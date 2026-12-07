using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using ReSekai;
using G = ReSekai.ReSekaiGui;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// Start screen (Title.unity): sync master data and the manifest, pick a song, its difficulty and vocal, set the game's
	/// own live settings (note speed, timing, note skin, tap sound…), then play the official chart as a solo live.
	/// The frame, the sync state and the settings page are ReSekaiLauncher's, as in the other ReSekai apps.
	/// </summary>
	public partial class SLBootDashboard : MonoBehaviour
	{
		private const float RowHeight = 54f;
		private const string PrefMusic = "LAST_MUSIC";
		private const string PrefVocal = "LAST_VOCAL";
		private const string PrefDifficulty = "LAST_DIFFICULTY";

		/// <summary>Bundles the OutGame and live screens load synchronously; fetched before entering (SekaiMV's list).</summary>
		private static readonly string[] PreloadPrefixes = { "font/", "ui/" };

		private static readonly MusicDifficulty[] Difficulties =
		{
			MusicDifficulty.easy, MusicDifficulty.normal, MusicDifficulty.hard, MusicDifficulty.expert, MusicDifficulty.master, MusicDifficulty.append
		};

		private static readonly Color[] DifficultyColors =
		{
			// The game's palette (uPalette difficulty_easy … difficulty_append, Resources/color/palettestore.asset).
			G.Hex(0x11DD77), G.Hex(0x33CCFF), G.Hex(0xFFCC00), G.Hex(0xFF4477), G.Hex(0xCC33FF), G.Hex(0xFF7DC9)
		};

		private static bool started;

		private ReSekaiLauncher launcher;
		private bool ready;
		private string search = string.Empty;
		private string shownFor;

		private const string PrefListFilter = "SL_LIST_FILTER";
		private const string PrefListSort = "SL_LIST_SORT";
		private static readonly string[] ListFilters = { "全部", "收藏", "玩过", "没玩过" };
		private static readonly string[] ListSorts = { "新歌在前", "按等级", "最近演奏", "按 ID" };
		private int listFilter = -1;
		private int listSort = -1;
		private readonly List<MasterMusicAll> shown = new List<MasterMusicAll>();
		private Vector2 listScroll;
		private Vector2 detailScroll;
		private float detailHeight;

		private List<MasterMusicAll> musics = new List<MasterMusicAll>();
		private int musicId;
		private int vocalId;
		private MusicDifficulty difficulty = MusicDifficulty.expert;

		private LiveSettingData settings;
		private SLLaunch.Outcome last;

		/// <summary>The display rate a 120 帧 live gets on this device (SLAndroidFiles.RefreshRate), -1 before it is asked.</summary>
		private float refresh120 = -1f;
		private bool lastIsBest;

		/// <summary>The statistics entry of the last result (null for auto plays): its share card.</summary>
		private SLStats.Play lastPlay;

		private static MasterDataManager Master => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		/// <summary>
		/// The game's SceneEntryPoint.Awake loads the built-in wordings before it creates the singletons
		/// (ApplicationLogger reads its format strings when it starts). Title.unity has no SceneEntryPoint.
		/// </summary>
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void LoadBuiltInWordings()
		{
			WordingManager.Init();
		}

		private void Awake()
		{
			launcher = new ReSekaiLauncher(new ReSekaiLauncher.Host
			{
				Page = "歌曲",
				MasterUrl = () => EnvironmentConfig.MasterDataBaseUrl,
				SetMasterUrl = url => EnvironmentConfig.MasterDataBaseUrl = url,
				SourceNames = new[] { "GitHub", "ghfast", "gh-proxy" },
				SourceUrls = new[]
				{
					EnvironmentConfig.DEFAULT_MASTER_DATA_BASE_URL, EnvironmentConfig.MIRROR_GHFAST_MASTER_DATA_BASE_URL,
					EnvironmentConfig.MIRROR_GHPROXY_MASTER_DATA_BASE_URL
				},
				Sync = force => SyncAsync(force).Forget(),
				CacheCleaned = () => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ClearCache(),
				RemoteCan = "选歌、开始演奏或自动演奏、用按键演奏、管理和编辑自制谱面、改演奏设置、看成绩、截图"
			});
		}

		private void Start()
		{
			Screen.sleepTimeout = SleepTimeout.NeverSleep;
			musicId = PlayerPrefs.GetInt(PrefMusic, 0);
			vocalId = PlayerPrefs.GetInt(PrefVocal, 0);
			difficulty = CP.TextUtility.StringToEnum(PlayerPrefs.GetString(PrefDifficulty, "expert"), MusicDifficulty.expert);
			settings = LiveSettingData.LoadFromStorage();
			last = SLLaunch.TakeOutcome();
			SLAndroidFiles.RefreshRate(0f, true);
			if (Application.targetFrameRate > 60) CP.FramerateUtility.SetFrameRate(60); // after a 120 帧 live, as the game's out-game screens
			SLReplay.End(); // a replay that never started (a download failed) gives the deck back too
			if (last?.Result != null && !last.Auto && last.Replayed == null)
			{
				string key = last.ChartId != null ? SLRecords.ChartKey(last.ChartId) : SLRecords.SongKey(last.MusicId, last.Difficulty);
				// Records are kept at the normal speed only; every play goes to the statistics with its speed.
				lastIsBest = Mathf.Approximately(last.Speed, 1f) && SLRecords.Add(key, last.Result);
				lastPlay = SLStats.Add(key, last.MusicId, last.Difficulty, last.ChartId, last.Result, last.Timing, last.Speed);
				if (lastPlay != null) SLReplay.Save(last.Recording, lastPlay.At);
			}
			if (last?.ChartId != null)
			{
				tab = Tab.Charts;
				chartId = last.ChartId;
			}
			string edited = SLLaunch.TakeEditedChart();
			if (edited != null)
			{
				tab = Tab.Charts;
				chartId = edited;
			}
			if (started && SLCdn.IsReady)
			{
				// Back from OutGame or the live: everything is still loaded.
				ready = true;
				launcher.Status = $"就绪  数据 {EnvironmentConfig.VersionData.DataVersion}";
				// The mirror route never sets the game's bundle address: a finished sync is what counts there.
				bool online = ReSekaiSource.Mirror ? SLCdn.Last != null : !string.IsNullOrEmpty(EnvironmentConfig.AssetBundleUrlBase);
				launcher.Net = online ? ReSekaiLauncher.NetState.Online : ReSekaiLauncher.NetState.Offline;
				BuildMusicList();
				return;
			}
			started = true;
			SyncAsync(false).Forget();
		}

		private void OnDestroy()
		{
			launcher.Dispose();
		}

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Escape)) launcher.Back();
		}

		// ------------------------------------------------------------------ work

		private void SetStatus(string text)
		{
			launcher.Status = text;
		}

		private async UniTaskVoid SyncAsync(bool forceCookie)
		{
			await launcher.Run("正在同步", true, ct => SyncCore(forceCookie, ct));
		}

		private async UniTask SyncCore(bool forceCookie, CancellationToken ct)
		{
			ready = false;
			bool online = await SLCdn.SyncAsync(forceCookie, SetStatus, ct);
			if (online)
			{
				launcher.Net = ReSekaiLauncher.NetState.Online;
			}
			else
			{
				ct.ThrowIfCancellationRequested();
				string why = launcher.Status;
				if (!await SLCdn.LoadCachedAsync(SetStatus))
				{
					launcher.Net = ReSekaiLauncher.NetState.Failed;
					launcher.Status = why + "（第一次使用需要联网）";
					return;
				}
				launcher.Net = ReSekaiLauncher.NetState.Offline;
				launcher.Status = "离线：只能玩已下载的歌曲。" + why;
			}
			// What TitleController did after loading master data: UI texts come from the wordings table.
			WordingManager.Init();
			WordingManager.AddMasterWording();
			SLMock.Use();
			BuildMusicList();
			if (online)
			{
				await PreloadAsync(ct);
				launcher.Status = $"就绪  数据 {EnvironmentConfig.VersionData.DataVersion}  {musics.Count} 首歌";
			}
			ready = true;
		}

		private async UniTask PreloadAsync(CancellationToken ct)
		{
			AssetBundleManager bundles = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			List<string> names = bundles.GetServerBundleNamesStartingWith(PreloadPrefixes);
			List<string> missing = SLCdn.GetMissingBundles(names);
			if (missing.Count > 0)
			{
				await SLCdn.DownloadBundlesAsync(missing, (text, p) =>
				{
					launcher.Status = "下载基础资源 " + text;
					launcher.Progress = p * 0.8f;
				}, ct);
			}
			await ReSekaiBundlePatcher.PrepareAsync(SLCdn.GetStoragePaths(names), (done, total) =>
			{
				launcher.Status = $"转换贴图 {done}/{total}（每个文件只做一次）";
				launcher.Progress = 0.8f + 0.2f * done / Mathf.Max(1, total);
			}, ct);
		}

		/// <summary>Songs with at least one chart, newest first.</summary>
		private void BuildMusicList()
		{
			long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			musics = Master.GetMasterMusicAllMap().Values
				.Where(m => m.music != null && m.musicDifficulties != null && m.musicDifficulties.Length > 0 && m.music.publishedAt <= now)
				.OrderByDescending(m => m.music.publishedAt).ThenByDescending(m => m.id).ToList();
			shownFor = null;
			if (musics.Count > 0 && musics.All(m => m.id != musicId))
			{
				SelectMusic(musics[0].id);
			}
			else if (musicId != 0)
			{
				EnsureVocal();
				EnsureDifficulty();
			}
		}

		/// <summary>Null until the master data is in (the list is built from it), so drawing before the first sync is safe.</summary>
		private MasterMusicAll Current => musicId == 0 || musics.Count == 0 ? null : Master.GetMasterMusicAll(musicId);

		private void SelectMusic(int id)
		{
			musicId = id;
			vocalId = 0;
			detailScroll = Vector2.zero;
			EnsureVocal();
			EnsureDifficulty();
			SavePicks();
		}

		private void SavePicks()
		{
			PlayerPrefs.SetInt(PrefMusic, musicId);
			PlayerPrefs.SetInt(PrefVocal, vocalId);
			PlayerPrefs.SetString(PrefDifficulty, difficulty.ToString());
			PlayerPrefs.Save();
		}

		private void EnsureVocal()
		{
			MasterMusicVocal[] vocals = Current?.musicVocals ?? new MasterMusicVocal[0];
			if (vocals.Length > 0 && vocals.All(v => v.id != vocalId))
			{
				// The vocal the game picks for the "default music" setting (MusicUtility.GetMasterMusicVocal), else the first.
				MasterMusicVocalModel vocal = Current == null ? null : MusicUtility.GetMasterMusicVocal(new MasterMusicAllModel(Current), ApplicationLocalSettings.LoadFromStorage().DefaultMusicType);
				vocalId = vocal?.Id ?? vocals.OrderBy(v => v.seq).First().id;
			}
		}

		/// <summary>Keeps the picked difficulty when the song has it, else the hardest one below it.</summary>
		private void EnsureDifficulty()
		{
			MasterMusicAll music = Current;
			if (music == null || music.ExistDifficulty(difficulty)) return;
			MusicDifficulty[] have = Difficulties.Where(music.ExistDifficulty).ToArray();
			if (have.Length == 0) return;
			MusicDifficulty[] below = have.Where(d => d < difficulty).ToArray();
			difficulty = below.Length > 0 ? below.Last() : have.First();
		}

		/// <summary>Null when the live starts, otherwise why not.</summary>
		private string Play(bool auto, bool perfect = false)
		{
			if (!ready || launcher.Busy || musicId == 0 || vocalId == 0)
			{
				return launcher.Busy ? "正在忙：" + launcher.Status : "列表还没准备好";
			}
			MasterMusicAll music = Current;
			if (music == null || !music.ExistDifficulty(difficulty))
			{
				return "这首歌没有这个难度";
			}
			SaveSettings();
			SavePicks();
			int song = musicId, vocal = vocalId;
			string diff = difficulty.ToString();
			StartLive(song, vocal, diff, () => SLLaunch.RequestPlay(song, vocal, diff, auto, perfect));
			return null;
		}

		/// <summary>The settings are the game's own LiveSettingData: what the live reads (LiveConfig.LoadOptionData).</summary>
		private void SaveSettings()
		{
			LiveSettingData.SaveToStorage(settings);
		}

		// ---- for the remote control (ReSekaiRemote)

		public bool IsBusy => launcher.Busy;

		public bool IsReady => ready;

		public string StatusLine => launcher.Status;

		public float Progress => launcher.Progress;

		public LiveSettingData Settings => settings;

		public SLLaunch.Outcome LastOutcome => last;

		/// <summary>The songs whose title, reading or id contains the query.</summary>
		public List<MasterMusicAll> FindMusics(string query)
		{
			query = (query ?? string.Empty).Trim();
			if (query.Length == 0)
			{
				return musics.ToList();
			}
			return musics.Where(m => m.id.ToString() == query || (m.music.title ?? string.Empty).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
				|| (m.music.pronunciation ?? string.Empty).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
		}

		public static string DescribeVocal(MasterMusicVocal v) => VocalName(v);

		/// <summary>The panel's own steps: pick the song, difficulty and vocal, then play. Null when it starts.</summary>
		public string RemotePlay(int id, string diff, int? vocal, bool auto, bool perfect = false)
		{
			if (!ready || launcher.Busy)
			{
				return launcher.Busy ? "正在忙：" + launcher.Status : "列表还没准备好（等同步完成）";
			}
			MasterMusicAll music = musics.FirstOrDefault(m => m.id == id);
			if (music == null)
			{
				return $"没有编号为 {id} 的歌（用 list_songs 查）";
			}
			tab = Tab.Songs;
			if (musicId != id)
			{
				SelectMusic(id);
			}
			if (!string.IsNullOrEmpty(diff))
			{
				MusicDifficulty d = CP.TextUtility.StringToEnum(diff, MusicDifficulty.none);
				if (d == MusicDifficulty.none || !music.ExistDifficulty(d))
				{
					return $"这首歌没有 {diff} 难度";
				}
				difficulty = d;
			}
			if (vocal.HasValue)
			{
				if (music.musicVocals == null || music.musicVocals.All(v => v.id != vocal.Value))
				{
					return $"这首歌没有编号为 {vocal.Value} 的演唱版本";
				}
				vocalId = vocal.Value;
			}
			return Play(auto || perfect, perfect);
		}

		/// <summary>Saves settings changed from the remote control.</summary>
		public void ApplySettings()
		{
			SaveSettings();
		}

		// ------------------------------------------------------------------ names

		private static string VocalCaption(MasterMusicVocal v)
		{
			return string.IsNullOrEmpty(v.caption) ? v.musicVocalType : v.caption;
		}

		private static string VocalName(MasterMusicVocal v)
		{
			string singers = Singers(v);
			return string.IsNullOrEmpty(singers) ? VocalCaption(v) : VocalCaption(v) + "  " + singers;
		}

		private static string CharacterName(MasterGameCharacter c)
		{
			return c == null ? "?" : (c.firstName ?? string.Empty) + (c.givenName ?? string.Empty);
		}

		/// <summary>Who sings this version (game characters and outside characters such as the original singer).</summary>
		private static string Singers(MasterMusicVocal v)
		{
			if (v.characters == null || v.characters.Length == 0)
			{
				return string.Empty;
			}
			return string.Join("・", v.characters.OrderBy(c => c.seq).Select(c =>
			{
				if (c.characterType == "game_character")
				{
					MasterGameCharacter g = Master.GetMasterGameCharacter(c.characterId);
					return g != null ? CharacterName(g) : "?";
				}
				MasterOutsideCharacter o = Master.GetMasterOutsideCharacter(c.characterId);
				return o != null ? o.name : "?";
			}));
		}

		public static string DifficultyLabel(MusicDifficulty d) => d.ToString().ToUpperInvariant();

		/// <summary>Best result on a difficulty: 0 none, 1 clear (a record), 2 FULL COMBO, 3 ALL PERFECT.</summary>
		private static int ResultLevel(int musicId, MusicDifficulty d)
		{
			SLRecords.Record r = SLRecords.Get(musicId, d.ToString());
			return r == null ? 0 : r.AllPerfect ? 3 : r.FullCombo ? 2 : 1;
		}

		/// <summary>The colours of the game's clear-status icons (Sprites/icon_clear, icon_fullCombo, icon_allPerfect: top and bottom).</summary>
		private static readonly Color MarkNone = G.Hex(0x4A4C6E), MarkClear = G.Hex(0xFDD03E), MarkFc = G.Hex(0xFE96F8), MarkApTop = G.Hex(0xEBA3FA), MarkApBottom = G.Hex(0x22EBD2);

		/// <summary>
		/// The song's difficulties as a 3×2 grid of diamonds in the list tile (EASY NORMAL HARD / EXPERT MASTER APPEND), coloured
		/// like the game's clear-status icons (UIPartsMusicDifficultyClearStatus): slate = not cleared, yellow = CLEAR, pink =
		/// FULL COMBO, pink over cyan = ALL PERFECT.
		/// </summary>
		private static void DrawDifficultyMarks(Rect tile, MasterMusicAll m)
		{
			const float half = 4.6f, step = 12f;
			float x0 = tile.center.x - step, y0 = tile.center.y - step / 2f;
			for (int i = 0; i < Difficulties.Length && i < 6; i++)
			{
				MusicDifficulty d = Difficulties[i];
				if (!m.ExistDifficulty(d)) continue;
				var c = new Vector2(x0 + (i % 3) * step, y0 + (i / 3) * step);
				int level = ResultLevel(m.id, d);
				Diamond(c, half, level == 0 ? MarkNone : level == 1 ? MarkClear : level == 2 ? MarkFc : MarkApTop);
				if (level == 3) Diamond(new Vector2(c.x, c.y + half * 0.4f), half * 0.6f, MarkApBottom);
			}
		}

		private static Texture2D diamondTexture;

		/// <summary>
		/// A square standing on its corner, <paramref name="half"/> from the centre to each corner: a tinted mask, since
		/// GUIUtility.RotateAroundPivot puts the pivot in the wrong place under the panel's scaled GUI.matrix.
		/// </summary>
		private static void Diamond(Vector2 c, float half, Color color)
		{
			if (Event.current.type != EventType.Repaint) return;
			if (diamondTexture == null)
			{
				const int n = 64;
				diamondTexture = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
				var px = new Color32[n * n];
				for (int y = 0; y < n; y++)
				{
					for (int x = 0; x < n; x++)
					{
						float d = Mathf.Abs(x + 0.5f - n / 2f) + Mathf.Abs(y + 0.5f - n / 2f);
						px[y * n + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01((n / 2f - 1f - d) / 1.5f) * 255f));
					}
				}
				diamondTexture.SetPixels32(px);
				diamondTexture.Apply(false, true);
			}
			GUI.DrawTexture(new Rect(c.x - half, c.y - half, half * 2f, half * 2f), diamondTexture, UnityEngine.ScaleMode.StretchToFill, true, 0f, color, 0f, 0f);
		}

		private static Color DifficultyColor(MusicDifficulty d)
		{
			int i = Array.IndexOf(Difficulties, d);
			return i >= 0 ? DifficultyColors[i] : G.TextDim;
		}

		private static string Credits(MasterMusic m)
		{
			var list = new List<string>(3);
			if (!string.IsNullOrEmpty(m.lyricist) && m.lyricist != "-") list.Add("作词 " + m.lyricist);
			if (!string.IsNullOrEmpty(m.composer) && m.composer != "-") list.Add("作曲 " + m.composer);
			if (!string.IsNullOrEmpty(m.arranger) && m.arranger != "-") list.Add("编曲 " + m.arranger);
			return string.Join(" · ", list);
		}

		// ------------------------------------------------------------------ drawing

		private void OnGUI()
		{
			RenderShareIfNeeded();
			bool dialog = (deckPick >= 0 || shareFor != null) && launcher.Page != 1;
			Rect body = launcher.Begin(dialog);
			if (launcher.Page == 1)
			{
				launcher.DrawSettings(body);
			}
			else if (body.width < 720f)
			{
				float h = Mathf.Round(body.height * 0.4f);
				DrawLeft(new Rect(body.x, body.y, body.width, h - 5f));
				DrawRight(new Rect(body.x, body.y + h + 5f, body.width, body.height - h - 5f));
			}
			else
			{
				float gap = launcher.Compact ? 10f : 20f;
				float w = Mathf.Round(Mathf.Clamp(body.width * 0.36f, 280f, 560f));
				DrawLeft(new Rect(body.x, body.y, w, body.height));
				DrawRight(new Rect(body.x + w + gap, body.y, body.width - w - gap, body.height));
			}
			if (dialog)
			{
				launcher.BeginModal();
				if (shareFor != null) DrawShareDialog();
				else DrawSkillPicker();
			}
			launcher.End();
		}

		private void DrawLeft(Rect rect)
		{
			if (tab == Tab.Songs) DrawList(rect);
			else DrawChartsList(rect);
		}

		private void DrawRight(Rect rect)
		{
			if (tab == Tab.Songs) DrawDetail(rect);
			else if (tab == Tab.Stats) DrawStatsDetail(rect);
			else DrawChartsDetail(rect);
		}

		/// <summary>The list of the chart tabs: the tabs, the library's import buttons, the charts.</summary>
		private void DrawChartsList(Rect rect)
		{
			G.Panel(rect);
			bool compact = launcher.Compact;
			float pad = compact ? 12f : 20f;
			var col = new G.Column(rect.x + pad, rect.y + pad, rect.width - pad * 2f);
			bool was = GUI.enabled;
			GUI.enabled = was && ready;
			DrawTabs(col.Take(compact ? 34f : 36f, 12f));
			if (tab == Tab.Charts) DrawChartListActions(col.Take(compact ? 38f : 40f, 12f));
			Rect view = new Rect(col.X, col.Y, rect.xMax - col.X - 6f, rect.yMax - col.Y - (compact ? 8f : 14f));
			if (tab == Tab.Charts) DrawChartList(view, col.W);
			else if (tab == Tab.Stats) DrawStatsList(view, col.W);
			else DrawCreatorList(view, col.W);
			GUI.enabled = was;
		}

		private void DrawList(Rect rect)
		{
			G.Panel(rect);
			bool compact = launcher.Compact;
			float pad = compact ? 12f : 20f;
			var col = new G.Column(rect.x + pad, rect.y + pad, rect.width - pad * 2f);
			bool was = GUI.enabled;
			GUI.enabled = was && ready;

			DrawTabs(col.Take(compact ? 34f : 36f, 12f));
			search = G.TextField(col.Take(compact ? 38f : 44f, 10f), "sl-search", search, 40, "搜索歌名或编号", ReSekaiIcon.Search);
			DrawListFilter(col.Take(compact ? 32f : 34f, 10f));
			string key = search + "|" + listFilter + "|" + listSort + "|" + difficulty + "|" + SLFavorites.Version + "|" + SLStats.All.Count + "|" + musics.Count;
			if (shownFor != key)
			{
				bool keepScroll = shownFor != null && shownFor.StartsWith(search + "|" + listFilter + "|" + listSort + "|") && listSort != 1;
				shownFor = key;
				shown.Clear();
				shown.AddRange(FilterAndSort(FindMusics(search)));
				if (!keepScroll) listScroll = Vector2.zero;
			}

			Rect view = new Rect(col.X, col.Y, rect.xMax - col.X - 6f, rect.yMax - col.Y - (compact ? 8f : 14f));
			if (shown.Count == 0)
			{
				G.Text(view, ready ? "没有符合的歌曲" : launcher.Busy ? "正在同步…" : "还没有歌曲数据", 13, G.TextFaint, false, TextAnchor.MiddleCenter);
				GUI.enabled = was;
				return;
			}
			float width = Mathf.Min(G.BeginScroll(10, view, ref listScroll, shown.Count * RowHeight), col.W);
			int first = Mathf.Max(0, Mathf.FloorToInt(listScroll.y / RowHeight));
			int lastRow = Mathf.Min(shown.Count - 1, Mathf.CeilToInt((listScroll.y + view.height) / RowHeight));
			for (int i = first; i <= lastRow; i++)
			{
				MasterMusicAll m = shown[i];
				bool on = m.id == musicId;
				Rect row = new Rect(0f, i * RowHeight, width, RowHeight - 4f);
				if (G.ListRow(row, on, m.id) && !on && !launcher.Busy) SelectMusic(m.id);
				if (Event.current.type != EventType.Repaint) continue;
				G.Text(new Rect(row.x + 6f, row.y, 42f, row.height), m.id.ToString(), 13, on ? G.AccentColor : G.TextFaint, false, TextAnchor.MiddleRight, false, ReSekaiFont.Mono);
				Rect tile = new Rect(row.x + 62f, row.center.y - 17f, 34f, 34f);
				G.Round(tile, 9f, on ? G.Accent(0.22f) : G.Raised);
				DrawDifficultyMarks(tile, m);
				MusicDifficulty shownDiff = listSort == 1 && m.ExistDifficulty(difficulty) ? difficulty : MusicDifficulty.master;
				int level = m.GetPlayLevelByDifficulty(shownDiff);
				string lv = level > 0 ? DifficultyShort(shownDiff) + " " + level : string.Empty;
				float lvWidth = lv.Length > 0 ? G.Measure(lv, 12, false, ReSekaiFont.Mono) + 8f : 0f;
				bool fav = SLFavorites.Has(m.id);
				float starWidth = fav ? 20f : 0f;
				G.Line(new Rect(row.x + 112f, row.y, row.width - 124f - lvWidth - starWidth, row.height), m.music.title, 14, G.TextColor, on);
				if (fav) ReSekaiIcons.Draw(new Rect(row.xMax - 10f - lvWidth - 18f, row.center.y - 8f, 16f, 16f), ReSekaiIcon.StarFilled, G.KeyColor, 14f);
				if (lv.Length > 0) G.Text(new Rect(row.xMax - 10f - lvWidth, row.y, lvWidth, row.height), lv, 12, G.TextFaint, false, TextAnchor.MiddleRight, false, ReSekaiFont.Mono);
			}
			G.EndScroll();
			GUI.enabled = was;
		}

		private const float FavoriteWidth = 92f;

		private const float MvWidth = 92f;

		/// <summary>看 MV: on Android, for a song with a 3D MV (MusicCategory.mv, the songs SekaiMV lists).</summary>
		private static bool HasMv(MasterMusicAll music) =>
			SLAndroidFiles.CanOpenMv && music.music?.Categories != null && music.music.Categories.Contains(MusicCategory.mv);

		/// <summary>Opens SekaiMV on this song and the chosen vocal.</summary>
		private void DrawMv(Rect r, int id)
		{
			if (G.Button(r, "看 MV", ReSekaiIcon.Play, G.Look.Outline, false, "在 SekaiMV 里看这首歌的 3D MV（这个演唱版本）", null, 13))
			{
				string error = SLAndroidFiles.OpenMv(id, vocalId);
				if (error != null) launcher.Status = error;
			}
		}

		private static void DrawFavorite(Rect r, int id)
		{
			bool fav = SLFavorites.Has(id);
			if (G.Button(r, fav ? "已收藏" : "收藏", fav ? ReSekaiIcon.StarFilled : ReSekaiIcon.Star, fav ? G.Look.Panel : G.Look.Outline, fav, null, null, 13))
			{
				SLFavorites.Toggle(id);
			}
		}

		/// <summary>全部 / 收藏 / 玩过 / 没玩过, and the order (a button that cycles).</summary>
		private void DrawListFilter(Rect r)
		{
			if (listFilter < 0) listFilter = Mathf.Clamp(PlayerPrefs.GetInt(PrefListFilter, 0), 0, ListFilters.Length - 1);
			if (listSort < 0) listSort = Mathf.Clamp(PlayerPrefs.GetInt(PrefListSort, 0), 0, ListSorts.Length - 1);
			float sortWidth = G.ButtonWidth(ListSorts[listSort], ReSekaiIcon.List, 12, r.height, null, ReSekaiIcon.None, null, false, 10f);
			int picked = G.Segmented(new Rect(r.x, r.y, r.width - sortWidth - 8f, r.height), ListFilters, listFilter, 12);
			if (picked >= 0 && picked != listFilter)
			{
				listFilter = picked;
				PlayerPrefs.SetInt(PrefListFilter, listFilter);
			}
			if (G.Button(new Rect(r.xMax - sortWidth, r.y, sortWidth, r.height), ListSorts[listSort], ReSekaiIcon.List, G.Look.Panel, false, "排序：" + string.Join(" / ", ListSorts), null, 12))
			{
				listSort = (listSort + 1) % ListSorts.Length;
				PlayerPrefs.SetInt(PrefListSort, listSort);
			}
		}

		/// <summary>The list filter and order on the search's songs (the master order is the newest first).</summary>
		private IEnumerable<MasterMusicAll> FilterAndSort(List<MasterMusicAll> found)
		{
			var lastPlayed = new Dictionary<int, long>();
			foreach (SLStats.Play p in SLStats.All)
			{
				if (p.ChartId == null) lastPlayed[p.MusicId] = Math.Max(p.At, lastPlayed.TryGetValue(p.MusicId, out long at) ? at : 0L);
			}
			bool Played(MasterMusicAll m) => lastPlayed.ContainsKey(m.id) || StatsDifficulties.Any(d => SLRecords.Get(m.id, d.ToString()) != null);
			IEnumerable<MasterMusicAll> list = found;
			switch (listFilter)
			{
			case 1:
				list = list.Where(m => SLFavorites.Has(m.id));
				break;
			case 2:
				list = list.Where(Played);
				break;
			case 3:
				list = list.Where(m => !Played(m));
				break;
			}
			switch (listSort)
			{
			case 1:
				// The selected difficulty's level, highest first (songs without it last).
				return list.Select((m, i) => (m, i)).OrderByDescending(x => x.m.ExistDifficulty(difficulty) ? x.m.GetPlayLevelByDifficulty(difficulty) : -1)
					.ThenBy(x => x.i).Select(x => x.m);
			case 2:
				return list.Select((m, i) => (m, i)).OrderByDescending(x => lastPlayed.TryGetValue(x.m.id, out long at) ? at : 0L).ThenBy(x => x.i).Select(x => x.m);
			case 3:
				// The song's number, oldest first: the order the community lists songs in.
				return list.OrderBy(m => m.id);
			default:
				return list;
			}
		}

		private void DrawDetail(Rect rect)
		{
			G.Panel(rect);
			MasterMusicAll music = Current;
			if (music == null)
			{
				G.Text(rect, ready ? "选择左边的歌曲" : "同步完成后在这里选难度和演唱版本", 14, G.TextFaint, false, TextAnchor.MiddleCenter);
				if (launcher.Busy) launcher.DrawBusy(new Rect(rect.x + 24f, rect.yMax - 108f, rect.width - 48f, 84f));
				return;
			}
			bool compact = launcher.Compact || rect.height < 500f;
			float pad = compact ? 14f : 32f;

			// Header of the song: number, title, who wrote it.
			float heroHeight = compact ? 72f : 132f;
			Rect hero = new Rect(rect.x, rect.y, rect.width, heroHeight);
			G.FadeRight(new Rect(hero.x + 1f, hero.y + 1f, hero.width - 2f, hero.height - 1f), G.Accent(0.1f), 17f);
			string number = "No. " + music.id;
			float tagWidth = G.TagWidth(number, 12, ReSekaiFont.Mono);
			if (compact)
			{
				G.Tag(new Rect(hero.x + pad, hero.y + 12f, tagWidth, 22f), number, G.AccentColor, G.Accent(0.16f), 12, ReSekaiFont.Mono);
				float mvRoom = HasMv(music) ? MvWidth + 10f : 0f;
				G.Line(new Rect(hero.x + pad + tagWidth + 10f, hero.y + 12f, hero.width - pad * 2f - tagWidth - 10f - FavoriteWidth - 10f - mvRoom, 22f), Credits(music.music), 12, G.TextDim);
				DrawFavorite(new Rect(hero.xMax - pad - FavoriteWidth, hero.y + 8f, FavoriteWidth, 30f), music.id);
				if (mvRoom > 0f) DrawMv(new Rect(hero.xMax - pad - FavoriteWidth - 10f - MvWidth, hero.y + 8f, MvWidth, 30f), music.id);
				G.Line(new Rect(hero.x + pad, hero.y + 36f, hero.width - pad * 2f, 30f), music.music.title, 19, G.TextColor, true);
			}
			else
			{
				G.Tag(new Rect(hero.x + pad, hero.y + 26f, tagWidth, 24f), number, G.AccentColor, G.Accent(0.16f), 12, ReSekaiFont.Mono);
				DrawFavorite(new Rect(hero.xMax - pad - FavoriteWidth, hero.y + 22f, FavoriteWidth, 34f), music.id);
				if (HasMv(music)) DrawMv(new Rect(hero.xMax - pad - FavoriteWidth - 10f - MvWidth, hero.y + 22f, MvWidth, 34f), music.id);
				G.Line(new Rect(hero.x + pad, hero.y + 56f, hero.width - pad * 2f, 42f), music.music.title, 28, G.TextColor, true);
				G.Line(new Rect(hero.x + pad, hero.y + 98f, hero.width - pad * 2f, 22f), Credits(music.music), 13, G.TextDim);
			}
			G.Fill(new Rect(hero.x + 1f, hero.yMax - 1f, hero.width - 2f, 1f), G.Hairline);

			// Play at the bottom.
			float barHeight = compact ? 68f : 100f;
			Rect bar = new Rect(rect.x + pad, rect.yMax - barHeight, rect.width - pad * 2f, barHeight);
			G.Fill(new Rect(bar.x, bar.y, bar.width, 1f), G.Hairline);
			Rect actions = compact ? new Rect(bar.x, bar.y + 10f, bar.width, 48f) : new Rect(bar.x, bar.y + 14f, bar.width, 72f);
			if (!launcher.DrawBusy(actions)) DrawPlay(actions, music, compact);

			bool was = GUI.enabled;
			GUI.enabled = was && ready && !launcher.Busy;
			float top = hero.yMax + 1f;
			Rect view = new Rect(rect.x + pad, top, rect.xMax - rect.x - pad - 8f, bar.y - top);
			float width = Mathf.Min(G.BeginScroll(20, view, ref detailScroll, detailHeight), rect.width - pad * 2f);
			float topPad = compact ? 12f : 22f;
			if (width >= 640f)
			{
				float leftWidth = Mathf.Round((width - 28f) * 0.5f);
				float a = DrawChart(new G.Column(0f, topPad, leftWidth), music);
				float b = DrawSettings(new G.Column(leftWidth + 28f, topPad, width - leftWidth - 28f));
				detailHeight = Mathf.Max(a, b) + 16f;
			}
			else
			{
				float a = DrawChart(new G.Column(0f, topPad, width), music);
				detailHeight = DrawSettings(new G.Column(0f, a + 22f, width)) + 16f;
			}
			G.EndScroll();
			GUI.enabled = was;
		}

		private static void Heading(Rect r, string title, string note)
		{
			float w = G.Measure(title, 15, true);
			G.Text(new Rect(r.x, r.y, w + 4f, r.height), title, 15, G.TextColor, true);
			if (note != null) G.Line(new Rect(r.x + w + 12f, r.y + 1f, r.width - w - 12f, r.height), note, 12, G.TextDim);
		}

		/// <summary>Difficulty, the best result on it, the last result and the vocal; returns where the column ends.</summary>
		private float DrawChart(G.Column col, MasterMusicAll music)
		{
			Heading(col.Take(24f, 10f), "难度", null);
			MusicDifficulty[] have = Difficulties.Where(music.ExistDifficulty).ToArray();
			float cellGap = 6f;
			float cellWidth = (col.W - cellGap * (have.Length - 1)) / Mathf.Max(1, have.Length);
			Rect cells = col.Take(58f, 10f);
			for (int i = 0; i < have.Length; i++)
			{
				MusicDifficulty d = have[i];
				bool on = d == difficulty;
				Rect r = new Rect(cells.x + i * (cellWidth + cellGap), cells.y, cellWidth, cells.height);
				Color c = DifficultyColor(d);
				if (G.Click(r, 0x5100 + (int)d, out bool hover, out bool down) && !on)
				{
					difficulty = d;
					SavePicks();
				}
				if (Event.current.type != EventType.Repaint) continue;
				G.Round(r, 12f, on ? new Color(c.r, c.g, c.b, 0.9f) : hover && !down ? G.ButtonColor : G.Raised);
				if (!on) G.RoundOutline(r, 12f, 1f, new Color(c.r, c.g, c.b, 0.55f));
				Color ink = on ? Color.white : c;
				G.Text(new Rect(r.x, r.y + 6f, r.width, 20f), DifficultyLabel(d), 11, ink, true, TextAnchor.MiddleCenter);
				G.Text(new Rect(r.x, r.y + 24f, r.width, 28f), music.GetPlayLevelByDifficulty(d).ToString(), 20, on ? Color.white : G.TextColor, true, TextAnchor.MiddleCenter, false, ReSekaiFont.Mono);
				int result = ResultLevel(music.id, d);
				if (result > 0 && r.width >= 64f)
				{
					// The best result in the bottom corner (the top holds the difficulty's name): AP, FC, or a tick for a clear.
					Rect badge = new Rect(r.xMax - 25f, r.yMax - 18f, 22f, 14f);
					if (result == 1) ReSekaiIcons.Draw(badge, ReSekaiIcon.Check, on ? Color.white : c, 12f);
					else G.Text(badge, result == 3 ? "AP" : "FC", 10, on ? Color.white : c, true, TextAnchor.MiddleCenter, false, ReSekaiFont.Mono);
				}
			}
			MasterMusicDifficulty md = music.GetMasterMusicDifficulty(difficulty);
			SLRecords.Record best = SLRecords.Get(music.id, difficulty.ToString());
			string bestLine = best == null ? "还没有成绩" : $"最高 {best.Score:N0} · 最大连击 {best.MaxCombo}" + (best.AllPerfect ? " · ALL PERFECT" : best.FullCombo ? " · FULL COMBO" : string.Empty);
			G.Line(col.Take(20f, 16f), (md != null ? $"物量 {md.totalNoteCount} · " : string.Empty) + bestLine, 12, G.TextDim);
			DrawEditorEntry(ref col, music);

			// The live that just ended when it was this song and difficulty, else this difficulty's newest play from the statistics.
			if (last != null && last.ChartId == null && last.MusicId == music.id && last.Difficulty == difficulty.ToString())
			{
				DrawLast(ref col);
			}
			else
			{
				List<SLStats.Play> plays = SLStats.Find(SLRecords.SongKey(music.id, difficulty.ToString()))?.Plays;
				if (plays != null && plays.Count > 0) DrawRecent(ref col, plays[plays.Count - 1]);
			}

			Heading(col.Take(24f, 10f), "演唱版本", null);
			foreach (MasterMusicVocal v in (music.musicVocals ?? new MasterMusicVocal[0]).OrderBy(v => v.seq))
			{
				bool on = v.id == vocalId;
				Rect row = col.Take(54f, 6f);
				if (G.Click(row, 0x7E00 + v.id, out bool hover, out bool down) && !on)
				{
					vocalId = v.id;
					SavePicks();
				}
				if (Event.current.type != EventType.Repaint) continue;
				G.Round(row, 12f, on ? Color.Lerp(G.Raised, G.AccentColor, 0.13f) : hover && !down ? G.ButtonColor : G.Raised);
				if (on) G.RoundOutline(row, 12f, 1f, G.Accent(0.6f));
				Rect ring = new Rect(row.x + 16f, row.center.y - 9f, 18f, 18f);
				G.RoundOutline(ring, 9f, 1.6f, on ? G.AccentColor : G.TextFaint);
				if (on) G.Dot(ring.center.x, ring.center.y, 4.5f, G.AccentColor);
				string singers = Singers(v);
				float tx = row.x + 48f, tw = row.xMax - tx - 12f;
				if (string.IsNullOrEmpty(singers))
				{
					G.Line(new Rect(tx, row.y, tw, row.height), VocalCaption(v), 14, G.TextColor, true);
				}
				else
				{
					G.Line(new Rect(tx, row.y + 6f, tw, 22f), VocalCaption(v), 14, G.TextColor, true);
					G.Line(new Rect(tx, row.y + 28f, tw, 18f), singers, 12, G.TextDim);
				}
			}
			return col.Y;
		}

		/// <summary>The result of the live that just ended.</summary>
		private void DrawLast(ref G.Column col)
		{
			MasterMusicAll m = Master.GetMasterMusicAll(last.MusicId);
			string title = last.ChartId != null ? SLCharts.Find(last.ChartId)?.Title ?? "谱面"
				: (m?.music?.title ?? last.MusicId.ToString()) + "  " + DifficultyLabel(CP.TextUtility.StringToEnum(last.Difficulty, MusicDifficulty.none));
			FreeLiveResultData r = last.Result;
			bool plain = last.Auto && !last.Perfect;
			float h = r == null || plain ? 64f : 132f;
			Rect box = col.Take(h, 18f);
			G.Round(box, 14f, G.Raised);
			G.RoundOutline(box, 14f, 1f, G.Accent(0.45f));
			G.Line(new Rect(box.x + 16f, box.y + 10f, box.width - 32f, 20f), (last.Replayed != null ? "重放 · " : "上一局 · ") + title + (Mathf.Approximately(last.Speed, 1f) ? string.Empty : $" · ×{last.Speed:0.##}") + (last.Perfect ? " · 完美演奏（不计成绩）" : last.Auto ? " · 自动演奏" : last.Replayed != null ? " · 不计成绩" : string.Empty), 12, G.TextDim);
			if (r == null)
			{
				G.Line(new Rect(box.x + 16f, box.y + 32f, box.width - 32f, 24f), "没有完成（中途退出或失败）", 15, G.TextColor, true);
				return;
			}
			if (plain)
			{
				// An auto play is not a record (SLRecords keeps only played results).
				G.Line(new Rect(box.x + 16f, box.y + 32f, box.width - 32f, 24f), "自动演奏完成（不计成绩）", 15, G.TextColor, true);
				return;
			}
			LivePersonalResultData my = r.myResult;
			bool fc = my.GoodCount == 0 && my.BadCount == 0 && my.MissCount == 0;
			string badge = fc && my.GreatCount == 0 ? "ALL PERFECT" : fc ? "FULL COMBO" : "CLEAR";
			G.Text(new Rect(box.x + 16f, box.y + 30f, box.width * 0.5f, 34f), my.TotalScore.ToString("N0"), 26, G.TextColor, true, TextAnchor.MiddleLeft, false, ReSekaiFont.Mono);
			int[] was = last.Replayed?.Result;
			bool same = was != null && was.Length >= 7 && was[0] == my.TotalScore && was[1] == my.PerfectCount && was[2] == my.GreatCount && was[3] == my.GoodCount
				&& was[4] == my.BadCount && was[5] == my.MissCount && was[6] == my.MaxCombo;
			string tail = badge + (lastIsBest && !last.Auto ? " · 新纪录" : string.Empty) + (last.Replayed == null ? string.Empty : same ? " · 和原局一致" : " · 和原局不同");
			float shareW = lastPlay != null ? 84f : 0f;
			G.Text(new Rect(box.x + box.width * 0.5f, box.y + 30f, box.width * 0.5f - 16f - shareW, 34f), tail, 14, G.AccentColor, true, TextAnchor.MiddleRight);
			if (lastPlay != null && G.Button(new Rect(box.xMax - 16f - 76f, box.y + 32f, 76f, 30f), "分享", ReSekaiIcon.Image, G.Look.Outline, false, "生成这一局的成绩图", null, 13))
			{
				OpenShare(lastPlay);
			}
			G.Line(new Rect(box.x + 16f, box.y + 70f, box.width - 32f, 20f),
				$"PERFECT {my.PerfectCount}  GREAT {my.GreatCount}  GOOD {my.GoodCount}  BAD {my.BadCount}  MISS {my.MissCount}", 12, G.TextColor, false, TextAnchor.MiddleLeft, ReSekaiFont.Mono);
			string detail = was == null || same ? $"最大连击 {my.MaxCombo}  FAST {my.FastCount}  LATE {my.LateCount}  FLICK {my.FlickCount}"
				: was.Length >= 7 ? $"原局 {was[0]:N0}  P {was[1]} GR {was[2]} GD {was[3]} B {was[4]} M {was[5]}  连击 {was[6]}" : "原局没有记下结果";
			G.Line(new Rect(box.x + 16f, box.y + 96f, box.width - 32f, 20f), detail, 12, was != null && !same ? G.AccentColor : G.TextDim, false, TextAnchor.MiddleLeft, ReSekaiFont.Mono);
		}

		/// <summary>The newest play of the shown song and difficulty (SLStats): when, the score, its judgments; share and replay.</summary>
		private void DrawRecent(ref G.Column col, SLStats.Play p)
		{
			Rect box = col.Take(124f, 18f);
			G.Round(box, 14f, G.Raised);
			string when = DateTimeOffset.FromUnixTimeMilliseconds(p.At).LocalDateTime.ToString("MM-dd HH:mm");
			string speed = Mathf.Approximately(p.Speed, 1f) || p.Speed <= 0f ? string.Empty : $" · ×{p.Speed:0.##}";
			G.Line(new Rect(box.x + 16f, box.y + 10f, box.width - 32f, 20f), $"这个难度最近一次 · {when}（{Ago(p.At)}）{speed}", 12, G.TextDim);
			G.Text(new Rect(box.x + 16f, box.y + 30f, box.width * 0.5f, 34f), p.Score.ToString("N0"), 26, G.TextColor, true, TextAnchor.MiddleLeft, false, ReSekaiFont.Mono);
			bool replay = SLReplay.Has(p.At);
			float bx = box.xMax - 16f - 76f;
			if (G.Button(new Rect(bx, box.y + 32f, 76f, 30f), "分享", ReSekaiIcon.Image, G.Look.Outline, false, "生成这一局的成绩图", null, 13)) OpenShare(p);
			if (replay)
			{
				bx -= 84f;
				if (G.Button(new Rect(bx, box.y + 32f, 76f, 30f), "重放", ReSekaiIcon.Play, G.Look.Outline, false, "按原来的按键再演一遍（不计成绩）", null, 13))
				{
					string error = StartReplay(p);
					if (error != null) launcher.Status = error;
				}
			}
			string badge = p.AllPerfect ? "ALL PERFECT" : p.FullCombo ? "FULL COMBO" : "CLEAR";
			G.Text(new Rect(box.x + box.width * 0.5f, box.y + 30f, bx - 8f - box.x - box.width * 0.5f, 34f), badge, 14, G.AccentColor, true, TextAnchor.MiddleRight);
			G.Line(new Rect(box.x + 16f, box.y + 70f, box.width - 32f, 20f),
				$"PERFECT {p.Perfect}  GREAT {p.Great}  GOOD {p.Good}  BAD {p.Bad}  MISS {p.Miss}", 12, G.TextColor, false, TextAnchor.MiddleLeft, ReSekaiFont.Mono);
			string timing = p.Timed > 0 ? $"  平均 {SLTiming.Lean(p.Mean)}  σ {p.Sd:0.0} ms" : string.Empty;
			G.Line(new Rect(box.x + 16f, box.y + 96f, box.width - 32f, 20f), $"最大连击 {p.MaxCombo}  FAST {p.Fast}  LATE {p.Late}{timing}", 12, G.TextDim, false, TextAnchor.MiddleLeft, ReSekaiFont.Mono);
		}

		/// <summary>The game's live settings (LiveSettingData, the ranges of its option screen); returns where the column ends.</summary>
		private float DrawSettings(G.Column col)
		{
			if (settings == null) settings = LiveSettingData.LoadFromStorage();
			bool changed = false;
			Heading(col.Take(24f, 10f), "演奏设置", null);
			float playSpeed = SLLaunch.SpeedSetting;
			if (Stepper(col.Take(44f, 2f), "演奏速度 ×", ref playSpeed, BGMPlayer.MinStretchSpeed, BGMPlayer.MaxStretchSpeed, 0.05f, "F2"))
			{
				SLLaunch.SpeedSetting = playSpeed;
			}
			G.Line(col.Take(18f, 8f), Mathf.Approximately(SLLaunch.SpeedSetting, 1f) ? "变速不变调；不是 1.00 时成绩不算最高纪录" : "变速不变调；这个速度的成绩只进统计，不算最高纪录", 12, G.TextFaint);
			SwitchRow(col.Take(40f, 2f), "音符流速跟着变速", SLLaunch.NoteSpeedFollows, v => SLLaunch.NoteSpeedFollows = v);
			G.Line(col.Take(18f, 8f), "开：变速时音符落下的快慢和 1.00 一样", 12, G.TextFaint);
			float speed = settings.NoteSpeed;
			if (Stepper(col.Take(44f, 8f), "音符速度", ref speed, 1f, 12f, 0.1f, "F1"))
			{
				settings.NoteSpeed = speed;
				changed = true;
			}
			float timing = settings.TimingAdjustData;
			if (Stepper(col.Take(44f, 8f), "判定时机", ref timing, -20f, 20f, 0.1f, "+0.0;-0.0;0.0"))
			{
				settings.TimingAdjustData = timing;
				changed = true;
			}
			int skins = Mathf.Max(1, ClientConfig.Live.CustomNoteSkinCount);
			int skin = Picker(col.Take(44f, 8f), "音符样式", settings.NoteSkinIndex, skins);
			if (skin != settings.NoteSkinIndex)
			{
				settings.NoteSkinIndex = skin;
				changed = true;
			}
			DrawSkinPreview(col.Take(72f, 10f), settings.NoteSkinIndex);
			int ses = Mathf.Max(1, ClientConfig.Live.CustomNoteSeCount);
			int se = Picker(col.Take(44f, 8f), "打击音效", settings.NoteSeIndex, ses);
			if (se != settings.NoteSeIndex)
			{
				settings.NoteSeIndex = se;
				changed = true;
			}
			float brightness = settings.Brightness * 100f;
			if (Stepper(col.Take(44f, 8f), "背景亮度 %", ref brightness, 50f, 100f, 10f, "F0"))
			{
				settings.Brightness = brightness / 100f;
				changed = true;
			}
			float lane = settings.LaneTransparent * 100f;
			if (Stepper(col.Take(44f, 8f), "轨道亮度 %", ref lane, 0f, 100f, 10f, "F0"))
			{
				settings.LaneTransparent = lane / 100f;
				changed = true;
			}
			changed |= SwitchRow(col.Take(40f, 6f), "镜像谱面", settings.IsMirror, v => settings.IsMirror = v);
			changed |= SwitchRow(col.Take(40f, 6f), "同时按的连线", settings.UseSimultaneousPushingLine, v => settings.UseSimultaneousPushingLine = v);
			changed |= SwitchRow(col.Take(40f, 6f), "FAST / LATE 显示在滑键", settings.IsFastLateFlick, v => settings.IsFastLateFlick = v);
			if (Application.isMobilePlatform)
			{
				// The game's own option (LiveSettingData.Use120FPS, FramerateUtility.SetFrameRate at the live's start). A press is
				// judged at the song time of the frame that reads it, so 120 frames halve that step. On a computer vsync sets the rate.
				changed |= SwitchRow(col.Take(40f, 2f), "120 帧", settings.Use120FPS, v => settings.Use120FPS = v);
				if (refresh120 < 0f) refresh120 = SLAndroidFiles.RefreshRate(120f, false);
				G.Line(col.Take(18f, 8f), refresh120 > 0f ? $"按帧判定，120 帧把每帧 17 ms 减半；演奏时请求 {refresh120:0} Hz（小米等系统只给白名单应用高刷时仍是 60）"
					: "这台设备现在没有 120 Hz 的屏幕模式（系统设置里的刷新率），打开也是 60 帧", 12, G.TextFaint);
			}
			if (changed) SaveSettings();
			SwitchRow(col.Take(40f, 2f), "实时偏差面板", SLLiveHud.On, v => SLLiveHud.On = v);
			if (SLLiveHud.On)
			{
				Rect sideRow = col.Take(36f, 6f);
				G.Text(new Rect(sideRow.x, sideRow.y, sideRow.width * 0.45f, sideRow.height), "放在", 13, G.TextDim);
				int pickedSide = G.Segmented(new Rect(sideRow.xMax - Mathf.Min(200f, sideRow.width * 0.55f), sideRow.y + 2f, Mathf.Min(200f, sideRow.width * 0.55f), sideRow.height - 4f),
					new[] { "左下", "右下" }, SLLiveHud.Side, 13);
				if (pickedSide >= 0 && pickedSide != SLLiveHud.Side) SLLiveHud.Side = pickedSide;
			}
			G.Line(col.Take(18f, 8f), "演奏时在角落显示最近音符的偏差，整体偏早边框变蓝，偏晚变橙", 12, G.TextFaint);
			DrawDeck(ref col);
			if (Application.isMobilePlatform) return col.Y;
			col.Take(10f, 0f);
			Heading(col.Take(24f, 8f), "按键", "鼠标也能打：点按、按住，拖动是滑键");
			KeyRow(col.Take(24f, 2f), "S D F J K L", "点按、长按，对应 6 条轨道");
			KeyRow(col.Take(24f, 2f), "W E R U I O", "滑键：按那条轨道正上方的键");
			KeyRow(col.Take(24f, 2f), "Esc", "暂停");
			return col.Y;
		}

		private static void KeyRow(Rect r, string keys, string what)
		{
			G.Text(new Rect(r.x, r.y, 112f, r.height), keys, 14, G.TextColor, true);
			G.Line(new Rect(r.x + 116f, r.y, r.width - 116f, r.height), what, 13, G.TextDim);
		}

		private static bool SwitchRow(Rect r, string label, bool value, Action<bool> set)
		{
			G.Text(new Rect(r.x, r.y, r.width - 60f, r.height), label, 14, G.TextColor);
			bool now = G.Switch(new Rect(r.xMax - 44f, r.center.y - 12f, 44f, 24f), value, label.GetHashCode());
			if (now == value) return false;
			set(now);
			return true;
		}

		/// <summary>A value with − and + buttons (the game's numeric selectors work the same way).</summary>
		private static bool Stepper(Rect r, string label, ref float value, float min, float max, float step, string format)
		{
			var row = new G.Row(r, 6f);
			Rect plus = row.FromRight(44f, 38f);
			Rect text = row.FromRight(70f, 38f);
			Rect minus = row.FromRight(44f, 38f);
			G.Text(row.Rest(), label, 14, G.TextColor);
			G.Round(text, 10f, G.Raised);
			G.Text(text, value.ToString(format), 15, G.TextColor, true, TextAnchor.MiddleCenter, false, ReSekaiFont.Mono);
			float before = value;
			if (G.Button(minus, "−", ReSekaiIcon.None, G.Look.Panel, false, null, null, 16)) value = Mathf.Max(min, Mathf.Round((value - step) / step) * step);
			if (G.Button(plus, "+", ReSekaiIcon.None, G.Look.Panel, false, null, null, 16)) value = Mathf.Min(max, Mathf.Round((value + step) / step) * step);
			return !Mathf.Approximately(before, value);
		}

		/// <summary>One of <paramref name="count"/> numbered choices.</summary>
		private int previewSkin = -1;
		private Texture skinPreview;
		private bool skinPreviewLoading;

		/// <summary>
		/// The skin's preview picture, as the game's note settings show it (OptionNoteSetting: notes_skinPreview.png of
		/// live/note_preview/customNN, LiveConfig.GetNotePreviewBundleName). Downloaded the first time a skin is shown.
		/// </summary>
		private void DrawSkinPreview(Rect r, int index)
		{
			float labelWidth = Mathf.Min(120f, r.width * 0.4f);
			Rect box = new Rect(r.x + labelWidth, r.y, r.width - labelWidth, r.height);
			if (previewSkin != index && !skinPreviewLoading && ready) LoadSkinPreviewAsync(index).Forget();
			if (Event.current.type != EventType.Repaint) return;
			G.Round(box, 12f, G.Raised);
			if (skinPreview != null && previewSkin == index)
			{
				GUI.DrawTexture(new Rect(box.x + 8f, box.y + 6f, box.width - 16f, box.height - 12f), skinPreview, ScaleMode.ScaleToFit);
			}
			else
			{
				G.Text(box, skinPreviewLoading ? "正在载入预览…" : "没有预览", 12, G.TextFaint, false, TextAnchor.MiddleCenter);
			}
		}

		private async UniTaskVoid LoadSkinPreviewAsync(int index)
		{
			skinPreviewLoading = true;
			previewSkin = index;
			try
			{
				string bundle = Sekai.Live.LiveConfig.GetNotePreviewBundleName(index);
				List<string> missing = SLCdn.GetMissingBundles(new List<string> { bundle });
				if (missing.Count > 0) await SLCdn.DownloadBundlesAsync(missing, null, this.GetCancellationTokenOnDestroy());
				if (this == null) return;
				Texture t = CP.SingletonMonoBehaviour<AssetManager>.Instance.LoadAssetBundle<Texture>(bundle, "notes_skinPreview.png");
				if (previewSkin == index) skinPreview = t;
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[SekaiSL] note skin preview {index}: {ex.Message}");
				if (previewSkin == index) skinPreview = null;
			}
			finally
			{
				skinPreviewLoading = false;
			}
		}

		private static int Picker(Rect r, string label, int value, int count)
		{
			float labelWidth = Mathf.Min(120f, r.width * 0.4f);
			G.Text(new Rect(r.x, r.y, labelWidth, r.height), label, 14, G.TextColor);
			string[] labels = Enumerable.Range(1, count).Select(i => i.ToString()).ToArray();
			Rect seg = new Rect(r.x + labelWidth, r.y + 2f, r.width - labelWidth, r.height - 4f);
			int picked = G.Segmented(seg, labels, Mathf.Clamp(value, 0, count - 1), 14);
			return picked >= 0 ? picked : value;
		}

		private void DrawPlay(Rect r, MasterMusicAll music, bool compact)
		{
			const float h = 48f;
			bool was = GUI.enabled;
			GUI.enabled = was && ready && vocalId != 0 && music.ExistDifficulty(difficulty);
			float playWidth = G.ButtonWidth("开始演奏", ReSekaiIcon.Play, 15, h, null, ReSekaiIcon.None, null, true, compact ? 18f : 28f);
			Rect play = new Rect(r.xMax - playWidth, r.center.y - h / 2f, playWidth, h);
			if (G.Button(play, "开始演奏", ReSekaiIcon.Play, G.Look.Accent, false, null, null, 15))
			{
				string error = Play(false);
				if (error != null) launcher.Status = error;
			}
			float left = DrawAutoButtons(play, perfect =>
			{
				string error = Play(true, perfect);
				if (error != null) launcher.Status = error;
			});
			GUI.enabled = was;
			if (Event.current.type != EventType.Repaint) return;
			float tw = left - r.x - 16f;
			if (tw < 120f) return;
			MasterMusicVocal vocal = (music.musicVocals ?? new MasterMusicVocal[0]).FirstOrDefault(v => v.id == vocalId);
			string line = DifficultyLabel(difficulty) + " " + music.GetPlayLevelByDifficulty(difficulty) + (vocal != null ? " · " + VocalCaption(vocal) : string.Empty);
			if (compact)
			{
				G.Line(new Rect(r.x, r.y, tw, r.height), line, 13, G.TextDim);
			}
			else
			{
				G.Line(new Rect(r.x, r.center.y - 20f, tw, 22f), line, 14, G.TextColor, true);
				G.Line(new Rect(r.x, r.center.y + 1f, tw, 18f), "2D 背景 · 资源在进入后由游戏的加载界面下载", 12, G.TextDim);
			}
		}
	}
}
