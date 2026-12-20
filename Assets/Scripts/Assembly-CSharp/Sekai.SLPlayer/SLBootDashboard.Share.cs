using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using ReSekai;
using Sekai.Live;
using UnityEngine;
using G = ReSekai.ReSekaiGui;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The share card of one play: a picture (landscape 1600×900 or portrait 1080×1350, light or dark, in one of four
	/// designs, see SLBootDashboard.ShareCards) with the song, the score, the judgments, how far from AP and FC, the offsets
	/// and the deck. It is drawn with the same GUI as the panel into a render texture and read back as a PNG; the dialog
	/// shows it before it is saved (Windows: a save dialog; Android: Pictures/SekaiSL, or the system share sheet).
	/// </summary>
	public partial class SLBootDashboard
	{
		private const string ShareFolder = "Pictures/SekaiSL";

		/// <summary>The play whose card the dialog shows, or null.</summary>
		private SLStats.Play shareFor;
		private ShareLook shareLook;
		private Texture2D shareCard;

		/// <summary>The song's picture as a copy that can be read and shrinks cleanly, with the colour a card takes from it.</summary>
		private Texture2D shareJacket;
		private int shareJacketFor = -1;
		private float shareHue, shareColour;
		private bool shareBright;

		/// <summary>The game's lettering for how a live ended, as copied from its effect bundle (kept once loaded).</summary>
		private readonly Lettering[] shareEndings = new Lettering[3];

		/// <summary>LIVE CLEAR!, FULL COMBO!, ALL PERFECT!!: the textures of the effect the game ends a live with, and the words.</summary>
		private static readonly string[] EndingPictures = { "LIVE-CLEAR", "FULL-COMBO", "ALL-PERFECT" }, EndingNames = { "LIVE CLEAR!", "FULL COMBO!", "ALL PERFECT!!" };

		private static int EndingOf(SLStats.Play p) => p.AllPerfect ? 2 : p.FullCombo ? 1 : 0;

		/// <summary>A picture of words and where in it the letters stand (its pixels, y down).</summary>
		private sealed class Lettering
		{
			public Texture2D Picture;
			public Rect Letters;
		}

		/// <summary>The pictures of the play's deck, leader first; null when the play has no cards on record.</summary>
		private Texture2D[] shareDeck;

		/// <summary>Counts the loads, so one overtaken by the next play does not put its pictures on the other's card.</summary>
		private int shareLoads;
		private bool shareDirty;
		private bool shareLoading;
		private string shareError;

		/// <summary>Every card is drawn afresh (a new key for the plot).</summary>
		private int cardDraws;
		private readonly SLPlot sharePlot = new SLPlot();

		/// <summary>How the card looks: the design (<see cref="ShareStyles"/>), light or dark, landscape or portrait.</summary>
		internal struct ShareLook
		{
			public int Style;
			public bool Dark, Portrait;
		}

		private const string PrefShareStyle = "SL_SHARE_STYLE", PrefShareDark = "SL_SHARE_DARK", PrefSharePortrait = "SL_SHARE_PORTRAIT";

		/// <summary>The look last chosen in the dialog; at first 曲绘, as light or dark as the panel, upright on a phone.</summary>
		internal static ShareLook SavedShareLook => new ShareLook
		{
			Style = Mathf.Clamp(PlayerPrefs.GetInt(PrefShareStyle, 0), 0, ShareStyles.Length - 1),
			Dark = PlayerPrefs.GetInt(PrefShareDark, G.Night ? 1 : 0) != 0,
			Portrait = PlayerPrefs.GetInt(PrefSharePortrait, Application.isMobilePlatform ? 1 : 0) != 0
		};

		private static readonly string[] JudgeNames = { "PERFECT", "GREAT", "GOOD", "BAD", "MISS" };

		private void OpenShare(SLStats.Play p) => OpenShare(p, SavedShareLook);

		private void OpenShare(SLStats.Play p, ShareLook look)
		{
			shareFor = p;
			shareLook = look;
			shareDirty = true;
			shareError = null;
			LoadSharePictures(p).Forget();
		}

		private void CloseShare()
		{
			shareFor = null;
			if (shareCard != null) Destroy(shareCard);
			shareCard = null;
		}

		/// <summary>The song's jacket and the deck's cards, downloaded first when they are not cached. A card is drawn without what cannot be had.</summary>
		private async UniTaskVoid LoadSharePictures(SLStats.Play p)
		{
			int load = ++shareLoads;
			shareLoading = true;
			shareDeck = null;
			Texture2D jacket = null;
			Texture2D[] deck = null;
			try
			{
				if (shareJacketFor != p.MusicId || shareJacket == null) jacket = await JacketOf(p.MusicId);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			try
			{
				deck = await DeckOf(p);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			int ending = EndingOf(p);
			try
			{
				if (shareEndings[ending] == null) shareEndings[ending] = await EndingArt(EndingPictures[ending]);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			if (this == null || load != shareLoads) return;
			if (shareJacketFor != p.MusicId || shareJacket == null)
			{
				if (shareJacket != null) Destroy(shareJacket);
				shareJacket = jacket != null ? ReadableCopy(jacket) : null;
				shareJacketFor = p.MusicId;
				TakeColour();
			}
			shareDeck = deck;
			shareLoading = false;
			shareDirty = true;
		}

		private static async UniTask<Texture2D> JacketOf(int musicId)
		{
			string asset = Master.GetMasterMusicAll(musicId)?.music?.assetbundleName;
			if (string.IsNullOrEmpty(asset)) return null;
			string bundle = AssetBundleNames.GetMusicJacketName(asset);
			if (SLSongs.TryAsset(bundle, asset, out Texture2D own)) return own;
			await Have(bundle);
			return CP.SingletonMonoBehaviour<AssetManager>.Instance.LoadAssetBundle<Texture2D>(bundle, asset);
		}

		/// <summary>The thumbnails of the cards a play was made with. Every live needs their bundle, so it is there after a play on this device.</summary>
		private static async UniTask<Texture2D[]> DeckOf(SLStats.Play p)
		{
			if (p.Cards == null || p.Cards.Length == 0) return null;
			string bundle = AssetBundleNames.GetCharacterThumbnailName();
			await Have(bundle);
			var list = new Texture2D[p.Cards.Length];
			for (int i = 0; i < list.Length; i++)
			{
				MasterCard card = Master.GetMasterCard(p.Cards[i]);
				if (card == null) return null;
				bool trained = p.Trained != null && i < p.Trained.Length && p.Trained[i];
				list[i] = CP.SingletonMonoBehaviour<AssetManager>.Instance.LoadAssetBundle<Texture2D>(bundle, card.assetbundleName + (trained ? "_after_training" : "_normal"));
				if (list[i] == null) return null;
			}
			return list;
		}

		/// <summary>
		/// The lettering from the bundle of the effects that end a live (there after any live on this device): a copy without
		/// the faint shade around the letters, which take their colour over their edges so that they shrink cleanly.
		/// </summary>
		private static async UniTask<Lettering> EndingArt(string name)
		{
			string bundle = LiveConfig.ResultBundleName;
			await Have(bundle);
			Texture2D from = CP.SingletonMonoBehaviour<AssetManager>.Instance.LoadAssetBundle<Texture2D>(bundle, name);
			if (from == null) return null;
			Texture2D copy = ReadableCopy(from);
			Color32[] px = copy.GetPixels32();
			int w = copy.width, h = copy.height, x0 = w, x1 = -1, y0 = h, y1 = -1;
			Color32 last = new Color32(255, 255, 255, 0);
			for (int x = 0; x < w; x++)
			{
				int r = 0, g = 0, b = 0, n = 0;
				for (int y = 0; y < h; y++)
				{
					Color32 c = px[y * w + x];
					if (c.a < 250) continue;
					r += c.r;
					g += c.g;
					b += c.b;
					n++;
					x0 = Mathf.Min(x0, x);
					x1 = Mathf.Max(x1, x);
					y0 = Mathf.Min(y0, y);
					y1 = Mathf.Max(y1, y);
				}
				if (n > 0) last = new Color32((byte)(r / n), (byte)(g / n), (byte)(b / n), 0);
				for (int y = 0; y < h; y++)
				{
					int i = y * w + x;
					byte a = px[i].a;
					if (a < 250) px[i] = new Color32(last.r, last.g, last.b, (byte)Mathf.Clamp((a - 128) * 2, 0, 255));
				}
			}
			if (x1 < 0)
			{
				Destroy(copy);
				return null;
			}
			copy.SetPixels32(px);
			copy.Apply(true);
			return new Lettering { Picture = copy, Letters = new Rect(x0, h - 1 - y1, x1 - x0 + 1, y1 - y0 + 1) };
		}

		private static async UniTask Have(string bundle)
		{
			List<string> missing = SLCdn.GetMissingBundles(new List<string> { bundle });
			if (missing.Count > 0) await SLCdn.DownloadBundlesAsync(missing, null, CancellationToken.None);
		}

		private static Texture2D ReadableCopy(Texture2D from)
		{
			RenderTexture rt = RenderTexture.GetTemporary(from.width, from.height, 0, RenderTextureFormat.ARGB32);
			RenderTexture prev = RenderTexture.active;
			try
			{
				Graphics.Blit(from, rt);
				RenderTexture.active = rt;
				var copy = new Texture2D(from.width, from.height, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, hideFlags = HideFlags.HideAndDontSave };
				copy.ReadPixels(new Rect(0f, 0f, from.width, from.height), 0, 0);
				copy.Apply(true);
				return copy;
			}
			finally
			{
				RenderTexture.active = prev;
				RenderTexture.ReleaseTemporary(rt);
			}
		}

		/// <summary>
		/// The jacket's main hue (the 30° that weigh most, a pixel counting by the square of its colourfulness), how colourful
		/// the jacket is as a whole (a nearly white or grey one gives a nearly grey card), and whether it is very bright.
		/// </summary>
		private void TakeColour()
		{
			shareHue = 200f;
			shareColour = 1f;
			shareBright = false;
			if (shareJacket == null) return;
			int level = 0;
			while (level + 1 < shareJacket.mipmapCount && (shareJacket.width >> (level + 1)) >= 40) level++;
			Color32[] px = shareJacket.GetPixels32(level);
			const int bins = 36;
			var weight = new float[bins];
			var cos = new float[bins];
			var sin = new float[bins];
			float colour = 0f, light = 0f;
			foreach (Color32 c in px)
			{
				Color.RGBToHSV(c, out float h, out float s, out float v);
				float chroma = s * v, w = chroma * chroma;
				int i = Mathf.Min(bins - 1, (int)(h * bins));
				weight[i] += w;
				cos[i] += w * Mathf.Cos(h * 2f * Mathf.PI);
				sin[i] += w * Mathf.Sin(h * 2f * Mathf.PI);
				colour += chroma;
				light += (0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b) / 255f;
			}
			colour /= px.Length;
			light /= px.Length;
			float Three(float[] a, int i) => a[(i + bins - 1) % bins] + a[i] + a[(i + 1) % bins];
			int best = 0;
			for (int i = 1; i < bins; i++)
			{
				if (Three(weight, i) > Three(weight, best)) best = i;
			}
			if (colour > 0.006f) shareHue = Mathf.Repeat(Mathf.Atan2(Three(sin, best), Three(cos, best)) * Mathf.Rad2Deg, 360f);
			shareColour = Mathf.Clamp01(colour / 0.06f);
			shareBright = light > 0.8f;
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
				shareCard = RenderShareCard(shareFor, shareLook);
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
		private Texture2D RenderShareCard(SLStats.Play p, ShareLook look)
		{
			bool portrait = look.Portrait;
			int w = portrait ? 1080 : 1600, h = portrait ? 1350 : 900;
			int tw = Mathf.Min(w, Screen.width), th = Mathf.Min(h, Screen.height);
			CardFacts f = Facts(p);
			cardDraws++;
			var tex = new Texture2D(w, h, TextureFormat.RGB24, true) { filterMode = FilterMode.Trilinear };
			RenderTexture rt = RenderTexture.GetTemporary(tw, th, 0, RenderTextureFormat.ARGB32);
			RenderTexture prev = RenderTexture.active;
			G.Begin();
			try
			{
				RenderTexture.active = rt;
				for (int y = 0; y < h; y += th)
				{
					for (int x = 0; x < w; x += tw)
					{
						int tx = Mathf.Min(x, w - tw), ty = Mathf.Min(y, h - th);
						GL.Clear(true, true, Color.black);
						GUI.matrix = Matrix4x4.Translate(new Vector3(-tx, -ty, 0f));
						DrawShareCard(f, look, w, h);
						tex.ReadPixels(new Rect(0f, 0f, tw, th), tx, h - ty - th, false);
					}
				}
				tex.Apply(true);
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
			public string Title, Credit, Difficulty, When;
			public MusicDifficulty Rank;
			public Color DiffColor;
			public int Level;

			/// <summary>PERFECT, GREAT, GOOD, BAD, MISS.</summary>
			public int[] Counts;

			/// <summary>From the jacket: its main hue, how colourful it is (0–1), and whether it is nearly white.</summary>
			public float Hue, Colour;
			public bool Bright;
			public SLStats.Play Play;
			public SLTiming.Data Timing;
			public List<int> Offsets;
			public SLTiming.Summary Sum;

			/// <summary>The notes smoothed along the song, for the chart's mean and band.</summary>
			public StatsData Along;
			public bool JudgeCard;
		}

		private CardFacts Facts(SLStats.Play p)
		{
			var f = new CardFacts { Play = p };
			MusicDifficulty d = CP.TextUtility.StringToEnum(p.Difficulty, MusicDifficulty.none);
			MasterMusicAll m = Master.GetMasterMusicAll(p.MusicId);
			SLCharts.Entry chart = p.ChartId != null ? SLCharts.Find(p.ChartId) : null;
			f.Title = p.ChartId != null ? chart?.Title ?? "谱面" : m?.music?.title ?? ("#" + p.MusicId);
			string composer = m?.music?.composer;
			f.Credit = p.ChartId != null ? "自制谱面" + (m?.music != null ? " · 原曲 " + m.music.title : string.Empty) : string.IsNullOrEmpty(composer) || composer == "-" ? string.Empty : "作曲 " + composer;
			f.Difficulty = DifficultyLabel(d);
			f.Rank = d;
			f.DiffColor = DifficultyColor(d);
			f.Level = p.ChartId != null ? chart?.Level ?? 0 : m != null && m.ExistDifficulty(d) ? m.GetPlayLevelByDifficulty(d) : 0;
			f.Counts = new[] { p.Perfect, p.Great, p.Good, p.Bad, p.Miss };
			f.When = DateTimeOffset.FromUnixTimeMilliseconds(p.At).LocalDateTime.ToString("yyyy-MM-dd HH:mm");
			f.Timing = SLStats.Timing(p);
			f.Offsets = f.Timing?.O.Where(o => o != SLTiming.None).ToList() ?? new List<int>();
			f.Sum = SLTiming.Summarize(f.Offsets);
			if (f.Offsets.Count > 0)
			{
				f.Along = new StatsData { Notes = new List<SLTiming.Data> { f.Timing } };
				Smooth(f.Along);
			}
			f.JudgeCard = p.Skills != null && p.Skills.Any(id => SkillKind(Master.GetMasterSkill(id)) == "判卡");
			f.Hue = shareHue;
			f.Colour = shareColour;
			f.Bright = shareBright;
			return f;
		}

		private void DrawShareCard(CardFacts f, ShareLook look, int w, int h)
		{
			switch (look.Style)
			{
				case 1: DrawCardNotes(f, look.Dark, look.Portrait, w, h); break;
				case 2: DrawCardLetters(f, look.Dark, look.Portrait, w, h); break;
				case 3: DrawCardResult(f, look.Dark, look.Portrait, w, h); break;
				default: DrawCardJacket(f, look.Dark, look.Portrait, w, h); break;
			}
		}

		// ------------------------------------------------------------------ the dialog

		/// <summary>The card's dialog over the page: the design, the picture, landscape / portrait, light / dark, save (and share on Android).</summary>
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
			float titleEnd = panel.x + 20f + G.Measure("分享成绩", 16, true) + 18f;
			int style = G.Segmented(new Rect(titleEnd, panel.y + 10f, Mathf.Min(G.SegmentedWidth(ShareStyles), panel.xMax - 60f - titleEnd), 32f), ShareStyles, shareLook.Style, 13);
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
			string[] layouts = { "横版", "竖版" }, themes = { "亮", "暗" };
			Rect seg = new Rect(bar.x, bar.y + 4f, G.SegmentedWidth(layouts), bar.height - 8f);
			int layout = G.Segmented(seg, layouts, shareLook.Portrait ? 1 : 0, 13);
			int theme = G.Segmented(new Rect(seg.xMax + 10f, seg.y, G.SegmentedWidth(themes), seg.height), themes, shareLook.Dark ? 1 : 0, 13);
			ShareLook next = shareLook;
			if (style >= 0) next.Style = style;
			if (layout >= 0) next.Portrait = layout == 1;
			if (theme >= 0) next.Dark = theme == 1;
			if (!next.Equals(shareLook))
			{
				shareLook = next;
				shareDirty = true;
				PlayerPrefs.SetInt(PrefShareStyle, next.Style);
				PlayerPrefs.SetInt(PrefShareDark, next.Dark ? 1 : 0);
				PlayerPrefs.SetInt(PrefSharePortrait, next.Portrait ? 1 : 0);
				PlayerPrefs.Save();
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
			$"SekaiSL-{p.Key.Replace(':', '-')}-{DateTimeOffset.FromUnixTimeMilliseconds(p.At).LocalDateTime:yyyyMMdd-HHmm}-{ShareStyles[shareLook.Style]}-{(shareLook.Dark ? "暗" : "亮")}-{(shareLook.Portrait ? "竖" : "横")}.png";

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
		/// drawn by OnGUI, so this waits for a repaint); <paramref name="close"/> shuts the dialog afterwards. The look is this
		/// call's own and does not change what the user chose.
		/// </summary>
		internal System.Collections.IEnumerator RemoteShare(SLStats.Play p, ShareLook look, bool close, Action<byte[], string> done)
		{
			if (shareCard != null) Destroy(shareCard);
			shareCard = null;
			OpenShare(p, look);
			float until = Time.realtimeSinceStartup + 60f;
			while ((shareDirty || shareLoading || shareCard == null) && shareError == null && Time.realtimeSinceStartup < until) yield return null;
			byte[] png = shareCard != null ? shareCard.EncodeToPNG() : null;
			string error = shareError ?? (png == null ? "生成超时" : null);
			if (close) CloseShare();
			done(png, error);
		}
	}
}
