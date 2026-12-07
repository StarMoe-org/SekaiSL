using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using Sekai.Live;
using Sekai.MusicScoreMaker.Ingame.Models;
using NBT = Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// USC (the community's JSON chart format: Sonolus pjsekai engine, MikuMikuWorld, usctool) to and from the game editor's
	/// notes. USC lanes are centres in -6..6 with a half width; the editor's are whole lanes 0..11. A beat is 480 editor
	/// ticks. Damage notes, guide colours other than green / yellow, guide fades, the offset and extra time-scale groups
	/// have no editor form and are reported.
	/// </summary>
	public static class SLUsc
	{
		private const double TicksPerBeat = SLSus.TicksPerBeat;

		// ------------------------------------------------------------------ editor -> USC

		public static JObject Write(MusicScoreMakerData data, List<string> warnings)
		{
			var objects = new JArray();
			List<MusicScoreEventData> events = data.MusicScoreEventDataList ?? new List<MusicScoreEventData>();
			foreach (MusicScoreEventData e in events.Where(e => e.eventType == MusicScoreEventType.BPM).OrderBy(e => e.ticks))
			{
				objects.Add(new JObject { ["type"] = "bpm", ["beat"] = Beat(e.ticks), ["bpm"] = Number(e.changeValue, 120f) });
			}
			var changes = new JArray(events.Where(e => e.eventType == MusicScoreEventType.HighSpeed).OrderBy(e => e.ticks)
				.Select(e => (object)new JObject { ["beat"] = Beat(e.ticks), ["timeScale"] = Number(e.changeValue, 1f) }).ToArray());
			if (changes.Count == 0) changes.Add(new JObject { ["beat"] = 0.0, ["timeScale"] = 1.0 });
			objects.Add(new JObject { ["type"] = "timeScaleGroup", ["changes"] = changes });

			var byId = (data.NoteList ?? new List<MusicScoreNoteBase>()).Where(n => n != null && n.noteBaseType != NBT.LongHoldCombo).ToDictionary(n => n.id);
			int dropped = 0;
			foreach (MusicScoreNoteBase root in byId.Values.Where(n => n.previousConnectionId == -1).OrderBy(n => n.ticks).ThenBy(n => n.laneStart))
			{
				var chain = new List<MusicScoreNoteBase> { root };
				var seen = new HashSet<int> { root.id };
				for (int next = root.nextConnectionId; next != -1 && byId.TryGetValue(next, out MusicScoreNoteBase m) && seen.Add(m.id); next = m.nextConnectionId) chain.Add(m);
				JObject o = chain.Count == 1 ? Single(root) : root.noteBaseType == NBT.Guide ? Guide(chain) : Slide(chain);
				if (o == null) dropped++;
				else objects.Add(o);
			}
			if (dropped > 0) warnings.Add($"{dropped} 个音符或连线在 USC 里没有对应（如无判定的隐藏滑键），没有导出");
			return new JObject { ["version"] = 2, ["usc"] = new JObject { ["offset"] = 0.0, ["objects"] = objects } };
		}

		private static double Beat(long ticks) => ticks / TicksPerBeat;

		private static double Number(object v, float fallback)
		{
			try
			{
				return v is string s ? double.Parse(s, System.Globalization.CultureInfo.InvariantCulture) : Convert.ToDouble(v, System.Globalization.CultureInfo.InvariantCulture);
			}
			catch (Exception)
			{
				return fallback;
			}
		}

		private static void Place(JObject o, MusicScoreNoteBase n)
		{
			int width = n.laneEnd - n.laneStart + 1;
			o["beat"] = Beat(n.ticks);
			o["timeScaleGroup"] = 0;
			o["lane"] = n.laneStart + width / 2.0 - 6;
			o["size"] = width / 2.0;
		}

		private static string Ease(NoteLineType t) => t == NoteLineType.EaseIn ? "in" : t == NoteLineType.EaseOut ? "out" : "linear";

		private static string Direction(NoteDirection d) => d == NoteDirection.Left ? "left" : d == NoteDirection.Right ? "right" : "up";

		private static JObject Single(MusicScoreNoteBase n)
		{
			bool trace, flick;
			switch (n.noteBaseType)
			{
			case NBT.Normal: trace = false; flick = false; break;
			case NBT.Flick: trace = false; flick = true; break;
			case NBT.Friction: trace = true; flick = false; break;
			case NBT.FrictionFlick: trace = true; flick = true; break;
			default: return null;
			}
			var o = new JObject { ["type"] = "single" };
			Place(o, n);
			o["critical"] = n.type == NoteType.Critical;
			o["trace"] = trace;
			if (flick) o["direction"] = Direction(n.direction);
			return o;
		}

		private static JObject Slide(List<MusicScoreNoteBase> chain)
		{
			MusicScoreNoteBase start = chain[0], end = chain[chain.Count - 1];
			string judge = start.noteBaseType == NBT.FrictionLong ? "trace" : start.noteBaseType == NBT.FrictionHideLong ? "none" : "normal";
			bool critical = start.type == NoteType.Critical;
			var connections = new JArray();
			var s = new JObject { ["type"] = "start" };
			Place(s, start);
			s["critical"] = critical;
			s["ease"] = Ease(start.noteLineType);
			s["judgeType"] = judge;
			connections.Add(s);
			for (int i = 1; i < chain.Count - 1; i++)
			{
				MusicScoreNoteBase n = chain[i];
				bool hidden = n.noteBaseType == NBT.HiddenConnection;
				if (n.isSkip)
				{
					// A hidden attached point does nothing (the game skips it when shaping the slide).
					if (!hidden) connections.Add(new JObject { ["type"] = "attach", ["beat"] = Beat(n.ticks), ["critical"] = critical, ["timeScaleGroup"] = 0 });
					continue;
				}
				var t = new JObject { ["type"] = "tick" };
				Place(t, n);
				if (!hidden) t["critical"] = critical;
				t["ease"] = Ease(n.noteLineType);
				connections.Add(t);
			}
			var e = new JObject { ["type"] = "end" };
			Place(e, end);
			e["critical"] = critical || end.type == NoteType.Critical;
			switch (end.noteBaseType)
			{
			case NBT.Flick: e["judgeType"] = "normal"; e["direction"] = Direction(end.direction); break;
			case NBT.FrictionFlick: e["judgeType"] = "trace"; e["direction"] = Direction(end.direction); break;
			case NBT.Friction: e["judgeType"] = "trace"; break;
			case NBT.FrictionHide: e["judgeType"] = "none"; break;
			default: e["judgeType"] = "normal"; break;
			}
			connections.Add(e);
			return new JObject { ["type"] = "slide", ["critical"] = critical, ["connections"] = connections };
		}

		private static JObject Guide(List<MusicScoreNoteBase> chain)
		{
			var points = new JArray();
			foreach (MusicScoreNoteBase n in chain)
			{
				var p = new JObject();
				Place(p, n);
				p["ease"] = Ease(n.noteLineType);
				points.Add(p);
			}
			return new JObject { ["type"] = "guide", ["color"] = chain[0].type == NoteType.Critical ? "yellow" : "green", ["fade"] = "out", ["midpoints"] = points };
		}

		/// <summary>The chart to USC and back (through SUS and the game's parser); returns the differences.</summary>
		public static List<string> RoundTrip(MusicScoreMakerData d0, List<string> warnings)
		{
			(List<MusicScoreNoteBase> notes, List<MusicScoreEventData> events) = Read(Write(d0, warnings), warnings);
			// USC has no hidden trace note and no hidden attached point; neither shows nor judges anything in the live.
			return SLSus.Compare(d0, SLSus.Read(SLSus.Write(notes, events, null, warnings)),
				n => n.noteBaseType == NBT.FrictionHide && n.previousConnectionId == -1 && n.nextConnectionId == -1 || n.isSkip && n.noteBaseType == NBT.HiddenConnection);
		}

		// ------------------------------------------------------------------ USC -> editor

		/// <summary>True for a USC document: {version, usc:{objects}} or a bare {offset, objects}.</summary>
		public static bool Is(JObject o) => o["usc"] is JObject u && u["objects"] is JArray || o["objects"] is JArray && o["NoteList"] == null;

		private sealed class Builder
		{
			public readonly List<MusicScoreNoteBase> Notes = new List<MusicScoreNoteBase>();
			public readonly List<MusicScoreEventData> Events = new List<MusicScoreEventData>();
			public readonly List<string> Warnings;
			public int Id;
			public bool Fractional;

			public Builder(List<string> warnings)
			{
				Warnings = warnings;
			}

			public int NextId() => ++Id;
		}

		/// <summary>The editor's notes and events for a USC document (version 1 or 2).</summary>
		public static (List<MusicScoreNoteBase> notes, List<MusicScoreEventData> events) Read(JObject doc, List<string> warnings)
		{
			JObject usc = doc["usc"] as JObject ?? doc;
			int version = (int?)doc["version"] ?? 2;
			var b = new Builder(warnings);
			var objects = (usc["objects"] as JArray ?? new JArray()).OfType<JObject>().ToList();

			foreach (JObject o in objects.Where(o => (string)o["type"] == "bpm").OrderBy(o => (double?)o["beat"] ?? 0))
			{
				b.Events.Add(new MusicScoreEventData { id = b.NextId(), eventType = MusicScoreEventType.BPM, ticks = Ticks(o["beat"]), changeValue = (float)((double?)o["bpm"] ?? 120) });
			}
			List<JObject> groups = objects.Where(o => (string)o["type"] == "timeScaleGroup").ToList();
			if (groups.Count > 1) warnings.Add($"USC 有 {groups.Count} 组变速，游戏只有一条变速：只用第一组");
			foreach (JObject c in (groups.FirstOrDefault()?["changes"] as JArray ?? new JArray()).OfType<JObject>())
			{
				b.Events.Add(new MusicScoreEventData { id = b.NextId(), eventType = MusicScoreEventType.HighSpeed, ticks = Ticks(c["beat"]), changeValue = (float)((double?)c["timeScale"] ?? 1) });
			}
			if (Math.Abs((double?)usc["offset"] ?? 0) > 1e-6) warnings.Add("USC 的 offset 在游戏里没有对应，已忽略");

			int damage = 0;
			foreach (JObject o in objects)
			{
				switch ((string)o["type"])
				{
				case "single":
					ReadSingle(b, o);
					break;
				case "damage":
					damage++;
					break;
				case "slide":
					string sub = (string)o["subType"];
					if (version < 2 && (sub == "dummy" || sub == "fadeDummy"))
					{
						// Version 1 guides: slides of subType dummy, their points the ticks.
						ReadGuide(b, (o["connections"] as JArray ?? new JArray()).OfType<JObject>().Where(c => (string)c["type"] != "attach").ToList(), (bool?)o["critical"] ?? false);
					}
					else
					{
						ReadSlide(b, o);
					}
					break;
				case "guide":
					string color = (string)o["color"];
					if (color != "green" && color != "yellow") warnings.Add($"辅助线颜色 {color} 在游戏里没有（只有普通和金色），按普通导入");
					ReadGuide(b, (o["midpoints"] as JArray ?? new JArray()).OfType<JObject>().ToList(), color == "yellow");
					break;
				}
			}
			if (damage > 0) warnings.Add($"{damage} 个伤害音符在游戏里没有，已忽略");
			if (b.Fractional) warnings.Add("有音符不在整条轨道上（半条轨道的位置），已取整");
			return (b.Notes, b.Events);
		}

		private static long Ticks(JToken beat) => (long)Math.Round(((double?)beat ?? 0) * TicksPerBeat);

		private static (int, int) Lanes(Builder b, JObject o)
		{
			double lane = (double?)o["lane"] ?? 0, size = (double?)o["size"] ?? 0.5;
			double start = lane - size + 6, end = lane + size + 6;
			if (Math.Abs(start - Math.Round(start)) > 1e-6 || Math.Abs(end - Math.Round(end)) > 1e-6) b.Fractional = true;
			int ls = (int)Math.Round(start), le = (int)Math.Round(end) - 1;
			ls = Math.Max(0, Math.Min(11, ls));
			le = Math.Max(ls, Math.Min(11, le));
			return (ls, le);
		}

		private static NoteLineType Ease(Builder b, JToken ease)
		{
			switch ((string)ease)
			{
			case "in": return NoteLineType.EaseIn;
			case "out": return NoteLineType.EaseOut;
			case "inOut":
			case "outIn":
				if (!b.Warnings.Contains("曲线 inOut / outIn 游戏里没有，按 in / out 导入")) b.Warnings.Add("曲线 inOut / outIn 游戏里没有，按 in / out 导入");
				return (string)ease == "inOut" ? NoteLineType.EaseIn : NoteLineType.EaseOut;
			default: return NoteLineType.Linear;
			}
		}

		private static NoteDirection? Direction(JToken d)
		{
			switch ((string)d)
			{
			case "up": return NoteDirection.Default;
			case "left": return NoteDirection.Left;
			case "right": return NoteDirection.Right;
			default: return null;
			}
		}

		private static MusicScoreNoteBase Note(Builder b, JObject o, NoteCategory category, NBT nbt, bool critical, NoteLineType line = NoteLineType.Linear, NoteDirection direction = NoteDirection.Default, bool skip = false)
		{
			(int ls, int le) = Lanes(b, o);
			var n = new MusicScoreNoteBase(b.NextId(), Ticks(o["beat"]), ls, le, category, critical ? NoteType.Critical : NoteType.Default, 1f, line, nbt, skip, direction);
			b.Notes.Add(n);
			return n;
		}

		private static void ReadSingle(Builder b, JObject o)
		{
			bool trace = (bool?)o["trace"] ?? false, critical = (bool?)o["critical"] ?? false;
			NoteDirection? dir = Direction(o["direction"]);
			if (dir.HasValue) Note(b, o, trace ? NoteCategory.FrictionFlick : NoteCategory.Flick, trace ? NBT.FrictionFlick : NBT.Flick, critical, NoteLineType.Linear, dir.Value);
			else if (trace) Note(b, o, NoteCategory.Friction, NBT.Friction, critical);
			else Note(b, o, NoteCategory.Normal, NBT.Normal, critical);
		}

		private static void Link(List<MusicScoreNoteBase> chain)
		{
			for (int i = 0; i < chain.Count; i++)
			{
				chain[i].previousConnectionId = i == 0 ? -1 : chain[i - 1].id;
				chain[i].nextConnectionId = i == chain.Count - 1 ? -1 : chain[i + 1].id;
			}
		}

		private static void ReadSlide(Builder b, JObject o)
		{
			List<JObject> cs = (o["connections"] as JArray ?? new JArray()).OfType<JObject>().ToList();
			JObject start = cs.FirstOrDefault(c => (string)c["type"] == "start"), end = cs.LastOrDefault(c => (string)c["type"] == "end");
			if (start == null || end == null)
			{
				b.Warnings.Add("有一条长条缺开头或结尾，没有导入");
				return;
			}
			bool critical = ((bool?)o["critical"] ?? false) || ((bool?)start["critical"] ?? false);
			var chain = new List<MusicScoreNoteBase>();
			string judge = (string)start["judgeType"];
			if (judge == "trace") chain.Add(Note(b, start, NoteCategory.FrictionLong, NBT.FrictionLong, critical, Ease(b, start["ease"])));
			else if (judge == "none") chain.Add(Note(b, start, NoteCategory.FrictionHideLong, NBT.FrictionHideLong, critical, Ease(b, start["ease"])));
			else chain.Add(Note(b, start, NoteCategory.Long, NBT.Long, critical, Ease(b, start["ease"])));
			foreach (JObject c in cs.Where(c => (string)c["type"] == "tick" || (string)c["type"] == "attach").OrderBy(c => (double?)c["beat"] ?? 0))
			{
				if ((string)c["type"] == "attach")
				{
					// Placed on the line by the game (lanes recomputed); the previous point's lanes stand in.
					MusicScoreNoteBase prev = chain[chain.Count - 1];
					var n = new MusicScoreNoteBase(b.NextId(), Ticks(c["beat"]), prev.laneStart, prev.laneEnd, NoteCategory.Connection, critical ? NoteType.Critical : NoteType.Default, 1f, NoteLineType.Linear, NBT.Connection, true);
					b.Notes.Add(n);
					chain.Add(n);
				}
				else if (c["critical"] != null)
				{
					chain.Add(Note(b, c, NoteCategory.Connection, NBT.Connection, critical, Ease(b, c["ease"])));
				}
				else
				{
					chain.Add(Note(b, c, NoteCategory.Hidden, NBT.HiddenConnection, critical, Ease(b, c["ease"])));
				}
			}
			bool endCritical = critical || ((bool?)end["critical"] ?? false);
			NoteDirection? dir = Direction(end["direction"]);
			switch ((string)end["judgeType"])
			{
			case "trace":
				chain.Add(dir.HasValue ? Note(b, end, NoteCategory.FrictionFlick, NBT.FrictionFlick, endCritical, NoteLineType.Linear, dir.Value) : Note(b, end, NoteCategory.Friction, NBT.Friction, endCritical));
				break;
			case "none":
				if (dir.HasValue) b.Warnings.Add("无判定的长条结尾带滑键方向，游戏里没有：去掉方向");
				chain.Add(Note(b, end, NoteCategory.FrictionHide, NBT.FrictionHide, endCritical));
				break;
			default:
				chain.Add(dir.HasValue ? Note(b, end, NoteCategory.Flick, NBT.Flick, endCritical, NoteLineType.Linear, dir.Value) : Note(b, end, NoteCategory.Long, NBT.Normal, endCritical));
				break;
			}
			Link(chain);
		}

		private static void ReadGuide(Builder b, List<JObject> points, bool critical)
		{
			points = points.OrderBy(p => (double?)p["beat"] ?? 0).ToList();
			if (points.Count < 2)
			{
				b.Warnings.Add("有一条辅助线不到两个点，没有导入");
				return;
			}
			var chain = new List<MusicScoreNoteBase>();
			for (int i = 0; i < points.Count; i++)
			{
				JObject p = points[i];
				if (i == 0) chain.Add(Note(b, p, NoteCategory.Guide, NBT.Guide, critical, Ease(b, p["ease"])));
				else if (i == points.Count - 1) chain.Add(Note(b, p, NoteCategory.Guide, NBT.GuideEnd, critical));
				else chain.Add(Note(b, p, NoteCategory.GuideHidden, NBT.GuideHiddenConnection, critical, Ease(b, p["ease"])));
			}
			Link(chain);
		}
	}
}
