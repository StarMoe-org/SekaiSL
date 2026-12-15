using ReSekai;
using UnityEngine;
using G = ReSekai.ReSekaiGui;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The live's offset panel (演奏设置 → 实时偏差面板): a small card low on the left (or right), beside the lanes, with the last
	/// notes' offsets as dots and their running mean; its edge turns blue when the recent notes are pressed early, orange
	/// when late. It only draws (no control, so it never takes a touch from the notes) and redraws its picture only when a
	/// note is judged.
	/// </summary>
	public sealed class SLLiveHud : MonoBehaviour
	{
		private const string PrefOn = "SL_LIVE_HUD";
		private const string PrefSide = "SL_LIVE_HUD_SIDE";

		/// <summary>Notes shown, and notes in the running mean.</summary>
		private const int Shown = 40, Recent = 16;

		/// <summary>Range of the offset axis (ms each way) and the mean beyond which the panel leans early or late.</summary>
		private const float Range = 60f, LeanMs = 8f;

		private static readonly Color FastColor = new Color32(0x3A, 0x9F, 0xD8, 0xFF);
		private static readonly Color LateColor = new Color32(0xD9, 0x74, 0x4A, 0xFF);
		private static readonly Color JustColor = new Color32(0x8A, 0x93, 0xA3, 0xFF);

		private static int on = -1, side = -1;

		public static bool On
		{
			get => (on < 0 ? on = PlayerPrefs.GetInt(PrefOn, 0) : on) == 1;
			set
			{
				on = value ? 1 : 0;
				PlayerPrefs.SetInt(PrefOn, on);
				PlayerPrefs.Save();
			}
		}

		/// <summary>0 = bottom left, 1 = bottom right.</summary>
		public static int Side
		{
			get => side < 0 ? side = Mathf.Clamp(PlayerPrefs.GetInt(PrefSide, 0), 0, 1) : side;
			set
			{
				side = Mathf.Clamp(value, 0, 1);
				PlayerPrefs.SetInt(PrefSide, side);
				PlayerPrefs.Save();
			}
		}

		private readonly SLPlot plot = new SLPlot();
		private float mean;
		private int counted;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Create()
		{
			var go = new GameObject("SLLiveHud") { hideFlags = HideFlags.HideAndDontSave };
			DontDestroyOnLoad(go);
			go.AddComponent<SLLiveHud>().useGUILayout = false;
		}

		private void OnGUI()
		{
			if (Event.current.type != EventType.Repaint || !On || SLLaunch.Auto || SLLaunch.InEditor || !SLKeys.LiveRunning) return;
			SLTiming.Data d = SLTiming.Live;
			G.Begin();
			try
			{
				// Over the live's picture: the slate palette (white text), whatever the frame. G.Begin starts every pass
				// light, so the scope opens after it.
				using var onSlate = G.Slate();
				// Read on a phone at arm's length: smaller there (its GUI unit is larger), nothing on it is touched.
				k = Application.isMobilePlatform ? 0.78f : 1f;
				Rect card = Place(G.Area, 200f * k, 96f * k, 16f);
				int pressed = Draw(card, d);
				bool leans = pressed >= 4 && Mathf.Abs(mean) > LeanMs;
				Color edge = leans ? mean > 0f ? FastColor : LateColor : G.OverlayEdge;
				G.RoundOutline(card, 12f, leans ? 2f : 1.5f, edge);
			}
			finally
			{
				G.End();
			}
		}

		/// <summary>Size factor of the card (smaller on a phone).</summary>
		private float k = 1f;

		/// <summary>
		/// Where the card goes: at the side, as low as it can be without reaching over the lanes. The lanes' outer edge runs on
		/// screen from the end of the judgment line (the outer judgment lane's edge, projected as SLKeys projects the lanes)
		/// up to where the lanes meet at the top middle; the card's bottom stops where that line is clear of its inner side.
		/// (The judgment positions live in the camera's near plane, so a second point "up the lane" cannot be projected.)
		/// Without the live's camera: the corner.
		/// </summary>
		private static Rect Place(Rect area, float w, float h, float margin)
		{
			bool left = Side == 0;
			float x = left ? area.x + margin : area.xMax - margin - w;
			float bottom = area.yMax - margin;
			Vector2[] p = Sekai.Live.LiveConfig.JudgmentPositions;
			Camera cam = Sekai.Core.CameraUtility.GetFrontCamera();
			if (cam != null && p != null && p.Length >= 12)
			{
				float half = Mathf.Abs(p[1].x - p[0].x) * 0.5f;
				float edgeX = left ? p[0].x - half : p[11].x + half;
				Vector2 j = G.ScreenToGui(cam.WorldToScreenPoint(new Vector3(edgeX, p[0].y, 0f)));
				var v = new Vector2(area.center.x, area.y);
				float inner = left ? x + w + 12f : x - 12f;
				bool clear = left ? inner < j.x : inner > j.x;
				if (!clear && Mathf.Abs(v.x - j.x) > 1f)
				{
					// The y where the edge line crosses the card's inner side; the card stays above it.
					float y = j.y + (inner - j.x) * (v.y - j.y) / (v.x - j.x);
					if (!float.IsNaN(y)) bottom = Mathf.Clamp(y, area.y + h + margin, area.yMax - margin);
				}
				else if (clear)
				{
					// Room beside the judgment line itself: keep the card above it, next to where notes are judged.
					bottom = Mathf.Min(bottom, j.y);
				}
			}
			return new Rect(x, bottom - h, w, h);
		}

		private static Color Lift(Color c) => Color.Lerp(c, Color.white, 0.35f);

		/// <summary>The card; returns how many of the recent notes were pressed.</summary>
		private int Draw(Rect card, SLTiming.Data d)
		{
			G.Round(card, 12f, G.OverlayFill);
			int n = d?.Count ?? 0;
			int pressed = 0;
			if (n != counted)
			{
				counted = n;
				float sum = 0f;
				for (int i = n - 1; i >= 0 && pressed < Recent; i--)
				{
					if (d.O[i] == SLTiming.None) continue;
					sum += d.O[i] / Mathf.Max(0.1f, SLLaunch.Speed);
					pressed++;
				}
				mean = pressed > 0 ? sum / pressed : 0f;
			}
			else
			{
				for (int i = n - 1; i >= 0 && pressed < Recent; i--) if (d.O[i] != SLTiming.None) pressed++;
			}
			string lean = pressed == 0 ? "等第一个音符" : Mathf.Abs(mean) < 0.5f ? "正好" : (mean > 0f ? "偏早 " : "偏晚 ") + Mathf.Abs(mean).ToString("0") + " ms";
			// FAST / LATE as words on the slate card: lifted towards white so they read (about 4 : 1), the hue kept.
			Color ink = pressed < 4 ? G.TextDim : mean > LeanMs ? Lift(FastColor) : mean < -LeanMs ? Lift(LateColor) : G.TextColor;
			float pad = 12f * k, head = 20f * k;
			G.Text(new Rect(card.x + pad, card.y + 6f * k, card.width - 2f * pad, head), "最近 " + Recent + " 个", Mathf.RoundToInt(11f * k), G.TextFaint);
			G.Text(new Rect(card.x + pad, card.y + 6f * k, card.width - 2f * pad, head), lean, Mathf.RoundToInt(13f * k), ink, true, TextAnchor.MiddleRight);
			Rect r = new Rect(card.x + 10f * k, card.y + 30f * k, card.width - 20f * k, card.height - 38f * k);
			if (plot.Begin(r, "hud|" + n + "|" + Mathf.RoundToInt(mean)))
			{
				float W = r.width, H = r.height;
				System.Func<float, float> Y = ms => (1f - (Mathf.Clamp(ms, -Range, Range) + Range) / (Range * 2f)) * (H - 4f) + 2f;
				plot.Box(0f, Y(SLTiming.JustHalfMs), W, Y(-SLTiming.JustHalfMs), new Color(1f, 1f, 1f, 0.06f));
				plot.Box(0f, Y(0f) - 0.5f, W, Y(0f) + 0.5f, new Color(1f, 1f, 1f, 0.25f));
				int k = 0;
				for (int i = n - 1; i >= 0 && k < Shown; i--, k++)
				{
					float x = W - (k + 0.5f) * W / Shown;
					if (d.O[i] == SLTiming.None)
					{
						if (d.R[i] == 0) plot.Box(x - 1f, H - 6f, x + 1f, H, G.CutColor);
						continue;
					}
					float ms = d.O[i] / Mathf.Max(0.1f, SLLaunch.Speed);
					// The grey of 正好 lifted too: as it is it would sink into the slate.
					plot.Dot(x, Y(ms), 2.2f, Mathf.Abs(ms) <= SLTiming.JustHalfMs ? Lift(JustColor) : ms > 0f ? FastColor : LateColor);
				}
				if (pressed > 0) plot.Box(0f, Y(mean) - 1f, W, Y(mean) + 1f, new Color(1f, 1f, 1f, 0.7f));
				plot.Apply();
			}
			plot.Draw(r);
			return pressed;
		}
	}
}
