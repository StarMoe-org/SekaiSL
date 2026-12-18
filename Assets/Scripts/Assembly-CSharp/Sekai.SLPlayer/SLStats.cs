using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// Every finished play on this device (user/history.json), for the 统计 tab: what was played, how often, how well.
	/// Auto plays are not counted (as in SLRecords).
	/// </summary>
	public static class SLStats
	{
		public sealed class Play
		{
			public long At;
			public string Key;
			public int MusicId;
			public string Difficulty;
			public string ChartId;
			public int Score;
			public int Perfect;
			public int Great;
			public int Good;
			public int Bad;
			public int Miss;
			public int MaxCombo;
			public int Fast;
			public int Late;

			/// <summary>
			/// Format: 1 = before 2026-12-07 (none of the fields below Speed except the offsets); 2 = with the deck, the
			/// settings, the interruptions and a note file whenever the live recorded anything.
			/// </summary>
			public int V = 1;

			/// <summary>Playback speed (1 = normal).</summary>
			public float Speed = 1f;

			/// <summary>Deck power the score was counted with, and each member's skill and skill level, leader first.</summary>
			public int Power;
			public int[] Skills;
			public int[] Levels;

			/// <summary>The deck's cards, leader first, and which show their trained picture (from 2.5.1 on; null before).</summary>
			public int[] Cards;
			public bool[] Trained;

			/// <summary>The live settings: note speed, judgment timing adjustment, mirrored chart.</summary>
			public float NoteSpeed;
			public float TimingAdjust;
			public bool Mirror;

			/// <summary>Where it was played: the platform (Android, Windows…) and the app version.</summary>
			public string Platform;
			public string App;

			/// <summary>Pauses by the player, and interruptions (the app left or lost the focus): SLTiming events.</summary>
			public int Pauses;
			public int Interrupts;

			/// <summary>Notes with a press offset (SLTiming), and their mean, spread, mean FAST and mean LATE offset (ms, + = early).</summary>
			public int Timed;
			public float Mean;
			public float Sd;
			public float FastMean;
			public float LateMean;

			[JsonIgnore]
			public SLTiming.Summary TimingSummary => new SLTiming.Summary { N = Timed, Mean = Mean, Sd = Sd, FastMean = FastMean, LateMean = LateMean };

			[JsonIgnore]
			public int Judged => Perfect + Great + Good + Bad + Miss;

			/// <summary>PERFECT / all judged notes, 0..1.</summary>
			[JsonIgnore]
			public float PerfectRate => Judged > 0 ? (float)Perfect / Judged : 0f;

			[JsonIgnore]
			public bool FullCombo => Good == 0 && Bad == 0 && Miss == 0 && Judged > 0;

			[JsonIgnore]
			public bool AllPerfect => FullCombo && Great == 0;

			/// <summary>
			/// Points short of an AP by the game's rank match count (PERFECT 3, GREAT 2, GOOD 1, BAD and MISS 0; skills and
			/// power play no part): GREAT −1, GOOD −2, BAD and MISS −3.
			/// </summary>
			[JsonIgnore]
			public int ApLoss => Great + 2 * Good + 3 * (Bad + Miss);

			/// <summary>Notes that broke the combo (GOOD, BAD, MISS): how far from a full combo.</summary>
			[JsonIgnore]
			public int FcLoss => Good + Bad + Miss;
		}

		/// <summary>One song (or library chart) and difficulty with its plays.</summary>
		public sealed class Entry
		{
			public string Key;
			public int MusicId;
			public string Difficulty;
			public string ChartId;
			public List<Play> Plays = new List<Play>();

			public int Best => Plays.Max(p => p.Score);

			public bool FullCombo => Plays.Any(p => p.FullCombo);

			public bool AllPerfect => Plays.Any(p => p.AllPerfect);

			public long LastAt => Plays.Max(p => p.At);
		}

		/// <summary>Plays kept; the oldest go beyond it.</summary>
		private const int Limit = 5000;

		private static List<Play> plays;

		private static List<Entry> entries;

		private static string FilePath => Path.Combine(ReSekai.ReSekaiPaths.User, "history.json");

		/// <summary>Each play's notes (SLTiming.Data) in a file of its own, user/timing/{At}.json, for the newest plays.</summary>
		private static string TimingDir => Path.Combine(ReSekai.ReSekaiPaths.User, "timing");

		/// <summary>Plays whose notes are kept.</summary>
		private const int TimingLimit = 1000;

		private static readonly Dictionary<long, SLTiming.Data> timingCache = new Dictionary<long, SLTiming.Data>();

		/// <summary>The notes of a play, or null when they were not kept.</summary>
		public static SLTiming.Data Timing(Play p)
		{
			if (p == null || (p.Timed == 0 && p.V < 2)) return null;
			if (timingCache.TryGetValue(p.At, out SLTiming.Data d)) return d;
			try
			{
				string path = Path.Combine(TimingDir, p.At + ".json");
				d = RealTime(SLSafeFile.Read(path, JsonConvert.DeserializeObject<SLTiming.Data>), p.Speed);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				d = null;
			}
			if (timingCache.Count > 60) timingCache.Clear();
			timingCache[p.At] = d;
			return d;
		}

		/// <summary>All plays, oldest first.</summary>
		public static List<Play> All
		{
			get
			{
				if (plays != null) return plays;
				try
				{
					plays = SLSafeFile.Read(FilePath, JsonConvert.DeserializeObject<List<Play>>);
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
				}
				return plays ?? (plays = new List<Play>());
			}
		}

		/// <summary>The plays by song and difficulty, the last played first.</summary>
		public static List<Entry> Entries
		{
			get
			{
				if (entries != null) return entries;
				entries = All.GroupBy(p => p.Key).Select(g => new Entry
				{
					Key = g.Key, MusicId = g.First().MusicId, Difficulty = g.First().Difficulty, ChartId = g.First().ChartId, Plays = g.ToList()
				}).OrderByDescending(e => e.LastAt).ToList();
				return entries;
			}
		}

		public static Entry Find(string key) => key == null ? null : Entries.FirstOrDefault(e => e.Key == key);

		/// <summary>Adds a finished play under the SLRecords key of its song or chart.</summary>
		public static Play Add(string key, int musicId, string difficulty, string chartId, FreeLiveResultData result, SLTiming.Data timing, float speed)
		{
			LivePersonalResultData my = result.myResult;
			var play = new Play
			{
				At = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), Key = key, MusicId = musicId, Difficulty = difficulty, ChartId = chartId,
				Score = my.TotalScore, Perfect = my.PerfectCount, Great = my.GreatCount, Good = my.GoodCount, Bad = my.BadCount, Miss = my.MissCount,
				MaxCombo = my.MaxCombo, Fast = my.FastCount, Late = my.LateCount, Speed = speed, V = 2,
				Power = SLDeck.Current.Power > 0 ? Mathf.Clamp(SLDeck.Current.Power, SLDeck.MinPower, SLDeck.MaxPower) : SLMock.DeckPower,
				Skills = SLMock.DeckSkills, Levels = SLMock.DeckLevels, Cards = SLMock.DeckCardIds, Trained = SLMock.DeckTrained, Platform = Application.platform.ToString(), App = Application.version
			};
			try
			{
				LiveSettingData settings = LiveSettingData.LoadFromStorage();
				play.NoteSpeed = settings.NoteSpeed;
				play.TimingAdjust = settings.TimingAdjustData;
				play.Mirror = settings.IsMirror;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			if (timing != null)
			{
				play.Pauses = timing.E.Count(e => e[1] == SLTiming.Pause);
				play.Interrupts = timing.E.Count - play.Pauses;
			}
			SLTiming.Summary sum = timing != null ? SLTiming.Summarize(RealTime(timing, speed).O) : default;
			if (sum.N > 0)
			{
				play.Timed = sum.N;
				play.Mean = sum.Mean;
				play.Sd = sum.Sd;
				play.FastMean = sum.FastMean;
				play.LateMean = sum.LateMean;
			}
			All.Add(play);
			if (All.Count > Limit) All.RemoveRange(0, All.Count - Limit);
			entries = null;
			try
			{
				// The note file first: a play listed in the history always has its notes.
				if (timing != null)
				{
					Directory.CreateDirectory(TimingDir);
					SLSafeFile.Write(Path.Combine(TimingDir, play.At + ".json"), JsonConvert.SerializeObject(timing));
					timingCache[play.At] = RealTime(timing, speed);
					PruneTiming();
				}
				SLSafeFile.Write(FilePath, JsonConvert.SerializeObject(All));
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			return play;
		}

		/// <summary>
		/// The offsets in real time: the game judges in song time, which runs at the play's speed, so a press 30 ms late at
		/// half speed is 15 ms in song time. The file keeps the game's values; the statistics compare plays in real ms.
		/// </summary>
		private static SLTiming.Data RealTime(SLTiming.Data d, float speed)
		{
			if (d == null || speed <= 0f || Mathf.Approximately(speed, 1f)) return d;
			return new SLTiming.Data
			{
				V = d.V, T = d.T, R = d.R, K = d.K, Ls = d.Ls, Le = d.Le, E = d.E, O = d.O.Select(o => o == SLTiming.None ? o : Mathf.RoundToInt(o / speed)).ToList()
			};
		}

		/// <summary>Deletes the note files of plays older than the newest <see cref="TimingLimit"/>.</summary>
		private static void PruneTiming()
		{
			var keep = new HashSet<string>(All.Skip(Math.Max(0, All.Count - TimingLimit)).Select(p => p.At + ".json"));
			foreach (string f in Directory.GetFiles(TimingDir, "*.json"))
			{
				if (!keep.Contains(Path.GetFileName(f))) File.Delete(f);
			}
		}
	}
}
