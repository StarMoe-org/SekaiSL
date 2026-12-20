using UnityEngine;
using G = ReSekai.ReSekaiGui;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// A chart drawn into a texture of its own, so thousands of marks cost IMGUI one draw. Redrawn only when its rectangle
	/// or its key (the data it shows) changes. Coordinates are GUI units inside the rectangle, y down.
	/// </summary>
	public sealed class SLPlot
	{
		private Texture2D tex;
		private Color32[] px;
		private int w;
		private int h;
		private float scale;
		private string key;

		/// <summary>Texture pixels across, and pixels per GUI unit (draw one column per pixel with these).</summary>
		public int Pixels => w;

		public float Scale => scale;

		/// <summary>Texture pixels down.</summary>
		public int Rows => h;

		/// <summary>At the screen's own pixels; drawn again when the page turns light or dark.</summary>
		public bool Begin(Rect r, string dataKey) => Begin(r, G.Night ? dataKey + "|night" : dataKey, G.Scale);

		/// <summary>
		/// Starts drawing for <paramref name="r"/> at <paramref name="s"/> texture pixels per GUI unit; false when the texture
		/// already holds this key at this size (nothing to draw), else draw the marks and call <see cref="Apply"/>.
		/// </summary>
		public bool Begin(Rect r, string dataKey, float s)
		{
			int nw = Mathf.Clamp(Mathf.RoundToInt(r.width * s), 1, 4096);
			int nh = Mathf.Clamp(Mathf.RoundToInt(r.height * s), 1, 4096);
			if (tex != null && nw == w && nh == h && dataKey == key) return false;
			if (tex == null || nw != w || nh != h)
			{
				if (tex != null) UnityEngine.Object.Destroy(tex);
				w = nw;
				h = nh;
				tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
				px = new Color32[w * h];
			}
			else
			{
				System.Array.Clear(px, 0, px.Length);
			}
			scale = s;
			key = dataKey;
			return true;
		}

		public void Apply()
		{
			tex.SetPixels32(px);
			tex.Apply(false);
		}

		public void Draw(Rect r)
		{
			if (tex != null && Event.current.type == EventType.Repaint) GUI.DrawTexture(r, tex, ScaleMode.StretchToFill, true);
		}

		/// <summary>A filled box between two corners.</summary>
		public void Box(float x0, float y0, float x1, float y1, Color c)
		{
			if (x1 < x0) (x0, x1) = (x1, x0);
			if (y1 < y0) (y0, y1) = (y1, y0);
			int ax = Mathf.Max(0, Mathf.RoundToInt(x0 * scale)), bx = Mathf.Min(w, Mathf.RoundToInt(x1 * scale));
			int ay = Mathf.Max(0, Mathf.RoundToInt(y0 * scale)), by = Mathf.Min(h, Mathf.RoundToInt(y1 * scale));
			if (bx <= ax) bx = Mathf.Min(w, ax + 1);
			if (by <= ay) by = Mathf.Min(h, ay + 1);
			Color32 c32 = c;
			for (int y = ay; y < by; y++)
			{
				int row = (h - 1 - y) * w;
				for (int x = ax; x < bx; x++) Blend(row + x, c32);
			}
		}

		/// <summary>
		/// One row of pixels (counted from the top) from x0 to x1, the pixels at its ends drawn as strong as they are covered:
		/// a shape drawn row by row has smooth sides.
		/// </summary>
		public void Row(int row, float x0, float x1, Color c)
		{
			if (row >= 0 && row < h) Strip((h - 1 - row) * w, 1, w, x0, x1, c);
		}

		/// <summary>One column of pixels from y0 down to y1, as <see cref="Row"/>.</summary>
		public void Column(int column, float y0, float y1, Color c)
		{
			if (column >= 0 && column < w) Strip((h - 1) * w + column, -w, h, y0, y1, c);
		}

		private void Strip(int first, int step, int count, float from, float to, Color c)
		{
			float a = Mathf.Clamp(from * scale, 0f, count), b = Mathf.Clamp(to * scale, 0f, count);
			for (int i = Mathf.FloorToInt(a); i < b; i++)
			{
				Color32 k = c;
				k.a = (byte)(k.a * (Mathf.Min(b, i + 1) - Mathf.Max(a, i)));
				Blend(first + i * step, k);
			}
		}

		/// <summary>A round dot.</summary>
		public void Dot(float x, float y, float radius, Color c)
		{
			float cx = x * scale, cy = y * scale, rr = Mathf.Max(0.75f, radius * scale);
			int ax = Mathf.Max(0, Mathf.FloorToInt(cx - rr)), bx = Mathf.Min(w - 1, Mathf.CeilToInt(cx + rr));
			int ay = Mathf.Max(0, Mathf.FloorToInt(cy - rr)), by = Mathf.Min(h - 1, Mathf.CeilToInt(cy + rr));
			Color32 c32 = c;
			for (int py = ay; py <= by; py++)
			{
				int row = (h - 1 - py) * w;
				for (int px0 = ax; px0 <= bx; px0++)
				{
					float dx = px0 + 0.5f - cx, dy = py + 0.5f - cy;
					float cover = Mathf.Clamp01(rr + 0.5f - Mathf.Sqrt(dx * dx + dy * dy));
					if (cover <= 0f) continue;
					Color32 k = c32;
					k.a = (byte)(c32.a * cover);
					Blend(row + px0, k);
				}
			}
		}

		/// <summary>A bar with round ends from x0 to x1 around y, <paramref name="thick"/> high.</summary>
		public void Capsule(float x0, float x1, float y, float thick, Color c)
		{
			float r = thick * scale / 2f, a = x0 * scale + r;
			Near(a, y * scale, Mathf.Max(a, x1 * scale - r), y * scale, r, c);
		}

		/// <summary>One straight stroke with round ends and smooth sides.</summary>
		public void Stroke(float x0, float y0, float x1, float y1, float width, Color c)
		{
			Near(x0 * scale, y0 * scale, x1 * scale, y1 * scale, Mathf.Max(0.5f, width * scale / 2f), c);
		}

		/// <summary>Every pixel within <paramref name="r"/> of the line from a to b (texture pixels, y down), those at the edge by their share.</summary>
		private void Near(float ax, float ay, float bx, float by, float r, Color c)
		{
			int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(ax, bx) - r - 1f)), x1 = Mathf.Min(w - 1, Mathf.CeilToInt(Mathf.Max(ax, bx) + r + 1f));
			int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(ay, by) - r - 1f)), y1 = Mathf.Min(h - 1, Mathf.CeilToInt(Mathf.Max(ay, by) + r + 1f));
			float dx = bx - ax, dy = by - ay, len = dx * dx + dy * dy;
			Color32 c32 = c;
			for (int y = y0; y <= y1; y++)
			{
				int row = (h - 1 - y) * w;
				for (int x = x0; x <= x1; x++)
				{
					float qx = x + 0.5f - ax, qy = y + 0.5f - ay, t = len > 0f ? Mathf.Clamp01((qx * dx + qy * dy) / len) : 0f;
					qx -= t * dx;
					qy -= t * dy;
					float cover = Mathf.Clamp01(r + 0.5f - Mathf.Sqrt(qx * qx + qy * qy));
					if (cover <= 0f) continue;
					Color32 k = c32;
					k.a = (byte)(c32.a * cover);
					Blend(row + x, k);
				}
			}
		}

		/// <summary>A straight line of the given width (GUI units).</summary>
		public void Line(float x0, float y0, float x1, float y1, Color c, float width = 1.5f)
		{
			float len = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)) * scale;
			int steps = Mathf.Max(1, Mathf.CeilToInt(len));
			float r = width / 2f;
			Color32 c32 = c;
			// Stamps a square per pixel step; overlapping stamps of a translucent colour would darken, so stamp opaque
			// into a mask first only when needed: lines here are drawn opaque or nearly so.
			for (int i = 0; i <= steps; i++)
			{
				float t = (float)i / steps;
				float x = Mathf.Lerp(x0, x1, t), y = Mathf.Lerp(y0, y1, t);
				int ax = Mathf.Max(0, Mathf.RoundToInt((x - r) * scale)), bx = Mathf.Min(w, Mathf.Max(Mathf.RoundToInt((x + r) * scale), Mathf.RoundToInt((x - r) * scale) + 1));
				int ay = Mathf.Max(0, Mathf.RoundToInt((y - r) * scale)), by = Mathf.Min(h, Mathf.Max(Mathf.RoundToInt((y + r) * scale), Mathf.RoundToInt((y - r) * scale) + 1));
				for (int py = ay; py < by; py++)
				{
					int row = (h - 1 - py) * w;
					for (int px0 = ax; px0 < bx; px0++) px[row + px0] = Over(px[row + px0], c32);
				}
			}
		}

		/// <summary>A dashed horizontal or vertical line.</summary>
		public void Dashed(float x0, float y0, float x1, float y1, Color c, float dash = 4f, float gap = 3f, float width = 1f)
		{
			float len = Mathf.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
			if (len <= 0f) return;
			for (float d = 0f; d < len; d += dash + gap)
			{
				float a = d / len, b = Mathf.Min(1f, (d + dash) / len);
				if (Mathf.Approximately(x0, x1)) Box(x0 - width / 2f, Mathf.Lerp(y0, y1, a), x0 + width / 2f, Mathf.Lerp(y0, y1, b), c);
				else Box(Mathf.Lerp(x0, x1, a), y0 - width / 2f, Mathf.Lerp(x0, x1, b), y0 + width / 2f, c);
			}
		}

		private void Blend(int i, Color32 c)
		{
			px[i] = Over(px[i], c);
		}

		/// <summary>c over d (straight alpha).</summary>
		private static Color32 Over(Color32 d, Color32 c)
		{
			if (c.a == 255 || d.a == 0) return c.a == 0 ? d : c;
			float ca = c.a / 255f, da = d.a / 255f;
			float oa = ca + da * (1f - ca);
			if (oa <= 0f) return default;
			float k = da * (1f - ca);
			return new Color32(
				(byte)((c.r * ca + d.r * k) / oa),
				(byte)((c.g * ca + d.g * k) / oa),
				(byte)((c.b * ca + d.b * k) / oa),
				(byte)(oa * 255f));
		}
	}
}
