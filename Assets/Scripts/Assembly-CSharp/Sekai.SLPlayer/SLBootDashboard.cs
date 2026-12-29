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

		private readonly List<MasterMusicAll> shown = new List<MasterMusicAll>();
		private Vector2 listScroll;

		/// <summary>Scroll the song list to the picked song when it is drawn next (a new list, back from a live, 随机).</summary>
		private bool locateSong;

		/// <summary>The height the song list last showed in.</summary>
		private float listHeight;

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

		private readonly SLPreview preview = new SLPreview();
		private readonly SLJackets jackets = new SLJackets();

		/// <summary>The window lost the focus since the panel opened: no 试听 until it is back.</summary>
		private bool focusLost;

		/// <summary>How the listed songs answer the search (SLNames.Find); empty without a search.</summary>
		private readonly Dictionary<int, SLNames.Hit> hits = new Dictionary<int, SLNames.Hit>();

		/// <summary>The own-aliases field: the song it is for and its text, saved when it loses the keyboard.</summary>
		private int aliasFor;
		private string aliasText = string.Empty;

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
				SourceNames = EnvironmentConfig.MasterDataSourceNames,
				SourceUrls = EnvironmentConfig.MasterDataSourceUrls,
				Sync = force => SyncAsync(force, true).Forget(),
				CacheCleaned = () => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ClearCache(),
				RemoteCan = "选歌、开始演奏或自动演奏、按键演奏、管理和编辑自制谱面、修改演奏设置、查看成绩、截图",
				Downloads = new ReSekaiDownloadsPage.App
				{
					Unit = "首", Noun = "歌曲", Playing = "演奏时", Verb = "演奏",
					Shares = "和其他歌曲共用的文件会保留。", Keeps = "收藏、成绩和自制谱面不变，演奏时会重新下载。", LooseNote = "试听、演奏和取消的下载留下的",
					Queue = new ReSekaiDownloads.Host
					{
						List = SLDownloads.List, ListKey = _ => SLLaunch.LookKey(),
						Keep = name => PreloadPrefixes.Any(p => name.StartsWith(p, StringComparison.Ordinal)) || name.StartsWith("music/jacket/", StringComparison.Ordinal)
					},
					Make = SLDownloads.Make, Covers = SLDownloads.Covers,
					Picture = (r, item) => DrawJacket(r, ready && int.TryParse(item.key, out int id) ? Master.GetMasterMusicAll(id) : null, false, 10f),
					Batches = SLDownloads.Batches(() => musics, () => shown.Count > 0 ? shown : FilterAndSort(musics), () => listUnit > 0 ? $"（{UnitTips[listUnit] ?? UnitLabels[listUnit]}）" : string.Empty)
				}
			});
			download = new ReSekaiDownloadButton(launcher);
		}

		private ReSekaiDownloadButton download;

		/// <summary>After a sync and on every return: what is here, and once what was played before there was a queue.</summary>
		private async UniTaskVoid CheckDownloadsAsync()
		{
			await ReSekaiDownloads.CheckAsync();
			await ReSekaiDownloads.AdoptAsync(() => SLDownloads.PlayedBefore(musics));
			// A song just played was downloaded by the live itself.
			MasterMusicAll played = last != null && last.ChartId == null ? Master.GetMasterMusicAll(last.MusicId) : null;
			ReSekaiDownloads.Item item = played == null || launcher.Downloads == null ? null : SLDownloads.PlayedBefore(new[] { played }).FirstOrDefault();
			if (item == null || ReSekaiDownloads.Find(item.kind, item.key) != null) return;
			await ReSekaiDownloads.ListAsync(item, CancellationToken.None);
			ReSekaiDownloads.Adopt(item);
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
				locateChart = true;
			}
			string edited = SLLaunch.TakeEditedChart();
			if (edited != null)
			{
				tab = Tab.Charts;
				chartId = edited;
				locateChart = true;
			}
			if (started && SLCdn.IsReady)
			{
				// Back from OutGame or the live: everything is still loaded.
				ready = true;
				// Said in the status line only (the log, the remote control): no message over the page on every return.
				launcher.SetStatus($"就绪  数据 {EnvironmentConfig.VersionData.DataVersion}", false);
				// The mirror route never sets the game's bundle address: a finished sync is what counts there.
				bool online = ReSekaiSource.Mirror ? SLCdn.Last != null : !string.IsNullOrEmpty(EnvironmentConfig.AssetBundleUrlBase);
				launcher.Net = online ? ReSekaiLauncher.NetState.Online : ReSekaiLauncher.NetState.Offline;
				BuildMusicList();
				SLNames.RefreshAsync(online).Forget();
				CheckDownloadsAsync().Forget();
				ShowFaults();
				return;
			}
			started = true;
			SyncAsync(false, false).Forget();
		}

		/// <summary>The errors of the live just played (SLFaults): what was left out, and the text for a report.</summary>
		private void ShowFaults()
		{
			string faults = last?.Faults;
			if (faults == null) return;
			launcher.Ask("演奏中出了错", "出错的音符已跳过，其他音符照常判定。把错误信息复制给开发者，有助于找到原因。", "复制错误信息", false,
				() =>
				{
					GUIUtility.systemCopyBuffer = faults;
					launcher.Status = "已复制错误信息";
				}, "关闭");
		}

		private void OnDestroy()
		{
			SaveAlias();
			SaveVolumes();
			UnloadTapSound();
			preview.Dispose();
			jackets.Dispose();
			launcher.Dispose();
		}

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Escape) && spinId == 0)
			{
				// A text field with the keyboard takes the press first, as on the other apps' start pages (launcher.Back does
				// the same): Esc while typing in 新歌曲 / 歌曲信息 closed the whole form and dropped what was typed.
				if (ReSekaiInput.Typing) ReSekaiInput.LeaveField();
				else if (!CloseOnTop()) launcher.Back();
			}
			TickKeyBinding();
			if (ready && !launcher.Busy) SLCharts.RecountOne();
			if (ready && !launcher.Busy && songsVersion != SLSongs.Version) BuildMusicList();
			TickSpin();
			TickVolumes();
			bool online = launcher.Net == ReSekaiLauncher.NetState.Online;
			preview.Tick(PreviewVocal(), online);
			if (ready && !launcher.Busy) jackets.Tick(online);
		}

		/// <summary>Escape: closes what is open over the song page; false when nothing is.</summary>
		private bool CloseOnTop()
		{
			if (launcher.Page != 0 || launcher.Asking) return false;
			if (shareFor != null) CloseShare();
			else if (deckPick >= 0) deckPick = -1;
			else if (songForm != null)
			{
				if (!launcher.Busy) CloseSongForm();
			}
			else if (songPick != null) CloseSongPick();
			else if (filterOpen) filterOpen = false;
			else if (bindSlot >= 0) bindSlot = -1;
			else if (settingsOpen) CloseSettings();
			else return false;
			return true;
		}

		private void OnApplicationFocus(bool focus)
		{
			focusLost = !focus;
			if (!focus) preview.Tick(null, false); // Android stops calling Update here
		}

		/// <summary>The sound file of the picked vocal while the song list is open (试听), else null.</summary>
		private string PreviewVocal()
		{
			if (!SLPreview.On || focusLost || !ready || launcher.Busy || launcher.Page != 0 || tab != Tab.Songs || spinId != 0) return null;
			return Current?.musicVocals?.FirstOrDefault(v => v.id == vocalId)?.assetbundleName;
		}

		// ------------------------------------------------------------------ work

		private void SetStatus(string text)
		{
			launcher.Status = text;
		}

		/// <summary>
		/// The sync was asked for by the user (the chip, the menu): its success is said in a message. That of a start is
		/// not (the header says 已同步), so no message lies over the top of the page each time the app opens; going
		/// offline, a failure or a warning is always said. As SekaiMV does.
		/// </summary>
		private bool syncAsked;

		private async UniTaskVoid SyncAsync(bool forceCookie, bool asked)
		{
			syncAsked = asked;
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
					launcher.Status = why + "（首次使用需要联网）";
					return;
				}
				launcher.Net = ReSekaiLauncher.NetState.Offline;
				launcher.Status = "离线：仅可演奏已下载的歌曲。" + why;
			}
			// What TitleController did after loading master data: UI texts come from the wordings table.
			WordingManager.Init();
			WordingManager.AddMasterWording();
			SLSongs.Register();
			SLMock.Use();
			BuildMusicList();
			SLNames.RefreshAsync(online).Forget();
			if (online)
			{
				await PreloadAsync(ct);
				launcher.SetStatus($"就绪  数据 {EnvironmentConfig.VersionData.DataVersion}  {musics.Count} 首歌", syncAsked);
			}
			ready = true;
			CheckDownloadsAsync().Forget();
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
				launcher.Status = $"转换贴图 {done}/{total}（每个文件仅需转换一次）";
				launcher.Progress = 0.8f + 0.2f * done / Mathf.Max(1, total);
			}, ct);
		}

		/// <summary>What the list was built from (SLSongs.Version).</summary>
		private int songsVersion;

		/// <summary>Songs with at least one chart, newest first.</summary>
		private void BuildMusicList()
		{
			SLSongs.Register();
			songsVersion = SLSongs.Version;
			long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			musics = Master.GetMasterMusicAllMap().Values
				.Where(m => m.music != null && m.musicDifficulties != null && (m.musicDifficulties.Length > 0 || SLSongs.IsOwn(m.id)) && m.music.publishedAt <= now)
				.OrderByDescending(m => m.music.publishedAt).ThenByDescending(m => m.id).ToList();
			shownFor = null;
			unitSongs = null;
			SLNames.Clear();
			jackets.Retry();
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
			spinId = 0;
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
				vocalId = SLDownloads.DefaultVocal(Current);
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
				return launcher.Busy ? "正在处理其他任务，请稍后再试" : !ready ? "数据尚未同步完成，请稍后再试" : "请先选择歌曲";
			}
			MasterMusicAll music = Current;
			if (music == null || !music.ExistDifficulty(difficulty))
			{
				return "此歌曲没有该难度";
			}
			SaveSettings();
			SavePicks();
			if (SLSongs.IsOwn(musicId))
			{
				SLCharts.Entry chart = SLSongs.ChartOf(musicId, difficulty.ToString());
				return chart == null ? "此歌曲没有该难度" : PlayChart(chart, auto, perfect);
			}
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

		/// <summary>What the 试听 plays now (a vocal's assetbundleName), or null.</summary>
		public string PreviewPlaying => preview.Playing;

		/// <summary>
		/// The songs that answer the query by their number, names (title, reading, translations, aliases), writers or singers
		/// (SLNames.Find), in that order; <paramref name="found"/> gets how each one does.
		/// </summary>
		public List<MasterMusicAll> FindMusics(string query, Dictionary<int, SLNames.Hit> found = null)
		{
			query = (query ?? string.Empty).Trim();
			if (query.Length == 0)
			{
				return musics.ToList();
			}
			return musics.Select(m => (m, hit: SLNames.Find(m, query, SingerNames))).Where(x => x.hit.Match != SLNames.Match.None).OrderBy(x => x.hit.Match).Select(x =>
			{
				if (found != null) found[x.m.id] = x.hit;
				return x.m;
			}).ToList();
		}

		/// <summary>Everyone who sings one of the song's versions, for the search: Japanese and Latin names.</summary>
		private static IEnumerable<string> SingerNames(MasterMusicAll m)
		{
			foreach (MasterMusicVocal v in m.musicVocals ?? new MasterMusicVocal[0])
			{
				foreach (MasterMusicVocalCharacter c in v.characters ?? new MasterMusicVocalCharacter[0])
				{
					if (c.characterType == "game_character")
					{
						MasterGameCharacter g = Master.GetMasterGameCharacter(c.characterId);
						if (g == null) continue;
						yield return CharacterName(g);
						yield return g.FullNameEnglish;
					}
					else
					{
						MasterOutsideCharacter o = Master.GetMasterOutsideCharacter(c.characterId);
						if (o != null) yield return o.name;
					}
				}
			}
		}

		public static string DescribeVocal(MasterMusicVocal v) => VocalName(v);

		/// <summary>The panel's own steps: pick the song, difficulty and vocal, then play. Null when it starts.</summary>
		public string RemotePlay(int id, string diff, int? vocal, bool auto, bool perfect = false)
		{
			if (!ready || launcher.Busy)
			{
				return launcher.Busy ? "正在处理其他任务，请稍后再试" : "数据尚未同步完成，请稍后再试";
			}
			MasterMusicAll music = musics.FirstOrDefault(m => m.id == id);
			if (music == null)
			{
				return $"没有编号为 {id} 的歌（用 list_songs 查）";
			}
			tab = Tab.Songs;
			settingsOpen = filterOpen = false;
			if (musicId != id)
			{
				SelectMusic(id);
			}
			if (!string.IsNullOrEmpty(diff))
			{
				MusicDifficulty d = CP.TextUtility.StringToEnum(diff, MusicDifficulty.none);
				if (d == MusicDifficulty.none || !music.ExistDifficulty(d))
				{
					return $"此歌曲没有 {diff} 难度";
				}
				difficulty = d;
			}
			if (vocal.HasValue)
			{
				if (music.musicVocals == null || music.musicVocals.All(v => v.id != vocal.Value))
				{
					return $"此歌曲没有编号为 {vocal.Value} 的演唱版本";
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

		/// <summary>The game's score rank (S, A, B, C, D) and <paramref name="after"/>; empty when the level has none.</summary>
		private static string RankText(int score, int playLevel, string after)
		{
			if (playLevel <= 0) return string.Empty;
			MasterPlayLevelScore scores = Master.GetMasterPlayLevelScore(playLevel, LiveType.solo.ToString());
			return scores == null ? string.Empty : MusicUtility.GetScoreRankStr(score, scores) + after;
		}

		public static string DifficultyLabel(MusicDifficulty d) => d.ToString().ToUpperInvariant();

		/// <summary>Best result on a difficulty: 0 none, 1 clear (a record), 2 FULL COMBO, 3 ALL PERFECT.</summary>
		private static int ResultLevel(int musicId, MusicDifficulty d)
		{
			SLRecords.Record r = SLRecords.Get(musicId, d.ToString());
			return r == null ? 0 : r.AllPerfect ? 3 : r.FullCombo ? 2 : 1;
		}

		/// <summary>The colours of the game's clear-status icons (Sprites/icon_clear, icon_fullCombo, icon_allPerfect: top and bottom).</summary>
		private static readonly Color MarkClear = G.Hex(0xFDD03E), MarkFc = G.Hex(0xFE96F8), MarkApTop = G.Hex(0xEBA3FA), MarkApBottom = G.Hex(0x22EBD2);

		/// <summary>Not cleared: the light neutral of the palette in force (the game's slate icon would be a hole on white).</summary>
		private static Color MarkNone => G.Colors.Edge;

		private static readonly Dictionary<(Color, float, bool), Color> legible = new Dictionary<(Color, float, bool), Color>();

		/// <summary>
		/// One of the app's own bright colours (a difficulty, a judgment, FAST / LATE) made to stand <paramref name="ratio"/> : 1
		/// against white, its hue kept: 4.5 for text, 3 for a mark or a ground of white text (G.Readable, kept: it is worked out
		/// step by step). On slate and on the dark share card it is the colour as it is.
		/// </summary>
		private static Color Legible(Color c, float ratio)
		{
			if (G.OnSlate) return c;
			if (!legible.TryGetValue((c, ratio, G.Night), out Color deep)) legible[(c, ratio, G.Night)] = deep = G.Readable(c, ratio);
			return deep;
		}

		/// <summary>
		/// The song's difficulties (EASY … APPEND) as a row of diamonds from <paramref name="left"/>, coloured like the
		/// game's clear-status icons (UIPartsMusicDifficultyClearStatus): a light neutral = not cleared, yellow = CLEAR, pink =
		/// FULL COMBO, pink over cyan = ALL PERFECT.
		/// </summary>
		private static void DrawDifficultyMarks(float left, float y, MasterMusicAll m)
		{
			const float half = 4.2f, step = 10f;
			float x = left + half;
			foreach (MusicDifficulty d in Difficulties)
			{
				if (!m.ExistDifficulty(d)) continue;
				var c = new Vector2(x, y);
				x += step;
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
			if (spinId != 0)
			{
				// The game takes no taps until 随机 is done (ScreenLayerSoloLiveMusicSelectBase.OnShuffleStart).
				EventType type = Event.current.type;
				if (type != EventType.Repaint && type != EventType.Layout) Event.current.Use();
			}
			bool dialog = (deckPick >= 0 || shareFor != null || filterOpen || songForm != null || songPick != null) && launcher.Page == 0;
			Rect body = launcher.Begin(dialog);
			if (launcher.Page != 0)
			{
				launcher.DrawPage(body);
			}
			else if (settingsOpen)
			{
				DrawSettingsPage(body);
			}
			else if (body.width < 720f)
			{
				float h = Mathf.Round(body.height * 0.48f);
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
				else if (deckPick >= 0) DrawSkillPicker();
				else if (songForm != null) DrawSongForm();
				else if (songPick != null) DrawSongPick();
				else DrawFilterDialog();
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
			if (spinId != 0) DrawShuffle(rect);
			else if (tab == Tab.Songs) DrawDetail(rect);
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
			if (tab == Tab.Charts) DrawChartListActions(col.Take(G.ControlHeight, 12f));
			Rect view = new Rect(col.X, col.Y, rect.xMax - col.X - 6f, rect.yMax - col.Y - (compact ? 8f : 14f));
			if (tab == Tab.Charts) DrawChartList(view, col.W);
			else if (tab == Tab.Stats) DrawStatsList(view, col.W);
			else DrawCreatorList(view, col.W);
			GUI.enabled = was;
		}

		/// <summary>收藏 as wide as its longer state (已收藏, drawn bold), so it does not move when clicked; at least the old 92.</summary>
		private static float FavoriteWidth(float height) => Mathf.Max(92f, G.ButtonWidth("收藏", ReSekaiIcon.Star, 13, height),
			G.ButtonWidth("已收藏", ReSekaiIcon.StarFilled, 13, height, null, ReSekaiIcon.None, null, true));

		private static float MvWidth(float height) => Mathf.Max(92f, G.ButtonWidth("看 MV", ReSekaiIcon.Play, 13, height));

		/// <summary>看 MV: on Android, for a song with a 3D MV (MusicCategory.mv, the songs SekaiMV lists).</summary>
		private static bool HasMv(MasterMusicAll music) =>
			SLAndroidFiles.CanOpenMv && music.music?.Categories != null && music.music.Categories.Contains(MusicCategory.mv);

		/// <summary>Opens SekaiMV on this song and the chosen vocal.</summary>
		private void DrawMv(Rect r, int id)
		{
			if (G.Button(r, "看 MV", ReSekaiIcon.Play, G.Look.Outline, false, "在 SekaiMV 中观看此歌曲的 3D MV（当前演唱版本）", null, 13))
			{
				string error = SLAndroidFiles.OpenMv(id, vocalId);
				if (error != null) launcher.Status = error;
			}
		}

		/// <summary>试听 on or off.</summary>
		private static void DrawPreviewSwitch(Rect r)
		{
			bool on = SLPreview.On;
			if (G.Button(r, null, ReSekaiIcon.Music, on ? G.Look.Tinted : G.Look.Line, false, on ? "试听：开（点击关闭）" : "试听：关（点击开启）"))
			{
				SLPreview.On = !on;
			}
		}

		/// <summary>The buttons at the right of the song's header: 试听, 看 MV, 收藏; returns where they begin.</summary>
		private float DrawSongButtons(float right, float y, float height, MasterMusicAll music)
		{
			float favorite = FavoriteWidth(height);
			float x = right - favorite;
			DrawFavorite(new Rect(x, y, favorite, height), music.id);
			if (HasMv(music))
			{
				float mv = MvWidth(height);
				x -= mv + 10f;
				DrawMv(new Rect(x, y, mv, height), music.id);
			}
			x -= height + 10f;
			DrawPreviewSwitch(new Rect(x, y, height, height));
			return x;
		}

		/// <summary>The song's title, with its Chinese one after it when there is room; a click on the title copies it.</summary>
		private static void DrawSongTitle(Rect r, MasterMusicAll music, int size, int underSize)
		{
			string title = music.music.title;
			string zh = SLNames.Chinese(music);
			float width = G.Measure(title, size, true, ReSekaiFont.Game);
			float room = r.width - width - 14f;
			// The buttons above reach up to 4 units into this box: the copy area starts below them.
			float trim = size > 19 ? 4f : 1f;
			G.CopyOnClick(new Rect(r.x, r.y + trim, Mathf.Min(r.width, width), r.height - trim * 2f), title);
			if (zh != null && room >= Mathf.Min(120f, G.Measure(zh, underSize)))
			{
				G.Text(new Rect(r.x, r.y, width + 4f, r.height), title, size, G.TextColor, true, TextAnchor.MiddleLeft, false, ReSekaiFont.Game);
				G.Line(new Rect(r.x + width + 14f, r.y + (size - underSize) * 0.25f, room, r.height), zh, underSize, G.TextDim);
			}
			else
			{
				G.Line(r, title, size, G.TextColor, true, TextAnchor.MiddleLeft, ReSekaiFont.Game);
			}
		}

		private static void DrawFavorite(Rect r, int id)
		{
			bool fav = SLFavorites.Has(id);
			// As SekaiMV's: 收藏 the main thing on the header band (a white pill), 已收藏 a quiet tint.
			if (G.Button(r, fav ? "已收藏" : "收藏", fav ? ReSekaiIcon.StarFilled : ReSekaiIcon.Star, fav ? G.Look.Tinted : G.Look.Accent, false, null, null, 13))
			{
				SLFavorites.Toggle(id);
			}
		}

		private void DrawDetail(Rect rect)
		{
			G.Panel(rect);
			MasterMusicAll music = Current;
			if (music == null)
			{
				Message(rect, ready ? "请在左侧选择歌曲" : "同步完成后可在此选择难度和演唱版本", 14);
				if (launcher.Busy) launcher.DrawBusy(new Rect(rect.x + 24f, rect.yMax - 108f, rect.width - 48f, 84f));
				return;
			}
			bool compact = launcher.Compact || rect.height < 500f;
			float pad = compact ? 14f : 32f;

			// Header of the song on the slate band: number, title, who wrote it.
			float heroHeight = compact ? 72f : 132f;
			Rect hero = new Rect(rect.x, rect.y, rect.width, heroHeight);
			G.HeaderBand(hero, 20f);
			string number = SLSongs.IsOwn(music.id) ? "自制" : "No. " + music.id;
			float tagWidth = G.TagWidth(number, 12);
			float jacketSize = compact ? 52f : 96f;
			// The jacket in a white frame (深色: a faint light one), flat (no shadow).
			Rect jacketRect = new Rect(hero.x + pad, hero.y + (heroHeight - jacketSize) / 2f, jacketSize, jacketSize);
			float frame = compact ? 2f : 3f, jacketRadius = compact ? 9f : 14f;
			G.Round(new Rect(jacketRect.x - frame, jacketRect.y - frame, jacketSize + frame * 2f, jacketSize + frame * 2f), jacketRadius + frame, G.FrameColor);
			DrawJacket(jacketRect, music, true, jacketRadius);
			float left = hero.x + pad + jacketSize + (compact ? 12f : 22f);
			float titleWidth = hero.xMax - pad - left;
			using (G.Slate())
			{
				if (compact)
				{
					G.Tag(new Rect(left, hero.y + 12f, tagWidth, 22f), number, Color.white, G.Colors.Button, 12);
					float creditsLeft = left + tagWidth + 10f;
					float buttons = DrawSongButtons(hero.xMax - pad, hero.y + 8f, 30f, music);
					if (buttons - 10f - creditsLeft > 40f) G.Line(new Rect(creditsLeft, hero.y + 12f, buttons - 10f - creditsLeft, 22f), Credits(music.music), 12, G.TextDim);
					DrawSongTitle(new Rect(left, hero.y + 37f, titleWidth, 30f), music, 19, 14);
				}
				else
				{
					G.Tag(new Rect(left, hero.y + 24f, tagWidth, 24f), number, Color.white, G.Colors.Button, 12);
					DrawSongButtons(hero.xMax - pad, hero.y + 22f, 34f, music);
					DrawSongTitle(new Rect(left, hero.y + 52f, titleWidth, 42f), music, 28, 16);
					G.Line(new Rect(left, hero.y + 95f, titleWidth, 22f), Credits(music.music), 13, G.TextDim);
				}
			}

			// Play at the bottom.
			float barHeight = compact ? 68f : 100f;
			Rect bar = new Rect(rect.x + pad, rect.yMax - barHeight, rect.width - pad * 2f, barHeight);
			BottomBar(rect, bar.y);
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
				var side = new G.Column(leftWidth + 28f, topPad, width - leftWidth - 28f);
				DrawQuickSettings(ref side);
				DrawNames(ref side, music);
				detailHeight = Mathf.Max(a, side.Y) + 16f;
			}
			else
			{
				float a = DrawChart(new G.Column(0f, topPad, width), music);
				var rest = new G.Column(0f, a + 16f, width);
				DrawQuickSettings(ref rest);
				DrawNames(ref rest, music);
				detailHeight = rest.Y + 16f;
			}
			G.EndScroll();
			GUI.enabled = was;
		}

		/// <summary>The bottom bar of a detail panel (as SekaiMV's): a shade off the panel (G.FootColor) under a hairline across it.</summary>
		private static void BottomBar(Rect panel, float top)
		{
			G.RoundCorners(new Rect(panel.x, top, panel.width, panel.yMax - top), new Vector4(0f, 0f, 20f, 20f), G.FootColor);
			G.Fill(new Rect(panel.x, top, panel.width, 1.5f), G.Hairline);
		}

		/// <summary>A section title with its stripe and a dim note after it; <paramref name="font"/> Game for a song's title.</summary>
		private static void Heading(Rect r, string title, string note, ReSekaiFont font = ReSekaiFont.Ui)
		{
			float w;
			if (font == ReSekaiFont.Ui)
			{
				w = G.Title(r, title, 15);
			}
			else
			{
				// G.Title's stripe and text in another face (the kit's takes none).
				float type = G.TypeSize(15), stripe = Mathf.Round(type * 0.62f);
				G.Stripe(new Rect(r.x, r.center.y - type * 0.66f, stripe, type * 1.32f));
				G.Text(new Rect(r.x + stripe + 6f, r.y, r.width - stripe - 6f, r.height), title, 15, G.TextColor, true, TextAnchor.MiddleLeft, false, font);
				w = stripe + 6f + G.Measure(title, 15, true, font);
			}
			if (note != null) G.Line(new Rect(r.x + w + 12f, r.y + 1f, r.width - w - 12f, r.height), note, 12, G.TextDim);
		}

		/// <summary>One line of text that ends in "…" when its room is too small; the whole text is then the tip.</summary>
		private static void FitLabel(Rect r, string text, int size, Color color, bool bold = false, TextAnchor anchor = TextAnchor.MiddleLeft)
		{
			if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(text) || r.width < 1f) return;
			G.Line(r, text, size, color, bold, anchor);
			if (G.Measure(text, size, bold) > r.width && G.Hover(r)) G.SetTip(text);
		}

		/// <summary>A message in the middle of an empty list or pane, wrapped to its width.</summary>
		private static void Message(Rect r, string text, int size = 13)
		{
			G.Paragraph(new Rect(r.x + 12f, r.y, Mathf.Max(0f, r.width - 24f), r.height), text, size, G.TextFaint, false, TextAnchor.MiddleCenter);
		}

		private static readonly Dictionary<string[], string[][]> segmentHalves = new Dictionary<string[], string[][]>();

		/// <summary>The first half (rounded up) and the rest of an array of labels or tips, kept (the arrays are static).</summary>
		private static string[][] Halves(string[] all)
		{
			if (segmentHalves.TryGetValue(all, out string[][] halves)) return halves;
			int half = (all.Length + 1) / 2;
			halves = new[] { all.Take(half).ToArray(), all.Skip(half).ToArray() };
			segmentHalves[all] = halves;
			return halves;
		}

		/// <summary>
		/// The least width at which the kit's segmented choice shows every label whole. Narrower than its natural width
		/// (G.SegmentedWidth) it shares the width out in proportion to the labels and cuts a label whose share,
		/// less 8, is narrower than the label (measured bold: the chosen one is drawn bold).
		/// </summary>
		private static float SegmentedNeed(string[] labels, int fontSize)
		{
			float total = 0f, ratio = 0f;
			foreach (string label in labels)
			{
				float m = G.Measure(label, fontSize, true), share = Mathf.Ceil(m) + 22f;
				total += share;
				ratio = Mathf.Max(ratio, (m + 8f) / share);
			}
			return Mathf.Ceil(8f + total * ratio) + 1f;
		}

		/// <summary>
		/// A segmented choice on one line when every label stays whole on it, else on two (the first half of the labels on
		/// the first): squeezed onto one line the kit would cut the labels to "…". The index clicked among all the labels,
		/// or −1. <paramref name="labels"/> and <paramref name="tips"/> must be arrays that live on (their halves are kept).
		/// </summary>
		private static int WrappedSegmented(ref G.Column col, string[] labels, int selected, int fontSize, string[] tips, float height, float gapAfter)
		{
			if (labels.Length < 4 || SegmentedNeed(labels, fontSize) <= col.W)
			{
				return G.Segmented(col.Take(height, gapAfter), labels, selected, fontSize, -1, tips);
			}
			string[][] parts = Halves(labels);
			string[][] partTips = tips != null ? Halves(tips) : null;
			int picked = -1, from = 0;
			for (int p = 0; p < 2; p++)
			{
				int count = parts[p].Length;
				int on = selected >= from && selected < from + count ? selected - from : -1;
				int i = G.Segmented(col.Take(height, p == 0 ? 6f : gapAfter), parts[p], on, fontSize, -1, partTips?[p]);
				if (i >= 0) picked = from + i;
				from += count;
			}
			return picked;
		}

		/// <summary>Difficulty, the best result on it, the last result and the vocal; returns where the column ends.</summary>
		private float DrawChart(G.Column col, MasterMusicAll music)
		{
			Heading(col.Take(24f, 10f), "难度", SLSongs.IsOwn(music.id) && music.musicDifficulties.Length == 0 ? "暂无谱面" : null);
			MusicDifficulty[] have = Difficulties.Where(music.ExistDifficulty).ToArray();
			const float cellGap = 6f, cellHeight = 58f;
			// One row of cards; two when a row leaves a card narrower than its difficulty's name (six on a phone's pane).
			float need = 0f;
			foreach (MusicDifficulty d in have) need = Mathf.Max(need, G.Measure(DifficultyLabel(d), 11, true) + 4f);
			int perRow = Mathf.Max(1, have.Length);
			if (have.Length > 3 && (col.W - cellGap * (perRow - 1)) / perRow < need) perRow = (have.Length + 1) / 2;
			int rows = (have.Length + perRow - 1) / perRow;
			float cellWidth = (col.W - cellGap * (perRow - 1)) / perRow;
			Rect cells = col.Take(rows > 0 ? rows * cellHeight + (rows - 1) * cellGap : 0f, 10f);
			for (int i = 0; i < have.Length; i++)
			{
				MusicDifficulty d = have[i];
				bool on = d == difficulty;
				Rect r = new Rect(cells.x + i % perRow * (cellWidth + cellGap), cells.y + i / perRow * (cellHeight + cellGap), cellWidth, cellHeight);
				Color c = DifficultyColor(d);
				if (G.Click(r, 0x5100 + (int)d, out bool hover, out bool down) && !on)
				{
					difficulty = d;
					SavePicks();
				}
				if (Event.current.type != EventType.Repaint) continue;
				// The chosen one filled with its colour (deepened so white reads on it), the others white in a frame of it.
				Color deep = Legible(c, 3f);
				if (on)
				{
					G.Round(r, 14f, deep);
				}
				else
				{
					G.Round(r, 14f, hover && !down ? G.Raised : G.PanelColor);
					G.RoundOutline(r, 14f, 2f, deep);
				}
				Color ink = on ? Color.white : Legible(c, 4.5f);
				G.Text(new Rect(r.x, r.y + 6f, r.width, 20f), DifficultyLabel(d), 11, ink, true, TextAnchor.MiddleCenter);
				G.Text(new Rect(r.x, r.y + 24f, r.width, 28f), music.GetPlayLevelByDifficulty(d).ToString(), 20, on ? Color.white : G.TextColor, true, TextAnchor.MiddleCenter, false, ReSekaiFont.Display);
				int result = ResultLevel(music.id, d);
				if (result > 0 && r.width >= 64f)
				{
					// The best result in the bottom corner (the top holds the difficulty's name): AP, FC, or a tick for a clear.
					Rect badge = new Rect(r.xMax - 25f, r.yMax - 18f, 22f, 14f);
					if (result == 1) ReSekaiIcons.Draw(badge, ReSekaiIcon.Check, ink, 12f);
					else G.Text(badge, result == 3 ? "AP" : "FC", 10, ink, true, TextAnchor.MiddleCenter, false, ReSekaiFont.Mono);
				}
			}
			MasterMusicDifficulty md = music.GetMasterMusicDifficulty(difficulty);
			SLRecords.Record best = SLRecords.Get(music.id, difficulty.ToString());
			string bestLine = best == null ? "暂无成绩" : $"{RankText(best.Score, music.GetPlayLevelByDifficulty(difficulty), " · ")}最高 {best.Score:N0} · 最大连击 {best.MaxCombo}" + (best.AllPerfect ? " · ALL PERFECT" : best.FullCombo ? " · FULL COMBO" : string.Empty);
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
				// As SekaiMV's: white in a lavender frame, the chosen one tinted in an accent frame.
				G.Round(row, 16f, on ? Color.Lerp(G.PanelColor, G.AccentColor, 0.1f) : hover && !down ? G.Raised : G.PanelColor);
				G.RoundOutline(row, 16f, 2f, on ? G.AccentLight : G.Colors.Edge);
				Rect ring = new Rect(row.x + 16f, row.center.y - 9f, 18f, 18f);
				if (on)
				{
					G.Dot(ring.center.x, ring.center.y, 9f, G.AccentFill);
					G.Dot(ring.center.x, ring.center.y, 3.5f, Color.white);
				}
				else
				{
					G.RoundOutline(ring, 9f, 2f, G.Colors.Edge);
				}
				string singers = Singers(v);
				float tx = row.x + 48f, tw = row.xMax - tx - 12f;
				if (string.IsNullOrEmpty(singers))
				{
					G.Line(new Rect(tx, row.y, tw, row.height), VocalCaption(v), 14, G.TextColor, true, TextAnchor.MiddleLeft, ReSekaiFont.Game);
				}
				else
				{
					G.Line(new Rect(tx, row.y + 6f, tw, 22f), VocalCaption(v), 14, G.TextColor, true, TextAnchor.MiddleLeft, ReSekaiFont.Game);
					G.Line(new Rect(tx, row.y + 28f, tw, 18f), singers, 12, on ? G.AccentInk : G.TextDim, false, TextAnchor.MiddleLeft, ReSekaiFont.Game);
				}
			}
			return col.Y;
		}

		private const string AliasField = "sl-alias";

		/// <summary>The song's other names, and the field for the user's own aliases.</summary>
		private void DrawNames(ref G.Column col, MasterMusicAll music)
		{
			col.Space(10f);
			Heading(col.Take(24f, 8f), "译名和别名", "均可用于搜索");
			string names = string.Join(" · ", new[] { SLNames.Chinese(music), SLNames.English(music) }.Where(n => n != null).Distinct(StringComparer.OrdinalIgnoreCase));
			if (names.Length > 0) G.Paragraph(col.Take(G.ParagraphHeight(names, 13, col.W), 8f), names, 13, G.TextDim);
			bool editing = GUI.GetNameOfFocusedControl() == AliasField;
			if (aliasFor != music.id)
			{
				SaveAlias();
				aliasFor = music.id;
				aliasText = SLNames.Own(music.id);
				if (editing) GUIUtility.keyboardControl = 0;
			}
			else if (!editing && Event.current.type == EventType.Repaint)
			{
				SaveAlias();
			}
			aliasText = G.TextField(col.Take(40f, 4f), AliasField, aliasText, 120, "添加自定义别名，以逗号分隔");
			G.Line(col.Take(18f, 8f), "译名 Moesekai（pjsk.moe）· 别名 Haruki", 12, G.TextFaint);
		}

		private void SaveAlias()
		{
			if (aliasFor == 0 || aliasText == SLNames.Own(aliasFor)) return;
			SLNames.SetOwn(aliasFor, aliasText);
			aliasText = SLNames.Own(aliasFor);
		}

		/// <summary>The 分享 button of a result box: what its label needs, at least the old 76.</summary>
		private static float ShareWidth => Mathf.Max(76f, G.ButtonWidth("分享", ReSekaiIcon.Image, 13, 30f));

		/// <summary>Where the text after a result box's score may start: the score's measured end and a gap.</summary>
		private static float ScoreRight(Rect box, string score) => box.x + 16f + G.Measure(score, 26, true, ReSekaiFont.Display) + 14f;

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
			G.RoundOutline(box, 14f, 2f, G.AccentLight);
			G.Line(new Rect(box.x + 16f, box.y + 10f, box.width - 32f, 20f), (last.Replayed != null ? "重放 · " : "上一局 · ") + title + (Mathf.Approximately(last.Speed, 1f) ? string.Empty : $" · ×{last.Speed:0.##}") + (last.Perfect ? " · 完美演奏（不计成绩）" : last.Auto ? " · 自动演奏" : last.Replayed != null ? " · 不计成绩" : string.Empty), 12, G.TextDim);
			if (r == null)
			{
				G.Line(new Rect(box.x + 16f, box.y + 32f, box.width - 32f, 24f), "未完成（中途退出或失败）", 15, G.TextColor, true);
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
			string score = my.TotalScore.ToString("N0");
			G.Text(new Rect(box.x + 16f, box.y + 30f, box.width * 0.5f, 34f), score, 26, G.TextColor, true, TextAnchor.MiddleLeft, false, ReSekaiFont.Display);
			int[] was = last.Replayed?.Result;
			bool same = was != null && was.Length >= 7 && was[0] == my.TotalScore && was[1] == my.PerfectCount && was[2] == my.GreatCount && was[3] == my.GoodCount
				&& was[4] == my.BadCount && was[5] == my.MissCount && was[6] == my.MaxCombo;
			string tail = (last.ChartId == null && m != null ? RankText(my.TotalScore, m.GetPlayLevelByDifficulty(CP.TextUtility.StringToEnum(last.Difficulty, MusicDifficulty.none)), " · ") : string.Empty) + badge + (lastIsBest && !last.Auto ? " · 新纪录" : string.Empty) + (last.Replayed == null ? string.Empty : same ? " · 和原局一致" : " · 和原局不同");
			float shareW = lastPlay != null ? ShareWidth : 0f;
			// The rank and badges between the score and the share button, cut short (with a tip) rather than over the score.
			float tailX = ScoreRight(box, score);
			FitLabel(new Rect(tailX, box.y + 30f, box.xMax - 16f - (shareW > 0f ? shareW + 8f : 0f) - tailX, 34f), tail, 14, G.AccentInk, true, TextAnchor.MiddleRight);
			if (lastPlay != null && G.Button(new Rect(box.xMax - 16f - shareW, box.y + 32f, shareW, 30f), "分享", ReSekaiIcon.Image, G.Look.Outline, false, "生成本局的成绩图", null, 13))
			{
				OpenShare(lastPlay);
			}
			G.Line(new Rect(box.x + 16f, box.y + 70f, box.width - 32f, 20f),
				$"PERFECT {my.PerfectCount}  GREAT {my.GreatCount}  GOOD {my.GoodCount}  BAD {my.BadCount}  MISS {my.MissCount}", 12, G.TextColor, false, TextAnchor.MiddleLeft, ReSekaiFont.Mono);
			string detail = was == null || same ? $"最大连击 {my.MaxCombo}  FAST {my.FastCount}  LATE {my.LateCount}  FLICK {my.FlickCount}"
				: was.Length >= 7 ? $"原局 {was[0]:N0}  P {was[1]} GR {was[2]} GD {was[3]} B {was[4]} M {was[5]}  连击 {was[6]}" : "原局未记录结果";
			G.Line(new Rect(box.x + 16f, box.y + 96f, box.width - 32f, 20f), detail, 12, was != null && !same ? G.AccentInk : G.TextDim, false, TextAnchor.MiddleLeft, ReSekaiFont.Mono);
		}

		/// <summary>The newest play of the shown song and difficulty (SLStats): when, the score, its judgments; share and replay.</summary>
		private void DrawRecent(ref G.Column col, SLStats.Play p)
		{
			Rect box = col.Take(124f, 18f);
			G.Round(box, 14f, G.Raised);
			// The date and time once, with the year when it is not this one: the "(today's time or the date)" that followed
			// only repeated it ("12-15 02:36（2026-12-15）", "02:36（02:36）").
			DateTime at = DateTimeOffset.FromUnixTimeMilliseconds(p.At).LocalDateTime;
			string when = at.ToString(at.Year == DateTime.Now.Year ? "MM-dd HH:mm" : "yyyy-MM-dd HH:mm");
			string speed = Mathf.Approximately(p.Speed, 1f) || p.Speed <= 0f ? string.Empty : $" · ×{p.Speed:0.##}";
			G.Line(new Rect(box.x + 16f, box.y + 10f, box.width - 32f, 20f), $"本难度最近一次 · {when}{speed}", 12, G.TextDim);
			string score = p.Score.ToString("N0");
			G.Text(new Rect(box.x + 16f, box.y + 30f, box.width * 0.5f, 34f), score, 26, G.TextColor, true, TextAnchor.MiddleLeft, false, ReSekaiFont.Display);
			bool replay = SLReplay.Has(p.At);
			float bx = box.xMax - 16f - ShareWidth;
			if (G.Button(new Rect(bx, box.y + 32f, ShareWidth, 30f), "分享", ReSekaiIcon.Image, G.Look.Outline, false, "生成本局的成绩图", null, 13)) OpenShare(p);
			if (replay)
			{
				float replayW = Mathf.Max(76f, G.ButtonWidth("重放", ReSekaiIcon.Play, 13, 30f));
				bx -= replayW + 8f;
				if (G.Button(new Rect(bx, box.y + 32f, replayW, 30f), "重放", ReSekaiIcon.Play, G.Look.Outline, false, "按原局的按键重新演奏一遍（不计成绩）", null, 13))
				{
					string error = StartReplay(p);
					if (error != null) launcher.Status = error;
				}
			}
			string badge = RankText(p.Score, Current?.GetPlayLevelByDifficulty(difficulty) ?? 0, " · ") + (p.AllPerfect ? "ALL PERFECT" : p.FullCombo ? "FULL COMBO" : "CLEAR");
			float badgeX = ScoreRight(box, score);
			FitLabel(new Rect(badgeX, box.y + 30f, bx - 8f - badgeX, 34f), badge, 14, G.AccentInk, true, TextAnchor.MiddleRight);
			G.Line(new Rect(box.x + 16f, box.y + 70f, box.width - 32f, 20f),
				$"PERFECT {p.Perfect}  GREAT {p.Great}  GOOD {p.Good}  BAD {p.Bad}  MISS {p.Miss}", 12, G.TextColor, false, TextAnchor.MiddleLeft, ReSekaiFont.Mono);
			string timing = p.Timed > 0 ? $"  平均 {SLTiming.Lean(p.Mean)}  σ {p.Sd:0.0} ms" : string.Empty;
			G.Line(new Rect(box.x + 16f, box.y + 96f, box.width - 32f, 20f), $"最大连击 {p.MaxCombo}  FAST {p.Fast}  LATE {p.Late}{timing}", 12, G.TextDim, false, TextAnchor.MiddleLeft, ReSekaiFont.Mono);
		}

		private void DrawPlay(Rect r, MasterMusicAll music, bool compact)
		{
			const float h = 48f;
			bool was = GUI.enabled;
			GUI.enabled = was && ready && vocalId != 0 && music.ExistDifficulty(difficulty);
			PlayButtonWidths(r.width, h, compact, out float playWidth, out float autoWidth, out float perfectWidth);
			Rect play = new Rect(r.xMax - playWidth, r.center.y - h / 2f, playWidth, h);
			if (G.Button(play, "开始演奏", ReSekaiIcon.Play, G.Look.Accent, false, null, null, 15))
			{
				string error = Play(false);
				if (error != null) launcher.Status = error;
			}
			float left = DrawAutoButtons(play, autoWidth, perfectWidth, perfect =>
			{
				string error = Play(true, perfect);
				if (error != null) launcher.Status = error;
			});
			GUI.enabled = was;
			if (download.On && !SLSongs.IsOwn(music.id))
			{
				bool online = launcher.Net == ReSekaiLauncher.NetState.Online;
				if (Event.current.type == EventType.Layout) download.Refresh(musicId + "|" + vocalId, () => ready && vocalId != 0 ? SLDownloads.SongItem(music, new[] { vocalId }) : null, ready && !launcher.Busy);
				// Where the words beside it would have no room left, its icon.
				float dw = ReSekaiDownloadButton.Width(G.LargeControlHeight);
				bool icon = left - r.x < dw + 150f;
				if (icon) dw = G.LargeControlHeight;
				if (left - r.x >= dw + 8f)
				{
					left -= dw + 10f;
					download.Draw(new Rect(left, r.center.y - G.LargeControlHeight / 2f, dw, G.LargeControlHeight), online, () => SLDownloads.SongWith(music, vocalId), icon);
				}
			}
			if (Event.current.type != EventType.Repaint) return;
			float tw = left - r.x - 16f;
			if (tw < 48f) return;
			MasterMusicVocal vocal = (music.musicVocals ?? new MasterMusicVocal[0]).FirstOrDefault(v => v.id == vocalId);
			string line = DifficultyLabel(difficulty) + " " + music.GetPlayLevelByDifficulty(difficulty) + (vocal != null && tw >= 100f ? " · " + VocalCaption(vocal) : string.Empty);
			if (!compact && tw < 100f)
			{
				// Room for the difficulty alone, on two lines.
				string name = DifficultyLabel(difficulty);
				int small = 14;
				while (small > 10 && G.Measure(name, small, true, ReSekaiFont.Game) > tw) small--;
				G.Line(new Rect(r.x, r.center.y - 20f, tw, 20f), name, small, G.TextColor, true, TextAnchor.MiddleLeft, ReSekaiFont.Game);
				G.Line(new Rect(r.x, r.center.y, tw, 20f), "Lv." + music.GetPlayLevelByDifficulty(difficulty), 13, G.TextDim);
				return;
			}
			// The version's name is long for some: smaller letters before it is cut.
			int size = compact ? 13 : 14;
			while (size > 11 && G.Measure(line, size, !compact, ReSekaiFont.Game) > tw) size--;
			if (compact)
			{
				G.Line(new Rect(r.x, r.y, tw, r.height), line, size, G.TextDim, false, TextAnchor.MiddleLeft, ReSekaiFont.Game);
			}
			else
			{
				G.Line(new Rect(r.x, r.center.y - 20f, tw, 22f), line, size, G.TextColor, true, TextAnchor.MiddleLeft, ReSekaiFont.Game);
				G.Line(new Rect(r.x, r.center.y + 1f, tw, 18f), SLSongs.IsOwn(music.id) ? SLSongs.ChartOf(music.id, difficulty.ToString())?.Title ?? "暂无谱面" : download.On ? download.Line("演奏") : "2D 背景 · 资源在进入后由游戏的加载界面下载", 12, G.TextDim);
			}
		}
	}
}
