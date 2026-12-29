using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ReSekai;
using G = ReSekai.ReSekaiGui;

namespace Sekai.SLPlayer
{
	/// <summary>The song list: search, the units' tabs, filters and orders (the game's song select), 随机.</summary>
	public partial class SLBootDashboard
	{
		private const string PrefListUnit = "SL_LIST_UNIT";
		private const string PrefListClear = "SL_LIST_CLEAR";
		private const string PrefListKind = "SL_LIST_KIND";
		private const string PrefListMv = "SL_LIST_MV";
		private const string PrefListSort = "SL_LIST_SORT";

		/// <summary>The game's unit tabs (CategoryTabType), with 收藏 where it has the player's own lists.</summary>
		private static readonly string[] UnitLabels = { "全部", "★", "VS", "LN", "MMJ", "VBS", "WS", "25", "其他", "自制" };

		private static readonly string[] UnitTips =
		{
			null, "已收藏的歌曲", "VIRTUAL SINGER", "Leo/need", "MORE MORE JUMP!", "Vivid BAD SQUAD", "Wonderlands×Showtime", "25时，Nightcord见。", null, "自行导入或新建的歌曲"
		};

		private static readonly MusicTag[] UnitTags =
		{
			MusicTag.all, MusicTag.all, MusicTag.vocaloid, MusicTag.light_music_club, MusicTag.idol, MusicTag.street, MusicTag.theme_park, MusicTag.school_refusal, MusicTag.other, MusicTag.all
		};

		private const int UnitFavorites = 1, UnitOwn = 9;

		// The game's filter dialog (MusicSelectFilterDialog), and 已玩 / 未玩.
		private static readonly string[] ClearLabels = { "全部", "已玩", "未玩", "未 FC", "未 AP", "未达 S" };
		private static readonly string[] KindLabels = { "全部", "书下曲", "有 APPEND", "有约稿谱面" };
		private static readonly string[] MvLabels = { "3D MV", "2D MV", "原版 MV", "无 MV" };

		// The game's orders (MusicSelectSortDialog), and 最近演奏 / 编号. The saved number is the place in SortLabels.
		private static readonly string[] SortLabels = { "新歌在前", "等级", "最近演奏", "编号", "歌名", "最高分" };

#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
		/// <summary>The own songs' empty list: a Mac cannot make a song (no file dialog for its audio), only import a pack.</summary>
		private const string OwnSongsEmpty = "暂无自制歌曲：可在「我的谱面」中导入歌曲包（Mac 版暂不支持新建歌曲）";
#else
		private const string OwnSongsEmpty = "暂无自制歌曲：可在「我的谱面」中导入歌曲包，或新建歌曲";
#endif

		private static readonly int[] SortShown = { 0, 4, 1, 5, 2, 3 };
		private const int SortLevel = 1, SortRecent = 2, SortId = 3, SortTitle = 4, SortScore = 5;

		private const string PrefListSaved = "SL_LIST_SAVED";

		/// <summary>下载状态 of the filter.</summary>
		private static readonly string[] SavedLabels = { "全部", "已下载", "未下载" };

		private int listUnit, listClear, listKind, listMv, listSaved;
		private int listSort = -1;
		private HashSet<int>[] unitSongs;

		private bool filterOpen;
		private Vector2 filterScroll;
		private float filterHeight = 420f;

		private bool ListFiltered => listClear != 0 || listKind != 0 || listMv != 0 || listSaved != 0;

		private void LoadListPicks()
		{
			if (listSort >= 0) return;
			int Pick(string key, int count) => Mathf.Clamp(PlayerPrefs.GetInt(key, 0), 0, count - 1);
			listUnit = Pick(PrefListUnit, UnitLabels.Length);
			listClear = Pick(PrefListClear, ClearLabels.Length);
			listKind = Pick(PrefListKind, KindLabels.Length);
			listSaved = launcher.Downloads != null ? Pick(PrefListSaved, SavedLabels.Length) : 0;
			listMv = SLAndroidFiles.CanOpenMv ? Pick(PrefListMv, 1 << MvLabels.Length) : 0;
			listSort = Pick(PrefListSort, SortLabels.Length);
		}

