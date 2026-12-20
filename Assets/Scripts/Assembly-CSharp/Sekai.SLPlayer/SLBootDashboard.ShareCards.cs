using System;
using System.Collections.Generic;
using System.Linq;
using ReSekai;
using Sekai.Live;
using UnityEngine;
using G = ReSekai.ReSekaiGui;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The four designs of the share card, each for a light and a dark card, landscape 1600×900 and portrait 1080×1350:
	/// 曲绘 (the jacket fills a side and gives the card its colour), 打点 (every note's offset along the song, and how the
	/// live ended in the game's own lettering), 大字 (how far from AP and FC, on the difficulty's colour) and 结算 (the app's
	/// own pages). Everything is placed in the card's pixels.
	/// A play without note offsets (before 2026-12-06) has its own layout in 打点 and 结算: the judgments as bars.
	/// </summary>
	public partial class SLBootDashboard
	{
		internal static readonly string[] ShareStyles = { "曲绘", "打点", "大字", "结算" };

		/// <summary>The face of a text on a card: Rodin's heavy face, its medium, Source Han bold, Source Han medium.</summary>
		private enum Face { Heavy, Plain, Bold, Medium }

		private const int Left = 0, Centre = 1, Right = 2;

		/// <summary>One stretch of a line that mixes sizes, faces or colours; <see cref="Gap"/> is the space before it.</summary>
		private struct Run
		{
			public string Text;
			public float Size, Gap;
			public Face Face;
			public Color Color;

			public Run(string text, float size, Face face, Color color, float gap = 0f)
			{
				Text = text;
				Size = size;
				Face = face;
				Color = color;
				Gap = gap;
			}
		}

		/// <summary>The judgments as text on a light card: the marks' colours (<see cref="MarksLight"/>), deepened to be read.</summary>
		private static readonly Color[] JudgeLight = { G.Hex(0x535BC0), G.Hex(0xA03CB8), G.Hex(0x1A73AD), G.Hex(0x17794E), G.Hex(0x6B697F) };

		/// <summary>The same as broad bars on a light card: between the two.</summary>
		private static readonly Color[] BarsLight = { G.Hex(0x7F87E2), G.Hex(0xC566DF), G.Hex(0x3FA0DA), G.Hex(0x2BAE7B), G.Hex(0x8D8BA3) };

		/// <summary>The half width of PERFECT (ms, song time).</summary>
		private const float PerfectWindow = 41.7f;

		/// <summary>The difficulty as a ground behind text, and the text on it: clear for the light card, deep for the dark one.</summary>
		private static (Color ground, Color ink) DifficultyField(MusicDifficulty d, bool dark)
		{
			switch (d)
			{
				case MusicDifficulty.easy: return dark ? (G.Hex(0x0B4A2E), G.Hex(0xA9F5CB)) : (G.Hex(0x0E9F57), Color.white);
				case MusicDifficulty.normal: return dark ? (G.Hex(0x0F4560), G.Hex(0xB4E6FF)) : (G.Hex(0x1A8BC0), Color.white);
				case MusicDifficulty.hard: return dark ? (G.Hex(0x574100), G.Hex(0xFFE28A)) : (G.Hex(0xFFC21A), G.Hex(0x3D2F00));
				case MusicDifficulty.master: return dark ? (G.Hex(0x4D1767), G.Hex(0xECC4FF)) : (G.Hex(0xA146CC), Color.white);
				case MusicDifficulty.append: return dark ? (G.Hex(0x6B2253), G.Hex(0xFFC9EA)) : (G.Hex(0xDD68B0), Color.white);
				default: return dark ? (G.Hex(0x6B1433), G.Hex(0xFFC2D3)) : (G.Hex(0xE6446F), Color.white);
			}
		}

		private static Color Hsl(float h, float s, float l, float a = 1f)
		{
			s = Mathf.Clamp01(s / 100f);
			l /= 100f;
			float c = s * Mathf.Min(l, 1f - l);
			float Channel(float n)
			{
				float k = Mathf.Repeat(n + h / 30f, 12f);
				return l - c * Mathf.Max(-1f, Mathf.Min(k - 3f, 9f - k, 1f));
			}
			return new Color(Channel(0f), Channel(8f), Channel(4f), a);
		}

		// ------------------------------------------------------------------ text

		/// <summary>The kit draws small type larger than asked (G.TypeSize); this is what to ask for to get <paramref name="px"/>.</summary>
		private static int Ask(float px)
		{
			int p = Mathf.Max(12, Mathf.RoundToInt(px));
			return p >= 24 ? p : p >= 22 ? p - 1 : p - 2;
		}

		private static bool IsBold(Face f) => f == Face.Heavy || f == Face.Bold;

		private static ReSekaiFont FontOf(Face f) => f == Face.Heavy ? ReSekaiFont.Display : f == Face.Plain ? ReSekaiFont.Game : ReSekaiFont.Han;

		private static float WidthOf(string text, float size, Face f) => G.Measure(text, Ask(size), IsBold(f), FontOf(f));

		/// <summary>
		/// One line in the middle of its box. Too wide, it gets smaller, to half its size at most, and ends in an ellipsis
		/// when that is not enough.
		/// </summary>
		private static void T(float x, float y, float w, float h, float size, Face face, Color color, string text, int align = Left)
		{
			if (string.IsNullOrEmpty(text)) return;
			float s = Shrink(size, w, k => WidthOf(text, k, face));
			TextAnchor anchor = align == Left ? TextAnchor.MiddleLeft : align == Centre ? TextAnchor.MiddleCenter : TextAnchor.MiddleRight;
			G.Line(new Rect(x, y, w, h), text, Ask(s), color, IsBold(face), anchor, FontOf(face));
		}

		/// <summary>The largest size up to <paramref name="size"/> at which the measured text fits <paramref name="w"/> (<paramref name="least"/> of the size at least).</summary>
		private static float Shrink(float size, float w, Func<float, float> measure, float least = 0.5f)
		{
			float s = size;
			for (int i = 0; i < 8; i++)
			{
				float now = measure(s);
				if (now <= w || s <= size * least) break;
				s = Mathf.Max(size * least, Mathf.Min(s - 1f, Mathf.Floor(s * w / now)));
			}
			return s;
		}

		/// <summary>Stretches of text on one baseline; too wide together, all get smaller alike.</summary>
		private static void Runs(float x, float y, float w, float h, int align, params Run[] runs)
		{
			Runs(x, y, w, h, align, (IReadOnlyList<Run>)runs);
		}

		private static void Runs(float x, float y, float w, float h, int align, IReadOnlyList<Run> runs)
		{
			if (runs.Count == 0) return;
			float Total(float k)
			{
				float sum = 0f;
				for (int i = 0; i < runs.Count; i++) sum += (i == 0 ? 0f : runs[i].Gap * k) + WidthOf(runs[i].Text, runs[i].Size * k, runs[i].Face);
				return sum;
			}
			float f = 1f;
			for (int i = 0; i < 6 && f > 0.5f && Total(f) > w; i++) f = Mathf.Max(0.5f, Mathf.Min(f - 0.02f, f * w / Total(f)));
			float total = Total(f), left = align == Left ? x : align == Centre ? x + (w - total) / 2f : x + w - total, big = runs.Max(r => r.Size) * f;
			for (int i = 0; i < runs.Count; i++)
			{
				Run r = runs[i];
				float s = r.Size * f, tw = WidthOf(r.Text, s, r.Face);
				if (i > 0) left += r.Gap * f;
				G.Text(new Rect(left, y + 0.38f * (big - s), tw + 4f, h), r.Text, Ask(s), r.Color, IsBold(r.Face), TextAnchor.MiddleLeft, false, FontOf(r.Face));
				left += tw;
			}
		}

		// ------------------------------------------------------------------ what all designs draw

		/// <summary>AP or AP-3, FC or FC-1: never a minus without a number; what was reached takes the bright colour.</summary>
		private static string ApText(SLStats.Play p) => p.ApLoss == 0 ? "AP" : "AP-" + p.ApLoss;

		private static string FcText(SLStats.Play p) => p.FcLoss == 0 ? "FC" : "FC-" + p.FcLoss;

		private static void ApFc(CardFacts f, float x, float y, float w, float h, float size, Color ink, Color got, int align = Left)
		{
			SLStats.Play p = f.Play;
			Runs(x, y, w, h, align, new Run(ApText(p), size, Face.Heavy, p.ApLoss == 0 ? got : ink), new Run(FcText(p), size, Face.Heavy, p.FcLoss == 0 ? got : ink, size * 0.36f));
		}

		/// <summary>
		/// The letters standing on <paramref name="edge"/>: Rodin's baseline is 0.385 em below the middle of its box, and round
		/// letters reach 0.012 em lower still.
		/// </summary>
		private static void Standing(float x, float edge, float w, float size, params Run[] runs)
		{
			float gap = runs.Length > 1 ? runs[1].Gap / size : 0f;
			float s = Shrink(size, w, k => runs.Sum(r => WidthOf(r.Text, k, Face.Heavy)) + gap * k * (runs.Length - 1), 0.25f);
			for (int i = 0; i < runs.Length; i++)
			{
				runs[i].Size = s;
				runs[i].Gap = gap * s;
			}
			// Fitted already: given all the room it wants, so that the line is not made smaller again off its edge.
			Runs(x, edge - 0.397f * s - 200f, float.MaxValue, 400f, Left, runs);
		}

		private static void Judges(CardFacts f, float x, float y, float w, float size, float label, Color ink, Color[] colors)
		{
			// The first column holds four digits.
			float[] share = { 1.36f, 1.08f, 0.94f, 0.82f, 0.8f };
			for (int i = 0; i < 5; i++)
			{
				float cw = w * share[i] / 5f;
				T(x, y, cw - 14f, size * 1.15f, size, Face.Heavy, ink, f.Counts[i].ToString());
				T(x, y + size * 1.15f + 4f, cw - 8f, label * 1.4f, label, Face.Plain, colors[i], JudgeNames[i]);
				x += cw;
			}
		}

		/// <summary>The judgments as one bar from edge to edge, each judgment as long as its part of the notes; the long parts carry it in %.</summary>
		private static void JudgeBar(CardFacts f, float y, float w, float h, Color[] colors, Color ink)
		{
			int total = Mathf.Max(1, f.Play.Judged);
			const float least = 5f;
			float spare = w - f.Counts.Count(n => n > 0) * least, x = 0f;
			for (int i = 0; i < 5; i++)
			{
				if (f.Counts[i] == 0) continue;
				// Whole pixels, so that no gap opens between two parts.
				float left = Mathf.Round(x);
				x += least + spare * f.Counts[i] / total;
				float right = Mathf.Round(x);
				G.Fill(new Rect(left, y, right - left, h), colors[i]);
				if (right - left > 150f) T(left + (left < 1f ? 52f : 20f), y, right - left - 60f, h, 34f, Face.Heavy, ink, Pct((float)f.Counts[i] / total));
			}
		}

		/// <summary>Picture of the song, or the music sign on <paramref name="ground"/> without one.</summary>
		private void Jacket(float x, float y, float s, float radius, Color ground, Color ink, float shade = 1f)
		{
			Rect r = new Rect(x, y, s, s);
			if (shareJacket != null)
			{
				GUI.DrawTexture(r, shareJacket, ScaleMode.ScaleAndCrop, true, 0f, new Color(shade, shade, shade, 1f), 0f, radius);
				return;
			}
			G.Round(r, radius, ground);
			ReSekaiIcons.Draw(r, ReSekaiIcon.Music, ink, s * 0.3f);
		}

		/// <summary>The deck's cards, the leader ringed; returns their width (0: this play has no cards on record).</summary>
		private float DeckCards(float x, float y, float s, float gap, Color ring)
		{
			if (shareDeck == null) return 0f;
			for (int i = 0; i < shareDeck.Length; i++)
			{
				Rect r = new Rect(x + i * (s + gap), y, s, s);
				if (i == 0) G.Round(new Rect(r.x - 3f, r.y - 3f, s + 6f, s + 6f), s * 0.16f + 3f, ring);
				GUI.DrawTexture(r, shareDeck[i], ScaleMode.ScaleAndCrop, true, 0f, Color.white, 0f, s * 0.16f);
			}
			return shareDeck.Length * s + (shareDeck.Length - 1) * gap;
		}

		/// <summary>The deck at the foot of a portrait card with its power beside it (or alone, for a play without cards on record).</summary>
		private void DeckAndPower(CardFacts f, float x, float y, Color ring, Color ink, Color dim)
		{
			float dw = DeckCards(x, y, 94f, 12f, ring);
			float left = dw > 0f ? x + dw + 26f : x;
			if (f.Play.Power <= 0) return;
			T(left, y + 4f, 230f, 48f, 38f, Face.Heavy, ink, f.Play.Power.ToString("N0"));
			T(left, y + 54f, 230f, 32f, 20f, Face.Medium, dim, "综合力");
		}

		/// <summary>最大连击, 物量, FAST, LATE (the first <paramref name="count"/>), each a number over its name.</summary>
		private static void Figures(CardFacts f, float x, float y, float step, float size, float label, Color ink, Color dim, int count, int align = Left)
		{
			SLStats.Play p = f.Play;
			(string name, int n)[] all = { ("最大连击", p.MaxCombo), ("物量", p.Judged), ("FAST", p.Fast), ("LATE", p.Late) };
			for (int i = 0; i < count; i++)
			{
				T(x + i * step, y, step - 10f, size * 1.36f, size, Face.Heavy, ink, all[i].n.ToString(), align);
				T(x + i * step, y + size * 1.36f + 2f, step - 10f, label * 1.5f, label, i < 2 ? Face.Medium : Face.Plain, dim, all[i].name, align);
			}
		}

		/// <summary>The app's name and that this is no official record, at the right end of the foot.</summary>
		private static void NameBelow(float right, float y, float size, Color ink, Color dim, float gap, float label)
		{
			T(right - 220f, y, 220f, size * 1.5f, size, Face.Heavy, ink, "SekaiSL", Right);
			T(right - 220f, y + gap, 220f, label * 1.6f, label, Face.Medium, dim, OwnRecord, Right);
		}

		private static void NameBeside(float right, float y, float h, float size, Color ink, Color dim, float label)
		{
			Runs(right - 444f, y, 444f, h, Right, new Run("SekaiSL", size, Face.Heavy, ink), new Run(OwnRecord, label, Face.Medium, dim, 14f));
		}

		private const string OwnRecord = "本地练习成绩";

		/// <summary>What the score must not be read without: another speed, and a deck with a judgment skill.</summary>
		private static List<string> Marks(CardFacts f)
		{
			var list = new List<string>(2);
			if (f.Play.Speed > 0f && !Mathf.Approximately(f.Play.Speed, 1f)) list.Add($"{f.Play.Speed:0.##} 倍速");
			if (f.JudgeCard) list.Add("含判卡");
			return list;
		}

		/// <summary>The date and <see cref="Marks"/> on one line, the marks in <paramref name="mark"/>.</summary>
		private static void DateAndMarks(CardFacts f, float x, float y, float w, float h, float size, Color dim, Color mark, int align = Left, bool dateLast = false)
		{
			var runs = Marks(f).Select(m => new Run(m, size, Face.Bold, mark, size)).ToList();
			runs.Insert(dateLast ? runs.Count : 0, new Run(f.When, size, Face.Plain, dim, size));
			Runs(x, y, w, h, align, runs);
		}

		private static Run[] FastLate(CardFacts f, float size, Color color, float gap = 0f) => new[]
		{
			new Run("FAST " + f.Play.Fast, size, Face.Plain, color, gap), new Run("LATE " + f.Play.Late, size, Face.Plain, color, size)
		};

		private static string Spread(CardFacts f) => $"{SLTiming.Lean(f.Sum.Mean)}　σ {f.Sum.Sd:0.0} ms";

		/// <summary>The P95 区间 in words, for the designs without a plot.</summary>
		private static string P95(CardFacts f) => f.Sum.HasP95 ? "P95 区间 " + SLTiming.Span(f.Sum.Lo, f.Sum.Hi) : string.Empty;

		private static string PillText(CardFacts f) => f.Difficulty + (f.Level > 0 ? " " + f.Level : string.Empty);

		private static void Pill(CardFacts f, float x, float y, float w, float h, float size, float radius)
		{
			(Color ground, Color ink) = DifficultyField(f.Rank, false);
			G.Round(new Rect(x, y, w, h), radius, ground);
			T(x + 10f, y, w - 20f, h, size, Face.Heavy, ink, PillText(f), Centre);
		}

		// ------------------------------------------------------------------ the notes

		private static bool HasNotes(CardFacts f) => f.Sum.N > 0 && f.Timing != null;

		/// <summary>Half the height of the offset axis in ms.</summary>
		private static float OffsetRange(CardFacts f) => Mathf.Clamp(Mathf.Ceil((Mathf.Abs(f.Sum.Mean) + 3f * f.Sum.Sd) / 10f) * 10f, 50f, 150f);

		/// <summary>
		/// How a chart <paramref name="w"/> wide is shared: the notes, a gap, the bars, the names at the bars.
		/// <paramref name="u"/> is the size of its marks.
		/// </summary>
		private static (float notes, float bars, float names) PlotShares(float w, float u)
		{
			float bars = Mathf.Min(86f * u, w * 0.15f), names = 40f * u;
			return (w - bars - names - 16f * u, bars, names);
		}

		/// <summary>
		/// Every note: time across, early above the line and late below it, in its judgment's colour, with the mean along the
		/// song and the band that holds 95% of the notes; at the right on the same axis how many were how early or late, and
		/// the two ends of the P95 区间. <paramref name="margin"/> is kept free at both sides; only the PERFECT window runs from
		/// edge to edge. The caller has drawn the ground.
		/// </summary>
		private void OffsetPlot(CardFacts f, Rect r, bool dark, Color hair, Color ink, Color dim, float margin, float u, float label)
		{
			float range = OffsetRange(f), w = r.width, h = r.height, inset = 5f * u;
			(float notes, float bars, _) = PlotShares(w - margin * 2f, u);
			float left = margin + notes + 16f * u;
			if (sharePlot.Begin(r, "card|" + cardDraws, 1f))
			{
				Color[] marks = dark ? MarksDark : MarksLight;
				float Y(float ms) => h / 2f - Mathf.Clamp(ms, -range, range) / range * (h / 2f - inset);
				// The judgment windows are song time; the offsets shown are real time.
				float perfect = f.Play.Speed > 0f ? PerfectWindow / f.Play.Speed : PerfectWindow;
				sharePlot.Box(0f, Y(perfect), w, Y(-perfect), G.Alpha(marks[0], dark ? 0.05f : 0.06f));
				sharePlot.Box(0f, h / 2f - 0.3f * u, left + bars, h / 2f + 0.3f * u, hair);
				PaintNotes(sharePlot, f.Along, 0f, f.Along.End, margin + 4f * u, margin + notes - 4f * u, Y, dark, (f.Sum.N > 650 ? 1.45f : 1.8f) * u, 1.3f * u, h - 5f * u);
				PaintBars(sharePlot, left, bars, Y, range, f.Offsets, null, f.Sum, f.Sum, marks[0], dark ? StrokeDark : StrokeLight, ink, u);
				sharePlot.Apply();
			}
			sharePlot.Draw(r);
			P95Names(r.y + inset, h - inset * 2f, range, f.Sum, label * 1.35f, label * 2.2f, (y, text, end) => T(r.x + left + bars + 8f * u, y - label, 60f * u, label * 2f, label, Face.Medium, end ? ink : dim, text));
		}

		// ------------------------------------------------------------------ 1 曲绘

		private void DrawCardJacket(CardFacts f, bool dark, bool portrait, float W, float H)
		{
			SLStats.Play p = f.Play;
			float hue = f.Hue, q = f.Colour, a = Mathf.Max(q, 0.85f);
			Color bg = dark ? Hsl(hue, 44f * q, 11f) : Hsl(hue, 62f * q, 93f), ink = dark ? Hsl(hue, 32f * q, 95f) : Hsl(hue, 42f * q, 16f);
			Color dim = dark ? Hsl(hue, 18f * q, 74f) : Hsl(hue, 20f * q, 34f), line = dark ? Hsl(hue, 24f * q, 23f) : Hsl(hue, 30f * q, 82f);
			Color ac = dark ? Hsl(hue, 82f * a, 72f) : Hsl(hue, 78f * a, 34f), empty = dark ? Hsl(hue, 40f * a, 20f) : Hsl(hue, 46f * a, 80f);
			Color[] colors = dark ? MarksDark : JudgeLight;
			(Color field, Color fieldInk) = DifficultyField(f.Rank, false);
			float shade = dark && f.Bright ? 0.86f : 1f;
			string marks = string.Join("　", Marks(f));
			G.Fill(new Rect(0f, 0f, W, H), bg);
			if (!portrait)
			{
				const float x = 964f, w = 580f;
				// A little past the card's edges: the first pixels of a picture's edge are drawn half clear.
				Jacket(-4f, -2f, 904f, 0f, empty, ac, shade);
				G.Round(new Rect(900f, 60f, 316f, 58f), 14f, field);
				G.Fill(new Rect(900f, 60f, 20f, 58f), field);
				T(964f, 60f, 236f, 58f, 30f, Face.Heavy, fieldInk, PillText(f));
				T(1240f, 60f, 304f, 58f, 21f, Face.Plain, dim, f.When, Right);
				T(x, 152f, w, 70f, 58f, Face.Heavy, ink, f.Title);
				float mw = marks.Length > 0 ? Mathf.Min(260f, WidthOf(marks, 23f, Face.Bold) + 8f) : 0f;
				T(x, 226f, w - mw - (mw > 0f ? 20f : 0f), 32f, 23f, Face.Plain, dim, f.Credit);
				T(x + w - mw, 226f, mw, 32f, 23f, Face.Bold, ac, marks, Right);
				T(x - 4f, 284f, w, 112f, 108f, Face.Heavy, ink, p.Score.ToString("N0"));
				ApFc(f, x - 2f, 406f, w, 104f, 94f, ink, ac);
				G.Fill(new Rect(x, 536f, w, 2f), line);
				Judges(f, x, 562f, w + 16f, 44f, 19f, ink, colors);
				bool notes = HasNotes(f);
				T(x, notes ? 654f : 664f, w - 250f, 34f, 21f, Face.Medium, dim, notes ? Spread(f) : $"最大连击 {p.MaxCombo}");
				Runs(x + w - 240f, notes ? 654f : 664f, 240f, 34f, Right, FastLate(f, 21f, dim));
				if (notes) T(x, 692f, w, 34f, 21f, Face.Medium, dim, P95(f));
				if (DeckCards(x, 758f, 80f, 9f, ac) <= 0f && p.Power > 0)
				{
					T(x, 758f, 300f, 44f, 34f, Face.Heavy, ink, p.Power.ToString("N0"));
					T(x, 802f, 300f, 30f, 17f, Face.Medium, dim, "综合力");
				}
				NameBelow(x + w, 758f, 26f, ink, dim, 44f, 17f);
			}
			else
			{
				const float x = 52f, w = 976f;
				Jacket(380f, -4f, 704f, 0f, empty, ac, shade);
				G.Fill(new Rect(0f, 0f, 380f, 16f), field);
				// Yellow is no colour for letters on a pale ground.
				Color rank = dark ? f.DiffColor : f.Rank == MusicDifficulty.hard ? G.Hex(0x946000) : field;
				if (f.Level > 0)
				{
					T(52f, 62f, 312f, 44f, 36f, Face.Heavy, rank, f.Difficulty);
					T(45f, 98f, 320f, 176f, 176f, Face.Heavy, ink, f.Level.ToString());
				}
				else
				{
					// A chart without a level: its difficulty takes the number's place.
					T(49f, 128f, 304f, 96f, 76f, Face.Heavy, rank, f.Difficulty);
				}
				T(49f, 318f, 296f, 132f, 124f, Face.Heavy, p.ApLoss == 0 ? ac : ink, ApText(p));
				T(49f, 446f, 296f, 132f, 124f, Face.Heavy, p.FcLoss == 0 ? ac : ink, FcText(p));
				T(52f, 604f, 180f, 46f, 23f, Face.Medium, dim, "最大连击");
				T(192f, 604f, 160f, 46f, 32f, Face.Heavy, ink, p.MaxCombo.ToString(), Right);
				T(52f, 650f, 180f, 46f, 23f, Face.Medium, dim, "物量");
				T(192f, 650f, 160f, 46f, 32f, Face.Heavy, ink, p.Judged.ToString(), Right);
				T(x, 740f, w, 78f, 66f, Face.Heavy, ink, f.Title);
				T(x, 820f, w - 260f, 36f, 25f, Face.Plain, dim, f.Credit);
				T(x + w - 240f, 820f, 240f, 36f, 23f, Face.Plain, dim, f.When, Right);
				T(x - 7f, 870f, marks.Length > 0 ? 700f : w, 146f, 144f, Face.Heavy, ink, p.Score.ToString("N0"));
				T(x + w - 266f, 912f, 266f, 60f, 30f, Face.Bold, ac, marks, Right);
				G.Fill(new Rect(x, 1026f, w, 2f), line);
				Judges(f, x, 1048f, w + 20f, 50f, 22f, ink, colors);
				T(x, 1158f, w - 300f, 34f, 22f, Face.Medium, dim, HasNotes(f) ? Spread(f) + "　" + P95(f) : $"PERFECT 率 {Pct(p.PerfectRate)}");
				Runs(x + w - 280f, 1158f, 280f, 34f, Right, FastLate(f, 22f, dim));
				DeckAndPower(f, x, 1212f, ac, ink, dim);
				NameBelow(x + w, 1216f, 32f, ink, dim, 50f, 20f);
			}
		}

		// ------------------------------------------------------------------ 2 打点

		private void DrawCardNotes(CardFacts f, bool dark, bool portrait, float W, float H)
		{
			SLStats.Play p = f.Play;
			Color bg = dark ? G.Hex(0x1B1A2B) : G.Hex(0xFAFAFE), ink = dark ? G.Hex(0xEEEDF8) : G.Hex(0x3C3A5C), dim = dark ? G.Hex(0xAEACC9) : G.Hex(0x6C6A8D);
			Color mark = dark ? StrokeDark : JudgeLight[0], empty = dark ? G.Hex(0x292B44) : G.Hex(0xE6E6F4);
			bool notes = HasNotes(f);
			string score = p.Score.ToString();
			// A fine line around the jacket: a white one would have no edge on the light card, a black one none on the dark.
			void Cover(float x, float y, float s, float radius)
			{
				Jacket(x, y, s, radius, empty, mark);
				G.RoundOutline(new Rect(x, y, s, s), radius, 2f, G.Alpha(ink, 0.14f));
			}
			G.Fill(new Rect(0f, 0f, W, H), bg);
			if (!portrait)
			{
				if (notes)
				{
					Cover(56f, 40f, 188f, 14f);
					float left = 1544f - WidthOf(score, 118f, Face.Heavy);
					T(944f, 34f, 600f, 200f, 118f, Face.Heavy, ink, score, Right);
					T(276f, 28f, left - 324f, 76f, 54f, Face.Heavy, ink, f.Title);
					Ending(f, dark, 277f, 132f, 35f, mark);
					Pill(f, 274f, 172f, 216f, 56f, 30f, 14f);
					WhenAndMarks(f, 514f, 172f, left - 544f, 56f, 24f, dim, mark);
					NoteStrip(f, dark, ink, dim, W, 262f, 378f, 56f, 2f, 21f);
				}
				else
				{
					Cover(56f, 40f, 430f, 14f);
					T(532f, 36f, 1012f, 92f, 70f, Face.Heavy, ink, f.Title);
					Ending(f, dark, 533f, 168f, 46f, mark);
					Pill(f, 530f, 220f, 232f, 60f, 32f, 14f);
					WhenAndMarks(f, 788f, 220f, 756f, 60f, 25f, dim, mark);
					T(521f, 292f, 1023f, 190f, 176f, Face.Heavy, ink, score);
					JudgeBar(f, 510f, W, 130f, dark ? MarksDark : BarsLight, bg);
				}
				DottedJudges(f, dark, 56f, 727f, 720f, 54f, 21f, ink, dim);
				Figure(1130f, 727f, 200f, 54f, 21f, ink, dim, p.MaxCombo, "最大连击", Right);
				Figure(1344f, 727f, 200f, 54f, 21f, ink, dim, p.Judged, "物量", Right);
				if (p.V >= 2)
				{
					var set = new List<Run>();
					if (p.Power > 0)
					{
						set.Add(new Run("综合力", 22f, Face.Medium, dim));
						set.Add(new Run(p.Power.ToString(), 22f, Face.Plain, dim, 8f));
					}
					set.Add(new Run("流速", 22f, Face.Medium, dim, 24f));
					set.Add(new Run(p.NoteSpeed.ToString("0.##"), 22f, Face.Plain, dim, 8f));
					set.Add(new Run("判定时机", 22f, Face.Medium, dim, 24f));
					set.Add(new Run(p.TimingAdjust.ToString("0.##"), 22f, Face.Plain, dim, 8f));
					if (p.Mirror) set.Add(new Run("镜像", 22f, Face.Medium, dim, 24f));
					Runs(56f, 820f, 900f, 36f, Left, set);
				}
				NameBeside(1544f, 820f, 36f, 30f, ink, dim, 22f);
				return;
			}
			if (notes)
			{
				Cover(52f, 52f, 300f, 20f);
				T(390f, 44f, 638f, 88f, 66f, Face.Heavy, ink, f.Title);
				Ending(f, dark, 391f, 172f, 46f, mark);
				Pill(f, 388f, 226f, 250f, 62f, 33f, 14f);
				WhenAndMarks(f, 390f, 300f, 638f, 52f, 26f, dim, mark);
				// The first digit's own margin is taken off, so that it stands on the cards' left edge.
				T(score[0] == '1' ? 40f : 45f, 350f, 988f, 200f, 150f, Face.Heavy, ink, score);
				NoteStrip(f, dark, ink, dim, W, 548f, 470f, 52f, 2.2f, 24f);
			}
			else
			{
				Cover(52f, 52f, 460f, 20f);
				T(548f, 44f, 480f, 88f, 64f, Face.Heavy, ink, f.Title);
				Ending(f, dark, 549f, 174f, 46f, mark);
				Pill(f, 548f, 236f, 250f, 64f, 33f, 14f);
				WhenAndMarks(f, 548f, 316f, 480f, 48f, 26f, dim, mark);
				T(score[0] == '1' ? 38f : 43f, 570f, 990f, 230f, 190f, Face.Heavy, ink, score);
				JudgeBar(f, 858f, W, 140f, dark ? MarksDark : BarsLight, bg);
			}
			DottedJudges(f, dark, 52f, 1114f, 996f, 56f, 23f, ink, dim);
			Figure(52f, 1250f, 190f, 44f, 23f, ink, dim, p.MaxCombo, "最大连击");
			Figure(246f, 1250f, 170f, 44f, 23f, ink, dim, p.Judged, "物量");
			if (p.Power > 0) Figure(424f, 1250f, 260f, 44f, 23f, ink, dim, p.Power, "综合力");
			NameBelow(1028f, 1223f, 36f, ink, dim, 50f, 23f);
		}

		/// <summary>
		/// How the live ended in the game's own lettering, its capitals <paramref name="cap"/> high around
		/// <paramref name="y"/>: as it is on the dark card; its pale colours get a dark rim on the light one. In plain type
		/// while the picture cannot be had.
		/// </summary>
		private void Ending(CardFacts f, bool dark, float x, float y, float cap, Color ink)
		{
			int which = EndingOf(f.Play);
			Lettering l = shareEndings[which];
			if (l == null || l.Picture == null)
			{
				T(x, y - cap, 480f, cap * 2f, cap * 1.3f, Face.Heavy, ink, EndingNames[which]);
				return;
			}
			float k = cap / l.Letters.height;
			Rect r = new Rect(x - l.Letters.x * k, y - l.Letters.center.y * k, l.Picture.width * k, l.Picture.height * k);
			void Draw(float dx, float dy, Color c) => GUI.DrawTexture(new Rect(r.x + dx, r.y + dy, r.width, r.height), l.Picture, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
			if (!dark)
			{
				Color rim = G.Hex(0x5C5894);
				for (int i = 0; i < 16; i++) Draw(Mathf.Cos(i * Mathf.PI / 8f) * cap * 0.062f, Mathf.Sin(i * Mathf.PI / 8f) * cap * 0.062f, rim);
			}
			Draw(0f, 0f, Color.white);
		}

		/// <summary>The date and what the score must not be read without, an own chart among it (this card has no credit line).</summary>
		private static void WhenAndMarks(CardFacts f, float x, float y, float w, float h, float size, Color dim, Color mark)
		{
			var runs = new List<Run> { new Run(f.When, size, Face.Plain, dim) };
			if (f.Play.ChartId != null) runs.Add(new Run("自制谱面", size, Face.Bold, mark, size));
			runs.AddRange(Marks(f).Select(m => new Run(m, size, Face.Bold, mark, size)));
			Runs(x, y, w, h, Left, runs);
		}

		/// <summary>The judgments as numbers around <paramref name="y"/>, each over its name with a dot in the chart's colour.</summary>
		private static void DottedJudges(CardFacts f, bool dark, float x, float y, float w, float size, float label, Color ink, Color dim)
		{
			// The first column holds four digits.
			float[] share = { 1.42f, 1.1f, 0.94f, 0.8f, 0.74f };
			Color[] marks = dark ? MarksDark : MarksLight;
			for (int i = 0; i < 5; i++)
			{
				float cw = w * share[i] / 5f, dot = Mathf.Round(label * 0.52f), ly = y + size * 0.93f;
				// Nothing stands at the right of the last one.
				T(x, y - size, i < 4 ? cw - 10f : cw * 1.6f, size * 2f, size, Face.Heavy, ink, f.Counts[i].ToString());
				G.Round(new Rect(x, ly - dot / 2f, dot, dot), dot / 2f, marks[i]);
				T(x + dot + label * 0.36f, ly - label, cw - dot - label * 0.36f - 4f, label * 2f, label, Face.Plain, dim, JudgeNames[i]);
				x += cw;
			}
		}

		/// <summary>One number around <paramref name="y"/> over its name.</summary>
		private static void Figure(float x, float y, float w, float size, float label, Color ink, Color dim, int n, string name, int align = Left)
		{
			T(x, y - size, w, size * 2f, size, Face.Heavy, ink, n.ToString(), align);
			T(x, y + size * 0.93f - label, w, label * 2f, label, Face.Medium, dim, name, align);
		}

		/// <summary>The offsets across the whole card: the ground and the PERFECT window to both edges, the marks inside the margins.</summary>
		private void NoteStrip(CardFacts f, bool dark, Color ink, Color dim, float W, float y, float h, float margin, float u, float label)
		{
			Color hair = dark ? G.Hex(0x3B395A) : G.Hex(0xE4E3F0);
			G.Fill(new Rect(0f, y, W, h), dark ? G.Hex(0x232237) : Color.white);
			OffsetPlot(f, new Rect(0f, y, W, h), dark, hair, ink, dim, margin, u, label);
			// At the right, over and under the names of the P95 区间: at the left they would lie on notes.
			T(W - margin - 240f, y + label * 0.15f, 240f, label * 2f, label, Face.Plain, dim, "FAST " + f.Play.Fast, Right);
			T(W - margin - 240f, y + h - label * 2.15f, 240f, label * 2f, label, Face.Plain, dim, "LATE " + f.Play.Late, Right);
			float end = f.Along.End, x0 = margin + 4f * u, across = PlotShares(W - margin * 2f, u).notes - 8f * u;
			float wordsW = WidthOf(Spread(f), label, Face.Medium), words = W - margin - wordsW;
			// Every half minute, or every minute where that stands too close.
			int step = across * 30f / end >= 130f ? 30 : 60;
			for (int s = step; s < end - 3f; s += step)
			{
				float x = x0 + s / end * across;
				if (x + label * 2.5f > words) break;
				T(x - 60f, y + h + label * 0.2f, 120f, label * 2f, label, Face.Plain, dim, $"{s / 60}:{s % 60:00}", Centre);
			}
			T(words - 10f, y + h + label * 0.2f, wordsW + 10f, label * 2f, label, Face.Medium, dim, Spread(f), Right);
		}

		// ------------------------------------------------------------------ 3 大字

		private void DrawCardLetters(CardFacts f, bool dark, bool portrait, float W, float H)
		{
			SLStats.Play p = f.Play;
			(Color field, Color fieldInk) = DifficultyField(f.Rank, dark);
			Color bg = dark ? Color.Lerp(G.Hex(0x141320), field, 0.16f) : Color.Lerp(G.Hex(0xFDFCFF), field, 0.05f);
			Color ink = dark ? G.Hex(0xECEBF5) : G.Hex(0x35345A), dim = dark ? G.Hex(0xC3C1D8) : G.Hex(0x5F5D84), ring = dark ? fieldInk : field;
			// HARD is yellow itself: there what was reached is white on the dark card and brown on the light one.
			Color got = f.Rank == MusicDifficulty.hard ? dark ? Color.white : G.Hex(0x8A4B00) : dark ? G.Hex(0xFFE58A) : G.Hex(0xFFEF9C), empty = Color.Lerp(field, dark ? Color.white : Color.black, 0.14f);
			Color[] colors = dark ? MarksDark : JudgeLight;
			float shade = dark && f.Bright ? 0.88f : 1f;
			Run Ap(float gap) => new Run(ApText(p), 300f, Face.Heavy, p.ApLoss == 0 ? got : fieldInk, gap);
			Run Fc(float gap) => new Run(FcText(p), 300f, Face.Heavy, p.FcLoss == 0 ? got : fieldInk, gap);
			var spread = new List<Run>();
			if (HasNotes(f))
			{
				spread.Add(new Run(Spread(f), 20f, Face.Medium, dim));
				if (f.Sum.HasP95) spread.Add(new Run(P95(f), 20f, Face.Medium, dim, 20f));
			}
			spread.AddRange(FastLate(f, 20f, dim, 20f));
			G.Fill(new Rect(0f, 0f, W, H), bg);
			if (!portrait)
			{
				G.Fill(new Rect(0f, 0f, W, 548f), field);
				T(56f, 44f, 1080f, 84f, 68f, Face.Heavy, fieldInk, f.Title);
				T(56f, 128f, 1080f, 36f, 25f, Face.Plain, fieldInk, f.Credit);
				T(1164f, 56f, 380f, 64f, 48f, Face.Heavy, fieldInk, PillText(f), Right);
				Standing(42f, 548f, 1080f, 300f, Ap(0f), Fc(300f * 0.36f));
				Jacket(1164f, 168f, 380f, 0f, empty, fieldInk, shade);
				T(50f, 586f, 900f, 116f, 112f, Face.Heavy, ink, p.Score.ToString("N0"));
				T(1044f, 592f, 500f, 40f, 24f, Face.Plain, dim, f.When, Right);
				var facts = Marks(f).Select(m => new Run(m, 24f, Face.Bold, ink, 24f)).ToList();
				facts.Add(new Run("最大连击", 24f, Face.Medium, dim, 24f));
				facts.Add(new Run(p.MaxCombo.ToString(), 24f, Face.Plain, dim, 8f));
				Runs(1000f, 636f, 544f, 40f, Right, facts);
				Judges(f, 56f, 724f, 860f, 54f, 22f, ink, colors);
				if (DeckCards(1108f, 726f, 80f, 9f, ring) <= 0f && p.Power > 0)
				{
					T(1244f, 728f, 300f, 48f, 38f, Face.Heavy, ink, p.Power.ToString("N0"), Right);
					T(1244f, 778f, 300f, 32f, 20f, Face.Medium, dim, "综合力", Right);
				}
				Runs(56f, 836f, 900f, 36f, Left, spread);
				NameBeside(1544f, 836f, 36f, 25f, ink, dim, 18f);
				return;
			}
			G.Fill(new Rect(0f, 0f, W, 800f), field);
			float titleW = 976f - Mathf.Min(268f, WidthOf(PillText(f), 42f, Face.Heavy)) - 40f;
			T(52f, 44f, titleW, 84f, 68f, Face.Heavy, fieldInk, f.Title);
			T(52f, 128f, titleW, 36f, 25f, Face.Plain, fieldInk, f.Credit);
			T(760f, 54f, 268f, 60f, 42f, Face.Heavy, fieldInk, PillText(f), Right);
			Standing(38f, 430f, 990f, 290f, Ap(0f));
			Standing(38f, 800f, 620f, 290f, Fc(0f));
			Jacket(688f, 460f, 340f, 0f, empty, fieldInk, shade);
			T(45f, 842f, 690f, 124f, 118f, Face.Heavy, ink, p.Score.ToString("N0"));
			T(728f, 858f, 300f, 40f, 24f, Face.Plain, dim, f.When, Right);
			Runs(728f, 902f, 300f, 40f, Right, new Run("最大连击", 24f, Face.Medium, dim), new Run(p.MaxCombo.ToString(), 24f, Face.Plain, dim, 8f));
			Judges(f, 52f, 1000f, 996f, 56f, 23f, ink, colors);
			List<Run> below = Marks(f).Select(m => new Run(m, 23f, Face.Bold, ink, 23f)).ToList();
			below.AddRange(spread.Select(r => new Run(r.Text, 23f, r.Face, r.Color, 23f)));
			Runs(52f, 1112f, 976f, 36f, Left, below);
			DeckAndPower(f, 52f, 1190f, ring, ink, dim);
			NameBelow(1028f, 1194f, 32f, ink, dim, 50f, 20f);
		}

		// ------------------------------------------------------------------ 4 结算

		private static Texture2D slopeTexture;

		/// <summary>The bottom right half of a square cut along its diagonal (the game's slanted planes).</summary>
		private static Texture2D SlopeTexture
		{
			get
			{
				if (slopeTexture != null) return slopeTexture;
				const int n = 256;
				slopeTexture = new Texture2D(n, n, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
				var px = new Color32[n * n];
				for (int y = 0; y < n; y++)
				{
					for (int x = 0; x < n; x++) px[y * n + x] = new Color32(255, 255, 255, (byte)(255f * Mathf.Clamp01((x - y) * 0.7071f + 0.5f)));
				}
				slopeTexture.SetPixels32(px);
				slopeTexture.Apply(false, true);
				return slopeTexture;
			}
		}

		private static void Slope(Rect r, bool mirrored, Color color)
		{
			Color saved = GUI.color;
			GUI.color = G.Tint(color);
			GUI.DrawTextureWithTexCoords(r, SlopeTexture, mirrored ? new Rect(1f, 0f, -1f, 1f) : new Rect(0f, 0f, 1f, 1f));
			GUI.color = saved;
		}

		private void DrawCardResult(CardFacts f, bool dark, bool portrait, float W, float H)
		{
			SLStats.Play p = f.Play;
			Color bg = dark ? G.Hex(0x181724) : G.Hex(0xF3F2FA), panel = dark ? G.Hex(0x2A2943) : Color.white, head = dark ? G.Hex(0x3B395E) : G.Hex(0x55537A);
			Color ink = dark ? G.Hex(0xECEBF5) : G.Hex(0x444466), dim = dark ? G.Hex(0xBDBBD4) : G.Hex(0x66648A), line = dark ? G.Hex(0x3D3B5C) : G.Hex(0xE2E0EF);
			Color[] colors = dark ? MarksDark : JudgeLight;
			Color[] broad = dark ? MarksDark : BarsLight;
			Color ac = dark ? broad[0] : colors[0], headInk = Color.white, headDim = G.Hex(0xDDDBEF), track = dark ? G.Hex(0x353355) : G.Hex(0xEEEBF9);
			bool notes = HasNotes(f);

			void Caps(float x, float y, float h, float size)
			{
				foreach ((string text, bool got) in new[] { (ApText(p), p.ApLoss == 0), (FcText(p), p.FcLoss == 0) })
				{
					float w = Mathf.Ceil(WidthOf(text, size, Face.Heavy)) + h * 0.8f;
					G.Round(new Rect(x, y, w, h), h / 2f, got ? ac : dark ? G.Hex(0x5B598A) : G.Hex(0x6F6C96));
					T(x, y, w, h, size, Face.Heavy, got && dark ? G.Hex(0x1E1D40) : Color.white, text, Centre);
					x += w + 14f;
				}
			}
			void Picture(float x, float y, float s)
			{
				for (int i = 0; i < 12; i++)
				{
					float grow = 10f + i * 2.4f;
					G.Round(new Rect(x - grow, y - grow + 14f, s + grow * 2f, s + grow * 2f), 4f + grow, dark ? new Color(0f, 0f, 0f, 0.06f) : new Color(0.24f, 0.22f, 0.42f, 0.032f));
				}
				G.Round(new Rect(x - 10f, y - 10f, s + 20f, s + 20f), 14f, dark ? G.Hex(0xE4E2F2) : Color.white);
				Jacket(x, y, s, 4f, track, ac);
			}
			void Rows(float x, float y, float w, float h, float size, bool bars)
			{
				float rh = h / 5f, total = Mathf.Max(1, p.Judged);
				for (int i = 0; i < 5; i++)
				{
					float top = y + i * rh;
					if (i > 0) G.Fill(new Rect(x, top, w, 1f), line);
					T(x, top, w * 0.6f, rh, size * 0.72f, Face.Heavy, colors[i], JudgeNames[i]);
					T(x + w - 160f, top, 160f, rh, size, Face.Heavy, ink, f.Counts[i].ToString(), Right);
					if (!bars) continue;
					float bx = x + size * 5.6f, bw = w - size * 5.6f - 150f;
					G.Round(new Rect(bx, top + rh / 2f - 9f, bw, 18f), 9f, track);
					if (f.Counts[i] > 0) G.Round(new Rect(bx, top + rh / 2f - 9f, Mathf.Max(18f, bw * f.Counts[i] / total), 18f), 9f, broad[i]);
				}
			}
			void Plot(float x, float y, float w, float h, float u, float label)
			{
				G.Round(new Rect(x, y, w, h), 10f, dark ? G.Hex(0x222136) : G.Hex(0xF8F8FD));
				OffsetPlot(f, new Rect(x, y, w, h), dark, dark ? G.Hex(0x45436A) : G.Hex(0xDDDCEC), ink, dim, 18f, u, label);
			}

			G.Fill(new Rect(0f, 0f, W, H), bg);
			Slope(new Rect(W - 620f, H - 560f, 620f, 560f), false, dark ? G.Hex(0x1E1D2F) : G.Hex(0xE9E7F5));
			Slope(new Rect(0f, H - 300f, 420f, 300f), true, dark ? G.Hex(0x1D1C2D) : G.Hex(0xEBE9F6));
			if (!portrait)
			{
				G.Fill(new Rect(0f, 0f, W, 168f), head);
				Picture(56f, 48f, 352f);
				T(452f, 28f, 780f, 76f, 60f, Face.Heavy, headInk, f.Title);
				T(452f, 106f, 780f, 34f, 23f, Face.Plain, headDim, f.Credit);
				Pill(f, 1324f, 34f, 220f, 58f, 29f, 29f);
				T(1200f, 106f, 344f, 34f, 22f, Face.Plain, headDim, f.When, Right);
				T(446f, 186f, 720f, 124f, 118f, Face.Heavy, ink, p.Score.ToString("N0"));
				Caps(452f, 324f, 84f, 50f);
				Runs(1144f, 214f, 400f, 46f, Right, new Run("最大连击", 24f, Face.Medium, dim), new Run(p.MaxCombo.ToString(), 34f, Face.Heavy, ink, 14f));
				T(1144f, 264f, 400f, 38f, 24f, Face.Bold, ac, string.Join("　", Marks(f)), Right);
				if (notes)
				{
					G.Round(new Rect(56f, 442f, 430f, 334f), 18f, panel);
					Rows(84f, 452f, 374f, 314f, 38f, false);
					G.Round(new Rect(510f, 442f, 1034f, 334f), 18f, panel);
					T(538f, 458f, 300f, 40f, 24f, Face.Bold, ink, "判定偏差");
					Runs(1100f, 458f, 416f, 40f, Right, FastLate(f, 22f, dim));
					Plot(538f, 508f, 978f, 208f, 1.5f, 18f);
					T(538f, 722f, 978f, 36f, 21f, Face.Medium, dim, Spread(f));
				}
				else
				{
					Runs(1100f, 344f, 444f, 44f, Right, FastLate(f, 24f, dim));
					G.Round(new Rect(56f, 442f, 1488f, 334f), 18f, panel);
					Rows(84f, 452f, 1432f, 314f, 38f, true);
				}
				float dw = DeckCards(56f, 802f, 66f, 10f, ac);
				if (p.Power > 0) Runs(dw > 0f ? 56f + dw + 22f : 56f, 802f, 420f, 66f, Left, new Run("综合力", 22f, Face.Medium, dim), new Run(p.Power.ToString("N0"), 34f, Face.Heavy, ink, 14f));
				NameBeside(1544f, 802f, 66f, 28f, ink, dim, 19f);
				return;
			}
			G.Fill(new Rect(0f, 0f, W, 196f), head);
			Picture(62f, 58f, 330f);
			T(440f, 36f, 588f, 80f, 62f, Face.Heavy, headInk, f.Title);
			T(440f, 120f, 588f, 36f, 24f, Face.Plain, headDim, f.Credit);
			Pill(f, 440f, 220f, 220f, 60f, 31f, 30f);
			DateAndMarks(f, 672f, 220f, 356f, 60f, 22f, dim, ac, Right, true);
			T(433f, 284f, 598f, 120f, 114f, Face.Heavy, ink, p.Score.ToString("N0"));
			Caps(440f, 422f, 84f, 50f);
			if (notes)
			{
				G.Round(new Rect(52f, 524f, 976f, 300f), 20f, panel);
				Rows(84f, 534f, 420f, 280f, 36f, false);
				(string name, int n)[] side = { ("最大连击", p.MaxCombo), ("物量", p.Judged), ("FAST", p.Fast), ("LATE", p.Late) };
				for (int i = 0; i < 4; i++)
				{
					T(600f, 534f + i * 70f, 200f, 70f, 26f, i < 2 ? Face.Medium : Face.Plain, dim, side[i].name);
					T(796f, 534f + i * 70f, 200f, 70f, 36f, Face.Heavy, ink, side[i].n.ToString(), Right);
				}
				G.Round(new Rect(52f, 846f, 976f, 324f), 20f, panel);
				T(84f, 862f, 300f, 44f, 26f, Face.Bold, ink, "判定偏差");
				T(500f, 862f, 496f, 44f, 23f, Face.Medium, dim, Spread(f), Right);
				Plot(84f, 918f, 912f, 232f, 1.6f, 20f);
			}
			else
			{
				G.Round(new Rect(52f, 524f, 976f, 400f), 20f, panel);
				Rows(84f, 534f, 912f, 380f, 38f, true);
				G.Round(new Rect(52f, 946f, 976f, 224f), 20f, panel);
				Figures(f, 72f, 1000f, 236f, 54f, 24f, ink, dim, 4, Centre);
			}
			DeckAndPower(f, 52f, 1204f, ac, ink, dim);
			NameBelow(1028f, 1206f, 32f, ink, dim, 50f, 20f);
		}
	}
}
