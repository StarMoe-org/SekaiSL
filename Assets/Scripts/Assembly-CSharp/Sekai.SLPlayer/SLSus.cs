using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Sekai.Live;
using Sekai.MusicScoreMaker.Ingame.Models;
using NBT = Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// Writes a chart of the game's editor as SUS that the game's own parser (Sekai.SUS.Converter) reads back to the same
	/// chart. The rules below are that parser's: notes are keyed by (position, left lane) and merged line by line, so the
	/// lines go in a fixed order (skip markers, other channel-1 lines, channel 5, slides, guides); slide and guide channels
	/// are hex (16 of each at once); CRLF line ends. What the editor allows but SUS cannot say is reported in warnings.
	/// </summary>
	public static class SLSus
	{
		public const int TicksPerBeat = 480;
		public const int TicksPerBar = 1920;
		private const string LaneChars = "23456789abcd";
		private const string WidthChars = "123456789abc";
		private const string HexChars = "0123456789abcdef";
		private const string IdChars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
		private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

		/// <summary>First line of SekaiSL's SUS (a comment for SUS readers): 1x3 / 1x4 here mean what the game's parser reads.</summary>
		public const string DialectLine = "This file was written by SekaiSL: SUS as the game's own parser reads it (1x3 = attach marker, 1x4 = skill).";

		// Line groups, written in this order (Converter merges notes at the same key in file order).
		private const int SkipMarkers = 0, Channel1 = 1, Channel5 = 2, Slides = 3, Guides = 4;

		private sealed class Item
		{
			public int Group;
			public int Bar;
			public string Channel;
			public int Offset;
			public string Value;
			public float Speed = 1f;
		}

		private sealed class Writer
		{
			public readonly List<Item> Items = new List<Item>();
			public readonly List<string> Warnings;
			/// <summary>Keys (ticks, left lane) taken by notes that are not guides: guide points there inherit them.</summary>
			public readonly HashSet<(long, int)> NoteKeys = new HashSet<(long, int)>();
			/// <summary>The (first) note written at each key of <see cref="NoteKeys"/>.</summary>
			public readonly Dictionary<(long, int), MusicScoreNoteBase> KeyNote = new Dictionary<(long, int), MusicScoreNoteBase>();
			/// <summary>Keys of guide points that want critical (they take it from a note at their key).</summary>
			public readonly HashSet<(long, int)> GuideCriticalKeys = new HashSet<(long, int)>();
			/// <summary>The root of each slide point.</summary>
			public readonly Dictionary<int, MusicScoreNoteBase> Root = new Dictionary<int, MusicScoreNoteBase>();
			/// <summary>Keys of guide points: a note line at one of them changes the guide point.</summary>
			public readonly HashSet<(long, int)> GuideKeys = new HashSet<(long, int)>();

			public Writer(List<string> warnings)
			{
				Warnings = warnings;
			}

			public void Add(int group, long ticks, string channel, string value, float speed = 1f)
			{
				Items.Add(new Item { Group = group, Bar = (int)(ticks / TicksPerBar), Offset = (int)(ticks % TicksPerBar), Channel = channel, Value = value, Speed = speed });
			}

			public void Warn(string text)
			{
				if (Warnings.Count < 50) Warnings.Add(text);
			}
		}

		public static string Write(MusicScoreMakerData data, string title, List<string> warnings)
		{
			return Write(data.NoteList ?? new List<MusicScoreNoteBase>(), data.MusicScoreEventDataList ?? new List<MusicScoreEventData>(), title, warnings);
		}

		public static string Write(IList<MusicScoreNoteBase> notes, IList<MusicScoreEventData> events, string title, List<string> warnings)
		{
			var w = new Writer(warnings);
			var byId = new Dictionary<int, MusicScoreNoteBase>();
			foreach (MusicScoreNoteBase n in notes)
			{
				if (n != null) byId[n.id] = n;
			}

			// Singles and chains (a slide or guide is a doubly linked list from its root); hold combos are the game's own.
			var singles = new List<MusicScoreNoteBase>();
			var chains = new List<List<MusicScoreNoteBase>>();
			foreach (MusicScoreNoteBase n in byId.Values.Where(n => n.previousConnectionId == -1 && n.noteBaseType != NBT.LongHoldCombo).OrderBy(n => n.ticks).ThenBy(n => n.laneStart))
			{
				if (n.nextConnectionId == -1)
				{
					singles.Add(n);
					continue;
				}
				var chain = new List<MusicScoreNoteBase> { n };
				var seen = new HashSet<int> { n.id };
				for (int next = n.nextConnectionId; next != -1 && byId.TryGetValue(next, out MusicScoreNoteBase m) && seen.Add(m.id); next = m.nextConnectionId)
				{
					if (m.noteBaseType != NBT.LongHoldCombo) chain.Add(m);
				}
				chains.Add(chain);
			}
			var slides = chains.Where(c => IsSlideRoot(c[0].noteBaseType)).ToList();
			foreach (List<MusicScoreNoteBase> c in slides)
			{
				foreach (MusicScoreNoteBase n in c) w.Root[n.id] = c[0];
			}
			var guides = chains.Where(c => c[0].noteBaseType == NBT.Guide).ToList();
			int odd = chains.Count - slides.Count - guides.Count;
			if (odd > 0) w.Warn($"{odd} 条连线的开头既不是长条也不是辅助线，没有导出");

			foreach (MusicScoreNoteBase n in singles) AddKey(w, n);
			foreach (List<MusicScoreNoteBase> c in slides)
			{
				// Attached points (isSkip) get their lanes from the game (Converter's skip fix-up), so they take a free key later.
				foreach (MusicScoreNoteBase n in c.Where(n => !n.isSkip)) AddKey(w, n);
			}
			foreach (List<MusicScoreNoteBase> c in guides)
			{
				for (int i = 0; i < c.Count; i++)
				{
					w.GuideKeys.Add((c[i].ticks, c[i].laneStart));
					if (GuideWantsCritical(c, i)) w.GuideCriticalKeys.Add((c[i].ticks, c[i].laneStart));
				}
			}

			foreach (MusicScoreNoteBase n in singles) WriteSingle(w, n);
			foreach ((List<MusicScoreNoteBase> c, int ch) in Allocate(w, slides, "长条")) WriteSlide(w, c, ch);
			foreach ((List<MusicScoreNoteBase> c, int ch) in Allocate(w, guides, "辅助线")) WriteGuide(w, c, ch);

			var sb = new StringBuilder();
			sb.Append(DialectLine).Append("\r\n");
			sb.Append("#REQUEST \"ticks_per_beat ").Append(TicksPerBeat).Append("\"\r\n");
			// The parser looks for "#BPM", "#TIL00" and "#VOLUME" anywhere in a line: no '#' (nor quotes, line ends) in the title.
			if (!string.IsNullOrEmpty(title)) sb.Append("#TITLE \"").Append(new string(title.Where(ch => ch != '#' && ch != '"' && ch != '\r' && ch != '\n').ToArray())).Append("\"\r\n");
			WriteEvents(w, events, sb);
			foreach (string line in Lines(w)) sb.Append(line).Append("\r\n");
			return sb.ToString();
		}

		private static bool IsSlideRoot(NBT t) => t == NBT.Long || t == NBT.FrictionLong || t == NBT.FrictionHideLong;

		/// <summary>
		/// A left lane for an attached point where no other note or guide point is: the parser merges lines by (position, left
		/// lane), and the point's lanes are recomputed from the slide anyway.
		/// </summary>
		private static int FreeLane(Writer w, MusicScoreNoteBase n)
		{
			for (int d = 0; d < 12; d++)
			{
				foreach (int l in new[] { n.laneStart - d, n.laneStart + d })
				{
					if (l < 0 || l > 11 || w.NoteKeys.Contains((n.ticks, l)) || w.GuideKeys.Contains((n.ticks, l))) continue;
					w.NoteKeys.Add((n.ticks, l));
					return l;
				}
			}
			w.Warn($"第 {Bar(n.ticks)} 小节：附着点所在时刻 12 条轨道都有音符，可能和别的音符合并");
			return Math.Max(0, Math.Min(11, n.laneStart));
		}

		private static void AddKey(Writer w, MusicScoreNoteBase n)
		{
			if (w.NoteKeys.Add((n.ticks, n.laneStart))) w.KeyNote[(n.ticks, n.laneStart)] = n;
			else w.Warn($"第 {Bar(n.ticks)} 小节：同一时刻、同一起始轨道有两个音符，SUS 只能存一个（游戏读回时会合并）");
		}

		private static string Bar(long ticks) => (ticks / TicksPerBar + 1).ToString(Inv);

		/// <summary>Lane and width characters, or null (reported) when the note is outside the 12 lanes or past bar 999.</summary>
		private static bool Place(Writer w, MusicScoreNoteBase n, out string lane, out string width)
		{
			lane = width = null;
			if (n.laneStart < 0 || n.laneEnd > 11 || n.laneEnd < n.laneStart || n.ticks < 0)
			{
				w.Warn($"第 {Bar(n.ticks)} 小节：音符位置超出 12 条轨道，没有导出");
				return false;
			}
			if (n.ticks / TicksPerBar > 999)
			{
				w.Warn("SUS 无法写入第 1000 小节之后的内容，该部分未导出");
				return false;
			}
			lane = LaneChars[n.laneStart].ToString();
			width = WidthChars[n.laneEnd - n.laneStart].ToString();
			return true;
		}

		private static bool Critical(MusicScoreNoteBase n) => n.type == NoteType.Critical;

		private static string Direction(MusicScoreNoteBase n) => n.direction == NoteDirection.Left ? "3" : n.direction == NoteDirection.Right ? "4" : "1";

		private static void Ease(Writer w, MusicScoreNoteBase n, string lane, string width)
		{
			if (n.noteLineType == NoteLineType.EaseIn) w.Add(Channel5, n.ticks, "5" + lane, "2" + width);
			else if (n.noteLineType == NoteLineType.EaseOut) w.Add(Channel5, n.ticks, "5" + lane, "5" + width);
		}

		private static void WriteSingle(Writer w, MusicScoreNoteBase n)
		{
			if (!Place(w, n, out string l, out string wd)) return;
			bool c = Critical(n);
			switch (n.noteBaseType)
			{
			case NBT.Normal:
				w.Add(Channel1, n.ticks, "1" + l, (c ? "2" : "1") + wd, n.speedRatio);
				break;
			case NBT.Flick:
				w.Add(Channel1, n.ticks, "1" + l, (c ? "2" : "1") + wd, n.speedRatio);
				w.Add(Channel5, n.ticks, "5" + l, Direction(n) + wd);
				break;
			case NBT.FrictionFlick:
				w.Add(Channel1, n.ticks, "1" + l, (c ? "6" : "5") + wd, n.speedRatio);
				w.Add(Channel5, n.ticks, "5" + l, Direction(n) + wd);
				break;
			case NBT.Friction:
				w.Add(Channel1, n.ticks, "1" + l, (c ? "6" : "5") + wd, n.speedRatio);
				break;
			case NBT.FrictionHide:
				w.Add(Channel1, n.ticks, "1" + l, (c ? "8" : "7") + wd, n.speedRatio);
				break;
			default:
				w.Warn($"第 {Bar(n.ticks)} 小节：单独的 {n.noteBaseType} 点（没有连线）没有导出");
				break;
			}
		}

		/// <summary>Hex channels: a channel is free for a chain once its previous chain ended strictly earlier.</summary>
		private static IEnumerable<(List<MusicScoreNoteBase>, int)> Allocate(Writer w, List<List<MusicScoreNoteBase>> chains, string what)
		{
			var lastEnd = Enumerable.Repeat(long.MinValue, 16).ToArray();
			int dropped = 0;
			foreach (List<MusicScoreNoteBase> c in chains.OrderBy(c => c[0].ticks))
			{
				if (c.Count < 2) continue;
				int ch = Array.FindIndex(lastEnd, e => e < c[0].ticks);
				if (ch < 0)
				{
					dropped++;
					continue;
				}
				lastEnd[ch] = c[c.Count - 1].ticks;
				yield return (c, ch);
			}
			if (dropped > 0) w.Warn($"同时超过 16 条{what}：{dropped} 条没有导出");
		}

		private static void WriteSlide(Writer w, List<MusicScoreNoteBase> c, int ch)
		{
			string[] lanes = new string[c.Count], widths = new string[c.Count];
			for (int i = 0; i < c.Count; i++)
			{
				if (!Place(w, c[i], out lanes[i], out widths[i])) return;
			}
			string id = HexChars[ch].ToString();
			for (int i = 0; i < c.Count; i++)
			{
				MusicScoreNoteBase n = c[i];
				if (n.isSkip && i > 0 && i < c.Count - 1)
				{
					lanes[i] = LaneChars[FreeLane(w, n)].ToString();
					widths[i] = "1";
				}
				string l = lanes[i], wd = widths[i], line = "3" + l + id;
				bool crit = Critical(n) && (i == 0 || EndMarkedCritical(w, n, c[0]));
				if (i == 0)
				{
					// Friction / FrictionHide before the slide start: Long merged into them gives FrictionLong / FrictionHideLong.
					if (n.noteBaseType == NBT.FrictionLong) w.Add(Channel1, n.ticks, "1" + l, (crit ? "6" : "5") + wd);
					else if (n.noteBaseType == NBT.FrictionHideLong) w.Add(Channel1, n.ticks, "1" + l, (crit ? "8" : "7") + wd);
					else if (crit) w.Add(Channel1, n.ticks, "1" + l, "2" + wd);
					Ease(w, n, l, wd);
					w.Add(Slides, n.ticks, line, "1" + wd, n.speedRatio);
				}
				else if (i < c.Count - 1)
				{
					if (n.noteBaseType != NBT.Connection && n.noteBaseType != NBT.HiddenConnection)
					{
						w.Warn($"第 {Bar(n.ticks)} 小节：长条中间的 {n.noteBaseType} 在 SUS 里会结束长条，按中继点导出");
					}
					// The skip marker has to be the first line touching the key, or the point is dropped.
					if (n.isSkip) w.Add(SkipMarkers, n.ticks, "1" + l, "3" + wd);
					Ease(w, n, l, wd);
					w.Add(Slides, n.ticks, line, (n.noteBaseType == NBT.HiddenConnection ? "5" : "3") + wd);
				}
				else
				{
					switch (n.noteBaseType)
					{
					case NBT.Flick:
						if (crit) w.Add(Channel1, n.ticks, "1" + l, "2" + wd);
						w.Add(Channel5, n.ticks, "5" + l, Direction(n) + wd);
						break;
					case NBT.FrictionFlick:
						w.Add(Channel1, n.ticks, "1" + l, (crit ? "6" : "5") + wd);
						w.Add(Channel5, n.ticks, "5" + l, Direction(n) + wd);
						break;
					case NBT.Friction:
						w.Add(Channel1, n.ticks, "1" + l, (crit ? "6" : "5") + wd);
						break;
					case NBT.FrictionHide:
						w.Add(Channel1, n.ticks, "1" + l, (crit ? "8" : "7") + wd);
						break;
					default:
						if (n.noteBaseType != NBT.Normal) w.Warn($"第 {Bar(n.ticks)} 小节：长条结尾的 {n.noteBaseType} 按普通结尾导出");
						if (crit) w.Add(Channel1, n.ticks, "1" + l, "2" + wd);
						break;
					}
					w.Add(Slides, n.ticks, line, "2" + wd);
				}
			}
		}

		/// <summary>A guide point's critical counts at its start, and later only while the guide itself is not critical.</summary>
		private static bool GuideWantsCritical(List<MusicScoreNoteBase> c, int i) => Critical(c[i]) && (i == 0 || !Critical(c[0]));

		/// <summary>
		/// Whether a critical slide end is written as critical. It is critical anyway when its slide is (SetParentNote); a guide
		/// point on the same key takes what is written there, so the mark follows what that guide point wants.
		/// </summary>
		private static bool EndMarkedCritical(Writer w, MusicScoreNoteBase end, MusicScoreNoteBase root) =>
			!Critical(root) || !w.GuideKeys.Contains((end.ticks, end.laneStart)) || w.GuideCriticalKeys.Contains((end.ticks, end.laneStart));

		private static void WriteGuide(Writer w, List<MusicScoreNoteBase> c, int ch)
		{
			string[] lanes = new string[c.Count], widths = new string[c.Count];
			for (int i = 0; i < c.Count; i++)
			{
				if (!Place(w, c[i], out lanes[i], out widths[i])) return;
			}
			string id = HexChars[ch].ToString();
			bool startCritical = Critical(c[0]);
			for (int i = 0; i < c.Count; i++)
			{
				MusicScoreNoteBase n = c[i];
				string l = lanes[i], wd = widths[i];
				bool end = i == c.Count - 1;
				// Guide points take critical and ease from a note at their key; with none there, a skip marker (dropped by the
				// parser) carries them. A later point's critical only counts while the guide itself is not critical.
				bool critCounts = i == 0 || !startCritical;
				bool wantCritical = GuideWantsCritical(c, i);
				bool wantEase = !end && n.noteLineType != NoteLineType.Linear;
				if (w.KeyNote.TryGetValue((n.ticks, n.laneStart), out MusicScoreNoteBase other))
				{
					// The point takes what is written at the key for that note (Converter AddGuideInfo): its critical marker or
					// critical line, its ease. A single note's or a slide end's line type means nothing, so an ease marker there
					// serves the guide (not on a flick: its channel-5 line is the direction); a slide start / middle carries its own.
					bool single = other.previousConnectionId == -1 && other.nextConnectionId == -1;
					bool flick = other.noteBaseType == NBT.Flick || other.noteBaseType == NBT.FrictionFlick;
					w.Root.TryGetValue(other.id, out MusicScoreNoteBase root);
					bool slideEnd = root != null && root != other && other.nextConnectionId == -1;
					bool loose = (single || slideEnd) && !flick;
					bool keyCritical = single || root == other ? Critical(other) : slideEnd && Critical(other) && EndMarkedCritical(w, other, root);
					if (wantEase && loose) Ease(w, n, l, wd);
					// A slide middle of a critical slide is critical anyway: a marker there serves the guide alone.
					if (wantCritical && !keyCritical && root != null && root != other && !slideEnd && Critical(root))
					{
						w.Add(Channel1, n.ticks, "1" + l, "2" + wd);
						keyCritical = true;
					}
					NoteLineType got = loose ? (wantEase ? n.noteLineType : NoteLineType.Linear) : root != null && !slideEnd ? other.noteLineType : NoteLineType.Linear;
					if (!end && got != n.noteLineType || critCounts && keyCritical != Critical(n))
					{
						w.Warn($"第 {Bar(n.ticks)} 小节：辅助线的点和音符重叠，关键/曲线跟随那个音符");
					}
				}
				else if (wantCritical || wantEase)
				{
					w.Add(SkipMarkers, n.ticks, "1" + l, "3" + wd);
					if (wantCritical) w.Add(Channel1, n.ticks, "1" + l, "2" + wd);
					if (wantEase) Ease(w, n, l, wd);
				}
				w.Add(Guides, n.ticks, "9" + l + id, (i == 0 ? "1" : end ? "2" : "3") + wd);
			}
		}

		private static float Value(object v)
		{
			if (v is string s) return float.TryParse(s, NumberStyles.Float, Inv, out float f) ? f : float.NaN;
			try
			{
				return Convert.ToSingle(v, Inv);
			}
			catch (Exception)
			{
				return float.NaN;
			}
		}

		private static string Num(float v) => v.ToString("0.0#####", Inv);

		/// <summary>BPM (#BPMxx + #mmm08), speed (#TIL00), SE volume (#VOLUME); the live chart is 4/4 only (ToMusicScore).</summary>
		private static void WriteEvents(Writer w, IList<MusicScoreEventData> events, StringBuilder sb)
		{
			List<(long ticks, float v)> Track(MusicScoreEventType type, float first)
			{
				var list = events.Where(e => e != null && e.eventType == type).OrderBy(e => e.ticks)
					.Select(e => (e.ticks, Value(e.changeValue))).Where(e => !float.IsNaN(e.Item2) && e.ticks >= 0).ToList();
				var dedup = new List<(long, float)>();
				foreach ((long t, float v) in list)
				{
					if (dedup.Count > 0 && dedup[dedup.Count - 1].Item1 == t) dedup[dedup.Count - 1] = (t, v);
					else dedup.Add((t, v));
				}
				if (dedup.Count == 0 || dedup[0].Item1 != 0) dedup.Insert(0, (0, dedup.Count > 0 && type == MusicScoreEventType.BPM ? dedup[0].Item2 : first));
				return dedup;
			}

			List<(long ticks, float v)> bpms = Track(MusicScoreEventType.BPM, 120f);
			var ids = new Dictionary<float, string>();
			foreach ((long _, float v) in bpms)
			{
				if (ids.ContainsKey(v)) continue;
				int k = ids.Count + 1;
				if (k >= IdChars.Length * IdChars.Length)
				{
					w.Warn("BPM 种类太多，超出的没有导出");
					break;
				}
				ids[v] = IdChars[k / IdChars.Length].ToString() + IdChars[k % IdChars.Length];
			}
			foreach (KeyValuePair<float, string> kv in ids) sb.Append("#BPM").Append(kv.Value).Append(": ").Append(Num(kv.Key)).Append("\r\n");
			sb.Append("#00002: 4\r\n");
			var bpmItems = bpms.Where(b => ids.ContainsKey(b.v) && b.ticks / TicksPerBar <= 999)
				.Select(b => new Item { Bar = (int)(b.ticks / TicksPerBar), Offset = (int)(b.ticks % TicksPerBar), Channel = "08", Value = ids[b.v] }).ToList();
			foreach (string line in Lines(w, bpmItems)) sb.Append(line).Append("\r\n");

			string Entries(List<(long ticks, float v)> track) => string.Join(", ", track.Select(e => $"{e.ticks / TicksPerBar}'{e.ticks % TicksPerBar}:{Num(e.v)}"));
			sb.Append("#TIL00: \"").Append(Entries(Track(MusicScoreEventType.HighSpeed, 1f))).Append("\"\r\n");
			sb.Append("#VOLUME: \"").Append(Entries(Track(MusicScoreEventType.SeVolume, 1f))).Append("\"\r\n");
		}

		private static IEnumerable<string> Lines(Writer w) => Lines(w, w.Items);

		/// <summary>One line per (group, bar, channel); slot i of n is position i/n of the bar.</summary>
		private static IEnumerable<string> Lines(Writer w, List<Item> items)
		{
			foreach (IGrouping<(int, int, string), Item> g in items.GroupBy(i => (i.Group, i.Bar, i.Channel)).OrderBy(g => g.Key.Item1).ThenBy(g => g.Key.Item2).ThenBy(g => g.Key.Item3, StringComparer.Ordinal))
			{
				var slots = new SortedDictionary<int, Item>();
				foreach (Item i in g)
				{
					if (slots.TryGetValue(i.Offset, out Item had))
					{
						if (had.Value != i.Value) w.Warn($"第 {g.Key.Item2 + 1} 小节：同一位置有两个相同轨道的音符，只导出一个");
						continue;
					}
					slots[i.Offset] = i;
				}
				int step = slots.Keys.Aggregate(TicksPerBar, Gcd);
				int n = TicksPerBar / step;
				var sb = new StringBuilder();
				sb.Append('#').Append(g.Key.Item2.ToString("000", Inv)).Append(g.Key.Item3).Append(':');
				bool speeds = slots.Values.Any(i => i.Speed != 1f);
				for (int s = 0; s < n; s++)
				{
					string v = slots.TryGetValue(s * step, out Item it) ? it.Value : "00";
					sb.Append(v);
					// Per-note speed: every slot as "vv,ratio " (Converter's NotesSpeedRatioRegex wants the trailing space).
					if (speeds) sb.Append(',').Append(Num(it?.Speed ?? 1f)).Append(' ');
				}
				yield return sb.ToString();
			}
		}

		private static int Gcd(int a, int b)
		{
			while (b != 0)
			{
				(a, b) = (b, a % b);
			}
			return a;
		}

		// ------------------------------------------------------------------ round trip

		/// <summary>
		/// Writes the chart as SUS, reads it back with the game's parser as the editor would, and compares the notes
		/// (position, lanes, kind, critical, ease, direction) and BPM changes. Returns the differences (empty = same).
		/// </summary>
		public static List<string> RoundTrip(MusicScoreMakerData d0, List<string> warnings)
		{
			string sus = Write(d0, null, warnings);
			return Compare(d0, Read(sus));
		}

		/// <summary>SUS read by the game's parser into editor data, as the editor reads a chart (no combos, no mirror).</summary>
		public static MusicScoreMakerData Read(string sus)
		{
			// As SLCharts.ReadSusAsync imports it (the notes; the info overlay only adds the time-signature events).
			var data = new MusicScoreMakerData(new Sekai.SUS.Converter().Convert(sus, isNeedCombo: false, false));
			data.RemoveOverlappingTraceGuideSingleNotes();
			return data;
		}

		/// <summary>Differences in notes and BPM changes between two charts, ignoring ids and the parser's normalizations.</summary>
		/// <param name="ignore">Notes the format cannot hold and that do nothing in the live (left out on both sides).</param>
		public static List<string> Compare(MusicScoreMakerData d0, MusicScoreMakerData d1, Func<MusicScoreNoteBase, bool> ignore = null)
		{
			var a = Signatures(d0.NoteList, ignore);
			var b = Signatures(d1.NoteList, ignore);
			var diffs = new List<string>();
			foreach (string s in a.Except(b).Take(10)) diffs.Add("少了 " + s);
			foreach (string s in b.Except(a).Take(10)) diffs.Add("多了 " + s);
			string Bpm(MusicScoreMakerData d) => string.Join(" ", Changes(d.MusicScoreEventDataList, MusicScoreEventType.BPM));
			if (Bpm(d0) != Bpm(d1)) diffs.Add($"BPM 不同：{Bpm(d0)} / {Bpm(d1)}");
			return diffs;
		}

		private static IEnumerable<string> Changes(List<MusicScoreEventData> events, MusicScoreEventType type)
		{
			float last = float.NaN;
			foreach (MusicScoreEventData e in (events ?? new List<MusicScoreEventData>()).Where(e => e.eventType == type).OrderBy(e => e.ticks))
			{
				float v = Value(e.changeValue);
				if (v == last) continue;
				last = v;
				yield return e.ticks + ":" + Num(v);
			}
		}

		/// <summary>One line per note, with the parser's normalizations applied to both sides (ends Linear, end critical = start or own…).</summary>
		private static List<string> Signatures(List<MusicScoreNoteBase> notes, Func<MusicScoreNoteBase, bool> ignore)
		{
			var byId = notes.Where(n => n.noteBaseType != NBT.LongHoldCombo).ToDictionary(n => n.id);
			var list = new List<string>();
			foreach (MusicScoreNoteBase root in byId.Values.Where(n => n.previousConnectionId == -1))
			{
				var chain = new List<MusicScoreNoteBase> { root };
				for (int next = root.nextConnectionId; next != -1 && byId.TryGetValue(next, out MusicScoreNoteBase m) && chain.Count < 100000; next = m.nextConnectionId) chain.Add(m);
				bool rootCritical = Critical(root);
				for (int i = 0; i < chain.Count; i++)
				{
					MusicScoreNoteBase n = chain[i];
					if (ignore != null && ignore(n)) continue;
					bool end = chain.Count > 1 && i == chain.Count - 1;
					NBT t = n.noteBaseType == NBT.Guide && end ? NBT.GuideEnd : n.noteBaseType;
					// A guide point on its own draws nothing (and is not exported).
					if (chain.Count == 1 && (t == NBT.Guide || t == NBT.GuideEnd || t == NBT.GuideHiddenConnection)) continue;
					bool flick = t == NBT.Flick || t == NBT.FrictionFlick;
					string lanes = n.isSkip ? "skip" : n.laneStart + "-" + n.laneEnd;
					string kind = chain.Count == 1 ? "single" : i == 0 ? "start@" + root.ticks : end ? "end@" + root.ticks : "mid@" + root.ticks;
					list.Add($"{kind} t={n.ticks} {lanes} {t} {(rootCritical || Critical(n) ? "C" : "-")} {(end || chain.Count == 1 ? NoteLineType.Linear : n.noteLineType)} {(flick ? n.direction : NoteDirection.Default)}");
				}
			}
			list.Sort(StringComparer.Ordinal);
			return list;
		}
	}
}