		private void SaveListPicks()
		{
			PlayerPrefs.SetInt(PrefListUnit, listUnit);
			PlayerPrefs.SetInt(PrefListClear, listClear);
			PlayerPrefs.SetInt(PrefListKind, listKind);
			PlayerPrefs.SetInt(PrefListSaved, listSaved);
			PlayerPrefs.SetInt(PrefListMv, listMv);
			PlayerPrefs.SetInt(PrefListSort, listSort);
			PlayerPrefs.Save();
		}

		private void DrawList(Rect rect)
		{
			LoadListPicks();
			G.Panel(rect);
			bool compact = launcher.Compact;
			float pad = compact ? 12f : 20f;
			var col = new G.Column(rect.x + pad, rect.y + pad, rect.width - pad * 2f);
			bool was = GUI.enabled;
			GUI.enabled = was && ready;

			DrawTabs(col.Take(compact ? 34f : 36f, compact ? 8f : 12f));
			var tools = new G.Row(col.Take(compact ? G.ControlHeight : G.LargeControlHeight, compact ? 8f : 10f), 8f);
			Rect random = tools.FromRight(Mathf.Max(56f, G.ButtonWidth("随机", ReSekaiIcon.None, 14, tools.H, null, ReSekaiIcon.None, null, false, 14f)));
			ReSekaiIcon filterIcon = compact ? ReSekaiIcon.None : ReSekaiIcon.List;
			Rect filter = tools.FromRight(Mathf.Max(56f, G.ButtonWidth("筛选", filterIcon, 14, tools.H)));
			Rect field = tools.Rest();
			search = G.TextField(field, "sl-search", search, 40, SearchHint(field.width), ReSekaiIcon.Search);
			if (G.Button(filter, "筛选", filterIcon, ListFiltered ? G.Look.Tinted : G.Look.Panel, false, "筛选和排序", null, 14))
			{
				filterOpen = true;
				filterScroll = Vector2.zero;
			}
			if (G.Button(random, "随机", ReSekaiIcon.None, G.Look.Panel, false, "从下方列表中随机选择一首含 " + DifficultyLabel(difficulty) + " 难度的歌曲", null, 14) && !launcher.Busy) PickRandom();
			int unit = WrappedSegmented(ref col, UnitLabels, listUnit, 12, UnitTips, G.SegmentedHeight, compact ? 8f : 10f);
			if (unit >= 0 && unit != listUnit)
			{
				listUnit = unit;
				SaveListPicks();
			}

			string picks = search + "|" + listUnit + "|" + listClear + "|" + listKind + "|" + listMv + "|" + listSort + "|" + (listSaved != 0 ? listSaved + ":" + ReSekaiDownloads.Version : string.Empty) + "|";
			string key = picks + difficulty + "|" + SLFavorites.Version + "|" + SLNames.Version + "|" + SLStats.All.Count + "|" + musics.Count;
			if (shownFor != key)
			{
				// A new panel, or another difficulty in an order or filter that goes by it: stay with the picked song.
				bool same = shownFor != null && shownFor.StartsWith(picks);
				if (shownFor == null || (same && (listSort == SortLevel || listSort == SortScore || listClear >= 3))) locateSong = true;
				if (!same) listScroll = Vector2.zero;
				shownFor = key;
				shown.Clear();
				hits.Clear();
				IEnumerable<MasterMusicAll> list = FilterAndSort(FindMusics(search, hits));
				// Found by a name before found by a person, in whatever order is picked.
				shown.AddRange(hits.Count > 0 ? list.OrderBy(m => hits[m.id].Match) : list);
				if (spinId != 0 && shown.All(m => m.id != spinId)) spinId = 0;
			}

			Rect view = new Rect(col.X, col.Y, rect.xMax - col.X - 6f, rect.yMax - col.Y - (compact ? 8f : 14f));
			listHeight = view.height;
			if (shown.Count == 0)
			{
				bool narrowed = ListFiltered || listUnit != 0;
				Message(view, ready ? listUnit == UnitOwn && search.Length == 0 && !ListFiltered ? OwnSongsEmpty : narrowed ? "没有符合条件的歌曲，请检查筛选条件" : "没有符合条件的歌曲" : launcher.Busy ? "正在同步…" : "暂无歌曲数据");
			}
			else if (spinId != 0)
			{
				DrawSpin(view, Mathf.Min(view.width - 12f, col.W));
			}
			else
			{
				DrawSongs(view, col.W);
			}
			GUI.enabled = was;
		}

