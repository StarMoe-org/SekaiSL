using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Sekai.Live;
using UnityEngine;

namespace Sekai.SLPlayer
{
	/// <summary>One of the player's own songs: what song.json in its folder says.</summary>
	public sealed class SLSong
	{
		public int Id;

		/// <summary>The id of the pack it came with, or one of its own.</summary>
		public string PackId;

		public string Title, Composer, Lyricist, Arranger, Singer, Collaboration, Description;

		/// <summary>Where the charts' first tick lies in the song's file (below 0: before it).</summary>
		public float FillerSec;

		public float PreviewSec;

		/// <summary>The tempo a new chart starts with.</summary>
		public float Bpm = 120f;

		/// <summary>The names of the files in the song's folder; Jacket null when there is none.</summary>
		public string Audio, Jacket;

		/// <summary>Of the audio file, to find the song again when another chart of it is imported.</summary>
		public string Hash;

		/// <summary>How long the audio file is.</summary>
		public float Seconds;

		/// <summary>Silence played before it: the live's opening needs the time the game's songs give it.</summary>
		public float LeadSec;

		public long CreatedAt;

		[JsonIgnore]
		public string Asset => SLSongs.AssetPrefix + Id;

		[JsonIgnore]
		public string Folder => Path.Combine(SLSongs.Root, Id.ToString());

		[JsonIgnore]
		public string SoundPath => Path.Combine(Folder, "audio.adx");

		[JsonIgnore]
		public int ChartSeconds => Mathf.Max(1, Mathf.CeilToInt(Seconds - FillerSec));
	}

	/// <summary>
	/// The player's own songs (user/songs/&lt;id&gt;): a song file, a jacket and a name, for charts on songs the game does not
	/// have. They stand among the game's songs in the master data, so the list, the editor and the live see ordinary songs;
	/// what those load from asset bundles comes from here instead (TryAsset, SLSongAudio, SkillEvents, BlankChart).
	/// </summary>
	public static class SLSongs
	{
		public const string AssetPrefix = "sl_song_";

		private const int FirstId = 900000, IdCount = 90000;

		/// <summary>The lead-in of the game's songs.</summary>
		private const float GameLead = 9f;

		private static List<SLSong> songs;

		/// <summary>Counts up whenever a song, or a chart of one, changed: the panel then builds its list again.</summary>
		public static int Version { get; private set; }

		public static string Root => Path.Combine(ReSekai.ReSekaiPaths.User, "songs");

		public static List<SLSong> All
		{
			get
			{
				if (songs != null) return songs;
				songs = new List<SLSong>();
				if (Directory.Exists(Root))
				{
					foreach (string d in Directory.GetDirectories(Root))
					{
						SLSong s = SLSafeFile.Read(Path.Combine(d, "song.json"), JsonConvert.DeserializeObject<SLSong>);
						if (s != null && s.Id.ToString() == Path.GetFileName(d) && IsOwn(s.Id)) songs.Add(s);
					}
				}
				return songs;
			}
		}

		/// <summary>An own song's number, also that of one deleted since.</summary>
		public static bool IsOwn(int id) => id >= FirstId && id < FirstId + IdCount;

		public static SLSong Find(int id) => IsOwn(id) ? All.Find(s => s.Id == id) : null;

		public static SLSong FindByAsset(string asset) =>
			asset != null && asset.StartsWith(AssetPrefix, StringComparison.Ordinal) && int.TryParse(asset.Substring(AssetPrefix.Length), out int id) ? Find(id) : null;

		/// <summary>A bundle the game would download for an own song: there is none.</summary>
		public static bool OwnBundle(string bundle)
		{
			if (bundle == null) return false;
			if (bundle.IndexOf("/" + AssetPrefix, StringComparison.Ordinal) >= 0) return true;
			const string scores = "music/music_score/";
			return bundle.StartsWith(scores, StringComparison.Ordinal) && int.TryParse(bundle.Substring(scores.Length).Split('_')[0], out int id) && IsOwn(id);
		}

		/// <summary>A chart of the song changed (or a song did).</summary>
		public static void Touch(int musicId)
		{
			if (IsOwn(musicId)) Version++;
		}

