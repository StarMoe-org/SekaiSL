using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// A chart together with its song, as the community shares them: OpenSekai's zip (manifest.json, score.json, the audio and
	/// the jacket; UniPjsk reads and writes it too) and UniPjsk's own project, .sekai (one JSON with the audio and the jacket
	/// as base64). In both the chart is the editor's JSON (MusicScoreMakerData), and its start lies FillerSec into the audio.
	/// </summary>
	public sealed class SLPack
	{
		public const int MaxFile = 256 * 1024 * 1024;
		public const int MaxMedia = 128 * 1024 * 1024;
		public const int MaxText = 32 * 1024 * 1024;

		public const string ProjectFormat = "sekai-chart-project";

		public static readonly string[] Difficulties = { "easy", "normal", "hard", "expert", "master", "append" };

		/// <summary>The pack's own id (OpenSekai keeps packs apart by it).</summary>
		public string Id = string.Empty;

		/// <summary>The song's name, and the chart's.</summary>
		public string Title = string.Empty, ScoreTitle = string.Empty;

		/// <summary>Who made the chart.</summary>
		public string Author = string.Empty;

		public string Composer = string.Empty, Lyricist = string.Empty, Arranger = string.Empty, Singer = string.Empty, Collaboration = string.Empty, Description = string.Empty;
		public string Difficulty = "master";
		public int Level;
		public float FillerSec, PreviewSec;

		/// <summary>Seconds of the chart the editor offers (secForMusicScoreMaker); written only.</summary>
		public int Seconds;

		/// <summary>The files' names and contents; null when the pack has none.</summary>
		public string AudioName, JacketName;

		public byte[] Audio, Jacket;

		public JObject Chart;

		public sealed class PackException : Exception
		{
			public PackException(string message) : base(message)
			{
			}
		}

		public enum Media
		{
			Unknown,
			Mp3,
			Ogg,
			Wav,
			Flac,
			M4a,
			Png,
			Jpg,
			Webp
		}

		/// <summary>What a file is, by its first bytes: names are often wrong.</summary>
		public static Media Sniff(byte[] d)
		{
			bool At(int i, string s) => d.Length >= i + s.Length && !s.Where((c, k) => d[i + k] != c).Any();
			if (d == null || d.Length < 12) return Media.Unknown;
			if (At(0, "ID3") || (d[0] == 0xFF && (d[1] & 0xE6) == 0xE2)) return Media.Mp3;
			if (At(0, "OggS")) return Media.Ogg;
			if (At(0, "RIFF")) return At(8, "WAVE") ? Media.Wav : At(8, "WEBP") ? Media.Webp : Media.Unknown;
			if (At(0, "fLaC")) return Media.Flac;
			if (At(4, "ftyp")) return Media.M4a;
			if (d[0] == 0x89 && At(1, "PNG")) return Media.Png;
			if (d[0] == 0xFF && d[1] == 0xD8) return Media.Jpg;
			return Media.Unknown;
		}

		public static bool IsAudio(Media m) => m == Media.Mp3 || m == Media.Ogg || m == Media.Wav;

		public static bool IsPicture(Media m) => m == Media.Png || m == Media.Jpg;

		private static string Mime(Media m)
		{
			switch (m)
			{
			case Media.Mp3: return "audio/mpeg";
			case Media.Ogg: return "audio/ogg";
			case Media.Wav: return "audio/wav";
			case Media.Png: return "image/png";
			case Media.Jpg: return "image/jpeg";
			default: return "application/octet-stream";
			}
		}

		public static string NormalDifficulty(string text)
		{
			text = (text ?? string.Empty).Trim().ToLowerInvariant();
			if (text.Length == 1 && text[0] >= '0' && text[0] <= '5') return Difficulties[text[0] - '0'];
			return Difficulties.Contains(text) ? text : "master";
		}

		private static string Text(JToken t) => t == null || t.Type == JTokenType.Null || t is JContainer ? string.Empty : t.ToString().Trim();

		private static float Number(JToken t)
		{
			return float.TryParse(t is JValue v ? Convert.ToString(v.Value, CultureInfo.InvariantCulture) : null, NumberStyles.Float, CultureInfo.InvariantCulture, out float f) && !float.IsNaN(f) && !float.IsInfinity(f) ? f : 0f;
		}

		private static float Offset(float s)
		{
			if (Math.Abs(s) > 3600f) throw new PackException("音乐起点无效：" + s.ToString(CultureInfo.InvariantCulture) + " 秒");
			return s;
		}

		private static JObject Json(byte[] d, string what)
		{
			try
			{
				return JObject.Parse(Encoding.UTF8.GetString(d).TrimStart('﻿'));
			}
			catch (JsonException)
			{
				throw new PackException(what + " 不是正确的 JSON");
			}
		}

		/// <summary>The editor's JSON, also when a tool wrapped it ({"MusicScoreMakerData": …}).</summary>
		public static JObject Unwrap(JObject chart) => chart["MusicScoreMakerData"] is JObject inner ? inner : chart;

		// ------------------------------------------------------------------ OpenSekai zip

		public static SLPack ReadZip(byte[] data, List<string> warnings)
		{
			try
			{
				var zip = new SLZip(data);
				SLZip.Entry manifest = zip.Entries.Where(e => Path.GetFileName(e.Name) == "manifest.json" && !e.Name.StartsWith("__MACOSX/", StringComparison.Ordinal)).OrderBy(e => e.Name.Count(c => c == '/')).FirstOrDefault();
				if (manifest == null) throw new PackException("zip 中没有 manifest.json，不是 OpenSekai 的歌曲包");
				string folder = manifest.Name.Substring(0, manifest.Name.Length - "manifest.json".Length);
				List<SLZip.Entry> files = zip.Entries.Where(e => e != manifest && e.Name.StartsWith(folder, StringComparison.Ordinal) && e.Name.IndexOf('/', folder.Length) < 0).ToList();
				JObject m = Json(zip.Read(manifest, MaxText), "manifest.json");
				if (Number(m["formatVersion"]) > 1f) warnings.Add("此歌曲包的格式较新，可能无法完整读取");
				var p = new SLPack
				{
					Id = Text(m["id"]),
					Title = Text(m["title"]),
					ScoreTitle = Text(m["scoreTitle"]),
					Author = Text(m["userName"]),
					Composer = Text(m["composer"]),
					Lyricist = Text(m["lyricist"]),
					Arranger = Text(m["arranger"]),
					Singer = Text(m["singer"]),
					Collaboration = Text(m["collaborationLabel"]),
					Description = Text(m["description"]),
					Difficulty = NormalDifficulty(Text(m["musicDifficultyType"])),
					Level = Math.Max(0, (int)Number(m["playLevel"])),
					FillerSec = Offset(Number(m["fillerSec"])),
					PreviewSec = Math.Max(0f, Number(m["previewStartTimeSec"]))
				};
				if (p.Title.Length == 0) p.Title = p.ScoreTitle;
				if (p.ScoreTitle.Length == 0) p.ScoreTitle = p.Title;

				// The named file, else the only one of its kind (a name the zip wrote in another encoding does not match).
				SLZip.Entry Named(string key, string fallback, params string[] extensions)
				{
					string name = Text(m[key]);
					if (name.Length == 0) name = fallback;
					SLZip.Entry found = name.Length == 0 ? null : files.FirstOrDefault(e => string.Equals(e.Name.Substring(folder.Length), name, StringComparison.OrdinalIgnoreCase));
					if (found != null) return found;
					List<SLZip.Entry> kind = files.Where(e => extensions.Contains(Path.GetExtension(e.Name).ToLowerInvariant())).ToList();
					return kind.Count == 1 ? kind[0] : null;
				}

				SLZip.Entry score = Named("scoreFileName", "score.json", ".json") ?? throw new PackException("歌曲包中没有谱面（score.json）");
				p.Chart = Unwrap(Json(zip.Read(score, MaxText), "谱面"));
				SLZip.Entry audio = Named("audioFileName", string.Empty, ".mp3", ".ogg", ".wav", ".m4a", ".flac");
				if (audio != null)
				{
					p.Audio = zip.Read(audio, MaxMedia);
					p.AudioName = Path.GetFileName(audio.Name);
				}
				SLZip.Entry jacket = Named("jacketFileName", string.Empty, ".png", ".jpg", ".jpeg", ".webp");
				if (jacket != null)
				{
					p.Jacket = zip.Read(jacket, MaxMedia);
					p.JacketName = Path.GetFileName(jacket.Name);
				}
				return p;
			}
			catch (InvalidDataException ex)
			{
				throw new PackException(ex.Message);
			}
			catch (Exception ex) when (ex is IndexOutOfRangeException || ex is ArgumentException || ex is OverflowException)
			{
				throw new PackException("zip 文件损坏");
			}
		}

		public void WriteZip(string path)
		{
			if (Audio == null) throw new PackException("歌曲包必须包含音频");
			if (FillerSec < 0f) throw new PackException("此歌曲的音乐起点为负数，无法存入歌曲包，请导出为 .sekai");
			Media audio = Sniff(Audio), jacket = Jacket == null ? Media.Unknown : Sniff(Jacket);
			string audioFile = "audio." + audio.ToString().ToLowerInvariant(), jacketFile = Jacket == null ? string.Empty : "jacket." + jacket.ToString().ToLowerInvariant();
			var manifest = new JObject
			{
				["formatVersion"] = 1,
				["id"] = Id,
				["title"] = Title,
				["scoreTitle"] = ScoreTitle,
				["composer"] = Composer,
				["lyricist"] = Lyricist,
				["arranger"] = Arranger,
				["singer"] = Singer,
				["collaborationLabel"] = Collaboration,
				["description"] = Description,
				["audioFileName"] = audioFile,
				["jacketFileName"] = jacketFile,
				["scoreFileName"] = "score.json",
				["videoFileName"] = string.Empty,
				["fillerSec"] = Round(FillerSec),
				["secForMusicScoreMaker"] = Seconds,
				["previewStartTimeSec"] = Round(PreviewSec),
				["userName"] = Author,
				["musicDifficultyType"] = Difficulty,
				["playLevel"] = Level
			};
			var files = new List<KeyValuePair<string, byte[]>>
			{
				new KeyValuePair<string, byte[]>("manifest.json", Encoding.UTF8.GetBytes(manifest.ToString(Formatting.Indented))),
				new KeyValuePair<string, byte[]>("score.json", Encoding.UTF8.GetBytes(Chart.ToString(Formatting.None))),
				new KeyValuePair<string, byte[]>(audioFile, Audio)
			};
			if (Jacket != null) files.Add(new KeyValuePair<string, byte[]>(jacketFile, Jacket));
			SLZip.Write(path, files);
		}

		private static double Round(float s) => Math.Round(s, 3);

		// ------------------------------------------------------------------ UniPjsk .sekai

		public static bool IsProject(JObject doc) => doc["project"] is JObject && Text(doc["format"]) == ProjectFormat;

		public static SLPack ReadProject(JObject doc, List<string> warnings)
		{
			if (Number(doc["version"]) > 1f) warnings.Add("此工程的格式较新，可能无法完整读取");
			var project = (JObject)doc["project"];
			if (!(project["chart"] is JObject chart)) throw new PackException("工程中没有谱面");
			chart = Unwrap(chart);
			JObject info = chart["_sekaiEditor"] as JObject ?? new JObject();
			JObject manifest = info["openSekaiManifest"] as JObject ?? new JObject();
			var p = new SLPack
			{
				Id = Text(manifest["id"]),
				ScoreTitle = Text(project["name"]),
				Title = Text(manifest["title"]),
				Author = Text(project["artist"]),
				Composer = Text(info["composer"]),
				Lyricist = Text(info["lyricist"]),
				Arranger = Text(info["arranger"]),
				Singer = Text(info["singer"]),
				Collaboration = Text(info["collaboration"]),
				Description = Text(manifest["description"]),
				Difficulty = NormalDifficulty(Text(info["difficulty"])),
				Level = Math.Max(0, (int)Number(info["playLevel"])),
				FillerSec = Offset(Number(project["offsetMs"]) / 1000f),
				PreviewSec = Math.Max(0f, Number(manifest["previewStartTimeSec"])),
				Chart = chart
			};
			if (p.Title.Length == 0) p.Title = p.ScoreTitle;
			if (p.ScoreTitle.Length == 0) p.ScoreTitle = p.Title;
			p.Audio = Blob(project["audio"], "音频", out p.AudioName);
			p.Jacket = Blob(project["cover"], "封面", out p.JacketName);
			return p;
		}

		private static byte[] Blob(JToken t, string what, out string name)
		{
			name = null;
			if (!(t is JObject o) || o["base64"]?.Type != JTokenType.String) return null;
			string text = (string)o["base64"];
			if (text.Length == 0) return null;
			if (text.Length > MaxMedia / 3 * 4) throw new PackException(what + "太大");
			name = Text(o["name"]);
			try
			{
				return Convert.FromBase64String(text);
			}
			catch (FormatException)
			{
				throw new PackException(what + "数据损坏");
			}
		}

		public void WriteProject(string path, long createdAt, long updatedAt)
		{
			var chart = (JObject)Chart.DeepClone();
			chart["_sekaiEditor"] = new JObject
			{
				["name"] = ScoreTitle,
				["artist"] = Author,
				["offsetMs"] = Math.Round(FillerSec * 1000.0),
				["difficulty"] = Difficulty,
				["playLevel"] = Level,
				["composer"] = Composer,
				["lyricist"] = Lyricist,
				["arranger"] = Arranger,
				["singer"] = Singer,
				["collaboration"] = Collaboration,
				// What only the zip has a place for: the song's own name and where its preview starts.
				["openSekaiManifest"] = new JObject { ["id"] = Id, ["title"] = Title, ["description"] = Description, ["previewStartTimeSec"] = Round(PreviewSec), ["secForMusicScoreMaker"] = Seconds }
			};
			JToken File(byte[] d, string name)
			{
				if (d == null) return JValue.CreateNull();
				Media m = Sniff(d);
				return new JObject { ["name"] = name + "." + m.ToString().ToLowerInvariant(), ["type"] = Mime(m), ["base64"] = Convert.ToBase64String(d) };
			}
			var doc = new JObject
			{
				["format"] = ProjectFormat,
				["version"] = 1,
				["project"] = new JObject
				{
					["name"] = ScoreTitle,
					["artist"] = Author,
					["createdAt"] = createdAt,
					["updatedAt"] = updatedAt,
					["offsetMs"] = Math.Round(FillerSec * 1000.0),
					["chart"] = chart,
					["audio"] = File(Audio, "audio"),
					["cover"] = File(Jacket, "jacket"),
					["openSekaiFiles"] = new JObject()
				}
			};
			using (var w = new StreamWriter(path, false, new UTF8Encoding(false)))
			using (var j = new JsonTextWriter(w))
			{
				doc.WriteTo(j);
			}
		}
	}
}