		private void DrawSongs(Rect view, float width)
		{
			if (locateSong)
			{
				locateSong = false;
				ScrollTo(ref listScroll, shown.FindIndex(m => m.id == musicId), shown.Count, RowHeight, view.height);
			}
			width = Mathf.Min(G.BeginScroll(10, view, ref listScroll, shown.Count * RowHeight), width);
			int first = Mathf.Max(0, Mathf.FloorToInt(listScroll.y / RowHeight));
			int lastRow = Mathf.Min(shown.Count - 1, Mathf.CeilToInt((listScroll.y + view.height) / RowHeight));
			float levelWidth = LevelColumnWidth();
			for (int i = first; i <= lastRow; i++)
			{
				MasterMusicAll m = shown[i];
				bool on = m.id == musicId;
				Rect row = new Rect(0f, i * RowHeight, width, RowHeight - 4f);
				if (G.ListRow(row, on, m.id) && !on && !launcher.Busy) SelectMusic(m.id);
				DrawSongRow(row, m, on, true, levelWidth);
			}
			G.EndScroll();
		}

		/// <summary>
		/// The width of the list's level column: its longest text (a difficulty's full name and a two-figure level, as
		/// "EXPERT 29") or the row of up to six clear marks under it, whichever is wider.
		/// </summary>
		private static float LevelColumnWidth()
		{
			float w = 62f;
			foreach (MusicDifficulty d in Difficulties) w = Mathf.Max(w, Mathf.Ceil(G.Measure(LevelText(d, 88), 12, false, ReSekaiFont.Mono)) + 2f);
			return w;
		}

		/// <summary>A difficulty's full name and its level (EASY 6, MASTER 31).</summary>
		private static string LevelText(MusicDifficulty d, int level) => (d == MusicDifficulty.none ? "?" : DifficultyLabel(d)) + " " + level;

		/// <summary>One song of the list: number, jacket, titles, the picked difficulty's level and the clear marks.</summary>
		private void DrawSongRow(Rect row, MasterMusicAll m, bool on, bool jacket, float rightWidth)
		{
			if (Event.current.type != EventType.Repaint) return;
			G.Text(new Rect(row.x + 2f, row.y, 42f, row.height), SLSongs.IsOwn(m.id) ? "自制" : m.id.ToString(), 12, on ? G.AccentInk : G.TextFaint, false, TextAnchor.MiddleRight);
			DrawJacket(new Rect(row.x + 54f, row.center.y - 21f, 42f, 42f), jacket ? m : null, false, 9f);

			// The level and the marks under it start at one line down the list.
			float right = row.xMax - 10f, levelX = right - rightWidth;
			// The picked difficulty's level, as in the game; for a song that does not have it MASTER's, or its hardest.
			bool has = m.ExistDifficulty(difficulty);
			MusicDifficulty d = has ? difficulty : m.ExistDifficulty(MusicDifficulty.master) ? MusicDifficulty.master : Difficulties.LastOrDefault(m.ExistDifficulty);
			int level = m.GetPlayLevelByDifficulty(d);
			if (level > 0) G.Text(new Rect(levelX, row.y + 6f, rightWidth, 22f), LevelText(d, level), 12, has ? Legible(DifficultyColor(d), 4.5f) : G.TextFaint, false, TextAnchor.MiddleLeft, false, ReSekaiFont.Mono);
			DrawDifficultyMarks(levelX, row.y + 37f, m);
			float end = levelX - 8f;
			if (SLFavorites.Has(m.id))
			{
				ReSekaiIcons.Draw(new Rect(end - 16f, row.center.y - 8f, 16f, 16f), ReSekaiIcon.StarFilled, G.KeyColor, 14f);
				end -= 20f;
			}
			// The download's mark left of the star; in a narrow list on the jacket's corner, the title needs the room.
			ReSekaiDownloads.Item saved = launcher.Downloads != null ? ReSekaiDownloads.Find(SLDownloads.Song, m.id.ToString()) : null;
			if (saved != null && saved.State != ReSekaiDownloads.State.None)
			{
				if (end - row.x - 108f < 170f)
				{
					// A ring, so that it stands out on a white jacket too.
					G.Dot(row.x + 88f, row.center.y + 13f, 11f, G.Hairline);
					G.Dot(row.x + 88f, row.center.y + 13f, 10f, G.PanelColor);
					ReSekaiDownloadsPage.Mark(new Rect(row.x + 79f, row.center.y + 4f, 18f, 18f), saved);
				}
				else if (ReSekaiDownloadsPage.Mark(new Rect(end - 17f, row.center.y - 9f, 18f, 18f), saved)) end -= 22f;
			}

			// Under the title: what the search found, when that is not a name shown here; else the Chinese title.
			string under = hits.TryGetValue(m.id, out SLNames.Hit hit) && hit.Why != null ? hit.Why : SLNames.Chinese(m);
			Rect text = new Rect(row.x + 108f, row.y, end - row.x - 108f, row.height);
			if (under == null)
			{
				G.Line(text, m.music.title, 14, G.TextColor, on, TextAnchor.MiddleLeft, ReSekaiFont.Game);
			}
			else
			{
				G.Line(new Rect(text.x, text.y + 5f, text.width, 22f), m.music.title, 14, G.TextColor, on, TextAnchor.MiddleLeft, ReSekaiFont.Game);
				G.Line(new Rect(text.x, text.y + 27f, text.width, 18f), under, 12, G.TextFaint);
			}
		}

