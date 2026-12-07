using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Sekai.MusicScoreMaker.Common;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using UnityEngine;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The chart library: charts made with the game's editor (譜面メーカー), kept on this device in user/charts.
	/// Each chart is <c>&lt;id&gt;.json</c>, the editor's own MusicScoreMakerData JSON exactly as the game writes it
	/// (DeepCopyHelper), and <c>&lt;id&gt;.sl.json</c> with SekaiSL's details (title, song, difficulty, vocal, source, times).
	/// Export writes the same JSON, or the server's form (GZipJsonHelper: gzip + base64). The game's JSON names .NET types
	/// ($type, TypeNameHandling.Auto), so a file from elsewhere is read only when every type in it is one of the chart's own.
	/// </summary>
	public static class SLCharts
	{
		public sealed class Entry
		{
			public string Id;
			public string Title;
			public int MusicId;
			public string Difficulty;
			public int VocalId;
			public string Source;
			public long CreatedAt;
			public long UpdatedAt;
			public int NoteCount;
		}

		public static string Root => Path.Combine(ReSekai.ReSekaiPaths.User, "charts");

		public static string ExportDir => Path.Combine(ReSekai.ReSekaiPaths.User, "exports");

		/// <summary>Files dropped here are imported by ImportInbox (for platforms without a file dialog).</summary>
		public static string Inbox => Path.Combine(Root, "import");

		/// <summary>Where the Android file picker copies the chosen file before it is imported (and deleted).</summary>
		public static string Picked => Path.Combine(Root, "picked");

		private static List<Entry> entries;

		/// <summary>The chart the editor works on: set when the editor opens; null for a new chart until its first save.</summary>
		public static Entry Editing { get; set; }

		/// <summary>Title for a new chart's first save.</summary>
		public static string NewTitle { get; set; }

		/// <summary>Where a new chart came from (new, official:&lt;id&gt;:&lt;difficulty&gt;, creator:&lt;scoreId&gt;).</summary>
		public static string NewSource { get; set; }

		private static long Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

		private static string DataPath(string id) => Path.Combine(Root, id + ".json");

		private static string InfoPath(string id) => Path.Combine(Root, id + ".sl.json");

		public static List<Entry> All
		{
			get
			{
				if (entries != null) return entries;
				entries = new List<Entry>();
				if (Directory.Exists(Root))
				{
					foreach (string f in Directory.GetFiles(Root, "*.sl.json"))
					{
						try
						{
							Entry e = JsonConvert.DeserializeObject<Entry>(File.ReadAllText(f));
							if (e != null && !string.IsNullOrEmpty(e.Id) && File.Exists(DataPath(e.Id))) entries.Add(e);
						}
						catch (Exception ex)
						{
							Debug.LogWarning($"[SekaiSL] chart info {f}: {ex.Message}");
						}
					}
				}
				entries.Sort((a, b) => b.UpdatedAt.CompareTo(a.UpdatedAt));
				return entries;
			}
		}

		public static void Reload() => entries = null;

		public static Entry Find(string id) => All.FirstOrDefault(e => e.Id == id);

		public static MusicScoreMakerData Load(Entry e)
		{
			return Read(File.ReadAllText(DataPath(e.Id), Encoding.UTF8), out string error) ?? throw new InvalidDataException(error);
		}

		/// <summary>The editor's save (MusicScoreMakerPresenter.SaveToSekaiSL). Returns an error message, or null when saved.</summary>
		public static string SaveEditing(MusicScoreMakerData data, int musicId, string difficulty, int vocalId)
		{
			try
			{
				Entry e = Editing;
				if (e == null)
				{
					e = NewEntry(NewTitle ?? DefaultTitle(musicId, difficulty), NewSource ?? "new");
					Editing = e;
				}
				e.MusicId = musicId;
				e.Difficulty = difficulty;
				e.VocalId = vocalId;
				Write(e, data);
				return null;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				// Shown in the editor, in the game's (Japanese) font.
				return "保存できませんでした：" + ex.Message;
			}
		}

		/// <summary>The vocal to use: the one given when the song has it, else the song's first (lowest seq).</summary>
		public static int ValidVocal(int musicId, int vocalId)
		{
			MasterMusicVocal[] vocals = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterMusicAll(musicId)?.musicVocals ?? new MasterMusicVocal[0];
			return vocals.Any(v => v.id == vocalId) ? vocalId : FirstVocal(musicId);
		}

		private static int FirstVocal(int musicId)
		{
			MasterMusicVocal[] vocals = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterMusicAll(musicId)?.musicVocals ?? new MasterMusicVocal[0];
			return vocals.OrderBy(v => v.seq).FirstOrDefault()?.id ?? 0;
		}

		public static string DefaultTitle(int musicId, string difficulty)
		{
			string title = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterMusicAll(musicId)?.music?.title ?? ("#" + musicId);
			return string.IsNullOrEmpty(difficulty) || difficulty == "none" ? title : $"{title} {difficulty.ToUpperInvariant()}";
		}

		private static Entry NewEntry(string title, string source)
		{
			string id = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
			while (File.Exists(DataPath(id))) id += "x";
			return new Entry { Id = id, Title = title, Source = source, CreatedAt = Now };
		}

		private static void Write(Entry e, MusicScoreMakerData data)
		{
			Directory.CreateDirectory(Root);
			e.UpdatedAt = Now;
			e.NoteCount = data.NoteList?.Count ?? 0;
			WriteAtomic(DataPath(e.Id), DeepCopyHelper.ToJsonString(data));
			WriteAtomic(InfoPath(e.Id), JsonConvert.SerializeObject(e, Formatting.Indented));
			entries = null;
		}

		private static void WriteAtomic(string path, string text)
		{
			string tmp = path + ".tmp";
			File.WriteAllText(tmp, text, new UTF8Encoding(false));
			if (File.Exists(path)) File.Delete(path);
			File.Move(tmp, path);
		}

		public static Entry Create(MusicScoreMakerData data, string title, int musicId, string difficulty, int vocalId, string source)
		{
			Entry e = NewEntry(title, source);
			e.MusicId = musicId;
			e.Difficulty = difficulty;
			e.VocalId = ValidVocal(musicId, vocalId);
			Write(e, data);
			return e;
		}

		public static Entry Duplicate(Entry e)
		{
			return Create(Load(e), e.Title + " 副本", e.MusicId, e.Difficulty, e.VocalId, "copy:" + e.Id);
		}

		public static void Rename(Entry e, string title)
		{
			e.Title = string.IsNullOrWhiteSpace(title) ? e.Title : title.Trim();
			WriteAtomic(InfoPath(e.Id), JsonConvert.SerializeObject(e, Formatting.Indented));
			entries = null;
		}

		public static void Delete(Entry e)
		{
			File.Delete(DataPath(e.Id));
			File.Delete(InfoPath(e.Id));
			if (Editing?.Id == e.Id) Editing = null;
			entries = null;
		}

		// ------------------------------------------------------------------ files from elsewhere

		// Types a chart file may name: the editor's chart model, the live's events, and generic lists of those.
		private static readonly Regex AllowedType = new Regex(
			@"^(Sekai\.MusicScoreMaker\.Ingame\.Models\.[A-Za-z0-9_+]+|Sekai\.Live\.[A-Za-z0-9_+]+)(\[\])?, Assembly-CSharp$|"
			+ @"^System\.(Int32|Int64|Single|Double|Boolean|String), (mscorlib|System\.Private\.CoreLib)$", RegexOptions.CultureInvariant);

		private static readonly Regex AllowedGeneric = new Regex(
			@"^System\.Collections\.Generic\.List`1\[\[(?<t>[^\[\]]+)\]\], (mscorlib|System\.Private\.CoreLib)$", RegexOptions.CultureInvariant);

		/// <summary>Null when every $type in the JSON is allowed, else the first type that is not.</summary>
		private static string DisallowedType(JToken token)
		{
			foreach (JToken t in token.SelectTokens("$..['$type']"))
			{
				string name = (string)t;
				if (name == null) return "(空)";
				Match g = AllowedGeneric.Match(name);
				if (AllowedType.IsMatch(name) || (g.Success && AllowedType.IsMatch(g.Groups["t"].Value))) continue;
				return name;
			}
			return null;
		}

		/// <summary>Chart text as the game writes it (JSON) or as the server stores it (gzip + base64).</summary>
		private static MusicScoreMakerData Read(string text, out string error)
		{
			error = null;
			text = text.Trim().TrimStart('\uFEFF');
			string json = text;
			if (!text.StartsWith("{", StringComparison.Ordinal))
			{
				try
				{
					json = GZipJsonHelper.DecompressStringToJson(text);
				}
				catch (Exception)
				{
					error = "不是谱面文件：既不是 JSON，也不是游戏服务器用的 gzip+base64";
					return null;
				}
			}
			JToken token;
			try
			{
				// Read without type names first: only plain JSON is parsed here.
				token = JToken.Parse(json);
			}
			catch (JsonException ex)
			{
				error = "JSON 格式不对：" + ex.Message;
				return null;
			}
			if (!(token is JObject o) || o["NoteList"] == null)
			{
				error = "不是谱面编辑器的谱面（没有 NoteList）";
				return null;
			}
			string bad = DisallowedType(token);
			if (bad != null)
			{
				error = "文件里有不允许的类型，没有读取：" + bad;
				return null;
			}
			MusicScoreMakerData data = DeepCopyHelper.FromJson<MusicScoreMakerData>(json);
			if (data == null)
			{
				error = "谱面读取失败";
				return null;
			}
			data.MigrateToCurrentVersion();
			data.InitializeIdCount();
			return data;
		}

		/// <summary>An import that failed; the message is for the user.</summary>
		public sealed class ImportException : Exception
		{
			public ImportException(string message) : base(message)
			{
			}
		}

		/// <summary>SUS text: header and data lines start with '#'.</summary>
		private static bool LooksLikeSus(string text)
		{
			return Regex.IsMatch(text, @"^\s*#(BPM[0-9A-Za-z]{2}:|\d{3}[0-9a-z]{2,3}:|REQUEST|TITLE|ARTIST|DESIGNER|WAVEOFFSET)", RegexOptions.Multiline);
		}

		/// <summary>
		/// Imports a chart file: the editor's JSON, the server's gzip + base64 of it, SUS text (the game's own chart format) or
		/// USC (the community's JSON format). The editor's JSON names its song; SUS and USC do not, so they go to songId.
		/// What could not be carried over goes to warnings. Throws ImportException.
		/// </summary>
		/// <param name="difficulty">The difficulty a SUS / USC chart is filed under (those formats do not say).</param>
		public static async UniTask<Entry> ImportAsync(string path, int songId, CancellationToken ct, List<string> warnings = null, string difficulty = "master")
		{
			warnings = warnings ?? new List<string>();
			string text;
			try
			{
				text = File.ReadAllText(path, Encoding.UTF8).Trim().TrimStart('\uFEFF');
			}
			catch (Exception ex)
			{
				throw new ImportException("读不了文件：" + ex.Message);
			}
			string name = Path.GetFileName(path);
			if (!text.StartsWith("{", StringComparison.Ordinal) && LooksLikeSus(text))
			{
				if (songId <= 0) throw new ImportException("SUS 谱面里没有歌曲编号：先在歌曲页选好这份谱面对应的歌，再导入");
				MusicScoreMakerData sus = await ReadSusAsync(text, songId, ct);
				if (!text.StartsWith(SLSus.DialectLine, StringComparison.Ordinal) && UsesCommunityMarkers(text)) warnings.Add("这份 SUS 用了 1x3 / 1x4：游戏里它们是附着点标记和技能，社区工具里是 trace 和伤害音符；按游戏的意思导入，社区谱面建议用 USC");
				Match title = Regex.Match(text, @"^\s*#TITLE\s+""(?<t>[^""]*)""", RegexOptions.Multiline);
				string t = title.Success && title.Groups["t"].Value.Trim().Length > 0 ? title.Groups["t"].Value.Trim() : Path.GetFileNameWithoutExtension(path);
				return Create(sus, t, songId, difficulty, 0, "import:" + name);
			}
			if (text.StartsWith("{", StringComparison.Ordinal))
			{
				JObject doc = null;
				try
				{
					doc = JObject.Parse(text);
				}
				catch (JsonException)
				{
					// Read below reports it.
				}
				if (doc != null && SLUsc.Is(doc))
				{
					if (songId <= 0) throw new ImportException("USC 谱面里没有歌曲编号：先在歌曲页选好这份谱面对应的歌，再导入");
					(List<MusicScoreNoteBase> notes, List<MusicScoreEventData> events) = SLUsc.Read(doc, warnings);
					if (notes.Count == 0) throw new ImportException("USC 里没有音符");
					// Through SUS: the game's own parser builds the editor's data, as for an official chart.
					string viaSus = SLSus.Write(notes, events, null, warnings);
					MusicScoreMakerData usc = await ReadSusAsync(viaSus, songId, ct);
					return Create(usc, Path.GetFileNameWithoutExtension(path), songId, difficulty, 0, "import:" + name);
				}
			}
			MusicScoreMakerData data = Read(text, out string error) ?? throw new ImportException(error);
			if (CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterMusicAll(data.MusicId) == null)
			{
				throw new ImportException($"谱面用的歌曲（编号 {data.MusicId}）不在当前游戏数据里");
			}
			return Create(data, Path.GetFileNameWithoutExtension(path), data.MusicId, "master", 0, "import:" + name);
		}

		/// <summary>Channel-1 values 3 or 4, which the game's parser and the community's tools read differently.</summary>
		private static bool UsesCommunityMarkers(string sus)
		{
			foreach (Match m in Regex.Matches(sus, @"^#\d{3}1[0-9a-f]:(?<d>[^\r\n]*)", RegexOptions.Multiline))
			{
				string d = m.Groups["d"].Value.Replace(" ", string.Empty);
				for (int i = 0; i + 1 < d.Length; i += 2)
				{
					if (d[i] == '3' || d[i] == '4') return true;
				}
			}
			return false;
		}

		/// <summary>
		/// SUS through the game's own parser (Sekai.SUS.Converter, as MusicScoreFactory reads the official charts), then set up as
		/// the editor sets up an official difficulty (MusicScoreMakerPresenter.LoadMusicScoreMakerData): the song's time
		/// signatures and skill / fever events come from its info chart. Unlike there, the chart's own speed changes stay:
		/// they are the chart author's.
		/// </summary>
		private static async UniTask<MusicScoreMakerData> ReadSusAsync(string text, int musicId, CancellationToken ct)
		{
			if (CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterMusicAll(musicId) == null) throw new ImportException($"没有这首歌：{musicId}");
			// The parser splits on '\n' and its speed and volume patterns expect the '\r' of the official files (CRLF).
			text = text.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "\r\n") + "\r\n";
			Sekai.Live.MusicScore score;
			try
			{
				score = new Sekai.SUS.Converter().Convert(text, isNeedCombo: false, false);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				throw new ImportException("SUS 读取失败：" + ex.Message);
			}
			if (score?.NoteArray == null || score.NoteArray.Length == 0) throw new ImportException("SUS 里没有音符");
			string bundle = AssetBundleNames.GetLiveMusicScoreName(musicId.ToString("0000") + "_01");
			List<string> missing = SLCdn.GetMissingBundles(new List<string> { bundle });
			if (missing.Count > 0) await SLCdn.DownloadBundlesAsync(missing, null, ct);
			Sekai.Live.MusicScore info = Sekai.Live.MusicScoreFactory.CreateDifficultyOnly(musicId, "master", isNeedComboNote: true, false);
			string infoSus = Sekai.Live.MusicScoreFactory.GetInfoSusText(bundle, "master");
			if (!string.IsNullOrEmpty(infoSus)) info = new Sekai.SUS.Converter().Convert(infoSus, isNeedCombo: false, false);
			var data = new MusicScoreMakerData(score);
			data.DiscardDifficultyScoreInfo();
			data.ApplyInfoOverlay(info);
			data.RemoveOverlappingTraceGuideSingleNotes();
			data.MusicId = musicId;
			return data;
		}

		/// <summary>Imports every file in the inbox folder (and moves each one into inbox/done); returns a summary.</summary>
		public static async UniTask<string> ImportInboxAsync(int songId, CancellationToken ct, string difficulty = "master")
		{
			Directory.CreateDirectory(Inbox);
			int ok = 0;
			var errors = new List<string>();
			foreach (string f in Directory.GetFiles(Inbox))
			{
				try
				{
					await ImportAsync(f, songId, ct, null, difficulty);
				}
				catch (ImportException ex)
				{
					errors.Add(Path.GetFileName(f) + "：" + ex.Message);
					continue;
				}
				ok++;
				string done = Path.Combine(Inbox, "done");
				Directory.CreateDirectory(done);
				string to = Path.Combine(done, Path.GetFileName(f));
				if (File.Exists(to)) File.Delete(to);
				File.Move(f, to);
			}
			return $"导入 {ok} 个" + (errors.Count > 0 ? "；失败：" + string.Join("；", errors) : string.Empty);
		}

		public enum Format
		{
			/// <summary>The editor's own JSON (MusicScoreMakerData).</summary>
			Json,
			/// <summary>The same JSON as the game's server keeps it: gzip, then base64.</summary>
			Server,
			/// <summary>SUS as the game's parser reads it.</summary>
			Sus,
			/// <summary>USC version 2.</summary>
			Usc
		}

		public static readonly string[] FormatNames = { "json", "server", "sus", "usc" };

		public static Format ParseFormat(string name)
		{
			int i = Array.IndexOf(FormatNames, (name ?? "json").ToLowerInvariant());
			if (i < 0) throw new ArgumentException("格式只能是 " + string.Join("、", FormatNames));
			return (Format)i;
		}

		/// <summary>Writes the chart to a file; returns an error message, or null. Losses of SUS / USC go to warnings.</summary>
		public static string Export(Entry e, string path, Format format, List<string> warnings)
		{
			try
			{
				string json = File.ReadAllText(DataPath(e.Id), Encoding.UTF8);
				string text;
				switch (format)
				{
				case Format.Server:
					text = GZipJsonHelper.CompressJsonToString(json);
					break;
				case Format.Sus:
					text = SLSus.Write(Load(e), e.Title, warnings);
					break;
				case Format.Usc:
					text = SLUsc.Write(Load(e), warnings).ToString(Formatting.None);
					break;
				default:
					text = json;
					break;
				}
				Directory.CreateDirectory(Path.GetDirectoryName(path));
				File.WriteAllText(path, text, new UTF8Encoding(false));
				return null;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return "导出失败：" + ex.Message;
			}
		}

		public static string Extension(Format format) => format == Format.Server ? ".txt" : format == Format.Sus ? ".sus" : format == Format.Usc ? ".usc" : ".json";

		/// <summary>A path in the export folder that does not exist yet: name, else "name (2)", "name (3)" ...</summary>
		public static string FreeExportPath(string fileName)
		{
			Directory.CreateDirectory(ExportDir);
			string path = Path.Combine(ExportDir, fileName);
			string stem = Path.GetFileNameWithoutExtension(fileName), ext = Path.GetExtension(fileName);
			for (int i = 2; File.Exists(path); i++) path = Path.Combine(ExportDir, $"{stem} ({i}){ext}");
			return path;
		}

		public static string ExportFileName(Entry e, Format format)
		{
			string name = new string((e.Title ?? e.Id).Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c).ToArray());
			return name + Extension(format);
		}

		// ------------------------------------------------------------------ official creator charts (公式譜面)

		/// <summary>The official creators' charts in the master data, newest first (those already published).</summary>
		public static List<Sekai.ApiData.MasterCustomMusicScoreOfficialCreator> OfficialCreatorCharts()
		{
			var all = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterCustomMusicScoreOfficialCreators();
			long now = Now;
			return (all?.Values ?? Enumerable.Empty<Sekai.ApiData.MasterCustomMusicScoreOfficialCreator>())
				.Where(c => c.publishedStartAt <= now)
				.OrderByDescending(c => c.publishedStartAt)
				.ToList();
		}

		/// <summary>The chart's asset bundle (score_maker/custom_score/&lt;scoreId&gt;), as the game's editor reads it.</summary>
		public static string OfficialBundle(string scoreId) => AssetBundleNames.GetOfficialMusicScoreAssetBundleName(scoreId);

		/// <summary>Downloads an official creator chart and adds it to the library.</summary>
		public static async UniTask<Entry> AddOfficialCreatorChartAsync(Sekai.ApiData.MasterCustomMusicScoreOfficialCreator c, CancellationToken ct)
		{
			// Fetched by SekaiSL's downloader first: the game's (AssetManager.DownloadAssetBundle) shows its network indicator
			// screen, which the start panel's scene does not have; with the bundle cached it only loads it.
			string bundle = OfficialBundle(c.scoreId);
			List<string> missing = SLCdn.GetMissingBundles(new List<string> { bundle });
			if (missing.Count > 0) await SLCdn.DownloadBundlesAsync(missing, null, ct);
			MusicScoreMakerData data = await Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreMakerDataAsync(c.scoreId, isOfficialScore: true, ct);
			if (data == null) throw new InvalidDataException("官方谱面下载失败：" + c.scoreId);
			string author = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterCustomMusicScoreOfficialCreatorProfile(c.customMusicScoreOfficialCreatorProfileId)?.name;
			string title = string.IsNullOrEmpty(author) ? c.title : $"{c.title}（{author}）";
			return Create(data, title, c.musicId, c.musicDifficultyType, FirstVocal(c.musicId), "creator:" + c.scoreId);
		}
	}
}
