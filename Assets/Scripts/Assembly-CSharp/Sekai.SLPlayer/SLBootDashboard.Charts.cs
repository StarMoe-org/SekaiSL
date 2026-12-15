using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;
using ReSekai;
using G = ReSekai.ReSekaiGui;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The chart pages of the start screen: the library of charts made with the game's editor (SLCharts) and the official
	/// creators' charts of the master data. A chart opens in the editor, plays like a song, and imports or exports as the
	/// editor's own JSON.
	/// </summary>
	public partial class SLBootDashboard
	{
		private enum Tab
		{
			Songs,
			Charts,
			Creators,
			Stats
		}

		private const float ChartRowHeight = 58f;

		private Tab tab;
		private string chartId;
		private int creatorId;
		private Vector2 chartScroll;

		/// <summary>Scroll 我的谱面 to the picked chart when it is drawn next: back from playing or editing it.</summary>
		private bool locateChart;
		private string renameText;
		private string renameFor;
		private string deleteArmed;
		private List<MasterCustomMusicScoreOfficialCreator> creators;

		private static readonly string[] TabNames = { "歌曲", "我的谱面", "约稿谱面", "统计" };

		private SLCharts.Entry CurrentChart => chartId == null ? null : SLCharts.Find(chartId);

		private List<MasterCustomMusicScoreOfficialCreator> Creators => creators ?? (ready ? creators = SLCharts.OfficialCreatorCharts() : new List<MasterCustomMusicScoreOfficialCreator>());

		private MasterCustomMusicScoreOfficialCreator CurrentCreator => Creators.FirstOrDefault(c => c.id == creatorId);

		/// <summary>Remote control: show the library (with a chart selected) or the creator charts, as play shows its song.</summary>
		public void RemoteShowCharts(bool creators, string chart = null, int creator = 0)
		{
			tab = creators ? Tab.Creators : Tab.Charts;
			settingsOpen = filterOpen = false;
			deleteArmed = null;
			if (chart != null) chartId = chart;
			if (creator != 0) creatorId = creator;
		}

		/// <summary>
		/// The four tabs over the list, inside its width: with their counts when they fit, else without, else the width
		/// shared out in proportion to what each name needs (so a long name is not cut while a short one has room to spare).
		/// The open tab is measured bold, as it is drawn.
		/// </summary>
		private void DrawTabs(Rect r)
		{
			const float gap = 6f;
			int n = TabNames.Length;
			var counts = new string[n];
			for (int i = 0; i < n; i++)
			{
				int count = i == 0 ? musics.Count : i == 1 ? SLCharts.All.Count : i == 2 ? Creators.Count : 0;
				counts[i] = count > 0 ? count.ToString() : null;
			}
			var widths = new float[n];
			float Measure(bool withCounts, float pad)
			{
				float total = gap * (n - 1);
				for (int i = 0; i < n; i++)
				{
					widths[i] = G.ButtonWidth(TabNames[i], ReSekaiIcon.None, 14, r.height, withCounts ? counts[i] : null, ReSekaiIcon.None, null, tab == (Tab)i, pad);
					total += widths[i];
				}
				return total;
			}
			bool showCounts = Measure(true, 12f) <= r.width;
			if (!showCounts && Measure(false, 12f) > r.width)
			{
				// The least each tab needs (its name and the button's own margins), scaled to the width.
				float least = Measure(false, 6f) - gap * (n - 1);
				float k = (r.width - gap * (n - 1)) / Mathf.Max(1f, least);
				for (int i = 0; i < n; i++) widths[i] *= k;
			}
			float x = r.x;
			for (int i = 0; i < n; i++)
			{
				if (G.Button(new Rect(x, r.y, widths[i], r.height), TabNames[i], ReSekaiIcon.None, G.Look.Ghost, tab == (Tab)i, null, showCounts ? counts[i] : null, 14) && tab != (Tab)i)
				{
					tab = (Tab)i;
					deleteArmed = null;
				}
				x += widths[i] + gap;
			}
		}

		// ------------------------------------------------------------------ 我的谱面

		private void DrawChartList(Rect view, float width)
		{
			List<SLCharts.Entry> all = SLCharts.All;
			if (all.Count == 0)
			{
				Message(view, "还没有谱面：在歌曲页用「改编」或「新建」打开编辑器，\n或导入谱面、歌曲包，或新建一首自己的歌");
				return;
			}
			if (locateChart)
			{
				locateChart = false;
				ScrollTo(ref chartScroll, all.FindIndex(e => e.Id == chartId), all.Count, ChartRowHeight, view.height);
			}
			width = Mathf.Min(G.BeginScroll(11, view, ref chartScroll, all.Count * ChartRowHeight), width);
			for (int i = 0; i < all.Count; i++)
			{
				SLCharts.Entry e = all[i];
				bool on = e.Id == chartId;
				Rect row = new Rect(0f, i * ChartRowHeight, width, ChartRowHeight - 4f);
				if (G.ListRow(row, on, 0x6C00 + i) && !on && !launcher.Busy)
				{
					chartId = e.Id;
					deleteArmed = null;
				}
				if (Event.current.type != EventType.Repaint) continue;
				G.Line(new Rect(row.x + 14f, row.y + 6f, row.width - 28f, 24f), e.Title, 14, G.TextColor, on);
				string song = Master.GetMasterMusicAll(e.MusicId)?.music?.title ?? ("#" + e.MusicId);
				G.Line(new Rect(row.x + 14f, row.y + 30f, row.width - 28f, 18f), $"{song} · 物量 {e.NoteCount} · {Ago(e.UpdatedAt)}", 12, G.TextFaint);
			}
			G.EndScroll();
		}

		private static string Ago(long ms)
		{
			DateTime t = DateTimeOffset.FromUnixTimeMilliseconds(ms).LocalDateTime;
			return t.Date == DateTime.Now.Date ? t.ToString("HH:mm") : t.ToString("yyyy-MM-dd");
		}

		private void DrawChartListActions(Rect r)
		{
			// Android has no folder to open (imports come through the system picker): the import button takes the row.
			int n = SLAndroidFiles.Active ? 2 : 3;
			float w = (r.width - 8f * (n - 1)) / n;
			// Too narrow for icon and name: the names alone.
			bool icons = G.ButtonWidth("新歌曲", ReSekaiIcon.Plus, 13, r.height) <= w;
			if (G.Button(new Rect(r.x, r.y, w, r.height), "导入", icons ? ReSekaiIcon.Download : ReSekaiIcon.None, G.Look.Panel, false, "谱面：JSON、游戏服务器格式、SUS、USC\n带歌曲的包：OpenSekai 的 zip、UniPjsk 的 sekai"))
			{
				ImportChart();
			}
			if (G.Button(new Rect(r.x + w + 8f, r.y, w, r.height), "新歌曲", icons ? ReSekaiIcon.Plus : ReSekaiIcon.None, G.Look.Panel, false, "用自己的音频和封面新建一首歌，再给它做谱面")) OpenSongForm(null);
			if (!SLAndroidFiles.Active && G.Button(new Rect(r.x + (w + 8f) * 2f, r.y, w, r.height), "文件夹", icons ? ReSekaiIcon.Folder : ReSekaiIcon.None, G.Look.Panel, false, "打开谱面所在的文件夹"))
			{
				SLFileDialog.OpenFolder(SLFileDialog.Supported ? SLCharts.Root : SLCharts.Inbox);
			}
		}

		private void ImportChart()
		{
			if (launcher.Busy) return;
			string path = null;
			if (SLFileDialog.Supported)
			{
				path = SLFileDialog.OpenChart();
				if (path == null) return;
			}
			else if (SLAndroidFiles.Active)
			{
				SLAndroidFiles.Pick(SLCharts.Picked);
			}
			int song = musicId;
			string diff = difficulty.ToString();
			launcher.Run("导入谱面", false, async ct =>
			{
				if (SLAndroidFiles.Active)
				{
					string picked;
					while ((picked = SLAndroidFiles.TakePicked()) == null) await UniTask.Delay(200, cancellationToken: ct);
					if (picked.Length == 0)
					{
						launcher.Status = "没有选文件";
						return;
					}
					if (picked[0] == '!')
					{
						launcher.Status = "读不到这个文件：" + picked.Substring(1);
						return;
					}
					await ImportFile(picked, 0, diff, true, ct);
					return;
				}
				if (path == null)
				{
					launcher.Status = await SLCharts.ImportInboxAsync(song, ct, diff);
					SelectNewest();
					return;
				}
				await ImportFile(path, 0, diff, false, ct);
			}).Forget();
		}

		/// <summary>Imports a file; one that does not say its song (<paramref name="song"/> 0) opens the song picker first.</summary>
		private async UniTask ImportFile(string path, int song, string diff, bool temporary, System.Threading.CancellationToken ct)
		{
			bool keep = false;
			try
			{
				var warnings = new List<string>();
				SLCharts.Entry entry = await SLCharts.ImportAsync(path, song, ct, warnings, diff, text => launcher.Status = text);
				tab = Tab.Charts;
				chartId = entry.Id;
				locateChart = true;
				launcher.Status = "已导入：" + entry.Title + (warnings.Count > 0 ? "（" + string.Join("；", warnings.Take(3)) + "）" : string.Empty);
			}
			catch (SLCharts.ImportException ex)
			{
				launcher.Status = ex.Message;
			}
			catch (SLCharts.NeedSongException ex)
			{
				keep = true;
				launcher.Status = ex.Message + "：选一首";
				OpenSongPick(path, ex.Message, temporary);
			}
			finally
			{
				if (temporary && !keep) System.IO.File.Delete(path);
			}
		}

		private void SelectNewest()
		{
			SLCharts.Entry newest = SLCharts.All.FirstOrDefault();
			if (newest != null) chartId = newest.Id;
		}

		private float DrawChartDetailBody(G.Column col, SLCharts.Entry e)
		{
			MasterMusicAll music = Master.GetMasterMusicAll(e.MusicId);
			if (renameFor != e.Id)
			{
				renameFor = e.Id;
				renameText = e.Title;
			}
			Heading(col.Take(24f, 10f), "谱面", SourceCaption(e.Source));
			Rect nameRow = col.Take(44f, 10f);
			float saveWidth = Mathf.Max(84f, G.ButtonWidth("改名", ReSekaiIcon.Check, 13, nameRow.height));
			renameText = G.TextField(new Rect(nameRow.x, nameRow.y, nameRow.width - saveWidth - 8f, nameRow.height), "sl-chart-name", renameText, 60, "谱面名称", ReSekaiIcon.Pencil);
			bool was = GUI.enabled;
			GUI.enabled = was && !string.IsNullOrWhiteSpace(renameText) && renameText != e.Title;
			if (G.Button(new Rect(nameRow.xMax - saveWidth, nameRow.y, saveWidth, nameRow.height), "改名", ReSekaiIcon.Check))
			{
				SLCharts.Rename(e, renameText);
				launcher.Status = "已改名";
			}
			GUI.enabled = was;
			string song = music?.music?.title ?? ("#" + e.MusicId);
			G.Line(col.Take(20f, 4f), $"物量 {e.NoteCount} · {song}", 13, G.TextColor);
			SLRecords.Record best = SLRecords.Get(SLRecords.ChartKey(e.Id));
			string bestLine = best == null ? "还没有成绩" : $"最高 {best.Score:N0} · 最大连击 {best.MaxCombo}" + (best.AllPerfect ? " · ALL PERFECT" : best.FullCombo ? " · FULL COMBO" : string.Empty);
			G.Line(col.Take(20f, 16f), $"改于 {DateTimeOffset.FromUnixTimeMilliseconds(e.UpdatedAt).LocalDateTime:yyyy-MM-dd HH:mm} · " + bestLine, 12, G.TextDim);
			if (last != null && last.ChartId == e.Id) DrawLast(ref col);
			DrawChartInfo(ref col, e);

			Heading(col.Take(24f, 10f), "操作", null);
			Rect a = col.Take(44f, 18f);
			float w = (a.width - 16f) / 3f;
			// Too narrow for icon and the longest name (确认删除): the names alone.
			bool icons = G.ButtonWidth("确认删除", ReSekaiIcon.Trash, 13, a.height) <= w;
			if (G.Button(new Rect(a.x, a.y, w, a.height), "编辑", icons ? ReSekaiIcon.Pencil : ReSekaiIcon.None, G.Look.Outline, false, "用游戏的谱面编辑器打开"))
			{
				launcher.Status = OpenEditor(e, 0, null, 0) ?? launcher.Status;
			}
			if (G.Button(new Rect(a.x + w + 8f, a.y, w, a.height), "复制", icons ? ReSekaiIcon.Copy : ReSekaiIcon.None))
			{
				chartId = SLCharts.Duplicate(e).Id;
				launcher.Status = "已复制";
			}
			bool armed = deleteArmed == e.Id;
			if (G.Button(new Rect(a.x + (w + 8f) * 2f, a.y, w, a.height), armed ? "确认删除" : "删除", icons ? ReSekaiIcon.Trash : ReSekaiIcon.None, armed ? G.Look.Danger : G.Look.Panel, false, armed ? "再点一次删除这个谱面" : null))
			{
				if (!armed)
				{
					deleteArmed = e.Id;
				}
				else
				{
					SLCharts.Delete(e);
					deleteArmed = null;
					chartId = null;
					launcher.Status = "已删除";
					return col.Y;
				}
			}
			bool own = SLSongs.IsOwn(e.MusicId);
			Heading(col.Take(24f, 10f), "导出", own ? "歌曲包带音频和封面，发给别人就能玩" : "只有谱面，不带游戏的音频和封面");
			string[] labels = { "JSON", "服务器格式", "SUS", "USC", "歌曲包（zip）", "UniPjsk（sekai）" };
			string[] tips =
			{
				"游戏谱面编辑器的 JSON（MusicScoreMakerData），导入回来完全一样",
				"同一份 JSON，按游戏服务器存放的方式 gzip 再 base64",
				"游戏自己的谱面格式，游戏的解析器读回来是同一份谱面",
				"社区谱面格式（Sonolus、MikuMikuWorld 等）",
				own ? "OpenSekai 的歌曲包：谱面、音频、封面和歌曲信息，OpenSekai、UniPjsk 和 SekaiSL 都能导入" : "歌曲包要带音频，只有自制的歌能导出",
				own ? "UniPjsk 的工程文件，谱面、音频、封面都在里面" : "UniPjsk 的工程文件（不带音频，要在 UniPjsk 里自己加）"
			};
			// What has the whole song in it first, where there is one.
			int[] order = own ? new[] { 4, 5, 0, 1, 2, 3 } : new[] { 0, 1, 2, 3, 5 };
			// Too narrow for the icon and the longest name: the names alone.
			bool exportIcons = G.ButtonWidth(labels[5], ReSekaiIcon.Upload, 13, 44f) <= (col.W - 8f) / 2f;
			for (int row = 0; row < 3; row++)
			{
				Rect b = col.Take(44f, row == 2 ? 18f : 8f);
				float w2 = (b.width - 8f) / 2f;
				for (int k = 0; k < 2; k++)
				{
					if (row * 2 + k >= order.Length) break;
					int f = order[row * 2 + k];
					if (G.Button(new Rect(b.x + k * (w2 + 8f), b.y, w2, b.height), labels[f], exportIcons ? ReSekaiIcon.Upload : ReSekaiIcon.None, G.Look.Panel, false, tips[f]))
					{
						ExportChart(e, (SLCharts.Format)f);
					}
				}
			}
			return col.Y;
		}

		private static string SourceCaption(string source)
		{
			if (string.IsNullOrEmpty(source)) return null;
			if (source.StartsWith("creator:", StringComparison.Ordinal)) return "官方约稿谱面";
			if (source.StartsWith("official:", StringComparison.Ordinal)) return "改编自官方谱面";
			if (source.StartsWith("import:", StringComparison.Ordinal)) return "导入：" + source.Substring(7);
			if (source.StartsWith("copy:", StringComparison.Ordinal)) return "复制";
			return "自己新建";
		}

		private void ExportChart(SLCharts.Entry e, SLCharts.Format format)
		{
			string name = SLCharts.ExportFileName(e, format);
			string path = SLFileDialog.Supported ? SLFileDialog.SaveChart(name, format) : SLCharts.FreeExportPath(name);
			if (path == null) return;
			var warnings = new List<string>();
			string error = SLCharts.Export(e, path, format, warnings);
			if (error == null && SLAndroidFiles.Active)
			{
				try
				{
					// A pack is there to be sent to someone: the system's share sheet opens with it.
					bool share = format == SLCharts.Format.Zip || format == SLCharts.Format.Sekai;
					path = share ? SLAndroidFiles.Share(path, SLAndroidFiles.ExportFolder, SLAndroidFiles.Mime(format), "分享歌曲包")
						: SLAndroidFiles.Publish(path, SLAndroidFiles.ExportFolder, SLAndroidFiles.Mime(format));
				}
				catch (Exception ex)
				{
					error = "导出到“下载”文件夹失败，文件留在 " + path + "：" + ex.Message;
				}
			}
			launcher.Status = error ?? "已导出：" + path + (warnings.Count > 0 ? "（" + string.Join("；", warnings.Take(3)) + "）" : string.Empty);
			if (error == null && !SLFileDialog.Supported && !SLAndroidFiles.Active) SLFileDialog.OpenFolder(SLCharts.ExportDir);
		}

		private void DrawChartPlay(Rect r, SLCharts.Entry e, bool compact)
		{
			const float h = 48f;
			bool was = GUI.enabled;
			GUI.enabled = was && ready && Master.GetMasterMusicAll(e.MusicId) != null;
			PlayButtonWidths(r.width, h, compact, out float playWidth, out float autoWidth, out float perfectWidth);
			Rect play = new Rect(r.xMax - playWidth, r.center.y - h / 2f, playWidth, h);
			if (G.Button(play, "开始演奏", ReSekaiIcon.Play, G.Look.Accent, false, null, null, 15))
			{
				PlayChart(e, false);
			}
			float left = DrawAutoButtons(play, autoWidth, perfectWidth, perfect => PlayChart(e, true, perfect));
			GUI.enabled = was;
			if (Event.current.type == EventType.Repaint && left - r.x - 16f >= 120f)
			{
				G.Line(new Rect(r.x, r.y, left - r.x - 16f, r.height), e.Title, compact ? 13 : 14, G.TextColor, true);
			}
		}

		/// <summary>
		/// The widths of 开始演奏, 自动演奏 and 完美演奏 in a bar <paramref name="width"/> wide: roomy when the three fit, with
		/// tight margins when not, and shared out in proportion when even that is too wide (a phone's narrow pane).
		/// </summary>
		private static void PlayButtonWidths(float width, float h, bool compact, out float play, out float auto, out float perfect)
		{
			const float gaps = 20f;
			float Main(float pad) => G.ButtonWidth("开始演奏", ReSekaiIcon.Play, 15, h, null, ReSekaiIcon.None, null, true, pad);
			float Side(string text, float pad) => G.ButtonWidth(text, ReSekaiIcon.None, 14, h, null, ReSekaiIcon.None, null, false, pad);
			play = Main(compact ? 18f : 28f);
			auto = Side("自动演奏", 18f);
			perfect = Side("完美演奏", 18f);
			if (play + auto + perfect + gaps <= width) return;
			play = Main(10f);
			auto = Side("自动演奏", 10f);
			perfect = Side("完美演奏", 10f);
			float total = play + auto + perfect;
			if (total + gaps <= width) return;
			float k = Mathf.Max(0f, width - gaps) / total;
			play *= k;
			auto *= k;
			perfect *= k;
		}

		/// <summary>完美演奏 and 自动演奏, left of the play button; returns where they start.</summary>
		private static float DrawAutoButtons(Rect play, float autoWidth, float perfectWidth, Action<bool> run)
		{
			Rect auto = new Rect(play.x - 10f - autoWidth, play.y, autoWidth, play.height);
			if (G.Button(auto, "自动演奏", ReSekaiIcon.None, G.Look.Panel, false, "游戏的 AUTO：判定显示 AUTO、分数打折，看谱面用", null, 14))
			{
				run(false);
			}
			Rect perfect = new Rect(auto.x - 10f - perfectWidth, play.y, perfectWidth, play.height);
			if (G.Button(perfect, "完美演奏", ReSekaiIcon.None, G.Look.Panel, false, "自动演奏，但每个音符都像正点按下：全 PERFECT，正常计分和技能（不计成绩）", null, 14))
			{
				run(true);
			}
			return perfect.x;
		}

		/// <summary>Plays a library chart. Returns an error message, or null when the live is on its way.</summary>
		public string PlayChart(SLCharts.Entry e, bool auto, bool perfect = false)
		{
			if (launcher.Busy || !ready) return "还在同步或下载，稍后再试";
			MasterMusicAll music = Master.GetMasterMusicAll(e.MusicId);
			if (music == null) return $"谱面用的歌曲（编号 {e.MusicId}）不在当前游戏数据里";
			if (e.VocalId == 0 || (music.musicVocals ?? new MasterMusicVocal[0]).All(v => v.id != e.VocalId))
			{
				MasterMusicVocal vocal = (music.musicVocals ?? new MasterMusicVocal[0]).OrderBy(v => v.seq).FirstOrDefault();
				if (vocal == null) return "这首歌没有演唱版本";
				e.VocalId = vocal.id;
			}
			StartLive(e.MusicId, e.VocalId, string.IsNullOrEmpty(e.Difficulty) || e.Difficulty == "none" ? "master" : e.Difficulty, () => SLLaunch.RequestPlayChart(e, auto, perfect));
			return null;
		}

		/// <summary>Downloads what the live loads outside its own download step, then starts it (SLLaunch.PrepareLiveAsync).</summary>
		private void StartLive(int song, int vocal, string diff, Action start)
		{
			launcher.Run("准备演奏", false, async ct =>
			{
				await SLLaunch.PrepareLiveAsync(song, vocal, diff, (s, _) => launcher.Status = s, ct);
				await SLCdn.DownloadsDoneAsync(ct);
				start();
			}).Forget();
		}

		/// <summary>重放 a play of the statistics: downloads like a live, then plays its recording. Returns an error or null.</summary>
		public string StartReplay(SLStats.Play p)
		{
			if (launcher.Busy) return "正在忙，稍后再试";
			SLReplay.Recording r = SLReplay.Load(p.At);
			if (r == null) return $"这一局没有重放（只留最近 {SLReplay.Keep} 局，录制之前的版本也没有）";
			SLCharts.Entry chart = r.Head.ChartId != null ? SLCharts.Find(r.Head.ChartId) : null;
			if (r.Head.ChartId != null && chart == null) return "这一局的谱面已经删除了";
			StartLive(r.Head.MusicId, r.Head.VocalId, r.Head.Difficulty, () => SLLaunch.RequestReplay(r, chart));
			return null;
		}

		/// <summary>Downloads what the editor loads synchronously, then opens it (SLLaunch.OpenEditor). Returns an error or null.</summary>
		public string OpenEditor(SLCharts.Entry chart, int musicId, string difficulty, int vocalId)
		{
			if (launcher.Busy) return "正在忙，稍后再试";
			int song = chart?.MusicId ?? musicId;
			int vocal = SLCharts.ValidVocal(song, chart?.VocalId ?? vocalId);
			launcher.Run("打开编辑器", false, async ct =>
			{
				await SLLaunch.PrepareEditorAsync(song, vocal, (s, _) => launcher.Status = s, ct);
				await SLCdn.DownloadsDoneAsync(ct);
				SLLaunch.OpenEditor(chart, musicId, difficulty, vocalId);
			}).Forget();
			return null;
		}

		// ------------------------------------------------------------------ 约稿谱面 (official creators)

		private void DrawCreatorList(Rect view, float width)
		{
			List<MasterCustomMusicScoreOfficialCreator> all = Creators;
			if (all.Count == 0)
			{
				Message(view, ready ? "游戏数据里没有约稿谱面" : "同步完成后显示");
				return;
			}
			width = Mathf.Min(G.BeginScroll(12, view, ref chartScroll, all.Count * ChartRowHeight), width);
			int first = Mathf.Max(0, Mathf.FloorToInt(chartScroll.y / ChartRowHeight));
			int lastRow = Mathf.Min(all.Count - 1, Mathf.CeilToInt((chartScroll.y + view.height) / ChartRowHeight));
			for (int i = first; i <= lastRow; i++)
			{
				MasterCustomMusicScoreOfficialCreator c = all[i];
				bool on = c.id == creatorId;
				Rect row = new Rect(0f, i * ChartRowHeight, width, ChartRowHeight - 4f);
				if (G.ListRow(row, on, 0x6D00 + c.id) && !on) creatorId = c.id;
				if (Event.current.type != EventType.Repaint) continue;
				string lv = LevelText(c.Difficulty, c.playLevel);
				float lvWidth = G.Measure(lv, 12, false, ReSekaiFont.Mono) + 8f;
				G.Line(new Rect(row.x + 14f, row.y + 6f, row.width - 36f - lvWidth, 24f), c.title, 14, G.TextColor, on, TextAnchor.MiddleLeft, ReSekaiFont.Game);
				G.Text(new Rect(row.xMax - 14f - lvWidth, row.y + 6f, lvWidth, 24f), lv, 12, Legible(DifficultyColor(c.Difficulty), 4.5f), true, TextAnchor.MiddleRight, false, ReSekaiFont.Mono);
				string song = Master.GetMasterMusicAll(c.musicId)?.music?.title ?? ("#" + c.musicId);
				G.Line(new Rect(row.x + 14f, row.y + 30f, row.width - 28f, 18f), Author(c) + " · " + song, 12, G.TextFaint);
			}
			G.EndScroll();
		}

		private static string Author(MasterCustomMusicScoreOfficialCreator c)
		{
			return CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterCustomMusicScoreOfficialCreatorProfile(c.customMusicScoreOfficialCreatorProfileId)?.name ?? "官方";
		}

		private static SLCharts.Entry InLibrary(MasterCustomMusicScoreOfficialCreator c)
		{
			return SLCharts.All.FirstOrDefault(e => e.Source == "creator:" + c.scoreId);
		}

		private float DrawCreatorDetailBody(G.Column col, MasterCustomMusicScoreOfficialCreator c)
		{
			Heading(col.Take(24f, 10f), "约稿谱面", Author(c));
			string song = Master.GetMasterMusicAll(c.musicId)?.music?.title ?? ("#" + c.musicId);
			G.Line(col.Take(20f, 4f), $"{song} · {DifficultyLabel(c.Difficulty)} {c.playLevel}", 13, G.TextColor);
			G.Line(col.Take(20f, 12f), $"发布 {DateTimeOffset.FromUnixTimeMilliseconds(c.publishedStartAt).LocalDateTime:yyyy-MM-dd} · 谱面 {c.scoreId}", 12, G.TextDim);
			if (!string.IsNullOrEmpty(c.description))
			{
				// Wrapped to the column (a plain label would run on in one line and be cut at its right edge).
				float h = G.ParagraphHeight(c.description, 13, col.W);
				G.Paragraph(col.Take(Mathf.Min(h, 160f), 14f), c.description, 13, G.TextDim);
			}
			SLCharts.Entry have = InLibrary(c);
			Rect a = col.Take(44f, 18f);
			if (have != null)
			{
				if (G.Button(a, "已在我的谱面：打开", ReSekaiIcon.ChevronRight, G.Look.Outline))
				{
					tab = Tab.Charts;
					chartId = have.Id;
				}
			}
			else
			{
				bool was = GUI.enabled;
				GUI.enabled = was && ready && !launcher.Busy;
				if (G.Button(a, "下载到我的谱面", ReSekaiIcon.Download, G.Look.Accent, false, "从游戏 CDN 下载这份谱面（游戏谱面编辑器的格式），之后可以游玩、编辑、导出"))
				{
					AddCreatorChart(c);
				}
				GUI.enabled = was;
			}
			return col.Y;
		}

		/// <summary>Downloads an official creator chart into the library. Returns an error message, or null when started.</summary>
		public string AddCreatorChart(MasterCustomMusicScoreOfficialCreator c)
		{
			if (launcher.Busy) return "正在忙，稍后再试";
			launcher.Run("下载约稿谱面", false, async ct =>
			{
				SLCharts.Entry e = await SLCharts.AddOfficialCreatorChartAsync(c, ct);
				chartId = e.Id;
				launcher.Status = "已下载：" + e.Title;
			}).Forget();
			return null;
		}

		/// <summary>The detail panel of the chart tabs: what the selected chart is, its actions, the live settings, play.</summary>
		private void DrawChartsDetail(Rect rect)
		{
			G.Panel(rect);
			SLCharts.Entry e = tab == Tab.Charts ? CurrentChart : null;
			MasterCustomMusicScoreOfficialCreator c = tab == Tab.Creators ? CurrentCreator : null;
			if (e == null && c == null)
			{
				Message(rect, tab == Tab.Charts ? "选择左边的谱面" : "选择左边的约稿谱面", 14);
				if (launcher.Busy) launcher.DrawBusy(new Rect(rect.x + 24f, rect.yMax - 108f, rect.width - 48f, 84f));
				return;
			}
			bool compact = launcher.Compact || rect.height < 500f;
			float pad = compact ? 14f : 32f;
			float barHeight = e != null ? (compact ? 68f : 100f) : 0f;
			Rect bar = new Rect(rect.x + pad, rect.yMax - barHeight, rect.width - pad * 2f, barHeight);
			if (e != null)
			{
				BottomBar(rect, bar.y);
				Rect actions = compact ? new Rect(bar.x, bar.y + 10f, bar.width, 48f) : new Rect(bar.x, bar.y + 14f, bar.width, 72f);
				if (!launcher.DrawBusy(actions)) DrawChartPlay(actions, e, compact);
			}
			else if (launcher.Busy)
			{
				launcher.DrawBusy(new Rect(rect.x + 24f, rect.yMax - 108f, rect.width - 48f, 84f));
			}
			bool was = GUI.enabled;
			GUI.enabled = was && ready && !launcher.Busy;
			float top = rect.y + (compact ? 12f : 22f);
			Rect view = new Rect(rect.x + pad, top, rect.xMax - rect.x - pad - 8f, (e != null ? bar.y : rect.yMax - (launcher.Busy ? 120f : 12f)) - top);
			float width = Mathf.Min(G.BeginScroll(21, view, ref detailScroll, detailHeight), rect.width - pad * 2f);
			if (width >= 640f && e != null)
			{
				float leftWidth = Mathf.Round((width - 28f) * 0.5f);
				float a = DrawChartDetailBody(new G.Column(0f, 0f, leftWidth), e);
				var side = new G.Column(leftWidth + 28f, 0f, width - leftWidth - 28f);
				DrawQuickSettings(ref side);
				detailHeight = Mathf.Max(a, side.Y) + 16f;
			}
			else
			{
				float a = e != null ? DrawChartDetailBody(new G.Column(0f, 0f, width), e) : DrawCreatorDetailBody(new G.Column(0f, 0f, width), c);
				var rest = new G.Column(0f, a, width);
				if (e != null)
				{
					rest.Space(22f);
					DrawQuickSettings(ref rest);
				}
				detailHeight = rest.Y + 16f;
			}
			G.EndScroll();
			GUI.enabled = was;
		}

		/// <summary>Under the difficulty of a song: open the game's editor on it.</summary>
		private void DrawEditorEntry(ref G.Column col, MasterMusicAll music)
		{
			if (SLSongs.Find(music.id) is SLSong own)
			{
				DrawOwnSongEntry(ref col, own);
				return;
			}
			Rect r = col.Take(40f, 16f);
			float w = (r.width - 8f) / 2f;
			bool was = GUI.enabled;
			GUI.enabled = was && ready && !launcher.Busy && music.ExistDifficulty(difficulty);
			if (G.Button(new Rect(r.x, r.y, w, r.height), "改编这个难度", ReSekaiIcon.Pencil, G.Look.Line, false, "用游戏的谱面编辑器打开这个难度的官方谱面，保存成自己的谱面"))
			{
				OpenEditor(null, music.id, difficulty.ToString(), vocalId);
			}
			GUI.enabled = was && ready && !launcher.Busy;
			if (G.Button(new Rect(r.x + w + 8f, r.y, w, r.height), "新建空白谱面", ReSekaiIcon.Plus, G.Look.Line, false, "用这首歌的官方节拍新建一份空谱面"))
			{
				OpenEditor(null, music.id, "none", vocalId);
			}
			GUI.enabled = was;
		}
	}
}