		/// <summary>A song's jacket, or a plain tile while there is none (<paramref name="music"/> null: always).</summary>
		private void DrawJacket(Rect r, MasterMusicAll music, bool big, float radius)
		{
			if (Event.current.type != EventType.Repaint) return;
			Texture t = music == null ? null : jackets.Get(music, big);
			if (t != null)
			{
				GUI.DrawTexture(r, t, UnityEngine.ScaleMode.StretchToFill, true, 0f, G.Tint(Color.white), 0f, radius);
				return;
			}
			G.Round(r, radius, G.Raised);
			ReSekaiIcons.Draw(r, ReSekaiIcon.Music, G.Alpha(G.TextFaint, 0.6f), r.width * 0.42f);
		}

		/// <summary>Brings a list's row to the middle of its view; a row that is not there (-1) moves nothing.</summary>
		private static void ScrollTo(ref Vector2 scroll, int row, int rows, float rowHeight, float viewHeight)
		{
			if (row < 0) return;
			scroll.y = Mathf.Clamp((row + 0.5f) * rowHeight - viewHeight / 2f, 0f, Mathf.Max(0f, rows * rowHeight - viewHeight));
		}

		/// <summary>The longest hint of the song search that fits a field this wide (with the search icon in it).</summary>
		private static string SearchHint(float fieldWidth)
		{
			// 编号, as the other apps' search boxes say it (the sort chip and the song page say 编号 / No. too).
			const string longHint = "搜索歌名、译名、别名、作者、编号", shortHint = "歌名、别名、作者、编号";
			float room = fieldWidth - 56f;
			return G.Measure(longHint, 14) <= room ? longHint : G.Measure(shortHint, 14) <= room ? shortHint : "搜索";
		}

		// ------------------------------------------------------------------ filters and orders

