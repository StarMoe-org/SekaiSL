using System;
using System.Collections.Generic;
using System.Linq;
using ReSekai;
using UnityEngine;
using G = ReSekai.ReSekaiGui;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The 统计 tab: the plays kept by SLStats, overall (the 全部 row) and per song and difficulty, with how early or late the
	/// notes were pressed (SLTiming): the spread of the offsets, each play's mean with its 95% confidence interval, and where
	/// in the song the offsets fall.
	/// </summary>
	public partial class SLBootDashboard
	{
		private const float StatsRowHeight = 58f;

		/// <summary>Plays whose notes the offset charts pool.</summary>
		private const int StatsPooledPlays = 10;

		/// <summary>Plays in the per-play charts.</summary>
		private const int StatsTrendPlays = 30;

		/// <summary>
		/// The marks of the judgments (PERFECT, GREAT, GOOD, BAD, MISS) on a light and on a dark ground, here and on the share
		/// card. PERFECT, nearly all of the notes, is a calm cyan; the others stand out against it, also for colour-blind eyes.
		/// </summary>
		private static readonly Color[] MarksLight = { G.Hex(0x1BA3C6), G.Hex(0xEE4F8B), G.Hex(0xE9A100), G.Hex(0x7C6FD6), G.Hex(0xE0344E) };
		private static readonly Color[] MarksDark = { G.Hex(0x4CC3E0), G.Hex(0xFF7FB0), G.Hex(0xFFC857), G.Hex(0xA98BF5), G.Hex(0xFF6B78) };

		private static readonly Color FastLight = G.Hex(0x2E93DE), FastDark = G.Hex(0x5AB2F2);
		private static readonly Color LateLight = G.Hex(0xEE7B33), LateDark = G.Hex(0xF7955C);
		private static readonly Color JustLight = G.Hex(0xA3A1BD), JustDark = G.Hex(0x8F8DAE);

		/// <summary>Leaving the app or losing the focus mid-live (not a judgment colour: amber, not the LATE orange).</summary>
		private static readonly Color InterruptColor = new Color32(0xF2, 0xC9, 0x4C, 0xFF);

		private static bool DarkGround => G.Night || G.OnSlate;
		private static Color FastMark => DarkGround ? FastDark : FastLight;
		private static Color LateMark => DarkGround ? LateDark : LateLight;
		private static Color JustMark => DarkGround ? JustDark : JustLight;
		private static Color InterruptMark => Legible(InterruptColor, 3f);
		private static Color JudgeMark(int i) => (DarkGround ? MarksDark : MarksLight)[i];

		/// <summary>The PERFECT window in a chart: the one lighter field on the chart's card.</summary>
		private static Color WindowField => DarkGround ? new Color(1f, 1f, 1f, 0.055f) : G.PanelColor;

		/// <summary>The P95 区间 along the song behind the dots: the PERFECT cyan under dots coloured by judgment, else neutral.</summary>
		private static Color BandColor(bool judged, float k = 1f) => judged ? G.Alpha(JudgeMark(0), (DarkGround ? 0.15f : 0.13f) * k) : G.Alpha(G.TextColor, (DarkGround ? 0.09f : 0.08f) * k);

		/// <summary>What lies outside the P95 区间 is this much of its colour.</summary>
		private const float Outside = 0.36f;

		/// <summary>
		/// A faint rule over a chart: white on slate; on the panel the text colour, about twice as strong (a wash of navy on
		/// white shows about half as much as one of white on the dark).
		/// </summary>
		private static Color Wash(float a) => G.OnSlate ? new Color(1f, 1f, 1f, a) : G.Alpha(G.TextColor, Mathf.Min(0.85f, a * 2f));

		private static string EventName(int kind) => kind == SLTiming.Pause ? "暂停" : kind == SLTiming.Left ? "切出" : "打断";

		private string statsKey;
		private Vector2 statsScroll;
		private Vector2 statsDetailScroll;

		/// <summary>Where the detail's content starts in screen GUI units (touches are read in those).</summary>
		private Vector2 statsDetailOrigin;
		private float statsDetailHeight;

		private readonly SLPlot histPlot = new SLPlot();
		private readonly SLPlot trendPlot = new SLPlot();
		private readonly SLPlot songPlot = new SLPlot();
		private readonly SLPlot ratePlot = new SLPlot();
		private readonly SLPlot densPlot = new SLPlot();

		private const string PrefOffsetCurves = "SL_OFFSET_CURVES";
		private static int offsetCurves = -1;

		/// <summary>
		/// The offset charts' style: 曲线 (unless turned off) stands the spread upright on
		/// the time chart's offset axis, the notes coloured by judgment; 柱状 is the histogram over the time chart. Both show
		/// the P95 区间.
		/// </summary>
		public static bool OffsetCurves
		{
			get
			{
				if (offsetCurves < 0) offsetCurves = PlayerPrefs.GetInt(PrefOffsetCurves, 1);
				return offsetCurves != 0;
			}
			set
			{
				offsetCurves = value ? 1 : 0;
				PlayerPrefs.SetInt(PrefOffsetCurves, offsetCurves);
				PlayerPrefs.Save();
			}
		}

		private static readonly string[] OffsetStyles = { "柱状", "曲线" };

		/// <summary>What the charts of the shown page are drawn from, worked out again when the page or the plays change.</summary>
		private sealed class StatsData
		{
			public string Key;
			public List<SLStats.Play> Plays;
			public List<SLStats.Play> Pooled;

			/// <summary>The one play the offsets are from; null when they are the last plays together.</summary>
			public SLStats.Play One;
			public List<SLTiming.Data> Notes;
			public List<int> Offsets;
			public SLTiming.Summary Sum;
			public List<SLStats.Play> Trend;

			/// <summary>The song's length (s) and the smoothed offsets along it, every <see cref="Step"/> seconds (<see cref="Smooth"/>).</summary>
			public float End = 1f;
			public float Step = 1f;
			public float[] Mean;
			public float[] Lo;
			public float[] Hi;
			public float[] Weight;

			/// <summary>Notes missed (no press), and the interruptions: (song time s, SLTiming kind).</summary>
			public int Misses;
			public List<(float t, int kind)> Events = new List<(float, int)>();
		}

		private StatsData statsData;

		/// <summary>判定偏差 of one play (<see cref="statsPlayAt"/>; 0 = the newest with offsets), or of the last plays together.</summary>
		private bool statsPooled;
		private long statsPlayAt;

		/// <summary>Where the 判定偏差 section starts on the page: picking a play further down scrolls back up to it.</summary>
		private float statsTimingY;

		private static readonly MusicDifficulty[] StatsDifficulties =
		{
			MusicDifficulty.easy, MusicDifficulty.normal, MusicDifficulty.hard, MusicDifficulty.expert, MusicDifficulty.master, MusicDifficulty.append
		};

		private string StatsTitle(SLStats.Entry e)
		{
			if (e.ChartId != null) return SLCharts.Find(e.ChartId)?.Title ?? "已删除的谱面";
			return Master.GetMasterMusicAll(e.MusicId)?.music?.title ?? ("#" + e.MusicId);
		}

		private StatsData Data(SLStats.Entry e)
		{
			List<SLStats.Play> plays = e?.Plays ?? SLStats.All;
			string key = (e?.Key ?? "*") + "|" + plays.Count + "|" + (plays.Count > 0 ? plays[plays.Count - 1].At : 0) + "|" + (statsPooled ? "pooled" : statsPlayAt.ToString());
			if (statsData?.Key == key) return statsData;
			List<SLStats.Play> timed = plays.Where(p => p.Timed > 0).ToList();
			var d = new StatsData { Key = key, Plays = plays };
			d.One = statsPooled ? null : timed.LastOrDefault(p => p.At == statsPlayAt) ?? timed.LastOrDefault();
			d.Pooled = d.One != null ? new List<SLStats.Play> { d.One } : timed.Skip(Math.Max(0, timed.Count - StatsPooledPlays)).ToList();
			d.Notes = d.Pooled.Select(SLStats.Timing).Where(t => t != null).ToList();
			d.Offsets = d.Notes.SelectMany(t => t.O).Where(o => o != SLTiming.None).ToList();
			d.Sum = SLTiming.Summarize(d.Offsets);
			d.Misses = d.Notes.Sum(t => Enumerable.Range(0, t.Count).Count(i => t.R[i] == 0));
			foreach (SLTiming.Data t in d.Notes)
			{
				if (t.E != null) d.Events.AddRange(t.E.Where(x => x != null && x.Length >= 2).Select(x => (x[0] / 1000f, x[1])));
			}
			d.Trend = timed.Skip(Math.Max(0, timed.Count - StatsTrendPlays)).ToList();
			Smooth(d);
			statsData = d;
			inspectChart = null;
			return d;
		}

		/// <summary>
		/// The offsets along the song through a sliding Gaussian window (σ 1.5 s, widened up to about 6 s where there are few
		/// notes): the mean and the band holding 95% of the notes (mean ± 1.96 sd) at every step, so line and band run smooth.
		/// </summary>
		private static void Smooth(StatsData d)
		{
			var pts = new List<(float t, float o)>();
			float end = 1f;
			foreach (SLTiming.Data t in d.Notes)
			{
				for (int i = 0; i < t.Count; i++)
				{
					end = Mathf.Max(end, t.T[i] / 1000f);
					if (t.O[i] != SLTiming.None) pts.Add((t.T[i] / 1000f, t.O[i]));
				}
			}
			pts.Sort((a, b) => a.t.CompareTo(b.t));
			float[] ts = pts.Select(x => x.t).ToArray();
			int n = Mathf.Clamp(Mathf.CeilToInt(end / 0.1f) + 1, 50, 1500);
			d.End = end;
			d.Step = end / (n - 1);
			d.Mean = new float[n];
			d.Lo = new float[n];
			d.Hi = new float[n];
			d.Weight = new float[n];
			for (int k = 0; k < n; k++)
			{
				float x = k * d.Step, sigma = 1.5f;
				double sw = 0, sw2 = 0, swo = 0, swoo = 0;
				for (int attempt = 0; attempt < 4; attempt++)
				{
					sw = sw2 = swo = swoo = 0;
					int i = LowerBound(ts, x - 3f * sigma);
					for (; i < ts.Length && ts[i] <= x + 3f * sigma; i++)
					{
						double u = (ts[i] - x) / sigma, w = Math.Exp(-0.5 * u * u), o = pts[i].o;
						sw += w;
						sw2 += w * w;
						swo += w * o;
						swoo += w * o * o;
					}
					if (sw2 > 0 && sw * sw / sw2 >= 8) break;
					sigma *= 1.6f;
				}
				if (sw <= 0) continue;
				double mean = swo / sw, neff = sw2 > 0 ? sw * sw / sw2 : 0;
				double sd = neff > 1 ? Math.Sqrt(Math.Max(0, swoo / sw - mean * mean) * neff / (neff - 1)) : 0;
				d.Mean[k] = (float)mean;
				d.Lo[k] = (float)(mean - 1.96 * sd);
				d.Hi[k] = (float)(mean + 1.96 * sd);
				d.Weight[k] = (float)neff;
			}
		}

		private static int LowerBound(float[] a, float v)
		{
			int lo = 0, hi = a.Length;
			while (lo < hi)
			{
				int mid = (lo + hi) / 2;
				if (a[mid] < v) lo = mid + 1;
				else hi = mid;
			}
			return lo;
		}

		/// <summary>The smoothed values at a time (linear between steps); weight 0 where no note is near.</summary>
		private static (float mean, float lo, float hi, float weight) SmoothAt(StatsData d, float sec)
		{
			if (d.Mean == null) return default;
			float f = Mathf.Clamp(sec / d.Step, 0f, d.Mean.Length - 1);
			int a = Mathf.FloorToInt(f), b = Mathf.Min(a + 1, d.Mean.Length - 1);
			float u = f - a;
			if (d.Weight[a] <= 0f || d.Weight[b] <= 0f) return d.Weight[a] > d.Weight[b] ? (d.Mean[a], d.Lo[a], d.Hi[a], d.Weight[a]) : (d.Mean[b], d.Lo[b], d.Hi[b], d.Weight[b]);
			return (Mathf.Lerp(d.Mean[a], d.Mean[b], u), Mathf.Lerp(d.Lo[a], d.Lo[b], u), Mathf.Lerp(d.Hi[a], d.Hi[b], u), Mathf.Lerp(d.Weight[a], d.Weight[b], u));
		}

		private void DrawStatsList(Rect view, float width)
		{
			List<SLStats.Entry> all = SLStats.Entries;
			if (all.Count == 0)
			{
				Message(view, "还没有成绩：完成一次演奏（不算自动演奏）就会记在这里");
				return;
			}
			int rows = all.Count + 1;
			width = Mathf.Min(G.BeginScroll(12, view, ref statsScroll, rows * StatsRowHeight), width);
			for (int i = 0; i < rows; i++)
			{
				SLStats.Entry e = i == 0 ? null : all[i - 1];
				bool on = e == null ? statsKey == null : e.Key == statsKey;
				Rect row = new Rect(0f, i * StatsRowHeight, width, StatsRowHeight - 4f);
				if (G.ListRow(row, on, 0x5A00 + i) && !on)
				{
					statsKey = e?.Key;
					statsDetailScroll = Vector2.zero;
					statsPlayAt = 0;
				}
				if (Event.current.type != EventType.Repaint) continue;
				if (e == null)
				{
					G.Line(new Rect(row.x + 14f, row.y + 6f, row.width - 28f, 24f), "全部", 14, G.TextColor, on);
					G.Line(new Rect(row.x + 14f, row.y + 30f, row.width - 28f, 18f), $"{SLStats.All.Count} 次演奏 · {all.Count} 个谱面", 12, G.TextFaint);
					continue;
				}
				string diff = DifficultyLabel(CP.TextUtility.StringToEnum(e.Difficulty, MusicDifficulty.none));
				G.Line(new Rect(row.x + 14f, row.y + 6f, row.width - 28f, 24f), StatsTitle(e), 14, G.TextColor, on, TextAnchor.MiddleLeft, e.ChartId == null ? ReSekaiFont.Game : ReSekaiFont.Ui);
				string badge = e.AllPerfect ? " · AP" : e.FullCombo ? " · FC" : string.Empty;
				G.Line(new Rect(row.x + 14f, row.y + 30f, row.width - 28f, 18f), $"{diff} · {e.Plays.Count} 次 · 最高 {e.Best:N0}{badge}", 12, G.TextFaint);
			}
			G.EndScroll();
		}

		private void DrawStatsDetail(Rect rect)
		{
			G.Panel(rect);
			bool compact = launcher.Compact || rect.height < 500f;
			float pad = compact ? 14f : 32f;
			float top = rect.y + (compact ? 12f : 22f);
			Rect view = new Rect(rect.x + pad, top, rect.xMax - rect.x - pad - 8f, rect.yMax - 12f - top);
			float width = Mathf.Min(G.BeginScroll(22, view, ref statsDetailScroll, statsDetailHeight), rect.width - pad * 2f);
			statsDetailOrigin = view.position - statsDetailScroll;
			var col = new G.Column(0f, 0f, width);
			SLStats.Entry e = SLStats.Find(statsKey);
			if (e == null) DrawStatsOverview(ref col);
			else DrawStatsEntry(ref col, e);
			statsDetailHeight = col.Y + 16f;
			if (SLStats.All.Count > 0)
			{
				float bw = G.ButtonWidth("导出", ReSekaiIcon.Upload, 13, 30f);
				if (G.Button(new Rect(width - bw, 0f, bw, 30f), "导出", ReSekaiIcon.Upload, G.Look.Outline, false,
					"把这一页的演奏记录（含每个音符的偏差）存成 JSON，给别的程序或 AI 分析", null, 13))
				{
					ExportStats(e?.Key);
				}
			}
			G.EndScroll();
		}

		/// <summary>
		/// The remote's stats show: the 统计 tab at an entry (null = 全部), its page scrolled to <paramref name="scroll"/>, and on a
		/// song's page the song-time window (s). Returns what is shown.
		/// </summary>
		public string ShowStats(string key, float? scroll, float? from, float? to, long? play = null, bool? pooled = null)
		{
			if (key != null && SLStats.Find(key) == null) throw new ArgumentException("没有这个 key（用 entries 返回的）");
			tab = Tab.Stats;
			if (statsKey != key)
			{
				statsDetailScroll = Vector2.zero;
				statsPlayAt = 0;
			}
			if (pooled.HasValue) statsPooled = pooled.Value;
			if (play.HasValue)
			{
				statsPooled = false;
				statsPlayAt = play.Value;
			}
			statsKey = key;
			if (scroll.HasValue) statsDetailScroll.y = Mathf.Max(0f, scroll.Value);
			SLStats.Entry e = SLStats.Find(key);
			if (e != null && (from.HasValue || to.HasValue))
			{
				StatsData d = Data(e);
				SongView(d);
				float a = Mathf.Clamp(from ?? songView0, 0f, d.End), b = Mathf.Clamp(to ?? songView1, 0f, d.End);
				SetSongView(d, b - a, a, 0f);
			}
			return $"统计 {(key ?? "全部")} · 滚动 {statsDetailScroll.y:0} / 页高 {statsDetailHeight:0}" + (e != null ? $" · 时间窗口 {songView0:0.0}–{songView1:0.0} s" : string.Empty);
		}

		/// <summary>Saves the shown page's plays with their notes as JSON (SLStatsExport): a save dialog on Windows, Download on Android.</summary>
		private void ExportStats(string key)
		{
			string name = "SekaiSL-统计-" + (key == null ? "全部" : key.Replace(':', '-')) + "-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".json";
			string path = SLFileDialog.Supported ? SLFileDialog.SaveJson(name, "导出统计") : SLCharts.FreeExportPath(name);
			if (path == null) return;
			string error = null;
			try
			{
				SLStatsExport.Write(path, key);
				if (SLAndroidFiles.Active) path = SLAndroidFiles.Publish(path, SLAndroidFiles.ExportFolder, "application/json");
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				error = "导出失败：" + ex.Message;
			}
			launcher.Status = error ?? "已导出：" + path;
			if (error == null && !SLFileDialog.Supported && !SLAndroidFiles.Active) SLFileDialog.OpenFolder(SLCharts.ExportDir);
		}

		private void DrawStatsOverview(ref G.Column col)
		{
			List<SLStats.Play> plays = SLStats.All;
			Heading(col.Take(24f, 10f), "总览", null);
			if (plays.Count == 0)
			{
				G.Line(col.Take(22f, 8f), "还没有成绩", 14, G.TextDim);
				return;
			}
			StatsData d = Data(null);
			long notes = plays.Sum(p => (long)p.Judged);
			long perfect = plays.Sum(p => (long)p.Perfect);
			Tiles(ref col,
				("演奏", plays.Count + " 次", $"{SLStats.Entries.Count} 个谱面 · 从 {DateTimeOffset.FromUnixTimeMilliseconds(plays[0].At).LocalDateTime:yyyy-MM-dd}"),
				("物量", notes.ToString("N0"), $"FC {plays.Count(p => p.FullCombo)} 次 · AP {plays.Count(p => p.AllPerfect)} 次"),
				("PERFECT 率", (notes > 0 ? (float)perfect / notes : 0f).ToString("P1"), "所有判定过的音符"));
			DrawTimingSection(ref col, d, d.One != null ? $"{PlayName(d.One)} · {When(d.One)} 这一局的 {d.Sum.N:N0} 个音符" : $"最近 {d.Pooled.Count} 次演奏的 {d.Sum.N:N0} 个音符", null);

			Heading(col.Take(24f, 10f), "各难度", null);
			foreach (MusicDifficulty diff in StatsDifficulties)
			{
				List<SLStats.Play> of = plays.Where(p => p.ChartId == null && p.Difficulty == diff.ToString()).ToList();
				if (of.Count == 0) continue;
				G.Line(col.Take(20f, 4f), $"{DifficultyLabel(diff),-8} {of.Count,4} 次   FC {of.Count(p => p.FullCombo),3}   AP {of.Count(p => p.AllPerfect),3}   {of.Average(p => p.PerfectRate):P1}", 12, G.TextColor, false, TextAnchor.MiddleLeft, ReSekaiFont.Mono);
			}
			List<SLStats.Play> charts = plays.Where(p => p.ChartId != null).ToList();
			if (charts.Count > 0)
			{
				G.Line(col.Take(20f, 4f), $"{"自制谱面",-6} {charts.Count,4} 次   FC {charts.Count(p => p.FullCombo),3}   AP {charts.Count(p => p.AllPerfect),3}   {charts.Average(p => p.PerfectRate):P1}", 12, G.TextColor, false, TextAnchor.MiddleLeft, ReSekaiFont.Mono);
			}
			col.Take(0f, 14f);

			List<SLStats.Play> recent = plays.Skip(Math.Max(0, plays.Count - StatsTrendPlays)).ToList();
			DrawRateSection(ref col, recent, "*");

			Heading(col.Take(24f, 10f), "最近的演奏", "点一局看它的偏差");
			foreach (SLStats.Play p in plays.AsEnumerable().Reverse().Take(10))
			{
				SLStats.Entry e = SLStats.Find(p.Key);
				string title = e != null ? StatsTitle(e) : ("#" + p.MusicId);
				string diff = DifficultyLabel(CP.TextUtility.StringToEnum(p.Difficulty, MusicDifficulty.none));
				DrawPlayLine(ref col, p, title + " · " + diff);
			}
		}

		private void DrawStatsEntry(ref G.Column col, SLStats.Entry e)
		{
			string diff = DifficultyLabel(CP.TextUtility.StringToEnum(e.Difficulty, MusicDifficulty.none));
			Heading(col.Take(24f, 10f), StatsTitle(e), diff + (e.ChartId != null ? " · 自制谱面" : string.Empty), e.ChartId == null ? ReSekaiFont.Game : ReSekaiFont.Ui);
			G.Line(col.Take(20f, 10f), $"第一次 {DateTimeOffset.FromUnixTimeMilliseconds(e.Plays[0].At).LocalDateTime:yyyy-MM-dd HH:mm} · 最近 {Ago(e.LastAt)}"
				+ (e.AllPerfect ? " · 打出过 ALL PERFECT" : e.FullCombo ? " · 打出过 FULL COMBO" : string.Empty), 12, G.TextDim);
			Rect go = col.Take(40f, 16f);
			bool canPlay = e.ChartId != null ? SLCharts.Find(e.ChartId) != null : Master.GetMasterMusicAll(e.MusicId) != null;
			bool was = GUI.enabled;
			GUI.enabled = was && canPlay;
			if (G.Button(new Rect(go.x, go.y, Mathf.Min(200f, go.width), go.height), e.ChartId != null ? "到我的谱面" : "到这首歌", ReSekaiIcon.ChevronRight, G.Look.Outline))
			{
				if (e.ChartId != null)
				{
					tab = Tab.Charts;
					chartId = e.ChartId;
				}
				else
				{
					tab = Tab.Songs;
					musicId = e.MusicId;
					difficulty = CP.TextUtility.StringToEnum(e.Difficulty, difficulty);
				}
			}
			GUI.enabled = was;
			StatsData d = Data(e);
			SLStats.Play bestAp = e.Plays.OrderBy(p => p.ApLoss).ThenByDescending(p => p.Score).First();
			Tiles(ref col,
				("演奏", e.Plays.Count + " 次", null),
				("最高分", e.Best.ToString("N0"), null),
				("离 AP 最近", bestAp.ApLoss == 0 ? "AP" : "−" + bestAp.ApLoss, bestAp.ApLoss == 0 ? "打出过 ALL PERFECT" : $"那一局离 FC {bestAp.FcLoss}"),
				("平均 PERFECT 率", e.Plays.Average(p => p.PerfectRate).ToString("P1"), null));
			DrawTimingSection(ref col, d, d.One != null ? $"{When(d.One)} 这一局" : $"最近 {d.Pooled.Count} 次演奏叠在一起", e);

			List<SLStats.Play> recent = e.Plays.Skip(Math.Max(0, e.Plays.Count - StatsTrendPlays)).ToList();
			DrawRateSection(ref col, recent, e.Key);
			Heading(col.Take(24f, 10f), "每一次", "点一局看它的偏差");
			foreach (SLStats.Play p in e.Plays.AsEnumerable().Reverse())
			{
				DrawPlayLine(ref col, p, null);
			}
		}

		/// <summary>The offset tiles and charts; with an entry also where in the song the offsets fall.</summary>
		private void DrawTimingSection(ref G.Column col, StatsData d, string scope, SLStats.Entry entry)
		{
			SLTiming.Summary s = d.Sum;
			statsTimingY = col.Y;
			// 32 high: a segmented choice's cells are 8 lower than it, and its text (12, drawn at 14) is cut below about 24.
			const float toolHeight = 32f;
			Rect top = col.Take(toolHeight, 10f);
			int timedPlays = d.Plays.Count(p => p.Timed > 0);
			if (timedPlays > 1)
			{
				// One play (the newest, or the one picked in the list below) or the last plays together.
				float sw = Mathf.Min(260f, top.width * 0.58f);
				string[] scopes = { "这一局", $"最近 {Mathf.Min(timedPlays, StatsPooledPlays)} 局叠加" };
				int picked = G.Segmented(new Rect(top.xMax - sw, top.y, sw, toolHeight), scopes, statsPooled ? 1 : 0, 12);
				if (picked >= 0) statsPooled = picked == 1;
				top.width -= sw + 10f;
			}
			Heading(new Rect(top.x, top.y + (toolHeight - 24f) / 2f, top.width, 24f), "判定偏差", "正 = FAST，负 = LATE");
			if (s.N == 0)
			{
				G.Line(col.Take(22f, 16f), "还没有可算偏差的按键：要有按下的音符（这个版本之前的演奏和自动演奏没有记录）", 13, G.TextDim);
				return;
			}
			Tiles(ref col,
				("平均偏差", SLTiming.Lean(s.Mean), $"95% 置信区间 ±{s.Ci95:0.0} ms"),
				("按早的音符", s.FastN > 0 ? $"平均早 {s.FastMean:0.0} ms" : "没有", $"{s.FastN:N0} 个（{(float)s.FastN / s.N:P0}）"),
				("按晚的音符", s.LateN > 0 ? $"平均晚 {-s.LateMean:0.0} ms" : "没有", $"{s.LateN:N0} 个（{(float)s.LateN / s.N:P0}）"),
				("P95 区间", s.HasP95 ? $"{s.Lo:+0;-0;0}～{s.Hi:+0;-0;0} ms" : "音符太少", $"σ {s.Sd:0.0} ms，越小越稳"));
			G.Line(col.Take(18f, 8f), scope + $" · ±{SLTiming.JustHalfMs:0.#} ms 内算正好", 12, G.TextDim);

			float range = OffsetRange(s);
			// On a song's page the spread follows the time window of the chart below it: zoom in there to see one passage.
			List<int> offsets = d.Offsets;
			SLTiming.Summary sum = s;
			string histKey = d.Key;
			string caption = null;
			bool windowed = false;
			if (entry != null)
			{
				SongView(d);
				windowed = songView1 - songView0 < d.End - 0.05f;
				if (windowed)
				{
					offsets = WindowOffsets(d, songView0, songView1, out histKey);
					sum = SLTiming.Summarize(offsets);
					caption = $"{Clock(songView0, songView1 - songView0)}–{Clock(songView1, songView1 - songView0)} 的 {offsets.Count} 个音符" + (sum.N > 0 ? " · " + SLTiming.Lean(sum.Mean) : string.Empty) + (sum.HasP95 ? " · P95 " + SLTiming.Span(sum.Lo, sum.Hi) : string.Empty);
				}
			}
			bool curves = entry != null && OffsetCurves;
			bool tools = entry != null || windowed;
			Rect head = col.Take(tools ? toolHeight : 24f, 6f);
			if (entry != null)
			{
				float sw = Mathf.Min(120f, head.width * 0.35f);
				int style = G.Segmented(new Rect(head.xMax - sw, head.y, sw, head.height), OffsetStyles, curves ? 1 : 0, 12);
				if (style >= 0) OffsetCurves = style == 1;
				head.width -= sw + 8f;
			}
			if (windowed)
			{
				float bw = G.ButtonWidth("看全曲", ReSekaiIcon.Fit, 12, head.height);
				if (G.Button(new Rect(head.xMax - bw, head.y, bw, head.height), "看全曲", ReSekaiIcon.Fit, G.Look.Panel, false, null, null, 12)) SetSongView(d, d.End, 0f, 0f);
				head.width -= bw + 8f;
			}
			Heading(new Rect(head.x, head.y + (head.height - 24f) / 2f, head.width, 24f), "偏差分布", caption);
			int misses = windowed ? WindowMisses(d, songView0, songView1) : d.Misses;
			if (curves)
			{
				var marks = new List<Swatch> { Swatch.Dot(JudgeMark(0), "PERFECT"), Swatch.Dot(JudgeMark(1), "GREAT"), Swatch.Dot(JudgeMark(2), "GOOD"),
					Swatch.Dot(JudgeMark(3), "BAD"), Swatch.Box(G.CutColor, "MISS"), Swatch.Rule(G.TextColor, "平均"), Swatch.Box(BandColor(true, 2.6f), "P95 区间") };
				EventSwatches(marks, d);
				Legend(ref col, marks.ToArray());
				DrawOffsetCurves(col.Take(240f, 8f), d, range, histKey, offsets, sum, misses, windowed);
				DrawScrubber(col.Take(32f, 18f), d);
			}
			else
			{
				Legend(ref col, Swatch.Box(FastMark, "按早"), Swatch.Box(LateMark, "按晚"), Swatch.Box(JustMark, "正好"),
					Swatch.Rule(G.TextColor, "平均"), Swatch.Dash(G.TextColor, "P95 区间"));
				DrawHistogram(col.Take(150f, 18f), histKey, offsets, sum, range, misses);
			}

			if (entry != null && !curves)
			{
				Heading(col.Take(24f, 6f), "偏差在歌曲中的分布", Application.isMobilePlatform ? "双指缩放" : "Ctrl + 滚轮缩放");
				var swatches = new List<Swatch> { Swatch.Dot(FastMark, "按早"), Swatch.Dot(LateMark, "按晚"), Swatch.Rule(G.TextColor, "平均"),
					Swatch.Box(BandColor(false, 2.6f), "P95 区间"), Swatch.Box(G.CutColor, "MISS") };
				EventSwatches(swatches, d);
				Legend(ref col, swatches.ToArray());
				DrawSongTime(ChartCard(col.Take(190f, 8f)), d, range, false);
				DrawScrubber(col.Take(32f, 18f), d);
			}

			if (d.Trend.Count > 1)
			{
				Heading(col.Take(24f, 6f), "每次演奏的平均偏差", "左旧右新");
				Legend(ref col, Swatch.Dot(FastMark, "平均偏早"), Swatch.Dot(LateMark, "平均偏晚"), Swatch.Rule(G.TextDim, "95% 置信区间"));
				DrawTrend(col.Take(130f, 18f), d);
			}
		}

		private static void EventSwatches(List<Swatch> swatches, StatsData d)
		{
			if (d.Events.Any(x => x.kind == SLTiming.Pause)) swatches.Add(Swatch.Dash(G.TextDim, "暂停"));
			if (d.Events.Any(x => x.kind != SLTiming.Pause)) swatches.Add(Swatch.Rule(InterruptMark, "切出 / 打断"));
		}

		/// <summary>Half the width of the offset axis: the notes within about 3σ, the PERFECT window, 30–150 ms.</summary>
		private static float OffsetRange(SLTiming.Summary s)
		{
			float want = Mathf.Max(Mathf.Abs(s.Mean) + 3f * s.Sd, PerfectWindowMs(out float before, out float after) ? Mathf.Max(before, after) + 8f : 40f);
			return Mathf.Clamp(Mathf.Ceil(want / 10f) * 10f, 30f, 150f);
		}

		/// <summary>The PERFECT window of a tap note (ms before and after), once a live has loaded the judge frames.</summary>
		private static bool PerfectWindowMs(out float before, out float after)
		{
			float[] w = TapWindowsMs();
			before = w?[0] ?? 0f;
			after = w?[1] ?? 0f;
			return w != null;
		}

		private static float[] tapWindows;

		/// <summary>
		/// A plain tap's judgment windows in ms from the master data (as LiveConfig loads them): PERFECT, GREAT, GOOD, BAD, each
		/// as (before the note, after it). Other kinds of note (flicks, criticals, hold ends) have windows of their own.
		/// </summary>
		private static float[] TapWindowsMs()
		{
			if (tapWindows != null) return tapWindows;
			try
			{
				MasterIngameJudgeFrame frame = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterIngameJudgeFrame(JudgeFrameType.Normal);
				if (frame == null) return null;
				var t = new Sekai.Live.JudgeTimeData(frame);
				tapWindows = new[]
				{
					t.PerfectBeforeJudgeTime, t.PerfectAfterJudgeTime, t.GreatBeforeJudgeTime, t.GreatAfterJudgeTime,
					t.GoodBeforeJudgeTime, t.GoodAfterJudgeTime, t.BadBeforeJudgeTime, t.BadAfterJudgeTime
				}.Select(x => x * 1000f).ToArray();
				return tapWindows[0] > 0f ? tapWindows : tapWindows = null;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return null;
			}
		}

		private static readonly string[] WindowNames = { "PERFECT", "GREAT", "GOOD", "BAD" };

		/// <summary>
		/// The judgment windows across an offset axis: PERFECT as the lighter field, the others by a hairline at their ends.
		/// <paramref name="at"/> maps ms to the plot's coordinate; <paramref name="horizontal"/> for a vertical axis.
		/// </summary>
		private static void DrawWindows(SLPlot plot, Func<float, float> at, float lo, float hi, float extent, bool horizontal)
		{
			float[] w = TapWindowsMs();
			if (w == null) return;
			void Part(float a, float b, Color c)
			{
				if (horizontal) plot.Box(0f, a, extent, b, c);
				else plot.Box(a, 0f, b, extent, c);
			}
			Part(at(Mathf.Max(lo, -w[1])), at(Mathf.Min(hi, w[0])), WindowField);
			float thin = 0.5f / plot.Scale;
			for (int k = 1; k < 4; k++)
			{
				foreach (float edge in new[] { w[k * 2], -w[k * 2 + 1] })
				{
					if (edge > lo && edge < hi) Part(at(edge) - thin, at(edge) + thin, G.Hairline);
				}
			}
		}

		/// <summary>The window names over a horizontal offset axis, each centred in its band where it fits.</summary>
		private static void WindowLabels(Rect plot, Func<float, float> at, float lo, float hi)
		{
			float[] w = TapWindowsMs();
			if (w == null || Event.current.type != EventType.Repaint) return;
			for (int k = 0; k < 4; k++)
			{
				var spans = k == 0 ? new[] { (-w[1], w[0]) } : new[] { (w[(k - 1) * 2], w[k * 2]), (-w[k * 2 + 1], -w[(k - 1) * 2 + 1]) };
				foreach ((float a, float b) in spans)
				{
					float x0 = plot.x + at(Mathf.Clamp(a, lo, hi)), x1 = plot.x + at(Mathf.Clamp(b, lo, hi));
					if (x1 - x0 < G.Measure(WindowNames[k], 10) + 6f) continue;
					G.Text(new Rect(x0, plot.y + 2f, x1 - x0, 14f), WindowNames[k], 10, G.TextFaint, false, TextAnchor.MiddleCenter);
				}
			}
		}

		private static Color OffsetColor(float ms, float alpha = 1f)
		{
			Color c = ms > SLTiming.JustHalfMs ? FastMark : ms < -SLTiming.JustHalfMs ? LateMark : JustMark;
			c.a = alpha;
			return c;
		}

		/// <summary>The card a chart sits on; returns the plot area inside its axis labels.</summary>
		private static Rect ChartCard(Rect r)
		{
			G.Card(r);
			return new Rect(r.x + 52f, r.y + 12f, r.width - 66f, r.height - 34f);
		}

		private static void AxisLabel(Rect plot, float y, string text)
		{
			G.Text(new Rect(plot.x - 50f, y - 9f, 44f, 18f), text, 12, G.TextDim, false, TextAnchor.MiddleRight, false, ReSekaiFont.Mono);
		}

		private static void XLabel(Rect plot, float x, string text, TextAnchor anchor)
		{
			float w = 120f;
			float left = anchor == TextAnchor.UpperLeft ? x : anchor == TextAnchor.UpperRight ? x - w : x - w / 2f;
			G.Text(new Rect(left, plot.yMax + 3f, w, 16f), text, 12, G.TextDim, false, anchor, false, ReSekaiFont.Mono);
		}

		// ---- reading a chart: a tap (or a click) pins a readout where it lands; a mouse also shows one where it hovers.

		/// <summary>The chart whose readout is pinned (hist, song, trend, rate), and where across its plot (0–1).</summary>
		private string inspectChart;
		private float inspectAt;

		private float pressX;
		private float dragLastX;
		private bool dragMoved;

		/// <summary>
		/// Tap / click handling of a chart's plot: a press that does not move pins (or unpins) a readout there; one that moves
		/// sideways calls <paramref name="drag"/> with the step in plot widths. Returns where to read the chart (0–1) or null.
		/// </summary>
		private float? ChartPointer(Rect plot, string chart, int hint, Action<float> drag = null, bool vertical = false)
		{
			int id = GUIUtility.GetControlID(hint, FocusType.Passive);
			Event e = Event.current;
			switch (e.GetTypeForControl(id))
			{
			case EventType.MouseDown:
				if (e.button == 0 && plot.Contains(e.mousePosition))
				{
					GUIUtility.hotControl = id;
					pressX = dragLastX = e.mousePosition.x;
					dragMoved = false;
					e.Use();
				}
				break;
			case EventType.MouseDrag:
				if (GUIUtility.hotControl == id)
				{
					if (Mathf.Abs(e.mousePosition.x - pressX) > 6f) dragMoved = true;
					if (dragMoved && drag != null) drag((e.mousePosition.x - dragLastX) / Mathf.Max(1f, plot.width));
					dragLastX = e.mousePosition.x;
					e.Use();
				}
				break;
			case EventType.MouseUp:
				if (GUIUtility.hotControl == id)
				{
					GUIUtility.hotControl = 0;
					if (!dragMoved)
					{
						float f = vertical ? Mathf.Clamp01((e.mousePosition.y - plot.y) / plot.height) : Mathf.Clamp01((e.mousePosition.x - plot.x) / plot.width);
						bool same = inspectChart == chart && Mathf.Abs(f - inspectAt) * (vertical ? plot.height : plot.width) < 12f;
						inspectChart = same ? null : chart;
						inspectAt = f;
					}
					e.Use();
				}
				break;
			}
			if (G.Hover(plot)) return vertical ? Mathf.Clamp01((e.mousePosition.y - plot.y) / plot.height) : Mathf.Clamp01((e.mousePosition.x - plot.x) / plot.width);
			return inspectChart == chart ? inspectAt : (float?)null;
		}

		/// <summary>A guide line at the point and the readout above the plot, kept inside it.</summary>
		private static void DrawReadout(Rect plot, float f, string text)
		{
			if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(text)) return;
			float x = plot.x + f * plot.width;
			G.Fill(new Rect(x - 0.5f, plot.y, 1f, plot.height), Wash(0.3f));
			float w = Mathf.Min(G.Measure(text, 12) + 18f, plot.width);
			float left = Mathf.Clamp(x - w / 2f, plot.x, plot.xMax - w);
			ReadoutBox(new Rect(left, plot.y + 2f, w, 22f), text);
		}

		/// <summary>A chart's readout: a slate tip like the kit's tooltips, white text.</summary>
		private static void ReadoutBox(Rect box, string text)
		{
			G.Round(box, 6f, G.SlateDeep);
			using (G.Slate()) G.Line(new Rect(box.x + 9f, box.y, box.width - 18f, box.height), text, 12, G.TextColor);
		}

		private string windowKey;
		private List<int> windowOffsets;

		/// <summary>The pooled offsets of the notes between two song times (s), kept until the window or the data changes.</summary>
		private List<int> WindowOffsets(StatsData d, float from, float to, out string key)
		{
			key = $"{d.Key}|{from:0.00}|{to:0.00}";
			if (windowKey == key) return windowOffsets;
			var list = new List<int>();
			int a = Mathf.FloorToInt(from * 1000f), b = Mathf.CeilToInt(to * 1000f);
			foreach (SLTiming.Data t in d.Notes)
			{
				for (int i = 0; i < t.Count; i++)
				{
					if (t.T[i] >= a && t.T[i] <= b && t.O[i] != SLTiming.None) list.Add(t.O[i]);
				}
			}
			windowKey = key;
			windowOffsets = list;
			return list;
		}

		/// <summary>Misses among the pooled notes between two song times (s).</summary>
		private static int WindowMisses(StatsData d, float from, float to)
		{
			int a = Mathf.FloorToInt(from * 1000f), b = Mathf.CeilToInt(to * 1000f), n = 0;
			foreach (SLTiming.Data t in d.Notes)
			{
				for (int i = 0; i < t.Count; i++)
				{
					if (t.R[i] == 0 && t.T[i] >= a && t.T[i] <= b) n++;
				}
			}
			return n;
		}

		/// <summary>The room over the bars for the windows' names.</summary>
		private const float HistTop = 18f;

		private void DrawHistogram(Rect r, string key, List<int> offsets, SLTiming.Summary sum, float range, int misses)
		{
			Rect card = ChartCard(r);
			// Misses have no offset: they get a column of their own at the right.
			Rect plot = misses > 0 ? new Rect(card.x, card.y, card.width - 44f, card.height) : card;
			Rect missBox = new Rect(card.xMax - 30f, card.y, 22f, card.height);
			float binMs = Mathf.Max(1f, Mathf.Ceil(range * 2f / 90f));
			int bins = Mathf.CeilToInt(range * 2f / binMs);
			var counts = new int[bins];
			foreach (int o in offsets)
			{
				int b = Mathf.FloorToInt((o + range) / binMs);
				if (b >= 0 && b < bins) counts[b]++;
			}
			int max = Mathf.Max(1, Mathf.Max(counts.Max(), misses));
			float? at = ChartPointer(plot, "hist", 0x5E01);
			if (histPlot.Begin(plot, $"{key}|{range}|{misses}|{TapWindowsMs() != null}"))
			{
				float W = plot.width, H = plot.height;
				Func<float, float> X = ms => (ms + range) / (range * 2f) * W;
				SLTiming.Summary s = sum;
				DrawWindows(histPlot, X, -range, range, H, false);
				float bw = W / bins;
				for (int i = 0; i < bins; i++)
				{
					if (counts[i] == 0) continue;
					float x0 = i * bw, h = Mathf.Max(1f, (H - HistTop) * counts[i] / max), ms = -range + (i + 0.5f) * binMs;
					histPlot.Box(x0 + (bw > 4f ? 0.5f : 0f), H - h, x0 + bw - (bw > 4f ? 0.5f : 0f), H, OffsetColor(ms, s.HasP95 && (ms < s.Lo || ms > s.Hi) ? Outside : 1f));
				}
				histPlot.Box(0f, H - 0.5f, W, H, Wash(0.25f));
				if (s.HasP95)
				{
					foreach (float ms in new[] { s.Lo, s.Hi }) histPlot.Dashed(X(ms), HistTop - 2f, X(ms), H, G.Alpha(G.TextColor, 0.6f), 3f, 3f);
				}
				if (s.N > 0) histPlot.Box(X(s.Mean) - 1f, HistTop - 2f, X(s.Mean) + 1f, H, G.TextColor);
				histPlot.Apply();
			}
			histPlot.Draw(plot);
			WindowLabels(plot, ms => (ms + range) / (range * 2f) * plot.width, -range, range);
			if (Event.current.type != EventType.Repaint) return;
			if (sum.HasP95)
			{
				// The ends' values on the outer sides of their rules, where the spread has thinned out.
				float a = plot.x + (Mathf.Max(sum.Lo, -range) + range) / (range * 2f) * plot.width, b = plot.x + (Mathf.Min(sum.Hi, range) + range) / (range * 2f) * plot.width;
				string lo = SLTiming.Side(sum.Lo), hi = SLTiming.Side(sum.Hi);
				G.Text(new Rect(Mathf.Max(plot.x, a - 4f - G.Measure(lo, 11)), plot.y + HistTop, 60f, 16f), lo, 11, G.TextColor);
				G.Text(new Rect(Mathf.Min(plot.xMax - G.Measure(hi, 11), b + 4f), plot.y + HistTop, 60f, 16f), hi, 11, G.TextColor);
			}
			if (misses > 0)
			{
				float h = Mathf.Max(2f, (missBox.height - HistTop) * misses / max);
				G.Fill(new Rect(missBox.x, missBox.yMax - h, missBox.width, h), G.CutColor);
				G.Text(new Rect(missBox.x - 12f, missBox.yMax + 2f, missBox.width + 24f, 14f), "MISS", 10, G.TextFaint, false, TextAnchor.UpperCenter, false, ReSekaiFont.Mono);
				G.Text(new Rect(missBox.x - 12f, missBox.yMax - h - 16f, missBox.width + 24f, 14f), misses.ToString(), 11, G.TextColor, false, TextAnchor.LowerCenter, false, ReSekaiFont.Mono);
			}
			AxisLabel(plot, plot.y + HistTop, max + " 个");
			AxisLabel(plot, plot.yMax - 4f, "0");
			XLabel(plot, plot.x, $"晚 {range:0} ms", TextAnchor.UpperLeft);
			XLabel(plot, plot.center.x, "0", TextAnchor.UpperCenter);
			XLabel(plot, plot.xMax, $"早 {range:0} ms", TextAnchor.UpperRight);
			if (at.HasValue)
			{
				int i = Mathf.Clamp(Mathf.FloorToInt(at.Value * bins), 0, bins - 1);
				float lo = -range + i * binMs, hi = lo + binMs;
				string side = hi <= 0f ? "晚" : lo >= 0f ? "早" : "约";
				string span = $"{Mathf.Min(Mathf.Abs(lo), Mathf.Abs(hi)):0}–{Mathf.Max(Mathf.Abs(lo), Mathf.Abs(hi)):0} ms";
				DrawReadout(plot, (i + 0.5f) / bins, $"{side} {span}：{counts[i]} 个（{(float)counts[i] / Mathf.Max(1, offsets.Count):P1}）");
			}
		}

		// ---- the song-time chart: zoomed and panned on the time axis, with a scrubber under it.

		/// <summary>The time shown (s) and the data it belongs to (the view starts over with new data).</summary>
		private float songView0, songView1;
		private string songViewKey;

		private bool pinching;
		private float pinchDist, pinchSpan, pinchTime;

		private const float MinSongSpan = 3f;

		private void SongView(StatsData d)
		{
			if (songViewKey == d.Key) return;
			songViewKey = d.Key;
			songView0 = 0f;
			songView1 = d.End;
		}

		/// <summary>Sets the shown span (s) around a time at a place across the plot, kept inside the song.</summary>
		private void SetSongView(StatsData d, float span, float time, float frac)
		{
			span = Mathf.Clamp(span, Mathf.Min(MinSongSpan, d.End), d.End);
			float start = Mathf.Clamp(time - frac * span, 0f, d.End - span);
			songView0 = start;
			songView1 = start + span;
		}

		/// <summary>
		/// Zoom on the plot, the time under the cursor or between the fingers staying put: two fingers, or Ctrl + wheel (a
		/// touchpad's pinch arrives as that). A plain wheel still scrolls the page; a sideways wheel (or Shift) pans.
		/// </summary>
		private void SongZoomInput(Rect plot, StatsData d)
		{
			Event e = Event.current;
			float span = songView1 - songView0;
			if (e.type == EventType.ScrollWheel && plot.Contains(e.mousePosition))
			{
				float frac = Mathf.Clamp01((e.mousePosition.x - plot.x) / plot.width);
				if (e.control || e.command)
				{
					SetSongView(d, span * Mathf.Pow(1.15f, e.delta.y), songView0 + frac * span, frac);
					e.Use();
				}
				else if (e.shift || Mathf.Abs(e.delta.x) > Mathf.Abs(e.delta.y))
				{
					float step = (Mathf.Abs(e.delta.x) > Mathf.Abs(e.delta.y) ? e.delta.x : e.delta.y) * 0.05f * span;
					SetSongView(d, span, songView0 + step, 0f);
					e.Use();
				}
				return;
			}
			if (e.type != EventType.Repaint) return;
			if (Input.touchCount != 2)
			{
				pinching = false;
				return;
			}
			Vector2 a = G.ScreenToGui(Input.GetTouch(0).position) - statsDetailOrigin;
			Vector2 b = G.ScreenToGui(Input.GetTouch(1).position) - statsDetailOrigin;
			float dist = Mathf.Max(1f, Mathf.Abs(a.x - b.x));
			float mid = Mathf.Clamp01(((a.x + b.x) / 2f - plot.x) / plot.width);
			if (!pinching)
			{
				if (!plot.Contains(a) || !plot.Contains(b)) return;
				pinching = true;
				pinchDist = dist;
				pinchSpan = span;
				pinchTime = songView0 + mid * span;
				GUIUtility.hotControl = 0;
				return;
			}
			SetSongView(d, pinchSpan * pinchDist / dist, pinchTime, mid);
		}

		/// <summary>The time chart in <paramref name="plot"/>; <paramref name="judged"/> for the 曲线 style (see <see cref="PaintSong"/>).</summary>
		private void DrawSongTime(Rect plot, StatsData d, float range, bool judged)
		{
			SongView(d);
			SongZoomInput(plot, d);
			float v0 = songView0, v1 = songView1, span = Mathf.Max(0.001f, v1 - v0);
			float? at = ChartPointer(plot, "song", 0x5E02, step =>
			{
				float s = songView1 - songView0;
				SetSongView(d, s, songView0 - step * s, 0f);
			});
			if (songPlot.Begin(plot, $"{d.Key}|{range}|{v0:0.000}|{v1:0.000}|{judged}"))
			{
				PaintSong(songPlot, d, v0, v1, plot.width, plot.height, range, judged, span < 20f ? 2.4f : 1.6f, 2f / Mathf.Max(0.5f, songPlot.Scale));
				songPlot.Apply();
			}
			songPlot.Draw(plot);
			if (Event.current.type != EventType.Repaint) return;
			foreach ((float t, int kind) in d.Events)
			{
				if (t < v0 || t > v1) continue;
				float x = plot.x + (t - v0) / span * plot.width;
				string name = EventName(kind);
				float tw = G.Measure(name, 10) + 6f;
				G.Text(new Rect(Mathf.Clamp(x + 3f, plot.x, plot.xMax - tw), plot.yMax - 22f, tw, 14f), name, 10, kind == SLTiming.Pause ? G.TextDim : Legible(InterruptColor, 4.5f));
			}
			if (!judged) OffsetAxis(plot, range);
			XLabel(plot, plot.x, Clock(v0, span), TextAnchor.UpperLeft);
			XLabel(plot, plot.center.x, Clock(v0 + span / 2f, span), TextAnchor.UpperCenter);
			XLabel(plot, plot.xMax, Clock(v1, span), TextAnchor.UpperRight);
			if (at.HasValue)
			{
				float sec = v0 + at.Value * span;
				var v = SmoothAt(d, sec);
				DrawReadout(plot, at.Value, v.weight < 2f
					? $"{Clock(sec, span)} · 附近没有按下的音符"
					: judged
						? $"{Clock(sec, span)} · 平均 {SLTiming.Lean(v.mean)} · P95 {SLTiming.Span(v.lo, v.hi)}"
						: $"{Clock(sec, span)} · 平均 {SLTiming.Lean(v.mean)} · P95 {SLTiming.Span(v.lo, v.hi)} · 约 {v.weight:0} 个音符");
			}
		}

		/// <summary>早 / 0 / 晚 down the left of a plot whose offsets run as <see cref="OffsetY"/>.</summary>
		private static void OffsetAxis(Rect plot, float range)
		{
			float h8 = plot.height - 8f;
			AxisLabel(plot, plot.y, $"早 {range:0}");
			AxisLabel(plot, plot.y + h8 / 2f, "0");
			AxisLabel(plot, plot.y + h8, $"晚 {range:0}");
		}

		/// <summary>Where an offset sits on a plot H high (early at the top; the bottom 8 units are for the misses).</summary>
		private static float OffsetY(float ms, float range, float H) => (1f - (Mathf.Clamp(ms, -range, range) + range) / (range * 2f)) * (H - 8f);

		/// <summary>
		/// The time chart's marks between two song times: the judgment windows, the interruptions, the smoothed band and mean,
		/// a dot per pressed note and a tick at the bottom per miss. <paramref name="judged"/>: the dots in their judgment's
		/// colour (the PERFECTs faint, the others over them); else FAST / LATE dots.
		/// </summary>
		private static void PaintSong(SLPlot p, StatsData d, float v0, float v1, float W, float H, float range, bool judged, float dot, float line)
		{
			float span = Mathf.Max(0.001f, v1 - v0);
			Func<float, float> X = sec => (sec - v0) / span * W;
			Func<float, float> Y = ms => OffsetY(ms, range, H);
			DrawWindows(p, Y, -range, range, W, true);
			// Interruptions: the player's pauses faint, leaving the app (or losing the focus) in amber.
			foreach ((float t, int kind) in d.Events)
			{
				if (t < v0 || t > v1) continue;
				float x = X(t);
				if (kind == SLTiming.Pause) p.Dashed(x, 0f, x, H, Wash(0.45f));
				else p.Box(x - 1f, 0f, x + 1f, H, InterruptMark);
			}
			// The band and the mean, one sample per column of pixels.
			int cols = Mathf.Max(2, p.Pixels);
			var means = new float[cols];
			var weights = new float[cols];
			Color band = BandColor(judged);
			for (int c = 0; c < cols; c++)
			{
				var v = SmoothAt(d, v0 + (c + 0.5f) / cols * span);
				means[c] = v.mean;
				weights[c] = v.weight;
				if (v.weight < 3f) continue;
				p.Column(c, Y(v.hi), Y(v.lo), band);
			}
			p.Box(0f, Y(0f) - 0.5f, W, Y(0f) + 0.5f, Wash(0.25f));
			Color perfect = G.Alpha(JudgeMark(0), 0.55f);
			// A ring under the other judgments' dots, of the ground they lie on.
			Color halo = G.Alpha(G.PanelColor, 0.9f);
			for (int pass = judged ? 0 : 1; pass < 2; pass++)
			{
				foreach (SLTiming.Data t in d.Notes)
				{
					for (int i = 0; i < t.Count; i++)
					{
						float sec = t.T[i] / 1000f;
						if (sec < v0 - 1f || sec > v1 + 1f) continue;
						// The earliest are kept whole under the top edge.
						float x = X(sec), y = Mathf.Max(Y(t.O[i]), dot * 1.4f + 1f);
						if (t.O[i] == SLTiming.None)
						{
							if (pass == 1 && t.R[i] == 0) p.Box(x - 0.75f, H - 6f, x + 0.75f, H, G.CutColor);
							continue;
						}
						if (!judged)
						{
							p.Dot(x, y, dot, OffsetColor(t.O[i], 0.55f));
						}
						else if (t.R[i] >= 4)
						{
							if (pass == 0) p.Dot(x, y, dot, perfect);
						}
						else if (pass == 1)
						{
							p.Dot(x, y, dot * 1.4f + 1f, halo);
							p.Dot(x, y, dot * 1.4f, JudgeMark(Mathf.Clamp(4 - t.R[i], 0, 4)));
						}
					}
				}
			}
			int last = -1;
			for (int c = 0; c < cols; c += 2)
			{
				if (weights[c] < 2f)
				{
					last = -1;
					continue;
				}
				if (last >= 0) p.Line((last + 0.5f) * W / cols, Y(means[last]), (c + 0.5f) * W / cols, Y(means[c]), G.TextColor, line);
				last = c;
			}
		}

		/// <summary>
		/// The 曲线 style: the time chart, and the spread stood upright at its right on the same offset axis (the notes in view,
		/// and the whole song as a grey line when zoomed in).
		/// </summary>
		private void DrawOffsetCurves(Rect r, StatsData d, float range, string key, List<int> offsets, SLTiming.Summary sum, int misses, bool windowed)
		{
			Rect plot = ChartCard(r);
			float dw = Mathf.Clamp(plot.width * 0.2f, 72f, 200f);
			Rect song = new Rect(plot.x, plot.y, plot.width - dw - 12f, plot.height);
			Rect dens = new Rect(plot.xMax - dw, plot.y, dw, plot.height);
			float? at = ChartPointer(dens, "dens", 0x5E06, null, true);
			if (densPlot.Begin(dens, $"{key}|{range}|{windowed}|{TapWindowsMs() != null}"))
			{
				DrawWindows(densPlot, v => OffsetY(v, range, dens.height), -range, range, dens.width, true);
				float y0 = OffsetY(0f, range, dens.height);
				densPlot.Box(0f, y0 - 0.5f, dens.width, y0 + 0.5f, Wash(0.25f));
				PaintSpread(densPlot, 0f, dens.width, dens.width - 6f, dens.height - 8f, range, offsets, windowed ? d.Offsets : null, sum, d.Sum, JudgeMark(0), DarkGround ? G.PanelColor : Color.white, G.TextColor, G.TextFaint, 1f);
				densPlot.Apply();
			}
			densPlot.Draw(dens);
			DrawSongTime(song, d, range, true);
			if (Event.current.type != EventType.Repaint) return;
			OffsetAxis(song, range);
			P95Labels(new Rect(dens.x, dens.y, dens.width - 2f, dens.height - 8f), range, sum, string.Empty, (box, end) => G.Text(box, end, 11, G.TextColor, false, TextAnchor.MiddleRight), 18f);
			if (misses > 0) G.Text(new Rect(dens.x, dens.yMax + 3f, dens.width, 16f), "MISS " + misses, 12, Legible(G.CutColor, 4.5f), false, TextAnchor.UpperRight);
			if (!at.HasValue || offsets.Count == 0) return;
			// The 2 ms under the pointer.
			float ms = range - at.Value * dens.height / (dens.height - 8f) * range * 2f;
			int lo = Mathf.FloorToInt(ms / 2f) * 2, hi = lo + 2, n = offsets.Count(o => o >= lo && o < hi);
			string side = hi <= 0 ? "晚" : lo >= 0 ? "早" : "约";
			string text = $"{side} {Mathf.Min(Mathf.Abs(lo), Mathf.Abs(hi))}–{Mathf.Max(Mathf.Abs(lo), Mathf.Abs(hi))} ms：{n} 个（{(float)n / offsets.Count:P1}）";
			float y = dens.y + OffsetY(Mathf.Clamp(lo + 1, -range, range), range, dens.height);
			G.Fill(new Rect(dens.x, y - 0.5f, dens.width, 1f), Wash(0.3f));
			float w = G.Measure(text, 12) + 18f;
			ReadoutBox(new Rect(dens.xMax - w, y > dens.center.y ? y - 28f : y + 6f, w, 22f), text);
		}

		/// <summary>
		/// How dense the offsets lie on a 1 ms grid from −range to range: each note a small bell, as wide as suits their number
		/// and spread (Silverman's rule), so that chance and the frame times of the presses leave no teeth.
		/// </summary>
		private static float[] Density(List<int> offsets, float range, float sd)
		{
			int R = Mathf.RoundToInt(range);
			var o = new float[R * 2 + 1];
			if (offsets.Count == 0) return o;
			float bell = Mathf.Max(2.5f, 0.95f * sd * Mathf.Pow(offsets.Count, -0.2f)), each = 1f / (offsets.Count * bell);
			int reach = Mathf.CeilToInt(bell * 3f);
			foreach (int x in offsets)
			{
				for (int v = Mathf.Max(-R, x - reach); v <= Mathf.Min(R, x + reach); v++) o[v + R] += each * Mathf.Exp(-0.5f * (v - x) * (v - x) / (bell * bell));
			}
			return o;
		}

		private static float DensityAt(float[] dens, float ms)
		{
			int R = dens.Length / 2;
			float f = Mathf.Clamp(ms + R, 0f, dens.Length - 1);
			int a = Mathf.FloorToInt(f), b = Mathf.Min(a + 1, dens.Length - 1);
			return Mathf.Lerp(dens[a], dens[b], f - a);
		}

		/// <summary>
		/// The spread stood upright (early at the top, range to −range over <paramref name="H"/>), growing right from
		/// <paramref name="left"/> by at most <paramref name="reach"/>: full in colour inside the P95 区间 and pale outside it,
		/// dashed rules at its ends as far as <paramref name="right"/>, the mean cut out of it. With <paramref name="all"/> the
		/// whole song's spread as a grey line over it. Also the share card's.
		/// </summary>
		private static void PaintSpread(SLPlot p, float left, float right, float reach, float H, float range, List<int> shown, List<int> all, SLTiming.Summary s, SLTiming.Summary whole, Color color, Color ground, Color ink, Color line, float thick)
		{
			if (s.N == 0) return;
			float Y(float ms) => (1f - (Mathf.Clamp(ms, -range, range) + range) / (range * 2f)) * H;
			float[] a = Density(shown, range, s.Sd), b = all != null ? Density(all, range, whole.Sd) : null;
			float peak = Mathf.Max(1e-6f, Mathf.Max(a.Max(), b?.Max() ?? 0f)), px = -1f, py = 0f;
			Color full = G.Alpha(color, 0.88f), pale = G.Alpha(color, 0.88f * Outside);
			for (int k = 0; k < p.Rows; k++)
			{
				float y = (k + 0.5f) / p.Scale, ms = range - y / H * range * 2f;
				if (y > H) break;
				p.Row(k, left, left + DensityAt(a, ms) / peak * reach, !s.HasP95 || ms >= s.Lo && ms <= s.Hi ? full : pale);
			}
			float mean = DensityAt(a, s.Mean) / peak * reach;
			p.Box(left, Y(s.Mean) - 0.8f * thick, left + mean, Y(s.Mean) + 0.8f * thick, ground);
			if (b != null)
			{
				for (float y = 0.5f; y < H; y += 1f)
				{
					float x = left + DensityAt(b, range - y / H * range * 2f) / peak * reach;
					if (px >= 0f) p.Line(px, py, x, y, line, 1.5f);
					px = x;
					py = y;
				}
			}
			if (!s.HasP95) return;
			foreach (float ms in new[] { s.Lo, s.Hi }) p.Dashed(left, Y(ms), right, Y(ms), G.Alpha(ink, 0.55f), 3f * thick, 3f * thick, thick);
		}

		/// <summary>The ends of the P95 区间 named at the right of a spread, each on the outer side of its rule (inside at the axis's end).</summary>
		private static void P95Labels(Rect r, float range, SLTiming.Summary s, string name, Action<Rect, string> draw, float height)
		{
			if (!s.HasP95) return;
			float Y(float ms) => r.y + (1f - (Mathf.Clamp(ms, -range, range) + range) / (range * 2f)) * r.height;
			float hi = Y(s.Hi) - height, lo = Y(s.Lo);
			draw(new Rect(r.x, hi < r.y ? Y(s.Hi) : hi, r.width, height), name + SLTiming.Side(s.Hi));
			draw(new Rect(r.x, lo + height > r.yMax ? lo - height : lo, r.width, height), name + SLTiming.Side(s.Lo));
		}

		/// <summary>Like a player's progress bar: the whole song, the shown part as a window to drag; zoom out, in and 全曲.</summary>
		private void DrawScrubber(Rect r, StatsData d)
		{
			const float b = 34f, gap = 6f;
			Rect track = new Rect(r.x, r.y + 3f, r.width - 3f * b - 3f * gap, r.height - 6f);
			float span = songView1 - songView0, center = songView0 + span / 2f;
			if (G.Button(new Rect(track.xMax + gap, r.y, b, r.height), null, ReSekaiIcon.ZoomOut, G.Look.Panel, false, "缩小（看更长一段）")) SetSongView(d, span * 2f, center, 0.5f);
			if (G.Button(new Rect(track.xMax + gap * 2f + b, r.y, b, r.height), null, ReSekaiIcon.ZoomIn, G.Look.Panel, false, "放大（看更短一段）")) SetSongView(d, span / 2f, center, 0.5f);
			if (G.Button(new Rect(track.xMax + gap * 3f + b * 2f, r.y, b, r.height), null, ReSekaiIcon.Fit, G.Look.Panel, false, "全曲")) SetSongView(d, d.End, 0f, 0f);

			int id = GUIUtility.GetControlID(0x5E05, FocusType.Passive);
			Event e = Event.current;
			Func<float, float> Sec = x => Mathf.Clamp01((x - track.x) / track.width) * d.End;
			float wx = track.x + songView0 / d.End * track.width, ww = Mathf.Max(10f, span / d.End * track.width);
			Rect win = new Rect(Mathf.Min(wx, track.xMax - ww), track.y, ww, track.height);
			switch (e.GetTypeForControl(id))
			{
			case EventType.MouseDown:
				if (e.button == 0 && track.Contains(e.mousePosition))
				{
					GUIUtility.hotControl = id;
					// Grab the window where it was taken, or jump it to the press.
					scrubGrab = win.Contains(e.mousePosition) ? Sec(e.mousePosition.x) - songView0 : span / 2f;
					SetSongView(d, span, Sec(e.mousePosition.x) - scrubGrab, 0f);
					e.Use();
				}
				break;
			case EventType.MouseDrag:
				if (GUIUtility.hotControl == id)
				{
					SetSongView(d, span, Sec(e.mousePosition.x) - scrubGrab, 0f);
					e.Use();
				}
				break;
			case EventType.MouseUp:
				if (GUIUtility.hotControl == id)
				{
					GUIUtility.hotControl = 0;
					e.Use();
				}
				break;
			}
			if (e.type != EventType.Repaint) return;
			G.Round(track, 8f, G.TrackColor);
			// The smoothed mean along the whole song, faint, so the bar shows where the timing drifts.
			if (d.Mean != null)
			{
				float mid = track.center.y;
				for (float x = 0f; x < track.width; x += 2f)
				{
					var v = SmoothAt(d, (x + 1f) / track.width * d.End);
					if (v.weight < 2f) continue;
					float h = Mathf.Clamp(v.mean / 60f, -1f, 1f) * (track.height / 2f - 2f);
					G.Fill(new Rect(track.x + x, h > 0f ? mid - h : mid, 2f, Mathf.Max(1f, Mathf.Abs(h))), OffsetColor(v.mean, 0.85f));
				}
			}
			G.Round(win, 6f, G.Accent(0.1f));
			G.RoundOutline(win, 6f, 2f, G.AccentLight);
			string label = $"{Clock(songView0, span)} – {Clock(songView1, span)}";
			if (win.width > G.Measure(label, 11, false, ReSekaiFont.Mono) + 10f)
			{
				float lw = G.Measure(label, 11, false, ReSekaiFont.Mono) + 12f;
				G.Round(new Rect(win.center.x - lw / 2f, win.center.y - 8f, lw, 16f), 8f, G.Alpha(G.PanelColor, 0.88f));
				G.Text(win, label, 11, G.TextColor, false, TextAnchor.MiddleCenter, false, ReSekaiFont.Mono);
			}
		}

		private float scrubGrab;

		/// <summary>m:ss, or m:ss.s when zoomed in close.</summary>
		private static string Clock(float sec, float span = 999f)
		{
			sec = Mathf.Max(0f, sec);
			int m = (int)(sec / 60f);
			float rest = sec - m * 60f;
			return span < 30f ? $"{m}:{rest:00.0}" : $"{m}:{(int)rest:00}";
		}

		private void DrawTrend(Rect r, StatsData d)
		{
			Rect plot = ChartCard(r);
			List<SLStats.Play> plays = d.Trend;
			float reach = plays.Max(p => Mathf.Abs(p.Mean) + p.TimingSummary.Ci95);
			float range = Mathf.Clamp(Mathf.Ceil(reach * 1.2f / 5f) * 5f, 5f, 60f);
			float? at = ChartPointer(plot, "trend", 0x5E03);
			int slots = Mathf.Max(plays.Count, 10);
			if (trendPlot.Begin(plot, $"{d.Key}|{range}"))
			{
				float W = plot.width, H = plot.height;
				Func<float, float> Y = ms => (1f - (Mathf.Clamp(ms, -range, range) + range) / (range * 2f)) * H;
				float step = W / slots;
				trendPlot.Box(0f, Y(0f) - 0.5f, W, Y(0f) + 0.5f, Wash(0.25f));
				for (int i = 0; i < plays.Count; i++)
				{
					SLStats.Play p = plays[i];
					float x = (i + 0.5f) * step, ci = p.TimingSummary.Ci95;
					trendPlot.Box(x - 0.75f, Y(p.Mean + ci), x + 0.75f, Y(p.Mean - ci), G.TextDim);
					trendPlot.Box(x - 3f, Y(p.Mean + ci) - 0.75f, x + 3f, Y(p.Mean + ci) + 0.75f, G.TextDim);
					trendPlot.Box(x - 3f, Y(p.Mean - ci) - 0.75f, x + 3f, Y(p.Mean - ci) + 0.75f, G.TextDim);
					trendPlot.Dot(x, Y(p.Mean), 4f, OffsetColor(p.Mean));
				}
				trendPlot.Apply();
			}
			trendPlot.Draw(plot);
			if (Event.current.type != EventType.Repaint) return;
			AxisLabel(plot, plot.y + 4f, $"早 {range:0}");
			AxisLabel(plot, plot.center.y, "0 ms");
			AxisLabel(plot, plot.yMax - 4f, $"晚 {range:0}");
			XLabel(plot, plot.x, "旧", TextAnchor.UpperLeft);
			XLabel(plot, plot.xMax, "新", TextAnchor.UpperRight);
			int k = at.HasValue ? Mathf.FloorToInt(at.Value * slots) : -1;
			if (k >= 0 && k < plays.Count)
			{
				SLStats.Play p = plays[k];
				DrawReadout(plot, (k + 0.5f) / slots, $"{PlayCaption(p)} · 平均 {SLTiming.Lean(p.Mean)}（±{p.TimingSummary.Ci95:0.0}）· σ {p.Sd:0.0} ms · {p.Timed} 个音符");
			}
		}

		/// <summary>When and what: "12-06 19:54 再会 EASY ×0.5".</summary>
		private string PlayCaption(SLStats.Play p)
		{
			SLStats.Entry e = SLStats.Find(p.Key);
			string diff = DifficultyLabel(CP.TextUtility.StringToEnum(p.Difficulty, MusicDifficulty.none));
			string speed = Mathf.Approximately(p.Speed, 1f) || p.Speed <= 0f ? string.Empty : $" ×{p.Speed:0.##}";
			return $"{DateTimeOffset.FromUnixTimeMilliseconds(p.At).LocalDateTime:MM-dd HH:mm} {(e != null ? StatsTitle(e) : "#" + p.MusicId)} {diff}{speed}";
		}

		private void DrawRateSection(ref G.Column col, List<SLStats.Play> plays, string key)
		{
			Heading(col.Take(24f, 6f), "PERFECT 率", null);
			Legend(ref col, Swatch.Box(JudgeMark(0), "PERFECT"), Swatch.Box(JudgeMark(1), "GREAT"));
			DrawRateChart(col.Take(160f, 18f), plays, key);
		}

		private const float NinesTop = 3.6f;

		private static readonly float[] RateTicks = { 0.5f, 0.9f, 0.99f, 0.999f, 1f };

		private static readonly string[] RateTickNames = { "50%", "90%", "99%", "99.9%", "100%" };

		/// <summary>
		/// The rate axis: −log₁₀ of the part short of 100% (50% → 0.3, 90% → 1, 99% → 2, 99.9% → 3), so a note or two short of
		/// an AP still shows; at most 3.25 below 100%, which sits a step above.
		/// </summary>
		private static float Nines(float rate) => rate >= 1f ? NinesTop : Mathf.Min(3.25f, -Mathf.Log10(Mathf.Max(1e-6f, 1f - rate)));

		private static float PerfectGreatRate(SLStats.Play p) => p.Judged > 0 ? (float)(p.Perfect + p.Great) / p.Judged : 0f;

		/// <summary>A rate in %, never rounded up to 100 (two decimals from 99.5%).</summary>
		private static string Pct(float v)
		{
			if (v >= 1f) return "100%";
			bool fine = v >= 0.995f;
			float k = fine ? 100f : 10f;
			return (Mathf.Floor(v * 100f * k) / k).ToString(fine ? "0.00" : "0.0") + "%";
		}

		/// <summary>One bar per play, oldest on the left: its PERFECT rate, then in GREAT's colour on up to PERFECT + GREAT.</summary>
		private void DrawRateChart(Rect r, List<SLStats.Play> plays, string key)
		{
			if (plays.Count == 0) return;
			Rect plot = ChartCard(r);
			float? at = ChartPointer(plot, "rate", 0x5E04);
			int slots = Mathf.Max(plays.Count, 10);
			float bottom = Nines(Mathf.Min(0.5f, Mathf.Floor(plays.Min(p => p.PerfectRate) * 10f) / 10f)) - 0.05f;
			Func<float, float> Y = v => (1f - (Nines(v) - bottom) / (NinesTop - bottom)) * plot.height;
			if (ratePlot.Begin(plot, key + "|" + plays.Count + "|" + plays[plays.Count - 1].At))
			{
				float W = plot.width, H = plot.height, step = W / slots, bw = Mathf.Min(34f, step - 3f);
				foreach (float v in RateTicks)
				{
					if (Nines(v) >= bottom) ratePlot.Box(0f, Y(v) - 0.5f, W, Y(v) + 0.5f, Wash(0.07f));
				}
				for (int i = 0; i < plays.Count; i++)
				{
					SLStats.Play p = plays[i];
					float x0 = i * step + (step - bw) / 2f, yp = Mathf.Min(H - 2f, Y(p.PerfectRate)), yg = Y(PerfectGreatRate(p));
					ratePlot.Box(x0, yp, x0 + bw, H, JudgeMark(0));
					if (yg < yp - 1.5f) ratePlot.Box(x0, yg, x0 + bw, yp - 1f, JudgeMark(1));
				}
				ratePlot.Apply();
			}
			ratePlot.Draw(plot);
			if (Event.current.type != EventType.Repaint) return;
			for (int i = 0; i < RateTicks.Length; i++)
			{
				if (Nines(RateTicks[i]) >= bottom) AxisLabel(plot, plot.y + Y(RateTicks[i]), RateTickNames[i]);
			}
			XLabel(plot, plot.x, "旧", TextAnchor.UpperLeft);
			XLabel(plot, plot.xMax, "新", TextAnchor.UpperRight);
			int k = at.HasValue ? Mathf.FloorToInt(at.Value * slots) : -1;
			if (k >= 0 && k < plays.Count)
			{
				SLStats.Play p = plays[k];
				DrawReadout(plot, (k + 0.5f) / slots, $"{PlayCaption(p)} · PERFECT {Pct(p.PerfectRate)} · 加 GREAT {Pct(PerfectGreatRate(p))}");
			}
		}

		/// <summary>A legend entry: a box, a dot, a solid rule or a dashed rule with its label.</summary>
		private struct Swatch
		{
			public int Kind;
			public Color Color;
			public string Label;

			public static Swatch Box(Color c, string label) => new Swatch { Kind = 0, Color = c, Label = label };
			public static Swatch Dot(Color c, string label) => new Swatch { Kind = 1, Color = c, Label = label };
			public static Swatch Rule(Color c, string label) => new Swatch { Kind = 2, Color = c, Label = label };
			public static Swatch Dash(Color c, string label) => new Swatch { Kind = 3, Color = c, Label = label };
		}

		/// <summary>
		/// A chart's legend, taken from the column: on one line of 18 when its swatches fit, else on as many as they need (a
		/// narrow column wraps it rather than leaving the last swatches out).
		/// </summary>
		private static void Legend(ref G.Column col, params Swatch[] items)
		{
			const float lineHeight = 18f, lineGap = 2f;
			int lines = 1;
			float x = 0f;
			foreach (Swatch s in items)
			{
				float tw = G.Measure(s.Label, 12);
				if (x > 0f && x + 18f + tw > col.W)
				{
					lines++;
					x = 0f;
				}
				x += 16f + tw + 14f;
			}
			Rect area = col.Take(lines * lineHeight + (lines - 1) * lineGap, 8f);
			if (Event.current.type != EventType.Repaint) return;
			x = area.x;
			float top = area.y;
			foreach (Swatch s in items)
			{
				float tw = G.Measure(s.Label, 12);
				if (x > area.x && x + 18f + tw > area.xMax)
				{
					x = area.x;
					top += lineHeight + lineGap;
				}
				DrawSwatch(new Rect(x, top, tw, lineHeight), s);
				x += 16f + tw + 14f;
			}
		}

		/// <summary>One swatch of a legend and its name, from the left of <paramref name="r"/> (as wide as the name).</summary>
		private static void DrawSwatch(Rect r, Swatch s)
		{
			float x = r.x, y = r.center.y;
			switch (s.Kind)
			{
			case 0:
				G.Fill(new Rect(x, y - 5f, 10f, 10f), s.Color);
				break;
			case 1:
				G.Round(new Rect(x + 1f, y - 4f, 8f, 8f), 4f, s.Color);
				break;
			case 2:
				G.Fill(new Rect(x, y - 1f, 12f, 2f), s.Color);
				break;
			default:
				G.Fill(new Rect(x, y - 0.5f, 4f, 1f), s.Color);
				G.Fill(new Rect(x + 7f, y - 0.5f, 4f, 1f), s.Color);
				break;
			}
			G.Text(new Rect(x + 16f, r.y, r.width + 4f, r.height), s.Label, 12, G.TextDim);
		}

		/// <summary>A row of figures, wrapping to two per row when narrow.</summary>
		private static void Tiles(ref G.Column col, params (string label, string value, string note)[] tiles)
		{
			const float gap = 10f, th = 70f;
			// One row when every tile's text fits in it, else two per row (a phone's narrow panel).
			float need = tiles.Max(t => Mathf.Max(G.Measure(t.value, 18, true), Mathf.Max(G.Measure(t.label, 12), t.note != null ? G.Measure(t.note, 11) : 0f))) + 24f;
			int perRow = (col.W - gap * (tiles.Length - 1)) / tiles.Length >= need ? tiles.Length : 2;
			int rows = (tiles.Length + perRow - 1) / perRow;
			Rect area = col.Take(rows * th + (rows - 1) * gap, 14f);
			if (Event.current.type != EventType.Repaint) return;
			float tw = (area.width - gap * (perRow - 1)) / perRow;
			for (int i = 0; i < tiles.Length; i++)
			{
				Rect t = new Rect(area.x + (i % perRow) * (tw + gap), area.y + (i / perRow) * (th + gap), tw, th);
				G.Card(t);
				G.Line(new Rect(t.x + 12f, t.y + 8f, t.width - 24f, 16f), tiles[i].label, 12, G.TextDim);
				G.Line(new Rect(t.x + 12f, t.y + 25f, t.width - 24f, 24f), tiles[i].value, 18, G.TextColor, true);
				if (tiles[i].note != null) G.Line(new Rect(t.x + 12f, t.y + 49f, t.width - 24f, 16f), tiles[i].note, 11, G.TextFaint);
			}
		}

		private static string When(SLStats.Play p) => DateTimeOffset.FromUnixTimeMilliseconds(p.At).LocalDateTime.ToString("MM-dd HH:mm");

		private string PlayName(SLStats.Play p)
		{
			SLStats.Entry e = SLStats.Find(p.Key);
			return (e != null ? StatsTitle(e) : "#" + p.MusicId) + " " + DifficultyLabel(CP.TextUtility.StringToEnum(p.Difficulty, MusicDifficulty.none));
		}

		/// <summary>One play: when, the score, its judgments, its mean offset; share and replay buttons at the right.</summary>
		private void DrawPlayLine(ref G.Column col, SLStats.Play p, string title)
		{
			string when = DateTimeOffset.FromUnixTimeMilliseconds(p.At).LocalDateTime.ToString("MM-dd HH:mm");
			string badge = p.AllPerfect ? "AP" : p.FullCombo ? "FC" : "  ";
			string timing = p.Timed > 0 ? $"  {p.Mean,5:+0.0;-0.0;0.0}ms σ{p.Sd:0}" : string.Empty;
			string speed = Mathf.Approximately(p.Speed, 1f) || p.Speed <= 0f ? string.Empty : $"  ×{p.Speed:0.##}";
			string ap = p.AllPerfect ? string.Empty : $"  AP−{p.ApLoss}";
			string stops = (p.Pauses > 0 ? $"  暂停{p.Pauses}" : string.Empty) + (p.Interrupts > 0 ? $"  切出{p.Interrupts}" : string.Empty);
			if (title != null) G.Line(col.Take(18f, 0f), title, 12, G.TextDim);
			Rect line = col.Take(24f, title != null ? 8f : 4f);
			bool picked = !statsPooled && statsData?.One != null && statsData.One.At == p.At;
			if (G.Button(new Rect(line.xMax - 28f, line.y, 28f, 24f), null, ReSekaiIcon.Image, G.Look.Ghost, false, "这一局的成绩图")) OpenShare(p);
			line.width -= 34f;
			if (SLReplay.Has(p.At))
			{
				if (G.Button(new Rect(line.xMax - 28f, line.y, 28f, 24f), null, ReSekaiIcon.Play, G.Look.Ghost, false, "重放这一局（按原来的按键再演一遍）"))
				{
					string error = StartReplay(p);
					if (error != null) launcher.Status = error;
				}
				line.width -= 34f;
			}
			// The line picks the play for the 判定偏差 above (plays from before offsets were kept have none).
			bool hover = false, down = false;
			if (p.Timed > 0 && G.Click(line, 0x6C0000 + (int)(p.At & 0xFFFF), out hover, out down) && !picked)
			{
				statsPooled = false;
				statsPlayAt = p.At;
				statsDetailScroll.y = Mathf.Max(0f, statsTimingY - 8f);
			}
			if (Event.current.type == EventType.Repaint && (picked || hover && p.Timed > 0))
			{
				G.Round(new Rect(line.x - 6f, line.y, line.width + 6f, line.height), 6f, picked ? G.Accent(0.18f) : down ? G.Colors.Press : G.Colors.Hover);
			}
			G.Line(line,
				$"{when}  {p.Score,9:N0}  {badge}  P {p.Perfect} GR {p.Great} GD {p.Good} B {p.Bad} M {p.Miss}  {p.PerfectRate:P1}{ap}{timing}{speed}{stops}", 12, G.TextColor, false, TextAnchor.MiddleLeft, ReSekaiFont.Mono);
		}
	}
}