		/// <summary>The newest chart of an own song on a difficulty, or null.</summary>
		public static SLCharts.Entry ChartOf(int id, string difficulty) =>
			SLCharts.All.FirstOrDefault(e => e.MusicId == id && SLPack.NormalDifficulty(e.Difficulty) == difficulty);

		// ------------------------------------------------------------------ adding and changing

		/// <summary>The song of a pack, added unless it is here already. Throws SLCharts.ImportException.</summary>
		public static async UniTask<SLSong> AddAsync(SLPack p, float bpm, List<string> warnings, CancellationToken ct, Action<float> progress = null)
		{
			SLPack.Media audio = SLPack.Sniff(p.Audio);
			if (!SLPack.IsAudio(audio)) throw new SLCharts.ImportException(SLSongAudio.Unreadable(audio));
			string hash = Hash(p.Audio);
			SLSong same = All.Find(s => s.Hash == hash && Mathf.Abs(s.FillerSec - p.FillerSec) < 0.0005f);
			if (same != null && (p.Title.Length == 0 || same.Title == p.Title)) return same;

			var song = new SLSong
			{
				Id = NewId(hash),
				PackId = p.Id.Length > 0 ? p.Id : hash.Substring(0, 8),
				Title = p.Title.Length > 0 ? p.Title : "没有名字的歌",
				Composer = p.Composer,
				Lyricist = p.Lyricist,
				Arranger = p.Arranger,
				Singer = p.Singer,
				Collaboration = p.Collaboration,
				Description = p.Description,
				FillerSec = p.FillerSec,
				PreviewSec = p.PreviewSec,
				Bpm = bpm,
				Hash = hash,
				CreatedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
			};
			bool done = false;
			try
			{
				Directory.CreateDirectory(song.Folder);
				song.Audio = "audio." + audio.ToString().ToLowerInvariant();
				File.WriteAllBytes(Path.Combine(song.Folder, song.Audio), p.Audio);
				SetJacket(song, p.Jacket, warnings);
				await ConvertAsync(song, progress, ct);
				Save(song);
				done = true;
			}
			finally
			{
				if (!done) DeleteFolder(song);
			}
			All.Add(song);
			Changed();
			return song;
		}

		/// <summary>Keeps what was changed on a song; with the paths of a new audio file or jacket (null: as it was).</summary>
		public static async UniTask UpdateAsync(SLSong song, string audioPath, string jacketPath, List<string> warnings, CancellationToken ct, Action<float> progress = null)
		{
			if (audioPath != null)
			{
				byte[] d = File.ReadAllBytes(audioPath);
				SLPack.Media m = SLPack.Sniff(d);
				if (!SLPack.IsAudio(m)) throw new SLCharts.ImportException(SLSongAudio.Unreadable(m));
				string old = song.Audio;
				song.Audio = "audio." + m.ToString().ToLowerInvariant();
				song.Hash = Hash(d);
				File.WriteAllBytes(Path.Combine(song.Folder, song.Audio), d);
				if (old != song.Audio) File.Delete(Path.Combine(song.Folder, old));
			}
			if (jacketPath != null) SetJacket(song, File.ReadAllBytes(jacketPath), warnings);
			if (audioPath != null || Mathf.Abs(Lead(song) - song.LeadSec) > 0.0005f)
			{
				SLSongAudio.Forget(song);
				await ConvertAsync(song, progress, ct);
			}
			Save(song);
			Changed();
		}

		/// <summary>Deletes the song and its charts.</summary>
		public static void Delete(SLSong song)
		{
			foreach (SLCharts.Entry e in SLCharts.All.Where(e => e.MusicId == song.Id).ToList()) SLCharts.Delete(e);
			SLSongAudio.Forget(song);
			DeleteFolder(song);
			All.Remove(song);
			if (jacketOf == song.Id) jacketOf = 0;
			Changed();
		}

		/// <summary>Before a song plays: its sound, made again when the file is gone.</summary>
		public static async UniTask PrepareAsync(int id, CancellationToken ct, Action<float> progress = null)
		{
			SLSong song = Find(id);
			if (song == null) return;
			SLFonts.Cover(song.Title, song.Composer, song.Lyricist, song.Arranger, song.Singer);
			if (File.Exists(song.SoundPath)) return;
			await ConvertAsync(song, progress, ct);
			Save(song);
		}