		/// <summary>The picked unit, filters and order on the search's songs (the master order is the newest first).</summary>
		private IEnumerable<MasterMusicAll> FilterAndSort(List<MasterMusicAll> found)
		{
			var lastPlayed = new Dictionary<int, long>();
			foreach (SLStats.Play p in SLStats.All)
			{
				if (p.ChartId == null) lastPlayed[p.MusicId] = Math.Max(p.At, lastPlayed.TryGetValue(p.MusicId, out long at) ? at : 0L);
			}
			bool Played(MasterMusicAll m) => lastPlayed.ContainsKey(m.id) || StatsDifficulties.Any(d => SLRecords.Get(m.id, d.ToString()) != null);
			SLRecords.Record Best(MasterMusicAll m) => SLRecords.Get(m.id, difficulty.ToString());

			IEnumerable<MasterMusicAll> list = found;
			if (listUnit == UnitFavorites)
			{
				list = list.Where(m => SLFavorites.Has(m.id));
			}
			else if (listUnit == UnitOwn)
			{
				list = list.Where(m => SLSongs.IsOwn(m.id));
			}
			else if (listUnit > 0)
			{
				HashSet<int> songs = UnitSongs(listUnit);
				list = list.Where(m => songs.Contains(m.id));
			}
			switch (listClear)
			{
			case 1:
				list = list.Where(Played);
				break;
			case 2:
				list = list.Where(m => !Played(m));
				break;
			case 3:
				list = list.Where(m => m.ExistDifficulty(difficulty) && Best(m)?.FullCombo != true);
				break;
			case 4:
				list = list.Where(m => m.ExistDifficulty(difficulty) && Best(m)?.AllPerfect != true);
				break;
			case 5:
				list = list.Where(m => m.ExistDifficulty(difficulty) && !(Best(m) is SLRecords.Record r && RankText(r.Score, m.GetPlayLevelByDifficulty(difficulty), null) == "S"));
				break;
			}
			switch (listKind)
			{
			case 1:
				list = list.Where(m => m.music.isNewlyWrittenMusic);
				break;
			case 2:
				list = list.Where(m => m.ExistDifficulty(MusicDifficulty.append));
				break;
			case 3:
				var charted = new HashSet<int>(Creators.Select(c => c.musicId));
				list = list.Where(m => charted.Contains(m.id));
				break;
			}
			if (listMv != 0) list = list.Where(m => (listMv & MvKinds(m)) != 0);
			if (listSaved != 0)
			{
				var saved = new HashSet<string>(ReSekaiDownloads.Downloaded.Select(i => i.key));
				list = list.Where(m => (SLSongs.IsOwn(m.id) || saved.Contains(m.id.ToString())) == (listSaved == 1));
			}

			switch (listSort)
			{
			case SortLevel:
				// The picked difficulty's level, highest first (songs without it last).
				return list.OrderByDescending(m => m.ExistDifficulty(difficulty) ? m.GetPlayLevelByDifficulty(difficulty) : -1);
			case SortScore:
				return list.OrderByDescending(m => Best(m)?.Score ?? -1);
			case SortRecent:
				return list.OrderByDescending(m => lastPlayed.TryGetValue(m.id, out long at) ? at : 0L);
			case SortTitle:
				return list.OrderBy(m => string.IsNullOrEmpty(m.music.pronunciation) ? m.music.title : m.music.pronunciation, StringComparer.Ordinal);
			case SortId:
				// The song's number, oldest first: the order the community lists songs in.
				return list.OrderBy(m => m.id);
			default:
				return list;
			}
		}

		private HashSet<int> UnitSongs(int unit)
		{
			if (unitSongs == null) unitSongs = new HashSet<int>[UnitLabels.Length];
			return unitSongs[unit] ?? (unitSongs[unit] = new HashSet<int>((Master.GetMasterMusicTags(UnitTags[unit]) ?? new MasterMusicTag[0]).Select(t => t.musicId)));
		}

		/// <summary>The kinds of MV a song has, as bits in the order of MvLabels.</summary>
		private static int MvKinds(MasterMusicAll m)
		{
			MusicCategory[] have = m.music.Categories;
			int bits = (have.Contains(MusicCategory.mv) ? 1 : 0) | (have.Contains(MusicCategory.mv_2d) ? 2 : 0) | (have.Contains(MusicCategory.original) ? 4 : 0);
			return bits != 0 ? bits : 8;
		}

