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
	/// Export writes the same JSON, the server's form (GZipJsonHelper: gzip + base64), SUS, USC, or the chart with its song
	/// (SLPack). The game's JSON names .NET types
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

			/// <summary>物量 as the game counts it: the judged notes (the full combo), not the editor's objects.</summary>
			public int NoteCount;

			/// <summary>How NoteCount was counted; below CountVersion it is counted again (RecountOne).</summary>
			public int CountedAs;

			/// <summary>Who made it, its level (0: not given), and the id of the pack it came in (SLPack).</summary>
			public string Author;
			public int Level;
			public string PackId;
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
			WriteAtomic(DataPath(e.Id), DeepCopyHelper.ToJsonString(data));
			CountNotes(e, data);
			WriteAtomic(InfoPath(e.Id), JsonConvert.SerializeObject(e, Formatting.Indented));
			entries = null;
			SLSongs.Touch(e.MusicId);
		}

		/// <summary>1: judged notes. 0 (up to 2.4.3): the objects in NoteList, with the unjudged ones and without the holds' ticks.</summary>
		private const int CountVersion = 1;

		/// <summary>The editor's own count (its ノーツ数 dialog), made from the chart the live plays. A failure only leaves the number as it was.</summary>
		private static void CountNotes(Entry e, MusicScoreMakerData data)
		{
			try
			{
				e.NoteCount = NoteAndComboCountInfo.Calculate(data).TotalComboCount;
				e.CountedAs = CountVersion;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		/// <summary>Counts one chart saved by an older version again. Called every frame on the start screen, so a large library does not block it.</summary>
		public static void RecountOne()
		{
			Entry e = All.Find(x => x.CountedAs < CountVersion);
			if (e == null) return;
			try
			{
				CountNotes(e, Load(e));
				if (e.CountedAs == CountVersion) SaveInfo(e);
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[SekaiSL] chart {e.Id} not counted: {ex.Message}");
			}
			e.CountedAs = CountVersion; // also when it failed: not again until the next start
		}

		private static void WriteAtomic(string path, string text)
		{
			string tmp = path + ".tmp";
			File.WriteAllText(tmp, text, new UTF8Encoding(false));
			if (File.Exists(path)) File.Delete(path);
			File.Move(tmp, path);
		}

		public static Entry Create(MusicScoreMakerData data, string title, int musicId, string difficulty, int vocalId, string source, SLPack pack = null)
		{
			Entry e = NewEntry(title, source);
			e.MusicId = musicId;
			e.Difficulty = difficulty;
			e.VocalId = ValidVocal(musicId, vocalId);
			e.Author = pack?.Author;
			e.Level = pack?.Level ?? 0;
			e.PackId = string.IsNullOrEmpty(pack?.Id) ? null : pack.Id;
			Write(e, data);
			return e;
		}

		public static Entry Duplicate(Entry e)
		{
			return Create(Load(e), e.Title + " 副本", e.MusicId, e.Difficulty, e.VocalId, "copy:" + e.Id, new SLPack { Author = e.Author, Level = e.Level });
		}

		/// <summary>Keeps what was changed on the entry itself (not its chart).</summary>
		public static void SaveInfo(Entry e)
		{
			WriteAtomic(InfoPath(e.Id), JsonConvert.SerializeObject(e, Formatting.Indented));
			SLSongs.Touch(e.MusicId);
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
			SLSongs.Touch(e.MusicId);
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
			if (!(token is JObject o) || SLPack.Unwrap(o)["NoteList"] == null)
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
			if (o["MusicScoreMakerData"] is JObject) json = SLPack.Unwrap(o).ToString(Formatting.None);
			MusicScoreMakerData data;
			try
			{
				data = DeepCopyHelper.FromJson<MusicScoreMakerData>(json);
			}
			catch (JsonException ex)
			{
				error = "谱面读取失败：" + ex.Message;
				return null;
			}
			if (data == null)
			{
				error = "谱面读取失败";
				return null;
			}
			foreach (MusicScoreEventData e in data.MusicScoreEventDataList ?? new List<MusicScoreEventData>())
			{
				// The game takes a BPM or a speed only as a floating-point number (else 120, or 1); other tools write 180 or "180".
				if (e?.changeValue is long || e?.changeValue is int) e.changeValue = Convert.ToDouble(e.changeValue);
				else if (e != null && e.eventType != MusicScoreEventType.TimeSignature && e.changeValue is string t && double.TryParse(t, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double v)) e.changeValue = v;
			}
			data.MigrateToCurrentVersion();
			data.InitializeIdCount();
			return data;
		}

		/// <summary>A chart's JSON; throws when it is not one.</summary>
		public static MusicScoreMakerData Parse(string json) => Read(json, out string error) ?? throw new ImportException(error);

		/// <summary>An import that failed; the message is for the user.</summary>
		public sealed class ImportException : Exception
		{
			public ImportException(string message) : base(message)
			{
			}
		}

		/// <summary>The file holds a chart but no song: the player has to say which song it is for.</summary>
		public sealed class NeedSongException : Exception
		{
			public NeedSongException(string message) : base(message)
			{
			}
		}

		/// <summary>SUS text: header and data lines start with '#'.</summary>
		private static bool LooksLikeSus(string text)
		{
			return Regex.IsMatch(text, @"^\s*#(BPM[0-9A-Za-z]{2}:|\d{3}[0-9a-z]{2,3}:|REQUEST|TITLE|ARTIST|DESIGNER|WAVEOFFSET)", RegexOptions.Multiline);
		}

		/// <summary>
		/// Imports a chart file: the editor's JSON, the server's gzip + base64 of it, SUS text (the game's own chart format),
		/// USC (the community's JSON format), or a chart with its song (SLPack: OpenSekai's zip, UniPjsk's .sekai), which adds
		/// the song too. A file that does not say its song goes to songId; NeedSongException when that is 0.
		/// What could not be carried over goes to warnings. Throws ImportException.
		/// </summary>
		/// <param name="difficulty">The difficulty a chart without its own is filed under.</param>
		public static async UniTask<Entry> ImportAsync(string path, int songId, CancellationToken ct, List<string> warnings = null, string difficulty = "master", Action<string> status = null)
		{
			warnings = warnings ?? new List<string>();
			byte[] file;
			try
			{
				if (new FileInfo(path).Length > SLPack.MaxFile) throw new ImportException("文件太大（最多 256 MB）");
				file = File.ReadAllBytes(path);
				if (file.Length > 2 && file[0] == 0x1F && file[1] == 0x8B) file = Unzip(file);
			}
			catch (Exception ex) when (!(ex is ImportException))
			{
				throw new ImportException("读不了文件：" + ex.Message);
			}
			string name = Path.GetFileName(path);
			try
			{
				if (SLZip.Is(file)) return await ImportPackAsync(SLPack.ReadZip(file, warnings), name, songId, warnings, status, ct);
				if (file.Length > 4 && file[0] == 'M' && file[1] == 'M' && file[2] == 'W') throw new ImportException("MikuMikuWorld 的工程读不了：先在 UniPjsk 或 MikuMikuWorld 里导出成 OpenSekai 的 zip、SUS 或 USC");
				string text = Encoding.UTF8.GetString(file).Trim().TrimStart('\uFEFF');
				if (!text.StartsWith("{", StringComparison.Ordinal) && LooksLikeSus(text))
				{
					if (songId <= 0) throw new NeedSongException("SUS 谱面里没有写是哪首歌");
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
					if (doc != null && SLPack.IsProject(doc)) return await ImportPackAsync(SLPack.ReadProject(doc, warnings), name, songId, warnings, status, ct);
					if (doc != null && SLUsc.Is(doc))
					{
						if (songId <= 0) throw new NeedSongException("USC 谱面里没有写是哪首歌");
						(List<MusicScoreNoteBase> notes, List<MusicScoreEventData> events) = SLUsc.Read(doc, warnings);
						if (notes.Count == 0) throw new ImportException("USC 里没有音符");
						// Through SUS: the game's own parser builds the editor's data, as for an official chart.
						string viaSus = SLSus.Write(notes, events, null, warnings);
						MusicScoreMakerData usc = await ReadSusAsync(viaSus, songId, ct);
						return Create(usc, Path.GetFileNameWithoutExtension(path), songId, difficulty, 0, "import:" + name);
					}
					if (doc?["entities"] is JArray) throw new ImportException("Sonolus 的关卡数据读不了：先在 UniPjsk 里导出成 OpenSekai 的 zip 或 JSON");
				}
				return CreateFor(Parse(text), Path.GetFileNameWithoutExtension(path), songId, difficulty, "import:" + name, null);
			}
			catch (SLPack.PackException ex)
			{
				throw new ImportException(ex.Message);
			}
		}

		/// <summary>A chart on the song it names, else on songId.</summary>
		private static Entry CreateFor(MusicScoreMakerData data, string title, int songId, string difficulty, string source, SLPack pack)
		{
			// A number of one of the player's own songs means nothing on another device.
			bool known = data.MusicId > 0 && !SLSongs.IsOwn(data.MusicId) && CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterMusicAllMap().ContainsKey(data.MusicId);
			if (!known)
			{
				if (songId <= 0) throw new NeedSongException(data.MusicId > 0 && !SLSongs.IsOwn(data.MusicId) ? $"谱面用的歌曲（编号 {data.MusicId}）不在当前游戏数据里" : "这份谱面里没有写是哪首歌");
				data.MusicId = songId;
			}
			return Create(data, title, data.MusicId, difficulty, 0, source, pack);
		}

		private static async UniTask<Entry> ImportPackAsync(SLPack p, string file, int songId, List<string> warnings, Action<string> status, CancellationToken ct)
		{
			MusicScoreMakerData data = Parse(p.Chart.ToString(Formatting.None));
			string title = p.ScoreTitle.Length > 0 ? p.ScoreTitle : Path.GetFileNameWithoutExtension(file);
			if (p.Audio == null) return CreateFor(data, title, songId, p.Difficulty, "import:" + file, p);
			float bpm = (data.MusicScoreEventDataList ?? new List<MusicScoreEventData>()).Where(e => e.eventType == MusicScoreEventType.BPM && e.changeValue is double).OrderBy(e => e.ticks).Select(e => (float)(double)e.changeValue).FirstOrDefault();
			if (p.Title.Length == 0) p.Title = title;
			SLSong song = await SLSongs.AddAsync(p, bpm > 0f ? bpm : 120f, warnings, ct, x => status?.Invoke($"转换音频 {x * 100f:0}%"));
			data.MusicId = song.Id;
			return Create(data, title, song.Id, p.Difficulty, 0, "import:" + file, p);
		}

		private static byte[] Unzip(byte[] d)
		{
			using (var gzip = new System.IO.Compression.GZipStream(new MemoryStream(d), System.IO.Compression.CompressionMode.Decompress))
			{
				var result = new MemoryStream();
				var buffer = new byte[65536];
				int n;
				while ((n = gzip.Read(buffer, 0, buffer.Length)) > 0)
				{
					result.Write(buffer, 0, n);
					if (result.Length > SLPack.MaxText) throw new ImportException("文件太大");
				}
				return result.ToArray();
			}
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
			Sekai.Live.MusicScore info = score; // an own song has no charts but these
			if (!SLSongs.IsOwn(musicId))
			{
				string bundle = AssetBundleNames.GetLiveMusicScoreName(musicId.ToString("0000") + "_01");
				List<string> missing = SLCdn.GetMissingBundles(new List<string> { bundle });
				if (missing.Count > 0) await SLCdn.DownloadBundlesAsync(missing, null, ct);
				info = Sekai.Live.MusicScoreFactory.CreateDifficultyOnly(musicId, "master", isNeedComboNote: true, false);
				string infoSus = Sekai.Live.MusicScoreFactory.GetInfoSusText(bundle, "master");
				if (!string.IsNullOrEmpty(infoSus)) info = new Sekai.SUS.Converter().Convert(infoSus, isNeedCombo: false, false);
			}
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
				catch (Exception ex) when (ex is ImportException || ex is NeedSongException)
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
			Usc,
			/// <summary>With its song, as OpenSekai shares them (own songs only).</summary>
			Zip,
			/// <summary>With its song, as UniPjsk keeps its projects.</summary>
			Sekai
		}

		public static readonly string[] FormatNames = { "json", "server", "sus", "usc", "zip", "sekai" };

		private static readonly string[] Extensions = { ".json", ".txt", ".sus", ".usc", ".zip", ".sekai" };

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
				Directory.CreateDirectory(Path.GetDirectoryName(path));
				if (format == Format.Zip || format == Format.Sekai)
				{
					SLPack p = Pack(e, warnings);
					if (format == Format.Zip) p.WriteZip(path);
					else p.WriteProject(path, e.CreatedAt, e.UpdatedAt);
					return null;
				}
				string json = File.ReadAllText(DataPath(e.Id), Encoding.UTF8);
				if (SLSongs.IsOwn(e.MusicId))
				{
					JObject chart = JObject.Parse(json);
					chart["MusicId"] = 0;
					json = chart.ToString(Formatting.None);
				}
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
				File.WriteAllText(path, text, new UTF8Encoding(false));
				return null;
			}
			catch (SLPack.PackException ex)
			{
				return "导出失败：" + ex.Message;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return "导出失败：" + ex.Message;
			}
		}

		/// <summary>The chart with its song; on one of the game's songs without the audio and the jacket, which are the game's.</summary>
		private static SLPack Pack(Entry e, List<string> warnings)
		{
			JObject chart = JObject.Parse(File.ReadAllText(DataPath(e.Id), Encoding.UTF8));
			MasterMusic music = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterMusicAll(e.MusicId)?.music;
			SLSong own = SLSongs.Find(e.MusicId);
			var p = new SLPack
			{
				Id = e.PackId ?? "sl" + e.Id.Replace("-", string.Empty),
				Title = music?.title ?? e.Title,
				ScoreTitle = e.Title,
				Author = e.Author ?? string.Empty,
				Difficulty = SLPack.NormalDifficulty(e.Difficulty),
				Level = e.Level,
				Chart = chart
			};
			if (own == null)
			{
				if (SLSongs.IsOwn(e.MusicId)) throw new SLPack.PackException("这份谱面的歌已经删除了");
				p.Composer = music?.composer ?? string.Empty;
				p.Lyricist = music?.lyricist ?? string.Empty;
				p.Arranger = music?.arranger ?? string.Empty;
				p.FillerSec = music?.fillerSec ?? 0f;
				p.Seconds = music?.secForMusicScoreMaker ?? 0;
				warnings.Add("游戏歌曲的音频和封面没有放进去");
				return p;
			}
			chart["MusicId"] = 0;
			p.Composer = own.Composer ?? string.Empty;
			p.Lyricist = own.Lyricist ?? string.Empty;
			p.Arranger = own.Arranger ?? string.Empty;
			p.Singer = own.Singer ?? string.Empty;
			p.Collaboration = own.Collaboration ?? string.Empty;
			p.Description = own.Description ?? string.Empty;
			p.FillerSec = own.FillerSec;
			p.PreviewSec = own.PreviewSec;
			p.Seconds = own.ChartSeconds;
			p.Audio = File.ReadAllBytes(Path.Combine(own.Folder, own.Audio));
			if (own.Jacket != null) p.Jacket = File.ReadAllBytes(Path.Combine(own.Folder, own.Jacket));
			return p;
		}

		public static string Extension(Format format) => Extensions[(int)format];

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
