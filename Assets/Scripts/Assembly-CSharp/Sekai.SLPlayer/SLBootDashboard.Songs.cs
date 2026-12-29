using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using ReSekai;
using G = ReSekai.ReSekaiGui;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The player's own songs on the panel (SLSongs): the dialog that makes or changes one, the dialog that asks which song an
	/// imported chart is for, and what their pages have in place of the official charts.
	/// </summary>
	public partial class SLBootDashboard
	{
		/// <summary>The song dialog: a new song, or one being changed.</summary>
		private sealed class SongForm
		{
			public SLSong Song;
			public string Title = string.Empty, Singer = string.Empty, Lyricist = string.Empty, Composer = string.Empty, Arranger = string.Empty;
			public string Bpm = "120", Filler = "0", Preview = "0";
			public string AudioPath, JacketPath, Error;
			public bool DeleteArmed;
			public Vector2 Scroll;
			public float Height = 520f;
		}

		/// <summary>The song picker for an imported file.</summary>
		private sealed class SongPick
		{
			public string Path, Why, Search = string.Empty, For;
			public bool Temporary, Located;
			public int MusicId;
			public MusicDifficulty Difficulty;
			public List<MasterMusicAll> Shown = new List<MasterMusicAll>();
			public Vector2 Scroll;
		}

		private SongForm songForm;
		private SongPick songPick;

		// ------------------------------------------------------------------ the song dialog

		private void OpenSongForm(SLSong song)
		{
			if (launcher.Busy) return;
			songForm = song == null ? new SongForm() : new SongForm
			{
				Song = song,
				Title = song.Title ?? string.Empty,
				Singer = song.Singer ?? string.Empty,
				Lyricist = song.Lyricist ?? string.Empty,
				Composer = song.Composer ?? string.Empty,
				Arranger = song.Arranger ?? string.Empty,
				Bpm = Plain(song.Bpm),
				Filler = Plain(song.FillerSec),
				Preview = Plain(song.PreviewSec)
			};
		}

		private void CloseSongForm()
		{
			songForm = null;
			GUIUtility.keyboardControl = 0;
			ClearPicked();
		}

		/// <summary>Android's picker leaves copies of the files it was asked for.</summary>
		private static void ClearPicked()
		{
			if (!SLAndroidFiles.Active) return;
			try
			{
				if (Directory.Exists(SLCharts.Picked)) Directory.Delete(SLCharts.Picked, true);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[SekaiSL] " + ex.Message);
			}
		}

		private static string Plain(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);

		private static bool Number(string text, float min, float max, out float v) =>
			float.TryParse(text.Trim().Replace('，', '.').Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v) && v >= min && v <= max;

		/// <summary>A dialog's frame over the darkened page, with its title; true when it was closed.</summary>
		private static bool DialogFrame(Rect panel, float head, string title)
		{
			G.FloatingPanel(panel, 20f);
			G.Line(new Rect(panel.x + 24f, panel.y, panel.width - 100f, head), title, 17, G.TextColor, true);
			return G.Button(new Rect(panel.xMax - 52f, panel.y + (head - 36f) / 2f, 36f, 36f), null, ReSekaiIcon.Close, G.Look.Ghost, false, "关闭");
		}

		private void DrawSongForm()
		{
			SongForm f = songForm;
			const float pad = 24f;
			bool compact = launcher.Compact;
			float head = compact ? 46f : 56f, foot = compact ? 52f : 64f;
			Rect full = G.Area;
			float w = Mathf.Min(640f, full.width - 32f), h = Mathf.Min(head + f.Height + foot, full.height - 16f);
			Rect panel = new Rect(full.center.x - w / 2f, full.center.y - h / 2f, w, h);
			bool busy = launcher.Busy, was = GUI.enabled;
			GUI.enabled = was && !busy;
			if (DialogFrame(panel, head, f.Song == null ? "新歌曲" : "歌曲信息"))
			{
				CloseSongForm();
				GUI.enabled = was;
				return;
			}

			Rect view = new Rect(panel.x + pad, panel.y + head, panel.width - pad - 12f, panel.height - head - foot);
			float width = Mathf.Min(G.BeginScroll(33, view, ref f.Scroll, f.Height), panel.width - pad * 2f);
			var col = new G.Column(0f, 2f, width);
			float field = compact ? 38f : 42f;

			void Field(Rect r, string label, string id, ref string value, int max, string hint, bool number = false)
			{
				float lw = Mathf.Min(76f, r.width * 0.32f);
				FitLabel(new Rect(r.x, r.y, lw - 4f, r.height), label, 13, G.TextDim);
				value = G.TextField(new Rect(r.x + lw, r.y, r.width - lw, r.height), id, value, max, hint, ReSekaiIcon.None, number ? ReSekaiFont.Mono : ReSekaiFont.Ui);
			}

			void File(Rect r, string label, string path, string had, bool audio)
			{
				float lw = Mathf.Min(76f, r.width * 0.32f), bw = Mathf.Max(84f, G.ButtonWidth("选择", ReSekaiIcon.Folder, 13, r.height));
				FitLabel(new Rect(r.x, r.y, lw - 4f, r.height), label, 13, G.TextDim);
				string name = path != null ? Path.GetFileName(path) : had;
				G.Line(new Rect(r.x + lw + 2f, r.y, r.width - lw - bw - 14f, r.height), name ?? (audio ? "mp3、ogg 或 wav" : "png 或 jpg，可留空"), 13, name != null ? G.TextColor : G.TextFaint);
				if (G.Button(new Rect(r.xMax - bw, r.y, bw, r.height), "选择", ReSekaiIcon.Folder, G.Look.Outline, false, null, null, 13)) PickSongFile(audio);
			}

			(Rect, Rect) Two(Rect r)
			{
				float half = (r.width - 16f) / 2f;
				return (new Rect(r.x, r.y, half, r.height), new Rect(r.x + half + 16f, r.y, half, r.height));
			}

			File(col.Take(field, 8f), "音频", f.AudioPath, f.Song?.Audio, true);
			File(col.Take(field, 14f), "封面", f.JacketPath, f.Song?.Jacket, false);
			Field(col.Take(field, 8f), "歌名", "sl-song-title", ref f.Title, 100, null);
			(Rect a, Rect b) = Two(col.Take(field, 8f));
			Field(a, "演唱", "sl-song-singer", ref f.Singer, 100, null);
			Field(b, "作词", "sl-song-lyricist", ref f.Lyricist, 100, null);
			(a, b) = Two(col.Take(field, 14f));
			Field(a, "作曲", "sl-song-composer", ref f.Composer, 100, null);
			Field(b, "编曲", "sl-song-arranger", ref f.Arranger, 100, null);
			(a, b) = Two(col.Take(field, 8f));
			Field(a, "BPM", "sl-song-bpm", ref f.Bpm, 8, null, true);
			Field(b, "音乐起点", "sl-song-filler", ref f.Filler, 9, null, true);
			string note = "BPM 用于新建空白谱面。音乐起点为第一小节在音频中的起始秒数，节拍与音乐不同步时请调整此项；已有谱面也会随之改变。";
			G.Paragraph(col.Take(G.ParagraphHeight(note, 12, col.W), 10f), note, 12, G.TextFaint);
			(a, b) = Two(col.Take(field, 10f));
			Field(a, "试听起点", "sl-song-preview", ref f.Preview, 9, "秒", true);
			if (f.Song != null)
			{
				int charts = SLCharts.All.Count(e => e.MusicId == f.Song.Id);
				string text = f.DeleteArmed ? charts > 0 ? $"确认删除（连同 {charts} 个谱面）" : "确认删除" : "删除此歌曲";
				if (G.Button(b, text, ReSekaiIcon.Trash, f.DeleteArmed ? G.Look.Danger : G.Look.Line, false, null, null, 13))
				{
					if (!f.DeleteArmed)
					{
						f.DeleteArmed = true;
					}
					else
					{
						DeleteOwnSong(f.Song);
						G.EndScroll();
						GUI.enabled = was;
						return;
					}
				}
			}
			G.EndScroll();
			if (Event.current.type == EventType.Repaint) f.Height = col.Y;

			Rect bar = new Rect(panel.x + pad, panel.yMax - foot, panel.width - pad * 2f, foot);
			G.Fill(new Rect(panel.x + 1f, bar.y, panel.width - 2f, 1f), G.Hairline);
			var row = new G.Row(bar, 10f);
			if (G.Button(row.FromRight(96f, 40f), f.Song == null ? "新建" : "保存", ReSekaiIcon.None, G.Look.Accent, false, null, null, 14)) SaveSongForm();
			if (busy) G.Line(row.Rest(), launcher.Status, 13, G.TextDim);
			else if (f.Error != null) G.Line(row.Rest(), f.Error, 13, G.DangerText);
			GUI.enabled = was;
		}

		private void PickSongFile(bool audio)
		{
			SongForm f = songForm;
			void Use(string path)
			{
				f.Error = null;
				if (audio)
				{
					f.AudioPath = path;
					if (f.Title.Length == 0) f.Title = Path.GetFileNameWithoutExtension(path);
				}
				else
				{
					f.JacketPath = path;
				}
			}
			if (SLFileDialog.Supported)
			{
				string path = audio ? SLFileDialog.OpenAudio() : SLFileDialog.OpenPicture();
				if (path != null) Use(path);
				return;
			}
			if (!SLAndroidFiles.Active)
			{
				f.Error = "此平台暂不支持选择文件，可通过导入歌曲包添加歌曲";
				return;
			}
			// The audio and the jacket may have the same name.
			SLAndroidFiles.Pick(Path.Combine(SLCharts.Picked, audio ? "audio" : "jacket"));
			launcher.Run("选择文件", false, async ct =>
			{
				string picked;
				while ((picked = SLAndroidFiles.TakePicked()) == null) await UniTask.Delay(200, cancellationToken: ct);
				launcher.Status = string.Empty;
				if (picked.Length == 0) return;
				if (picked[0] == '!')
				{
					Debug.LogWarning("[SekaiSL] picked file: " + picked.Substring(1));
					f.Error = "无法读取此文件：" + ReSekaiErrors.Describe(picked.Substring(1));
				}
				else Use(picked);
			}).Forget();
		}

		private void SaveSongForm()
		{
			SongForm f = songForm;
			f.Error = null;
			if (f.Song == null && f.AudioPath == null) f.Error = "请先选择音频";
			else if (f.Title.Trim().Length == 0) f.Error = "请填写歌名";
			float bpm = 0f, filler = 0f, preview = 0f;
			if (f.Error == null)
			{
				if (!Number(f.Bpm, 10f, 1000f, out bpm)) f.Error = "BPM 须为 10 到 1000 之间的数值";
				else if (!Number(f.Filler, -60f, 600f, out filler)) f.Error = "音乐起点须为 −60 到 600 之间的秒数";
				else if (!Number(f.Preview, 0f, 1200f, out preview)) f.Error = "试听起点须为 0 到 1200 之间的秒数";
			}
			if (f.Error != null) return;
			GUIUtility.keyboardControl = 0;
			launcher.Run(f.Song == null ? "新建歌曲" : "保存歌曲", false, async ct =>
			{
				var warnings = new List<string>();
				void Progress(float p) => launcher.Status = $"转换音频 {p * 100f:0}%";
				try
				{
					SLSong song = f.Song;
					if (song == null)
					{
						song = await SLSongs.AddAsync(new SLPack
						{
							Title = f.Title.Trim(), Singer = f.Singer.Trim(), Lyricist = f.Lyricist.Trim(), Composer = f.Composer.Trim(), Arranger = f.Arranger.Trim(),
							FillerSec = filler, PreviewSec = preview, Audio = File.ReadAllBytes(f.AudioPath), Jacket = f.JacketPath != null ? File.ReadAllBytes(f.JacketPath) : null
						}, bpm, warnings, ct, Progress);
					}
					else
					{
						StopPreview();
						song.Title = f.Title.Trim();
						song.Singer = f.Singer.Trim();
						song.Lyricist = f.Lyricist.Trim();
						song.Composer = f.Composer.Trim();
						song.Arranger = f.Arranger.Trim();
						song.Bpm = bpm;
						song.FillerSec = filler;
						song.PreviewSec = preview;
						await SLSongs.UpdateAsync(song, f.AudioPath, f.JacketPath, warnings, ct, Progress);
						jackets.Forget(song.Id);
					}
					if (songForm == f) CloseSongForm();
					ShowOwnSong(song.Id);
					launcher.Status = (f.Song == null ? "已新建：" : "已保存：") + song.Title + (warnings.Count > 0 ? "（" + string.Join("；", warnings) + "）" : f.Song == null ? "，现在可以新建空白谱面或导入谱面" : string.Empty);
				}
				catch (SLCharts.ImportException ex)
				{
					f.Error = ex.Message;
					launcher.Status = ex.Message;
				}
			}).Forget();
		}

		/// <summary>The preview must not read a song whose sound is being made again.</summary>
		private void StopPreview() => preview.Tick(null, false);

		/// <summary>Shows an own song on the song page, whatever the list was narrowed to.</summary>
		private void ShowOwnSong(int id)
		{
			BuildMusicList();
			tab = Tab.Songs;
			search = string.Empty;
			if (listUnit != 0 && listUnit != UnitOwn) listUnit = UnitOwn;
			listClear = listKind = listMv = listSaved = 0;
			SaveListPicks();
			SelectMusic(id);
			locateSong = true;
		}

		private void DeleteOwnSong(SLSong song)
		{
			StopPreview();
			SLSongs.Delete(song);
			jackets.Forget(song.Id);
			CloseSongForm();
			if (CurrentChart == null) chartId = null;
			BuildMusicList();
			launcher.Status = "已删除：" + song.Title;
		}

		// ------------------------------------------------------------------ on an own song's page

		/// <summary>In place of 改编 and 新建 under the difficulties: the chart shown, a new one, the song's details.</summary>
		private void DrawOwnSongEntry(ref G.Column col, SLSong song)
		{
			SLCharts.Entry chart = SLSongs.ChartOf(song.Id, difficulty.ToString());
			bool was = GUI.enabled;
			GUI.enabled = was && ready && !launcher.Busy;
			Rect r = col.Take(40f, 8f);
			float w = (r.width - 8f) / 2f;
			// Too narrow for the icon and the longest name: the names alone.
			bool icons = G.ButtonWidth("谱面信息和导出", ReSekaiIcon.Upload, 13, r.height) <= w;
			bool row = GUI.enabled;
			GUI.enabled = row && chart != null;
			if (G.Button(new Rect(r.x, r.y, w, r.height), "编辑此谱面", icons ? ReSekaiIcon.Pencil : ReSekaiIcon.None, G.Look.Line)) launcher.Status = OpenEditor(chart, 0, null, 0) ?? launcher.Status;
			GUI.enabled = row;
			if (G.Button(new Rect(r.x + w + 8f, r.y, w, r.height), "新建空白谱面", icons ? ReSekaiIcon.Plus : ReSekaiIcon.None, G.Look.Line)) launcher.Status = OpenEditor(null, song.Id, "none", song.Id) ?? launcher.Status;
			r = col.Take(40f, 16f);
			if (G.Button(new Rect(r.x, r.y, w, r.height), "歌曲信息", icons ? ReSekaiIcon.Music : ReSekaiIcon.None, G.Look.Line, false, "修改歌名、音频、封面、BPM 和音乐起点，或删除歌曲")) OpenSongForm(song);
			GUI.enabled = row && chart != null;
			if (G.Button(new Rect(r.x + w + 8f, r.y, w, r.height), "谱面信息和导出", icons ? ReSekaiIcon.Upload : ReSekaiIcon.None, G.Look.Line))
			{
				tab = Tab.Charts;
				chartId = chart.Id;
				locateChart = true;
			}
			GUI.enabled = was;
		}

		private string infoFor, infoAuthor, infoLevel;

		/// <summary>A library chart's author, level and difficulty: what goes into an exported pack, and an own song's difficulties.</summary>
		private void DrawChartInfo(ref G.Column col, SLCharts.Entry e)
		{
			if (infoFor != e.Id)
			{
				infoFor = e.Id;
				infoAuthor = e.Author ?? string.Empty;
				infoLevel = e.Level > 0 ? e.Level.ToString() : string.Empty;
			}
			Heading(col.Take(24f, 10f), "谱面信息", "导出歌曲包时一并写入");
			Rect r = col.Take(40f, 8f);
			string author = G.TextField(new Rect(r.x, r.y, r.width - 108f, r.height), "sl-chart-author", infoAuthor, 60, "谱师");
			string level = G.TextField(new Rect(r.xMax - 100f, r.y, 100f, r.height), "sl-chart-level", infoLevel, 2, "等级", ReSekaiIcon.None, ReSekaiFont.Mono);
			if (author != infoAuthor || level != infoLevel)
			{
				infoAuthor = author;
				infoLevel = new string(level.Where(char.IsDigit).ToArray());
				e.Author = author.Trim();
				e.Level = int.TryParse(infoLevel, out int n) ? n : 0;
				SLCharts.SaveInfo(e);
			}
			int now = Array.IndexOf(SLPack.Difficulties, SLPack.NormalDifficulty(e.Difficulty));
			int pick = WrappedSegmented(ref col, InfoDifficulties, now, 12, null, G.SegmentedHeight, 18f);
			if (pick >= 0 && pick != now)
			{
				e.Difficulty = SLPack.Difficulties[pick];
				SLCharts.SaveInfo(e);
			}
		}

		private static readonly string[] InfoDifficulties = SLPack.Difficulties.Select(d => d.ToUpperInvariant()).ToArray();

		// ------------------------------------------------------------------ which song an imported chart is for

		private void OpenSongPick(string path, string why, bool temporary)
		{
			songPick = new SongPick { Path = path, Why = why, Temporary = temporary, MusicId = musicId, Difficulty = difficulty };
		}

		private void CloseSongPick()
		{
			if (songPick != null && songPick.Temporary)
			{
				try
				{
					File.Delete(songPick.Path);
				}
				catch (Exception ex)
				{
					Debug.LogWarning("[SekaiSL] " + ex.Message);
				}
			}
			songPick = null;
			GUIUtility.keyboardControl = 0;
		}

		private void DrawSongPick()
		{
			SongPick p = songPick;
			// Rows of the kit's least list-row height, and the gap under each.
			const float pad = 24f, rowHeight = G.ListRowMinHeight + 4f;
			bool compact = launcher.Compact;
			float head = compact ? 46f : 56f, foot = compact ? 52f : 64f;
			Rect full = G.Area;
			float w = Mathf.Min(600f, full.width - 32f), h = Mathf.Min(640f, full.height - 16f);
			Rect panel = new Rect(full.center.x - w / 2f, full.center.y - h / 2f, w, h);
			bool was = GUI.enabled;
			GUI.enabled = was && !launcher.Busy;
			if (DialogFrame(panel, head, "此谱面对应哪首歌曲"))
			{
				CloseSongPick();
				GUI.enabled = was;
				return;
			}
			var col = new G.Column(panel.x + pad, panel.y + head, panel.width - pad * 2f);
			G.Line(col.Take(20f, 8f), Path.GetFileName(p.Path) + " · " + p.Why, 12, G.TextDim);
			p.Search = G.TextField(col.Take(compact ? 38f : 42f, 8f), "sl-pick-search", p.Search, 40, SearchHint(col.W), ReSekaiIcon.Search);
			if (p.For != p.Search)
			{
				p.For = p.Search;
				p.Shown = FindMusics(p.Search);
				p.Scroll = Vector2.zero;
			}
			Rect view = new Rect(col.X, col.Y, panel.xMax - 12f - col.X, panel.yMax - foot - G.SegmentedHeight - 16f - col.Y);
			if (!p.Located)
			{
				p.Located = true;
				ScrollTo(ref p.Scroll, p.Shown.FindIndex(m => m.id == p.MusicId), p.Shown.Count, rowHeight, view.height);
			}
			float width = Mathf.Min(G.BeginScroll(34, view, ref p.Scroll, p.Shown.Count * rowHeight), col.W);
			int first = Mathf.Max(0, Mathf.FloorToInt(p.Scroll.y / rowHeight)), end = Mathf.Min(p.Shown.Count - 1, Mathf.CeilToInt((p.Scroll.y + view.height) / rowHeight));
			for (int i = first; i <= end; i++)
			{
				MasterMusicAll m = p.Shown[i];
				bool on = m.id == p.MusicId;
				Rect row = new Rect(0f, i * rowHeight, width, rowHeight - 4f);
				if (G.ListRow(row, on, 0x6E00 + i)) p.MusicId = m.id;
				DrawJacket(new Rect(row.x + 8f, row.center.y - 18f, 36f, 36f), m, false, 8f);
				if (Event.current.type != EventType.Repaint) continue;
				string number = SLSongs.IsOwn(m.id) ? "自制" : m.id.ToString();
				G.Text(new Rect(row.xMax - 60f, row.y, 50f, row.height), number, 12, G.TextFaint, false, TextAnchor.MiddleRight, false, ReSekaiFont.Mono);
				G.Line(new Rect(row.x + 56f, row.y, row.width - 124f, row.height), m.music.title, 14, G.TextColor, on, TextAnchor.MiddleLeft, ReSekaiFont.Game);
			}
			G.EndScroll();

			int now = Array.IndexOf(Difficulties, p.Difficulty);
			int pick = G.Segmented(new Rect(panel.x + pad, panel.yMax - foot - G.SegmentedHeight - 8f, panel.width - pad * 2f, G.SegmentedHeight), InfoDifficulties, now, 12);
			if (pick >= 0) p.Difficulty = Difficulties[pick];
			Rect bar = new Rect(panel.x + pad, panel.yMax - foot, panel.width - pad * 2f, foot);
			G.Fill(new Rect(panel.x + 1f, bar.y, panel.width - 2f, 1f), G.Hairline);
			var buttons = new G.Row(bar, 10f);
			MasterMusicAll chosen = musics.FirstOrDefault(m => m.id == p.MusicId);
			bool able = GUI.enabled;
			GUI.enabled = able && chosen != null;
			if (G.Button(buttons.FromRight(96f, 40f), "导入", ReSekaiIcon.None, G.Look.Accent, false, null, null, 14))
			{
				songPick = null;
				GUIUtility.keyboardControl = 0;
				launcher.Run("导入谱面", false, ct => ImportFile(p.Path, p.MusicId, p.Difficulty.ToString(), p.Temporary, ct)).Forget();
			}
			GUI.enabled = able;
			if (chosen != null) G.Line(buttons.Rest(), chosen.music.title, 13, G.TextDim, false, TextAnchor.MiddleLeft, ReSekaiFont.Game);
			GUI.enabled = was;
		}
	}
}