		/// <summary>筛选和排序, over the darkened page; what is picked shows at once.</summary>
		private void DrawFilterDialog()
		{
			const float pad = 24f;
			bool compact = launcher.Compact;
			float head = compact ? 46f : 56f, foot = compact ? 52f : 64f;
			Rect full = G.Area;
			float w = Mathf.Min(580f, full.width - 32f);
			float h = Mathf.Min(head + filterHeight + foot, full.height - 16f);
			Rect panel = new Rect(full.center.x - w / 2f, full.center.y - h / 2f, w, h);
			Event e = Event.current;
			if (e.type == EventType.MouseDown && !panel.Contains(e.mousePosition))
			{
				filterOpen = false;
				e.Use();
				return;
			}
			G.FloatingPanel(panel, 20f);
			G.Text(new Rect(panel.x + pad, panel.y, panel.width - 100f, head), "筛选和排序", 17, G.TextColor, true);
			if (G.Button(new Rect(panel.xMax - 52f, panel.y + (head - 36f) / 2f, 36f, 36f), null, ReSekaiIcon.Close, G.Look.Ghost, false, "关闭")) filterOpen = false;

			Rect view = new Rect(panel.x + pad, panel.y + head, panel.width - pad - 12f, panel.height - head - foot);
			float width = Mathf.Min(G.BeginScroll(32, view, ref filterScroll, filterHeight), panel.width - pad * 2f);
			var col = new G.Column(0f, 2f, width);
			bool changed = false;
			int picked = Chips(ref col, compact, "排序", listSort == SortLevel || listSort == SortScore ? "按 " + DifficultyLabel(difficulty) : null,
				SortShown.Select(i => SortLabels[i]).ToArray(), i => SortShown[i] == listSort);
			if (picked >= 0)
			{
				listSort = SortShown[picked];
				changed = true;
			}
			picked = Chips(ref col, compact, "完成情况", "未 FC、未 AP、未达 S 以 " + DifficultyLabel(difficulty) + " 为准", ClearLabels, i => i == listClear);
			if (picked >= 0)
			{
				listClear = picked;
				changed = true;
			}
			picked = Chips(ref col, compact, "曲目", null, KindLabels, i => i == listKind);
			if (picked >= 0)
			{
				listKind = picked;
				changed = true;
			}
			picked = launcher.Downloads == null ? -1 : Chips(ref col, compact, "下载状态", null, SavedLabels, i => i == listSaved);
			if (picked >= 0)
			{
				listSaved = picked;
				changed = true;
			}
			if (SLAndroidFiles.CanOpenMv)
			{
				picked = Chips(ref col, compact, "MV", "可多选", MvLabels, i => (listMv & (1 << i)) != 0);
				if (picked >= 0)
				{
					listMv ^= 1 << picked;
					changed = true;
				}
			}
			G.EndScroll();
			if (Event.current.type == EventType.Repaint) filterHeight = col.Y;

			Rect bar = new Rect(panel.x + pad, panel.yMax - foot, panel.width - pad * 2f, foot);
			G.Fill(new Rect(panel.x + 1f, bar.y, panel.width - 2f, 1f), G.Hairline);
			var row = new G.Row(bar, 10f);
			if (G.Button(row.FromRight(96f, 40f), "完成", ReSekaiIcon.None, G.Look.Accent, false, null, null, 14)) filterOpen = false;
			bool was = GUI.enabled;
			GUI.enabled = was && (ListFiltered || listSort != 0);
			if (G.Button(row.FromRight(80f, 40f), "重置", ReSekaiIcon.None, G.Look.Line, false, null, null, 14))
			{
				listClear = listKind = listMv = listSort = listSaved = 0;
				changed = true;
			}
			GUI.enabled = was;
			G.Text(row.Rest(), "共 " + shown.Count + " 首", 13, G.TextDim);
			if (changed) SaveListPicks();
		}

		/// <summary>A heading and its choices as pills, as many to a line as fit; the one clicked, or -1.</summary>
		private static int Chips(ref G.Column col, bool compact, string title, string note, string[] labels, Func<int, bool> on)
		{
			float height = compact ? 32f : 34f, gap = compact ? 6f : 8f;
			Heading(col.Take(compact ? 22f : 24f, gap), title, note);
			int result = -1;
			float x = 0f;
			Rect line = col.Take(height, gap);
			for (int i = 0; i < labels.Length; i++)
			{
				float w = Mathf.Max(56f, G.ChipWidth(labels[i], null) + 4f);
				if (x > 0f && x + w > col.W)
				{
					x = 0f;
					line = col.Take(height, gap);
				}
				if (G.Button(new Rect(line.x + x, line.y, w, height), labels[i], ReSekaiIcon.None, G.Look.Line, on(i), null, null, 13, ReSekaiIcon.None, null, null, height / 2f)) result = i;
				x += w + gap;
			}
			col.Space(compact ? 6f : 12f);
			return result;
		}

		// ------------------------------------------------------------------ 随机

		// The game's 随机 (ScreenLayerSoloLiveMusicSelectBase.ExecuteShuffle, MusicSelectListView.ExecuteShuffleAsync): the song
		// is drawn first; the endless list shoots off at ShuffleSpeed, slows to ShuffleStopSpeed, and keeps that speed until
		// the drawn song comes by (or ShuffleTimeout passes); then it snaps to the song. No jackets and no taps meanwhile.
		// The speeds are in the game list's units, whose cells are 144 high.
		private const float SpinUnit = RowHeight / 144f;
		private const float SpinDeceleration = 0.08f; // the list's ScrollRect.decelerationRate
		private const float SpinSnapSpeed = 2000f * SpinUnit; // its snapSelectedCellSpd

		/// <summary>The drawn song while the list spins, else 0.</summary>
		private int spinId;

		/// <summary>Where the spinning list is: it goes round and round, this only grows.</summary>
		private float spinPos;
		private float spinSpeed, spinLeft;

		/// <summary>The row that is caught (counted through the rounds) and where the list stops on it; -1 while it runs.</summary>
		private int spinRow = -1;
		private float spinStop;

