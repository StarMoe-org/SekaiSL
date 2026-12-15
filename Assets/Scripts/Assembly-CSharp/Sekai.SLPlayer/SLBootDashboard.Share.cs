using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using ReSekai;
using UnityEngine;
using G = ReSekai.ReSekaiGui;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The share card of one play: a picture (landscape 1600×900 or portrait 1080×1350) with the song, the score, the
	/// judgments, how far from AP / FC, the offsets (spread and along the song), the deck and the settings. It is drawn with
	/// the same GUI as the panel into a render texture and read back as a PNG; the dialog shows it before it is saved
	/// (Windows: a save dialog; Android: Pictures/SekaiSL, or the system share sheet).
	/// </summary>
	public partial class SLBootDashboard
	{
		private const string ShareFolder = "Pictures/SekaiSL";

		/// <summary>The play whose card the dialog shows, or null.</summary>
		private SLStats.Play shareFor;
		private bool sharePortrait = Application.isMobilePlatform;
		private Texture2D shareCard;
		private Texture2D shareJacket;
		private int shareJacketFor = -1;
		private bool shareDirty;
		private bool shareLoading;
		private string shareError;

		private readonly SLPlot shareHist = new SLPlot();

		/// <summary>Every card is drawn afresh (a new key for the plots).</summary>
		private int cardDraws;
		private readonly SLPlot shareSong = new SLPlot();

		private static readonly Color[] JudgeColors =
		{
			new Color32(0xC9, 0xA8, 0xFF, 0xFF), new Color32(0xFF, 0x7E, 0xB6, 0xFF), new Color32(0x6F, 0xD3, 0xA8, 0xFF),
			new Color32(0x8F, 0xA3, 0xC7, 0xFF), new Color32(0x5A, 0x61, 0x70, 0xFF)
		};

		private static readonly string[] JudgeNames = { "PERFECT", "GREAT", "GOOD", "BAD", "MISS" };

		private void OpenShare(SLStats.Play p)
		{
			shareFor = p;
			shareDirty = true;
			shareError = null;
			if (shareJacketFor != p.MusicId || shareJacket == null) LoadShareJacket(p.MusicId).Forget();
		}

		private void CloseShare()
		{
			shareFor = null;
			if (shareCard != null) Destroy(shareCard);
			shareCard = null;
		}

		/// <summary>The song's jacket (downloaded first when it is not cached); library charts have none.</summary>
		private async UniTaskVoid LoadShareJacket(int musicId)
		{
			shareLoading = true;
			try
			{
				MasterMusicAll m = Master.GetMasterMusicAll(musicId);
				string asset = m?.music?.assetbundleName;
				if (string.IsNullOrEmpty(asset)) return;
				string bundle = AssetBundleNames.GetMusicJacketName(asset);
				if (!SLSongs.TryAsset(bundle, asset, out shareJacket))
				{
					List<string> missing = SLCdn.GetMissingBundles(new List<string> { bundle });
					if (missing.Count > 0) await SLCdn.DownloadBundlesAsync(missing, null, CancellationToken.None);
					shareJacket = CP.SingletonMonoBehaviour<AssetManager>.Instance.LoadAssetBundle<Texture2D>(bundle, asset);
				}
				shareJacketFor = musicId;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				shareJacket = null;
			}
			finally
			{
				shareLoading = false;
				shareDirty = true;
			}
		}

		/// <summary>
		/// Renders a waiting card at the start of a repaint, outside every group and scroll view (the card is drawn in its own
		/// pixels into a render texture).
		/// </summary>
		private void RenderShareIfNeeded()
		{
			if (shareFor == null || !shareDirty || shareLoading || Event.current.type != EventType.Repaint) return;
			shareDirty = false;
			try
			{
				if (shareCard != null) Destroy(shareCard);
				shareCard = RenderShareCard(shareFor, sharePortrait);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				shareError = "生成失败：" + ex.Message;
			}
		}

		/// <summary>
		/// The card as a texture. The GUI draws one unit per pixel of the active render texture but clips to the screen, so
		/// the card is drawn in tiles no larger than the screen (each moved into place, the last ones overlapping the
		/// previous) and read back piece by piece.
		/// </summary>
		internal Texture2D RenderShareCard(SLStats.Play p, bool portrait)
		{
			int w = portrait ? 1080 : 1600, h = portrait ? 1350 : 900;
			int tw = Mathf.Min(w, Screen.width), th = Mathf.Min(h, Screen.height);
			CardFacts f = Facts(p);
			cardDraws++;
			var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
			RenderTexture rt = RenderTexture.GetTemporary(tw, th, 0, RenderTextureFormat.ARGB32);
			RenderTexture prev = RenderTexture.active;
			G.Begin();
			try
			{
				RenderTexture.active = rt;
				// The card is a picture of its own with its own dark design: drawn in the dark palette of before 12-15, whatever
				// the panel around it uses (G.Begin above starts every pass light, so the scope opens after it).
				using (G.Dark())
				{
					for (int y = 0; y < h; y += th)
					{
						for (int x = 0; x < w; x += tw)
						{
							int tx = Mathf.Min(x, w - tw), ty = Mathf.Min(y, h - th);
							GL.Clear(true, true, new Color(0.035f, 0.047f, 0.075f, 1f));
							GUI.matrix = Matrix4x4.Translate(new Vector3(-tx, -ty, 0f));
							DrawShareCard(f, portrait, w, h);
							tex.ReadPixels(new Rect(0f, 0f, tw, th), tx, h - ty - th);
						}
					}
				}
				tex.Apply();
				return tex;
			}
			catch
			{
				Destroy(tex);
				throw;
			}
			finally
			{
				G.End();
				RenderTexture.active = prev;
				RenderTexture.ReleaseTemporary(rt);
			}
		}

		// ------------------------------------------------------------------ the card

		private sealed class CardFacts
		{
			public string Title, Credit, Difficulty, When, Clear, Settings, Footer;
			public Color DiffColor;
			public int Level, Notes;
			public SLStats.Play Play;
			public SLTiming.Data Timing;
			public List<int> Offsets;
			public SLTiming.Summary Sum;
			public bool JudgeCard;
		}

		private CardFacts Facts(SLStats.Play p)
		{
			var f = new CardFacts { Play = p };
			MusicDifficulty d = CP.TextUtility.StringToEnum(p.Difficulty, MusicDifficulty.none);
			MasterMusicAll m = Master.GetMasterMusicAll(p.MusicId);
			SLCharts.Entry chart = p.ChartId != null ? SLCharts.Find(p.ChartId) : null;
			f.Title = p.ChartId != null ? chart?.Title ?? "谱面" : m?.music?.title ?? ("#" + p.MusicId);
			f.Credit = p.ChartId != null ? "自制谱面" + (m?.music != null ? " · 原曲 " + m.music.title : string.Empty) : m?.music != null ? Credits(m.music) : string.Empty;
			f.Difficulty = DifficultyLabel(d);
			f.DiffColor = DifficultyColor(d);
			f.Level = m != null && m.ExistDifficulty(d) ? m.GetPlayLevelByDifficulty(d) : 0;
			f.Notes = p.Judged;
			f.When = DateTimeOffset.FromUnixTimeMilliseconds(p.At).LocalDateTime.ToString("yyyy-MM-dd HH:mm");
			f.Clear = p.AllPerfect ? "ALL PERFECT" : p.FullCombo ? "FULL COMBO" : "CLEAR";
			f.Timing = SLStats.Timing(p);
			f.Offsets = f.Timing?.O.Where(o => o != SLTiming.None).ToList() ?? new List<int>();
			f.Sum = SLTiming.Summarize(f.Offsets);
			f.JudgeCard = p.Skills != null && p.Skills.Any(id => SkillKind(Master.GetMasterSkill(id)) == "判卡");
			var parts = new List<string> { "v" + (string.IsNullOrEmpty(p.App) ? Application.version : p.App), PlatformName(p.Platform) };
			if (p.V >= 2) parts.Add($"音符速度 {p.NoteSpeed:0.##} · 判定时机 {p.TimingAdjust:0.##} · {(p.Mirror ? "镜像" : "不镜像")}");
			f.Settings = string.Join(" · ", parts.Where(s => !string.IsNullOrEmpty(s)));
			f.Footer = "本地练习成绩 · 不是官方记录";
			return f;
		}

		private static string PlatformName(string platform)
		{
			if (string.IsNullOrEmpty(platform)) return null;
			if (platform.StartsWith("Windows", StringComparison.Ordinal)) return "Windows";
			if (platform.StartsWith("OSX", StringComparison.Ordinal)) return "macOS";
			if (platform.StartsWith("WebGL", StringComparison.Ordinal)) return "网页";
			return platform;
		}

		private void DrawShareCard(CardFacts f, bool portrait, int w, int h)
		{
			Rect full = new Rect(0f, 0f, w, h);
			G.Fill(full, new Color32(0x0B, 0x0F, 0x18, 0xFF));
			G.Glow(new Rect(-w * 0.35f, -h * 0.55f, w * 1.0f, h * 1.0f), G.Accent(0.16f));
			G.Glow(new Rect(w * 0.55f, h * 0.55f, w * 0.9f, h * 0.9f), new Color(0.79f, 0.66f, 1f, 0.1f));
			if (portrait) DrawCardPortrait(f, w, h);
			else DrawCardLandscape(f, w, h);
		}

		private void DrawCardLandscape(CardFacts f, int w, int h)
		{
			SLStats.Play p = f.Play;
			const float pad = 56f;
			DrawJacket(new Rect(pad, 48f, 300f, 300f), f);
			float x = pad + 340f, right = w - pad;
			DrawClearTag(new Rect(right - 240f, 56f, 240f, 40f), f, TextAnchor.MiddleRight);
			G.Line(new Rect(x, 44f, right - x - 260f, 72f), f.Title, 52, G.TextColor, true);
			G.Line(new Rect(x, 120f, right - x, 28f), f.Credit, 19, G.TextDim);
			float dx = DrawDifficultyPill(new Rect(x, 168f, 0f, 40f), f, 22);
			G.Text(new Rect(x + dx + 18f, 168f, 600f, 40f), $"物量 {f.Notes}　{f.When}", 18, G.TextDim);
			G.Text(new Rect(x, 236f, 200f, 22f), "SCORE", 15, G.TextFaint);
			G.Text(new Rect(x - 4f, 254f, 700f, 96f), p.Score.ToString("N0"), 84, G.TextColor, true, TextAnchor.MiddleLeft, false, ReSekaiFont.Display);
			DrawChips(new Rect(x + 520f, 296f, right - x - 520f, 40f), f, 18, TextAnchor.MiddleRight);

			DrawJudgmentPanel(new Rect(pad, 378f, 520f, 300f), f, 19f, 36f);
			DrawOffsetPanel(new Rect(pad + 548f, 378f, right - pad - 548f, 300f), f, 330f);
			DrawDeckRow(new Rect(pad, 700f, right - pad, 96f), f, false);
			DrawFooter(new Rect(pad, h - 78f, right - pad, 48f), f);
		}

		private void DrawCardPortrait(CardFacts f, int w, int h)
		{
			SLStats.Play p = f.Play;
			const float pad = 56f;
			float right = w - pad;
			DrawJacket(new Rect(pad, 56f, 260f, 260f), f);
			float x = pad + 294f;
			DrawClearTag(new Rect(x, 64f, 240f, 36f), f, TextAnchor.MiddleLeft);
			G.Line(new Rect(x, 110f, right - x, 64f), f.Title, 46, G.TextColor, true);
			G.Line(new Rect(x, 178f, right - x, 26f), f.Credit, 18, G.TextDim);
			float dx = DrawDifficultyPill(new Rect(x, 222f, 0f, 38f), f, 20);
			G.Line(new Rect(x + dx + 16f, 222f, right - x - dx - 16f, 38f), $"物量 {f.Notes}　{f.When}", 17, G.TextDim);
			G.Text(new Rect(pad, 352f, 200f, 22f), "SCORE", 15, G.TextFaint);
			G.Text(new Rect(pad - 4f, 370f, 640f, 100f), p.Score.ToString("N0"), 90, G.TextColor, true, TextAnchor.MiddleLeft, false, ReSekaiFont.Display);
			DrawChips(new Rect(pad + 560f, 420f, right - pad - 560f, 40f), f, 17, TextAnchor.MiddleRight);

			DrawJudgmentPanel(new Rect(pad, 500f, right - pad, 270f), f, 19f, 34f);
			DrawOffsetPanel(new Rect(pad, 790f, right - pad, 290f), f, 300f);
			DrawDeckRow(new Rect(pad, 1100f, right - pad, 130f), f, true);
			DrawFooter(new Rect(pad, h - 82f, right - pad, 48f), f);
		}

		private void DrawJacket(Rect r, CardFacts f)
		{
			if (shareJacket != null && shareJacketFor == f.Play.MusicId && f.Play.ChartId == null)
			{
				G.Round(new Rect(r.x - 1f, r.y - 1f, r.width + 2f, r.height + 2f), 19f, new Color(1f, 1f, 1f, 0.08f));
				GUI.DrawTexture(r, shareJacket, ScaleMode.ScaleAndCrop, true, 0f, Color.white, 0f, 18f);
				return;
			}
			G.Round(r, 18f, G.Raised);
			ReSekaiIcons.Draw(r, ReSekaiIcon.Music, G.TextFaint, r.width * 0.3f);
		}

		private static void DrawClearTag(Rect r, CardFacts f, TextAnchor anchor)
		{
			int size = Mathf.RoundToInt(r.height * 0.52f);
			float tw = G.Measure(f.Clear, size, true, ReSekaiFont.Display) + 36f;
			Rect tag = new Rect(anchor == TextAnchor.MiddleRight ? r.xMax - tw : r.x, r.y, tw, r.height);
			Color fill = f.Play.AllPerfect ? new Color32(0xE4, 0xCC, 0xFF, 0xFF) : f.Play.FullCombo ? new Color32(0xFF, 0xD7, 0x8A, 0xFF) : G.Raised;
			G.Round(tag, r.height * 0.32f, fill);
			if (!f.Play.FullCombo) G.RoundOutline(tag, r.height * 0.32f, 1f, G.HairlineStrong);
			G.Text(tag, f.Clear, size, f.Play.FullCombo ? new Color32(0x1A, 0x12, 0x24, 0xFF) : G.TextColor, true, TextAnchor.MiddleCenter, false, ReSekaiFont.Display);
		}

		/// <summary>The difficulty and level in its colour; returns its width.</summary>
		private static float DrawDifficultyPill(Rect r, CardFacts f, int size)
		{
			string text = f.Difficulty + (f.Level > 0 ? "  Lv " + f.Level : string.Empty);
			float tw = G.Measure(text, size, true, ReSekaiFont.Display) + 28f;
			Rect pill = new Rect(r.x, r.y, tw, r.height);
			G.Round(pill, 10f, f.DiffColor);
			G.Text(pill, text, size, new Color32(0x0A, 0x0D, 0x12, 0xFF), true, TextAnchor.MiddleCenter, false, ReSekaiFont.Display);
			return tw;
		}

		/// <summary>离 AP, 离 FC, the speed when not 1×, and 含判卡 when a skill raised judgments.</summary>
		private static void DrawChips(Rect r, CardFacts f, int size, TextAnchor anchor)
		{
			SLStats.Play p = f.Play;
			var chips = new List<(string text, Color ink, Color edge)>
			{
				(p.ApLoss == 0 ? "离 AP 0" : "离 AP −" + p.ApLoss, G.TextColor, G.HairlineStrong),
				("离 FC " + p.FcLoss, G.TextColor, G.HairlineStrong)
			};
			if (!Mathf.Approximately(p.Speed, 1f) && p.Speed > 0f) chips.Add(($"×{p.Speed:0.##} 速度", G.AccentColor, G.Accent(0.5f)));
			if (f.JudgeCard) chips.Add(("含判卡", new Color32(0xFF, 0xCF, 0x8A, 0xFF), new Color(1f, 0.7f, 0.35f, 0.55f)));
			float gap = 10f;
			float[] widths = chips.Select(c => G.Measure(c.text, size, true) + 30f).ToArray();
			float total = widths.Sum() + gap * (chips.Count - 1);
			float x = anchor == TextAnchor.MiddleRight ? r.xMax - total : r.x;
			for (int i = 0; i < chips.Count; i++)
			{
				Rect c = new Rect(x, r.y, widths[i], r.height);
				G.Round(c, r.height / 2f, G.Raised);
				G.RoundOutline(c, r.height / 2f, 1f, chips[i].edge);
				G.Text(c, chips[i].text, size, chips[i].ink, true, TextAnchor.MiddleCenter);
				x += widths[i] + gap;
			}
		}

		private static void CardPanel(Rect r)
		{
			G.Round(r, 18f, new Color(1f, 1f, 1f, 0.035f));
			G.RoundOutline(r, 18f, 1f, new Color(1f, 1f, 1f, 0.08f));
		}

		private static void DrawJudgmentPanel(Rect r, CardFacts f, float size, float rowH)
		{
			CardPanel(r);
			SLStats.Play p = f.Play;
			int[] counts = { p.Perfect, p.Great, p.Good, p.Bad, p.Miss };
			int total = Mathf.Max(1, p.Judged);
			float x = r.x + 26f, y = r.y + 20f, nameW = size * 6.2f, numW = size * 3.4f;
			float barX = x + nameW + 10f, barW = r.xMax - 26f - numW - 14f - barX;
			for (int i = 0; i < 5; i++)
			{
				Rect row = new Rect(x, y + i * (rowH + 6f), r.width - 52f, rowH);
				G.Text(new Rect(row.x, row.y, nameW, rowH), JudgeNames[i], Mathf.RoundToInt(size), JudgeColors[i], true, TextAnchor.MiddleLeft, false, ReSekaiFont.Display);
				Rect track = new Rect(barX, row.center.y - rowH * 0.2f, barW, rowH * 0.4f);
				G.Round(track, track.height / 2f, new Color(1f, 1f, 1f, 0.05f));
				if (counts[i] > 0) G.Round(new Rect(track.x, track.y, Mathf.Max(track.height, track.width * counts[i] / total), track.height), track.height / 2f, JudgeColors[i]);
				G.Text(new Rect(row.xMax - numW, row.y, numW, rowH), counts[i].ToString(), Mathf.RoundToInt(size * 1.15f), G.TextColor, true, TextAnchor.MiddleRight, false, ReSekaiFont.Display);
			}
			float by = y + 5f * (rowH + 6f) + 2f;
			int small = Mathf.RoundToInt(size * 0.86f);
			// Three notes on one line: the outer two at the ends, the middle one centred in what they leave (measured: with the
			// interface's own fonts the three no longer fit thirds of the line, and the middle one ran into the last).
			string comboNote = $"最大连击 {p.MaxCombo}", rateNote = $"PERFECT 率 {p.PerfectRate:P1}", leanNote = $"FAST {p.Fast} · LATE {p.Late}";
			float lineWidth = r.width - 52f;
			float comboEnd = x + G.Measure(comboNote, small), leanStart = x + lineWidth - G.Measure(leanNote, small);
			G.Text(new Rect(x, by, lineWidth, 26f), comboNote, small, G.TextDim);
			G.Text(new Rect(comboEnd, by, Mathf.Max(0f, leanStart - comboEnd), 26f), rateNote, small, G.TextDim, false, TextAnchor.MiddleCenter);
			G.Text(new Rect(x, by, lineWidth, 26f), leanNote, small, G.TextDim, false, TextAnchor.MiddleRight);
		}

		private void DrawOffsetPanel(Rect r, CardFacts f, float histWidth)
		{
			CardPanel(r);
			float x = r.x + 24f, wInner = r.width - 48f;
			G.Text(new Rect(x, r.y + 16f, 200f, 28f), "判定偏差", 19, G.TextColor, true);
			SLTiming.Summary s = f.Sum;
			if (s.N == 0)
			{
				G.Text(new Rect(x, r.y + 60f, wInner, 28f), "这一局没有偏差记录", 16, G.TextFaint);
				return;
			}
			string line = $"{SLTiming.Lean(s.Mean)}　σ {s.Sd:0.0} ms　95% 置信区间 ±{s.Ci95:0.0} ms";
			G.Text(new Rect(x + 120f, r.y + 16f, wInner - 120f, 28f), line, 16, s.Mean >= 0f ? FastColor : LateColor, true, TextAnchor.MiddleRight);
			float ly = r.y + 52f;
			float lx = x;
			bool curves = OffsetCurves;
			var legend = curves
				? new[] { (JudgeColors[0], "PERFECT"), (JudgeColors[1], "GREAT"), (JudgeColors[2], "GOOD"), (JudgeColors[3], "BAD"), (G.CutColor, "MISS"), (G.TextColor, "平均"), (new Color(1f, 1f, 1f, 0.2f), "±σ") }
				: new[] { (FastColor, "按早"), (LateColor, "按晚"), (JustColor, "正好"), (G.TextColor, "平均"), (new Color(1f, 1f, 1f, 0.2f), "95% 的音符"), (G.CutColor, "MISS") };
			foreach ((Color c, string name) in legend)
			{
				G.Round(new Rect(lx, ly + 5f, 10f, 10f), 3f, c);
				G.Text(new Rect(lx + 15f, ly, 120f, 20f), name, 13, G.TextDim);
				lx += 15f + G.Measure(name, 13) + 16f;
			}
			float top = r.y + 84f, chartH = r.height - 84f - 22f;
			float range = Mathf.Clamp(Mathf.Ceil((Mathf.Abs(s.Mean) + 3f * s.Sd) / 10f) * 10f, 40f, 150f);
			if (curves)
			{
				// The 曲线 style, as the 统计 page shows it: the spread upright on the time chart's offset axis.
				const float labelW = 64f;
				Rect dens = new Rect(x + labelW, top, histWidth * 0.6f, chartH - 22f);
				DrawCardCurves(dens, new Rect(dens.xMax + 16f, top, x + wInner - dens.xMax - 16f, chartH - 22f), f, range);
				return;
			}
			Rect hist = new Rect(x, top, histWidth, chartH - 22f);
			Rect song = new Rect(x + histWidth + 26f, top, wInner - histWidth - 26f, chartH - 22f);
			DrawCardHistogram(hist, f, range);
			DrawCardSong(song, f, range);
		}

		private void DrawCardHistogram(Rect r, CardFacts f, float range)
		{
			float binMs = Mathf.Max(2f, Mathf.Ceil(range * 2f / 36f));
			int bins = Mathf.CeilToInt(range * 2f / binMs);
			var counts = new int[bins];
			foreach (int o in f.Offsets)
			{
				int b = Mathf.FloorToInt((o + range) / binMs);
				if (b >= 0 && b < bins) counts[b]++;
			}
			int max = Mathf.Max(1, counts.Max());
			if (!shareHist.Begin(r, "card|" + cardDraws, 1f))
			{
				shareHist.Draw(r);
				DrawHistLabels(r, range);
				return;
			}
			float W = r.width, H = r.height;
			Func<float, float> X = ms => (ms + range) / (range * 2f) * W;
			DrawWindowBands(shareHist, X, -range, range, H, false);
			SLTiming.Summary s = f.Sum;
			shareHist.Box(X(s.Mean - 1.96f * s.Sd), 0f, X(s.Mean + 1.96f * s.Sd), H, new Color(1f, 1f, 1f, 0.06f));
			float bw = W / bins;
			for (int i = 0; i < bins; i++)
			{
				if (counts[i] == 0) continue;
				float bh = Mathf.Max(2f, H * counts[i] / max);
				shareHist.Box(i * bw + 1f, H - bh, (i + 1) * bw - 1f, H, OffsetColor(-range + (i + 0.5f) * binMs));
			}
			shareHist.Box(X(0f) - 0.5f, 0f, X(0f) + 0.5f, H, new Color(1f, 1f, 1f, 0.25f));
			shareHist.Box(X(s.Mean) - 1.5f, 0f, X(s.Mean) + 1.5f, H, G.TextColor);
			shareHist.Apply();
			shareHist.Draw(r);
			DrawHistLabels(r, range);
		}

		private void DrawCardCurves(Rect dens, Rect song, CardFacts f, float range)
		{
			SLTiming.Data t = f.Timing;
			var d = new StatsData { Key = "card", Notes = t != null ? new List<SLTiming.Data> { t } : new List<SLTiming.Data>() };
			if (t?.E != null) d.Events.AddRange(t.E.Where(x => x != null && x.Length >= 2).Select(x => (x[0] / 1000f, x[1])));
			Smooth(d);
			float end = Mathf.Max(1f, d.End);
			string key = "card|curves|" + cardDraws;
			if (shareHist.Begin(dens, key, 1f))
			{
				PaintDensity(shareHist, dens.width, dens.height, range, f.Offsets, null, f.Sum, null);
				shareHist.Apply();
			}
			shareHist.Draw(dens);
			if (shareSong.Begin(song, key, 1f))
			{
				PaintSong(shareSong, d, 0f, end, song.width, song.height, range, true, 2.6f, 2.5f);
				shareSong.Apply();
			}
			shareSong.Draw(song);
			float h8 = dens.height - 8f;
			foreach ((float y, string text) in new[] { (0f, $"早 {range:0}"), (h8 / 2f, "0"), (h8, $"晚 {range:0}") })
			{
				G.Text(new Rect(dens.x - 70f, dens.y + y - 10f, 62f, 20f), text, 14, G.TextFaint, false, TextAnchor.MiddleRight, false, ReSekaiFont.Mono);
			}
			DensityLabels(dens, range, f.Sum, null, f.Play.Miss, 14);
			DrawSongLabels(song, end);
		}

		private static void DrawHistLabels(Rect r, float range)
		{
			CardAxis(r, r.x, $"晚 {range:0} ms", TextAnchor.UpperLeft);
			CardAxis(r, r.center.x, "0", TextAnchor.UpperCenter);
			CardAxis(r, r.xMax, $"早 {range:0} ms", TextAnchor.UpperRight);
		}

		private void DrawCardSong(Rect r, CardFacts f, float range)
		{
			SLTiming.Data t = f.Timing;
			var d = new StatsData { Key = "card", Notes = t != null ? new List<SLTiming.Data> { t } : new List<SLTiming.Data>() };
			Smooth(d);
			float end = Mathf.Max(1f, d.End);
			if (!shareSong.Begin(r, "card|" + cardDraws, 1f))
			{
				shareSong.Draw(r);
				DrawSongLabels(r, end);
				return;
			}
			float W = r.width, H = r.height;
			Func<float, float> X = sec => sec / end * W;
			Func<float, float> Y = ms => (1f - (Mathf.Clamp(ms, -range, range) + range) / (range * 2f)) * (H - 8f) + 2f;
			DrawWindowBands(shareSong, Y, -range, range, W, true);
			int cols = Mathf.Max(2, Mathf.RoundToInt(W));
			var means = new float[cols];
			var weights = new float[cols];
			for (int c = 0; c < cols; c++)
			{
				var v = SmoothAt(d, (c + 0.5f) / cols * end);
				means[c] = v.mean;
				weights[c] = v.weight;
				if (v.weight >= 3f) shareSong.Box(c, Y(v.hi), c + 1, Y(v.lo), new Color(1f, 1f, 1f, 0.08f));
			}
			shareSong.Box(0f, Y(0f) - 0.5f, W, Y(0f) + 0.5f, new Color(1f, 1f, 1f, 0.22f));
			if (t != null)
			{
				for (int i = 0; i < t.Count; i++)
				{
					float x = X(t.T[i] / 1000f);
					if (t.O[i] == SLTiming.None)
					{
						if (t.R[i] == 0) shareSong.Box(x - 1f, H - 8f, x + 1f, H, G.CutColor);
						continue;
					}
					shareSong.Dot(x, Y(t.O[i]), 3f, OffsetColor(t.O[i], 0.8f));
				}
				foreach (int[] e in t.E)
				{
					if (e == null || e.Length < 2) continue;
					float x = X(e[0] / 1000f);
					if (e[1] == SLTiming.Pause) shareSong.Dashed(x, 0f, x, H, new Color(1f, 1f, 1f, 0.45f));
					else shareSong.Box(x - 1f, 0f, x + 1f, H, InterruptColor);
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
				if (last >= 0) shareSong.Line(last + 0.5f, Y(means[last]), c + 0.5f, Y(means[c]), G.TextColor, 2.5f);
				last = c;
			}
			shareSong.Apply();
			shareSong.Draw(r);
			DrawSongLabels(r, end);
		}

		private static void DrawSongLabels(Rect r, float end)
		{
			CardAxis(r, r.x, "0:00", TextAnchor.UpperLeft);
			CardAxis(r, r.center.x, Clock(end / 2f), TextAnchor.UpperCenter);
			CardAxis(r, r.xMax, Clock(end), TextAnchor.UpperRight);
		}

		/// <summary>An axis label under a card chart (larger than the panel's: the picture is viewed scaled down).</summary>
		private static void CardAxis(Rect plot, float x, string text, TextAnchor anchor)
		{
			const float w = 160f;
			float left = anchor == TextAnchor.UpperLeft ? x : anchor == TextAnchor.UpperRight ? x - w : x - w / 2f;
			G.Text(new Rect(left, plot.yMax + 4f, w, 20f), text, 14, G.TextFaint, false, anchor, false, ReSekaiFont.Mono);
		}

		private void DrawDeckRow(Rect r, CardFacts f, bool portrait)
		{
			SLStats.Play p = f.Play;
			float labelW = portrait ? 0f : 220f;
			Rect skills = portrait ? new Rect(r.x, r.y + 50f, r.width, r.height - 50f) : new Rect(r.x + labelW + 24f, r.y, r.width - labelW - 24f, r.height);
			if (portrait)
			{
				G.Text(new Rect(r.x, r.y, 140f, 40f), "卡组综合力", 15, G.TextFaint);
				G.Text(new Rect(r.x + 110f, r.y, 400f, 40f), p.Power > 0 ? p.Power.ToString("N0") : "—", 32, G.TextColor, true, TextAnchor.MiddleLeft, false, ReSekaiFont.Display);
			}
			else
			{
				G.Text(new Rect(r.x, r.y + 14f, labelW, 22f), "卡组综合力", 15, G.TextFaint);
				G.Text(new Rect(r.x, r.y + 36f, labelW, 48f), p.Power > 0 ? p.Power.ToString("N0") : "—", 38, G.TextColor, true, TextAnchor.MiddleLeft, false, ReSekaiFont.Display);
			}
			if (p.Skills == null || p.Skills.Length == 0)
			{
				G.Text(skills, "这一局没有记下卡组（旧版本的记录）", 15, G.TextFaint);
				return;
			}
			int n = p.Skills.Length;
			float gap = 12f, cw = (skills.width - gap * (n - 1)) / n;
			for (int i = 0; i < n; i++)
			{
				MasterSkill skill = Master.GetMasterSkill(p.Skills[i]);
				int level = p.Levels != null && i < p.Levels.Length ? p.Levels[i] : 0;
				Rect c = new Rect(skills.x + i * (cw + gap), skills.y, cw, skills.height);
				G.Round(c, 14f, G.Raised);
				G.RoundOutline(c, 14f, 1f, i == 0 ? G.Accent(0.45f) : new Color(1f, 1f, 1f, 0.08f));
				G.Text(new Rect(c.x + 14f, c.y + 10f, c.width - 28f, 24f), SkillKind(skill) + (i == 0 ? "  队长" : string.Empty), 16, G.TextColor, true);
				if (level > 0) G.Text(new Rect(c.x + 14f, c.y + 10f, c.width - 28f, 24f), "Lv " + level, 14, G.TextDim, false, TextAnchor.MiddleRight, false, ReSekaiFont.Display);
				// The skill's words in the size that fits the tile whole (the portrait card's tiles are narrow): never cut by its edge.
				string words = SLDeck.Describe(skill, Mathf.Max(1, level));
				Rect wordsRect = new Rect(c.x + 14f, c.y + 38f, c.width - 28f, c.height - 46f);
				int wordsSize = 12;
				while (wordsSize > 9 && G.ParagraphHeight(words, wordsSize, wordsRect.width) > wordsRect.height + 0.5f) wordsSize--;
				if (G.ParagraphHeight(words, wordsSize, wordsRect.width) > wordsRect.height + 0.5f) G.Line(new Rect(wordsRect.x, wordsRect.y, wordsRect.width, 20f), words, wordsSize, G.TextDim);
				else G.Paragraph(wordsRect, words, wordsSize, G.TextDim);
			}
		}

		private static void DrawFooter(Rect r, CardFacts f)
		{
			Rect logo = new Rect(r.x, r.y + 4f, 40f, 40f);
			G.Round(logo, 12f, G.AccentColor);
			G.Text(logo, "SL", 16, new Color32(0x06, 0x10, 0x18, 0xFF), true, TextAnchor.MiddleCenter, false, ReSekaiFont.Display);
			G.Text(new Rect(r.x + 52f, r.y + 2f, 300f, 24f), "SekaiSL", 18, G.TextColor, true);
			G.Text(new Rect(r.x + 52f, r.y + 24f, 400f, 20f), f.Footer, 13, G.TextFaint);
			G.Line(new Rect(r.x + 420f, r.y + 10f, r.width - 420f, 28f), f.Settings, 14, G.TextFaint, false, TextAnchor.MiddleRight);
		}

		// ------------------------------------------------------------------ the dialog

		/// <summary>The card's dialog over the page: the picture, landscape / portrait, save (and share on Android).</summary>
		private void DrawShareDialog()
		{
			Rect full = G.Area;
			float w = Mathf.Min(980f, full.width - 32f), h = Mathf.Min(720f, full.height - 32f);
			Rect panel = new Rect(full.center.x - w / 2f, full.center.y - h / 2f, w, h);
			Event e = Event.current;
			if (e.type == EventType.MouseDown && !panel.Contains(e.mousePosition))
			{
				CloseShare();
				e.Use();
				return;
			}
			G.FloatingPanel(panel, 20f);
			G.Text(new Rect(panel.x + 20f, panel.y, 300f, 52f), "分享成绩", 16, G.TextColor, true);
			if (G.Button(new Rect(panel.xMax - 48f, panel.y + 10f, 36f, 32f), null, ReSekaiIcon.Close, G.Look.Ghost, false, "关闭"))
			{
				CloseShare();
				return;
			}
			const float barH = 56f;
			Rect view = new Rect(panel.x + 16f, panel.y + 52f, panel.width - 32f, panel.height - 52f - barH - 8f);
			if (shareCard != null)
			{
				float k = Mathf.Min(view.width / shareCard.width, view.height / shareCard.height);
				Rect pic = new Rect(view.center.x - shareCard.width * k / 2f, view.center.y - shareCard.height * k / 2f, shareCard.width * k, shareCard.height * k);
				if (e.type == EventType.Repaint) GUI.DrawTexture(pic, shareCard, ScaleMode.StretchToFill, false);
			}
			else
			{
				G.Text(view, shareError ?? "正在生成…", 14, G.TextDim, false, TextAnchor.MiddleCenter);
			}
			Rect bar = new Rect(panel.x + 16f, panel.yMax - barH, panel.width - 32f, barH - 12f);
			int picked = G.Segmented(new Rect(bar.x, bar.y + 4f, Mathf.Min(220f, bar.width * 0.4f), bar.height - 8f), new[] { "横版", "竖版" }, sharePortrait ? 1 : 0, 13);
			if (picked >= 0 && picked != (sharePortrait ? 1 : 0))
			{
				sharePortrait = picked == 1;
				shareDirty = true;
			}
			GUI.enabled = shareCard != null;
			float bw = 120f;
			if (SLAndroidFiles.Active && SLAndroidFiles.Shared)
			{
				if (G.Button(new Rect(bar.xMax - bw, bar.y, bw, bar.height), "分享", ReSekaiIcon.Upload, G.Look.Accent)) SaveShareCard(true);
				if (G.Button(new Rect(bar.xMax - bw * 2f - 10f, bar.y, bw, bar.height), "保存到相册", ReSekaiIcon.Download, G.Look.Panel)) SaveShareCard(false);
			}
			else if (G.Button(new Rect(bar.xMax - bw, bar.y, bw, bar.height), "保存图片", ReSekaiIcon.Download, G.Look.Accent))
			{
				SaveShareCard(false);
			}
			GUI.enabled = true;
		}

		private string ShareFileName(SLStats.Play p) =>
			$"SekaiSL-{p.Key.Replace(':', '-')}-{DateTimeOffset.FromUnixTimeMilliseconds(p.At).LocalDateTime:yyyyMMdd-HHmm}-{(sharePortrait ? "竖" : "横")}.png";

		private void SaveShareCard(bool share)
		{
			if (shareCard == null || shareFor == null) return;
			string name = ShareFileName(shareFor);
			string error = null, path = null;
			try
			{
				byte[] png = shareCard.EncodeToPNG();
				if (SLFileDialog.Supported)
				{
					path = SLFileDialog.SavePng(name);
					if (path == null) return;
					File.WriteAllBytes(path, png);
				}
				else
				{
					path = Path.Combine(SLCharts.ExportDir, name);
					Directory.CreateDirectory(SLCharts.ExportDir);
					File.WriteAllBytes(path, png);
					if (SLAndroidFiles.Active) path = share ? SLAndroidFiles.Share(path, ShareFolder, "image/png") : SLAndroidFiles.Publish(path, ShareFolder, "image/png");
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				error = "保存失败：" + ex.Message;
			}
			launcher.Status = error ?? (share ? "已保存并打开分享：" : "已保存：") + path;
			if (error == null && !SLFileDialog.Supported && !SLAndroidFiles.Active) SLFileDialog.OpenFolder(SLCharts.ExportDir);
		}

		/// <summary>
		/// The remote control's stats share: opens the dialog for a play and returns its card as PNG once drawn (the card is
		/// drawn by OnGUI, so this waits for a repaint); <paramref name="close"/> shuts the dialog afterwards.
		/// </summary>
		internal System.Collections.IEnumerator RemoteShare(SLStats.Play p, bool portrait, bool close, Action<byte[], string> done)
		{
			sharePortrait = portrait;
			OpenShare(p);
			float until = Time.realtimeSinceStartup + 60f;
			while ((shareDirty || shareLoading || shareCard == null) && shareError == null && Time.realtimeSinceStartup < until) yield return null;
			byte[] png = shareCard != null ? shareCard.EncodeToPNG() : null;
			string error = shareError ?? (png == null ? "生成超时" : null);
			if (close) CloseShare();
			done(png, error);
		}
	}
}
