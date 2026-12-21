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
	/// The design of the share card, made like the app's own pages: light or dark, landscape 1600×900 or portrait 1080×1350.
	/// Everything is placed in the card's pixels. A play without note offsets (before 2026-12-06) shows its judgments as
	/// bars. No cards and no characters: in SekaiSL one sets skills, nobody picks a character.
	/// </summary>
	public partial class SLBootDashboard
	{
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

		/// <summary>The difficulty as a ground behind text, and the text on it.</summary>
		private static (Color ground, Color ink) DifficultyField(MusicDifficulty d)
		{
			switch (d)
			{
				case MusicDifficulty.easy: return (G.Hex(0x0E9F57), Color.white);
				case MusicDifficulty.normal: return (G.Hex(0x1A8BC0), Color.white);
				case MusicDifficulty.hard: return (G.Hex(0xFFC21A), G.Hex(0x3D2F00));
				case MusicDifficulty.master: return (G.Hex(0xA146CC), Color.white);
				case MusicDifficulty.append: return (G.Hex(0xDD68B0), Color.white);
				default: return (G.Hex(0xE6446F), Color.white);
			}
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

		// ------------------------------------------------------------------ the parts

		/// <summary>AP or AP-3, FC or FC-1: never a minus without a number.</summary>
		private static string ApText(SLStats.Play p) => p.ApLoss == 0 ? "AP" : "AP-" + p.ApLoss;

		private static string FcText(SLStats.Play p) => p.FcLoss == 0 ? "FC" : "FC-" + p.FcLoss;

		/// <summary>Picture of the song, or the music sign on <paramref name="ground"/> without one.</summary>
		private void Jacket(float x, float y, float s, float radius, Color ground, Color ink)
		{
			Rect r = new Rect(x, y, s, s);
			if (shareJacket != null)
			{
				GUI.DrawTexture(r, shareJacket, ScaleMode.ScaleAndCrop, true, 0f, Color.white, 0f, radius);
				return;
			}
			G.Round(r, radius, ground);
			ReSekaiIcons.Draw(r, ReSekaiIcon.Music, ink, s * 0.3f);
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

		private static string PillText(CardFacts f) => f.Difficulty + (f.Level > 0 ? " " + f.Level : string.Empty);

		private static void Pill(CardFacts f, float x, float y, float w, float h, float size, float radius)
		{
			(Color ground, Color ink) = DifficultyField(f.Rank);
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

		// ------------------------------------------------------------------ the card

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

		private void DrawShareCard(CardFacts f, bool dark, bool portrait, float W, float H)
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
				if (p.Power > 0) Runs(56f, 802f, 420f, 66f, Left, new Run("综合力", 22f, Face.Medium, dim), new Run(p.Power.ToString("N0"), 34f, Face.Heavy, ink, 14f));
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
			if (p.Power > 0)
			{
				T(52f, 1208f, 300f, 48f, 38f, Face.Heavy, ink, p.Power.ToString("N0"));
				T(52f, 1258f, 300f, 32f, 20f, Face.Medium, dim, "综合力");
			}
			NameBelow(1028f, 1206f, 32f, ink, dim, 50f, 20f);
		}
	}
}