		/// <summary>One of the listed songs that have the picked difficulty; another one than now when there is one.</summary>
		private void PickRandom()
		{
			List<MasterMusicAll> from = shown.Where(m => m.ExistDifficulty(difficulty)).ToList();
			if (from.Count > 1) from.RemoveAll(m => m.id == musicId);
			if (from.Count == 0)
			{
				launcher.Say(shown.Count == 0 ? "列表中没有歌曲" : "列表中没有 " + DifficultyLabel(difficulty) + " 难度的歌曲");
				return;
			}
			spinId = from[UnityEngine.Random.Range(0, from.Count)].id;
			spinPos = listScroll.y;
			spinSpeed = ClientConfig.SoloLive.ShuffleSpeed * SpinUnit;
			spinLeft = ClientConfig.SoloLive.ShuffleTimeout;
			spinRow = -1;
			GUIUtility.keyboardControl = 0;
		}

		private void TickSpin()
		{
			if (spinId == 0) return;
			if (launcher.Busy || launcher.Page != 0 || tab != Tab.Songs || settingsOpen || listHeight <= 0f)
			{
				spinId = 0;
				return;
			}
			float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
			if (spinRow >= 0)
			{
				spinPos = Mathf.MoveTowards(spinPos, spinStop, SpinSnapSpeed * dt);
				if (Mathf.Approximately(spinPos, spinStop)) EndSpin();
				return;
			}
			float stop = ClientConfig.SoloLive.ShuffleStopSpeed * SpinUnit;
			if (spinSpeed > stop)
			{
				spinSpeed = Mathf.Max(stop, spinSpeed * Mathf.Pow(SpinDeceleration, dt));
			}
			else
			{
				int n = shown.Count, at = shown.FindIndex(m => m.id == spinId);
				// The game's list also has a cell above and one below what shows.
				int first = Mathf.FloorToInt(spinPos / RowHeight) - 1, end = Mathf.FloorToInt((spinPos + listHeight) / RowHeight) + 1;
				for (int row = first; row <= end; row++)
				{
					if ((row % n + n) % n != at) continue;
					// To where the list itself shows the song: nothing jumps when it takes over again.
					Vector2 rest = Vector2.zero;
					ScrollTo(ref rest, at, n, RowHeight, listHeight);
					spinRow = row;
					spinStop = (row - at) * RowHeight + rest.y;
					return;
				}
				spinLeft -= dt;
				if (spinLeft < 0f)
				{
					EndSpin();
					return;
				}
			}
			spinPos += spinSpeed * dt;
		}

		private void EndSpin()
		{
			int id = spinId;
			spinId = 0;
			if (id != musicId) SelectMusic(id);
			locateSong = true;
		}

		private void DrawSpin(Rect view, float width)
		{
			if (Event.current.type != EventType.Repaint) return;
			GUI.BeginGroup(view);
			int n = shown.Count, first = Mathf.FloorToInt(spinPos / RowHeight);
			float levelWidth = LevelColumnWidth();
			for (int row = first; row * RowHeight < spinPos + view.height; row++)
			{
				Rect r = new Rect(0f, row * RowHeight - spinPos, width, RowHeight - 4f);
				bool caught = row == spinRow;
				if (caught) G.Round(r, 14f, G.Accent(0.16f));
				DrawSongRow(r, shown[(row % n + n) % n], caught, caught, levelWidth);
			}
			GUI.EndGroup();
		}

		/// <summary>The song's page while the list spins (the game's shuffle view in place of the song).</summary>
		private void DrawShuffle(Rect rect)
		{
			G.Panel(rect);
			float side = Mathf.Min(140f, rect.height * 0.36f);
			Rect tile = new Rect(rect.center.x - side / 2f, rect.center.y - side * 0.5f - 26f, side, side);
			G.Round(tile, 20f, G.Raised);
			G.RoundOutline(tile, 20f, 2f, G.AccentLight);
			G.Text(tile, "?", Mathf.RoundToInt(side * 0.42f), G.AccentInk, false, TextAnchor.MiddleCenter, false, ReSekaiFont.Display);
			G.Text(new Rect(rect.x, tile.yMax + 14f, rect.width, 26f), "随机选曲 · " + DifficultyLabel(difficulty), 15, G.TextDim, false, TextAnchor.MiddleCenter);
		}
	}
}
