using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.Live;
using UnityEngine;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// How early or late each note of the live was pressed, for the 统计 tab.
	/// LiveConfig's Calculate*NoteResult offer the offset of a press (note time − press time, the game's own sign:
	/// positive = early = FAST); LiveLogic.OnJudgmentNote files it with the note's result once the note is judged.
	/// Hold ticks and slide relay points are left out (no press of their own); a note judged without a press (a miss,
	/// a trace) is kept without an offset. Auto plays and the editor's test plays are not recorded.
	/// </summary>
	public static class SLTiming
	{
		/// <summary>One live's notes, in judgment order.</summary>
		public sealed class Data
		{
			/// <summary>Format: 1 = T, O, R, K (2026-12-06); 2 = also the lanes (Ls, Le) and the interruptions (E).</summary>
			public int V = 1;

			/// <summary>Note times, ms into the chart.</summary>
			public List<int> T = new List<int>();

			/// <summary>Offsets in ms, positive = early (FAST); <see cref="None"/> for a note judged without a press.</summary>
			public List<int> O = new List<int>();

			/// <summary>Results: 0 miss, 1 bad, 2 good, 3 great, 4 perfect.</summary>
			public List<byte> R = new List<byte>();

			/// <summary>Kinds: 0 tap, 1 flick, 2 hold start, 3 hold end, 4 other (trace, a miss).</summary>
			public List<byte> K = new List<byte>();

			/// <summary>First and last lane of each note (0–11, as the chart has them).</summary>
			public List<byte> Ls = new List<byte>();

			public List<byte> Le = new List<byte>();

			/// <summary>What interrupted the live: [song time in ms, kind] (<see cref="Pause"/>, <see cref="Left"/>, <see cref="Interrupted"/>).</summary>
			public List<int[]> E = new List<int[]>();

			public int Count => T.Count;
		}

		public const int None = short.MinValue;

		public const byte Tap = 0, Flick = 1, HoldStart = 2, HoldEnd = 3, Other = 4;

		/// <summary>
		/// Interruptions: the player paused (pause button, Esc, back key); the app went to the background (a swipe home or
		/// to another app); the app lost the focus while staying in front (the notification shade, a system dialog, another
		/// window on a PC). The game pauses the live for all three.
		/// </summary>
		public const int Pause = 0, Left = 1, Interrupted = 2;

		public const int Format = 2;

		/// <summary>Set by SoloLiveController.OnSystemPause while the pause it causes runs.</summary>
		public static bool SystemPause;

		private static bool awaitingResume;

		private static readonly Dictionary<INote, (float offset, byte kind)> offered = new Dictionary<INote, (float, byte)>();

		private static Data data = new Data();

		/// <summary>A new live (SLLaunch.Play) or a retry (SoloLiveController.OnRetry).</summary>
		public static void Reset()
		{
			offered.Clear();
			data = new Data { V = Format };
			awaitingResume = false;
		}

		/// <summary>The live paused (SoloLiveController.OnPause), at song time <paramref name="musicMs"/>.</summary>
		public static void Paused(long musicMs)
		{
			if (SLLaunch.Auto || SLLaunch.InEditor) return;
			data.E.Add(new[] { (int)Math.Max(0L, musicMs), SystemPause ? Interrupted : Pause });
			awaitingResume = true;
		}

		/// <summary>
		/// The app went to the background (BaseController.OnApplicationPause). Android first takes the focus away, which
		/// already paused the live as an interruption: that one becomes a 切出.
		/// </summary>
		public static void Background()
		{
			if (!awaitingResume || data.E.Count == 0) return;
			int[] last = data.E[data.E.Count - 1];
			if (last[1] == Interrupted) last[1] = Left;
		}

		public static void Resumed()
		{
			awaitingResume = false;
		}

		public static void Offer(INote note, float offset, byte kind)
		{
			if (note != null) offered[note] = (offset, kind);
		}

		public static void Judged(NoteBase note)
		{
			if (SLLaunch.Auto || SLLaunch.InEditor || note == null || note is LongHoldCombo || note is ConnectionNote) return;
			byte result = Code(note.Result);
			if (result == byte.MaxValue) return;
			bool pressed = offered.TryGetValue(note, out (float offset, byte kind) o);
			offered.Remove(note);
			data.T.Add(Mathf.RoundToInt(note.MusicScoreInfo.time * 1000f));
			data.O.Add(pressed && result > 0 ? Mathf.Clamp(Mathf.RoundToInt(o.offset * 1000f), -30000, 30000) : None);
			data.R.Add(result);
			data.K.Add(pressed ? o.kind : Other);
			data.Ls.Add((byte)Mathf.Clamp(note.LaneStart, 0, 255));
			data.Le.Add((byte)Mathf.Clamp(note.LaneEnd, 0, 255));
		}

		/// <summary>The notes of the live so far (read only: the live panel, SLLiveHud).</summary>
		public static Data Live => data;

		/// <summary>The notes recorded since the last reset (null when none), and starts over.</summary>
		public static Data Take()
		{
			Data d = data;
			Reset();
			return d.Count > 0 || d.E.Count > 0 ? d : null;
		}

		private static byte Code(NoteResult r)
		{
			switch (r)
			{
			case NoteResult.Miss:
			case NoteResult.Pass:
				return 0;
			case NoteResult.Bad:
				return 1;
			case NoteResult.Good:
				return 2;
			case NoteResult.Great:
				return 3;
			case NoteResult.Perfect:
			case NoteResult.JustPerfect:
				return 4;
			default:
				return byte.MaxValue;
			}
		}

		/// <summary>Mean and spread of a set of offsets (ms).</summary>
		public struct Summary
		{
			public int N;
			public float Mean;
			public float Sd;
			public int FastN;
			public float FastMean;
			public int LateN;
			public float LateMean;

			/// <summary>The P95 区间: the middle 95% of the offsets lie between these (the 2.5% and the 97.5% point).</summary>
			public float Lo, Hi;

			/// <summary>Half the width of the 95% confidence interval of the mean.</summary>
			public float Ci95 => N > 1 ? 1.96f * Sd / Mathf.Sqrt(N) : 0f;

			/// <summary>Enough notes for a P95 区间 to say anything.</summary>
			public bool HasP95 => N >= 10;
		}

		/// <summary>FAST / LATE split at the game's just window (LiveConfig.JustPerfectJudgeTimeHalf).</summary>
		public static float JustHalfMs => LiveConfig.JustPerfectJudgeTimeHalf * 1000f;

		public static Summary Summarize(IEnumerable<int> offsets)
		{
			var s = new Summary();
			double sum = 0, sq = 0, fast = 0, late = 0;
			float just = JustHalfMs;
			var sorted = new List<int>();
			foreach (int o in offsets)
			{
				if (o == None) continue;
				sorted.Add(o);
				s.N++;
				sum += o;
				sq += (double)o * o;
				if (o > just)
				{
					s.FastN++;
					fast += o;
				}
				else if (o < -just)
				{
					s.LateN++;
					late += o;
				}
			}
			if (s.N == 0) return s;
			s.Mean = (float)(sum / s.N);
			s.Sd = s.N > 1 ? (float)Math.Sqrt(Math.Max(0.0, (sq - sum * sum / s.N) / (s.N - 1))) : 0f;
			s.FastMean = s.FastN > 0 ? (float)(fast / s.FastN) : 0f;
			s.LateMean = s.LateN > 0 ? (float)(late / s.LateN) : 0f;
			sorted.Sort();
			s.Lo = Quantile(sorted, 0.025f);
			s.Hi = Quantile(sorted, 0.975f);
			return s;
		}

		/// <summary>The value a part <paramref name="q"/> of the sorted values lies below (between two values by proportion).</summary>
		private static float Quantile(List<int> sorted, float q)
		{
			float at = q * (sorted.Count - 1);
			int i = Mathf.FloorToInt(at);
			return Mathf.Lerp(sorted[i], sorted[Mathf.Min(i + 1, sorted.Count - 1)], at - i);
		}

		/// <summary>"偏早 3.2 ms" / "偏晚 …" / "正好".</summary>
		public static string Lean(float meanMs)
		{
			if (Mathf.Abs(meanMs) < 0.05f) return "不早不晚";
			return (meanMs > 0f ? "偏早 " : "偏晚 ") + Mathf.Abs(meanMs).ToString("0.0") + " ms";
		}

		/// <summary>An offset in whole ms by its side: "早 32", "晚 34", "0".</summary>
		public static string Side(float ms)
		{
			int v = Mathf.RoundToInt(ms);
			return v > 0 ? "早 " + v : v < 0 ? "晚 " + -v : "0";
		}

		/// <summary>The notes between two offsets: "晚 34～早 32 ms".</summary>
		public static string Span(float lo, float hi) => Side(lo) + "～" + Side(hi) + " ms";
	}
}