		private static async UniTask ConvertAsync(SLSong song, Action<float> progress, CancellationToken ct)
		{
			song.LeadSec = Lead(song);
			song.Seconds = await SLSongAudio.ConvertAsync(Path.Combine(song.Folder, song.Audio), song.SoundPath, song.LeadSec, progress, ct);
		}

		private static float Lead(SLSong song) => Mathf.Max(0f, GameLead - song.FillerSec);

		private static void SetJacket(SLSong song, byte[] d, List<string> warnings)
		{
			if (d == null) return;
			SLPack.Media m = SLPack.Sniff(d);
			if (!SLPack.IsPicture(m))
			{
				warnings?.Add("无法读取" + (m == SLPack.Media.Webp ? " webp 封面" : "此格式的封面") + "，请换用 png 或 jpg 格式");
				return;
			}
			if (song.Jacket != null) File.Delete(Path.Combine(song.Folder, song.Jacket));
			song.Jacket = "jacket." + m.ToString().ToLowerInvariant();
			File.WriteAllBytes(Path.Combine(song.Folder, song.Jacket), d);
			if (jacketOf == song.Id) jacketOf = 0;
		}

		private static void Save(SLSong song) => SLSafeFile.Write(Path.Combine(song.Folder, "song.json"), JsonConvert.SerializeObject(song, Formatting.Indented));

