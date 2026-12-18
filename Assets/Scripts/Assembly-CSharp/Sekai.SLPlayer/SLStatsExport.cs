using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The 统计 data as JSON, for the export button and the remote control's stats tool (so another program or an AI can
	/// analyse it): each play with its result, and the notes with how early or late each was pressed.
	/// </summary>
	public static class SLStatsExport
	{
		private static readonly string[] Results = { "miss", "bad", "good", "great", "perfect" };

		private static readonly string[] Kinds = { "tap", "flick", "hold_start", "hold_end", "other" };

		public const string About = "offset_ms：正 = 按早了（FAST），负 = 按晚了（LATE），按真实时间（变速的演奏已换算：游戏判定用的歌曲时间 ÷ 速度）；"
			+ "null = 没有按下（MISS、滑过的音符）。time_ms：音符在谱面里的时间。kind：tap 点按、flick 滑键、hold_start 长条开头、hold_end 长条松开、other 其他。"
			+ "长条中间的连击和中继点不记录。lane_start/lane_end：音符占的轨道（0–11）。ap_loss：按排位赛判定分离 AP 差几分（GREAT −1、GOOD −2、BAD 和 MISS −3）；"
			+ "fc_loss：断连的音符数。events：演奏中的暂停（pause）、切出 App（left_app）、失去焦点（lost_focus，通知栏、弹窗、切到别的窗口），time_ms 是歌曲时间。";

		public static string Title(int musicId, string chartId)
		{
			if (chartId != null) return SLCharts.Find(chartId)?.Title ?? "已删除的谱面";
			return CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterMusicAll(musicId)?.music?.title ?? ("#" + musicId);
		}

		public static JObject Play(SLStats.Play p, bool withNotes)
		{
			var o = new JObject
			{
				["id"] = p.At,
				["played_at"] = DateTimeOffset.FromUnixTimeMilliseconds(p.At).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss zzz"),
				["key"] = p.Key, ["music_id"] = p.MusicId, ["title"] = Title(p.MusicId, p.ChartId), ["difficulty"] = p.Difficulty, ["chart_id"] = p.ChartId,
				["speed"] = p.Speed, ["score"] = p.Score, ["perfect"] = p.Perfect, ["great"] = p.Great, ["good"] = p.Good, ["bad"] = p.Bad, ["miss"] = p.Miss,
				["max_combo"] = p.MaxCombo, ["fast"] = p.Fast, ["late"] = p.Late, ["perfect_rate"] = Math.Round(p.PerfectRate, 4),
				["full_combo"] = p.FullCombo, ["all_perfect"] = p.AllPerfect, ["ap_loss"] = p.ApLoss, ["fc_loss"] = p.FcLoss, ["format"] = p.V, ["has_replay"] = SLReplay.Has(p.At)
			};
			if (p.V >= 2)
			{
				o["deck"] = new JObject { ["power"] = p.Power, ["skills"] = p.Skills != null ? new JArray(p.Skills) : null, ["levels"] = p.Levels != null ? new JArray(p.Levels) : null, ["cards"] = p.Cards != null ? new JArray(p.Cards) : null };
				o["settings"] = new JObject { ["note_speed"] = Math.Round(p.NoteSpeed, 2), ["timing_adjust"] = Math.Round(p.TimingAdjust, 2), ["mirror"] = p.Mirror };
				o["platform"] = p.Platform;
				o["app"] = p.App;
				o["pauses"] = p.Pauses;
				o["interrupts"] = p.Interrupts;
			}
			if (p.Timed > 0)
			{
				o["timing"] = new JObject
				{
					["notes"] = p.Timed, ["mean_ms"] = Math.Round(p.Mean, 2), ["sd_ms"] = Math.Round(p.Sd, 2),
					["ci95_ms"] = Math.Round(p.TimingSummary.Ci95, 2), ["fast_mean_ms"] = Math.Round(p.FastMean, 2), ["late_mean_ms"] = Math.Round(p.LateMean, 2)
				};
			}
			if (withNotes)
			{
				SLTiming.Data d = SLStats.Timing(p);
				if (d != null)
				{
					o["notes"] = new JObject
					{
						["time_ms"] = new JArray(d.T),
						["offset_ms"] = new JArray(d.O.Select(x => x == SLTiming.None ? null : (int?)x)),
						["result"] = new JArray(d.R.Select(r => r < Results.Length ? Results[r] : r.ToString())),
						["kind"] = new JArray(d.K.Select(k => k < Kinds.Length ? Kinds[k] : k.ToString()))
					};
					if (d.Ls != null && d.Ls.Count == d.Count)
					{
						o["notes"]["lane_start"] = new JArray(d.Ls.Select(x => (int)x));
						o["notes"]["lane_end"] = new JArray(d.Le.Select(x => (int)x));
					}
					if (d.E != null && d.E.Count > 0)
					{
						o["events"] = new JArray(d.E.Where(x => x != null && x.Length >= 2).Select(x => new JObject
						{
							["time_ms"] = x[0], ["kind"] = x[1] == SLTiming.Pause ? "pause" : x[1] == SLTiming.Left ? "left_app" : "lost_focus"
						}));
					}
				}
			}
			return o;
		}

		/// <summary>The plays of an entry (key), or all of them; with their notes when asked.</summary>
		public static JObject Export(string key, bool withNotes, int limit = 0)
		{
			List<SLStats.Play> plays = key == null ? SLStats.All : SLStats.Find(key)?.Plays ?? new List<SLStats.Play>();
			if (limit > 0) plays = plays.Skip(Math.Max(0, plays.Count - limit)).ToList();
			return new JObject
			{
				["app"] = "SekaiSL", ["exported_at"] = DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"),
				["scope"] = key == null ? "全部" : key, ["about"] = About, ["plays"] = new JArray(plays.Select(p => Play(p, withNotes)))
			};
		}

		/// <summary>Every song and difficulty with its play count and figures (the 统计 list).</summary>
		public static JArray Entries()
		{
			return new JArray(SLStats.Entries.Select(e =>
			{
				List<SLStats.Play> timed = e.Plays.Where(p => p.Timed > 0).ToList();
				return new JObject
				{
					["key"] = e.Key, ["music_id"] = e.MusicId, ["title"] = Title(e.MusicId, e.ChartId), ["difficulty"] = e.Difficulty, ["chart_id"] = e.ChartId,
					["plays"] = e.Plays.Count, ["best"] = e.Best, ["full_combo"] = e.FullCombo, ["all_perfect"] = e.AllPerfect,
					["perfect_rate"] = Math.Round(e.Plays.Average(p => p.PerfectRate), 4), ["timed_plays"] = timed.Count,
					["last_played"] = DateTimeOffset.FromUnixTimeMilliseconds(e.LastAt).ToLocalTime().ToString("yyyy-MM-dd HH:mm")
				};
			}));
		}

		/// <summary>Writes the export to a file; returns the path or throws.</summary>
		public static void Write(string path, string key)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			File.WriteAllText(path, Export(key, true).ToString(Newtonsoft.Json.Formatting.Indented));
		}
	}
}