		private static void DeleteFolder(SLSong song)
		{
			try
			{
				if (Directory.Exists(song.Folder)) Directory.Delete(song.Folder, true);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		private static string Hash(byte[] d)
		{
			using (SHA1 sha = SHA1.Create()) return BitConverter.ToString(sha.ComputeHash(d)).Replace("-", string.Empty).ToLowerInvariant();
		}

		private static int NewId(string hash)
		{
			int n = (int)(Convert.ToUInt32(hash.Substring(0, 8), 16) % IdCount);
			while (All.Any(s => s.Id == FirstId + n) || Directory.Exists(Path.Combine(Root, (FirstId + n).ToString()))) n = (n + 1) % IdCount;
			return FirstId + n;
		}

		private static void Changed()
		{
			Version++;
			Register();
		}

		// ------------------------------------------------------------------ in the game's data

		/// <summary>Puts the songs into the master data: after it was loaded, and when they or their charts change.</summary>
		public static void Register()
		{
			if (CP.SingletonMonoBehaviour<MasterDataManager>.Instance.IsValid) CP.SingletonMonoBehaviour<MasterDataManager>.Instance.SLSetSongs(All.Select(Build).ToList(), IsOwn);
		}

		private static MasterMusicAll Build(SLSong s)
		{
			string Or(string text) => string.IsNullOrEmpty(text) ? "-" : text;
			return new MasterMusicAll
			{
				id = s.Id,
				music = new MasterMusic
				{
					id = s.Id, seq = s.Id, title = s.Title, pronunciation = s.Title, lyricist = Or(s.Lyricist), composer = Or(s.Composer), arranger = Or(s.Arranger),
					assetbundleName = s.Asset, description = s.Description ?? string.Empty, publishedAt = s.CreatedAt, releasedAt = s.CreatedAt,
					fillerSec = s.FillerSec + s.LeadSec, secForMusicScoreMaker = s.ChartSeconds, isAvailableForMusicScoreMaker = true
				},
				musicDifficulties = SLCharts.All.Where(e => e.MusicId == s.Id).GroupBy(e => SLPack.NormalDifficulty(e.Difficulty)).Select(g => new MasterMusicDifficulty
				{
					id = s.Id * 10 + Array.IndexOf(SLPack.Difficulties, g.Key), musicId = s.Id, musicDifficulty = g.Key, playLevel = g.First().Level, totalNoteCount = g.First().NoteCount
				}).OrderBy(d => d.id).ToArray(),
				musicVocals = new[]
				{
					new MasterMusicVocal
					{
						id = s.Id, musicId = s.Id, musicVocalType = "original_song", seq = 1, caption = string.IsNullOrEmpty(s.Singer) ? "自制" : s.Singer,
						characters = new MasterMusicVocalCharacter[0], assetbundleName = s.Asset
					}
				},
				musicAchievements = new MasterMusicAchievement[0],
				musicVideoCharacters = new List<MasterMusicVideoCharacter>()
			};
		}

		// ------------------------------------------------------------------ in place of asset bundles

		/// <summary>The game's jackets' size: the 2D background shows them by their pixels.</summary>
		private const int JacketSize = 740;

		private static Texture2D jacket;

		private static int jacketOf;

		/// <summary>In place of loading an asset: false when it is the game's. Only an own song's jacket is ever asked for.</summary>
		public static bool TryAsset<T>(string bundle, string asset, out T result) where T : UnityEngine.Object
		{
			result = null;
			if (!OwnBundle(bundle)) return false;
			if (typeof(T) == typeof(Texture2D)) result = Jacket(FindByAsset(asset)) as T;
			return true;
		}

		private static Texture2D Jacket(SLSong song)
		{
			if (song == null) return null;
			if (jacketOf == song.Id && jacket != null) return jacket;
			// A new one each time: what shows the last one keeps it until Unity collects it.
			jacket = new Texture2D(JacketSize, JacketSize, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = song.Asset };
			jacketOf = song.Id;
			var full = new Texture2D(2, 2, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp };
			bool ok = false;
			try
			{
				ok = song.Jacket != null && full.LoadImage(File.ReadAllBytes(Path.Combine(song.Folder, song.Jacket)), true);
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[SekaiSL] {song.Asset}: {ex.Message}");
			}
			RenderTexture before = RenderTexture.active, square = RenderTexture.GetTemporary(JacketSize, JacketSize, 0, RenderTextureFormat.ARGB32);
			if (ok)
			{
				// The middle of a picture that is not square.
				float side = Mathf.Min(full.width, full.height);
				var part = new Vector2(side / full.width, side / full.height);
				Graphics.Blit(full, square, part, (Vector2.one - part) / 2f);
				RenderTexture.active = square;
			}
			else
			{
				RenderTexture.active = square;
				GL.Clear(false, true, new Color(0.23f, 0.24f, 0.35f));
			}
			jacket.ReadPixels(new Rect(0f, 0f, JacketSize, JacketSize), 0, 0, false);
			jacket.Apply(false, true);
			RenderTexture.active = before;
			RenderTexture.ReleaseTemporary(square);
			UnityEngine.Object.Destroy(full);
			return jacket;
		}

		/// <summary>The skills of a chart on an own song (the game's songs have theirs in a chart of their own): six, evenly over it.</summary>
		public static EventBase[] SkillEvents(MusicScore score)
		{
			const int skills = 6;
			var notes = (score.NoteArray ?? new NoteBase[0]).Where(n => n != null).OrderBy(n => n.MusicScoreInfo.time).ToList();
			if (notes.Count < skills) return new EventBase[0];
			float from = notes[0].MusicScoreInfo.time, to = notes[notes.Count - 1].MusicScoreInfo.time;
			return Enumerable.Range(0, skills).Select(i => notes.First(n => n.MusicScoreInfo.time >= from + (to - from) * (i + 0.5f) / skills)).Distinct()
				.Select(n => (EventBase)new SkillEvent(n.MusicScoreInfo)).ToArray();
		}

		/// <summary>An empty chart on an own song, as the editor keeps it.</summary>
		public static MusicScoreMaker.Ingame.Models.MusicScoreMakerData BlankChart(int id)
		{
			SLSong song = Find(id);
			var sb = new StringBuilder("{\"VersionCode\":1,\"MusicScoreEventDataList\":[");
			sb.Append("{\"id\":1,\"ticks\":0,\"eventType\":0,\"changeValue\":").Append((song?.Bpm ?? 120f).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)).Append("},");
			sb.Append("{\"id\":2,\"ticks\":0,\"eventType\":1,\"changeValue\":1},{\"id\":3,\"ticks\":0,\"eventType\":2,\"changeValue\":1},{\"id\":4,\"ticks\":0,\"eventType\":3,\"changeValue\":\"4/4\"}");
			sb.Append("],\"EventArray\":[],\"NoteList\":[],\"MusicScoreTicksMax\":0,\"MusicId\":").Append(id).Append("}");
			return SLCharts.Parse(sb.ToString());
		}
	}
}
