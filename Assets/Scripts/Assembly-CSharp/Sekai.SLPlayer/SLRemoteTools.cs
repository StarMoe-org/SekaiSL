using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Sekai;
using Sekai.Core.Live;
using Sekai.SLPlayer;
using Sekai.MusicScoreMaker.Ingame.Models;

namespace ReSekai
{
	/// <summary>
	/// SekaiSL's part of the remote control: list and start songs, the live settings, results, and the screen as a person
	/// sees and touches it (screenshot, ui). Taps go through the real input path (SLRemoteInput, from SekaiCP).
	/// Picture coordinates: pixels of a picture <c>width</c> wide (default 960), origin top left, as in screenshot.
	/// </summary>
	public sealed partial class ReSekaiRemote
	{
		private const string AgentName = "SekaiSL（世界计划演奏）";

		private const string McpInstructions = "SekaiSL：《世界计划》的演奏（单人 Live，官方谱面）。完整说明请调用 help 工具（同 GET /help）。先调用 status。"
			+ "list_songs 找歌，play 开始（auto=true 是游戏的自动演奏），live 看分数连击、谱面或退出，keys 按键盘演奏，settings 读写演奏设置，results 看成绩，"
			+ "charts 管理自制谱面（列出、下载约稿谱面、新建或打开编辑器、游玩、导入导出），editor 编辑器里保存和退出，screenshot 看画面，ui 像人一样点按。";

		/// <summary>The touches of the ui tool go through the real input path.</summary>
		static partial void OnCreated(GameObject go)
		{
			go.AddComponent<SLRemoteInput>();
		}

		/// <summary>No badge in the pictures the UI scan takes.</summary>
		static partial void HideBadge(ref bool hide)
		{
			hide |= SLRemoteInput.Capturing;
		}

		private const int DefaultWidth = 960;

		private readonly List<SLRemoteInput.Item> lastScan = new List<SLRemoteInput.Item>();

		private static List<Tool> Tools()
		{
			if (tools != null) return tools;
			const string widthArg = "\"width\":{\"type\":\"integer\",\"default\":960,\"description\":\"画面坐标按多宽的图片算（同 screenshot 的 width）\"}";
			tools = new List<Tool>
			{
				new Tool { Name = "help", Run = (r, c) => r.Help(c), Schema = Schema("{}"),
					Description = "完整使用说明（同 GET /help）。第一次使用先读。" },
				new Tool { Name = "status", Run = (r, c) => r.Status(c), Schema = Schema("{}"),
					Description = "当前状态：在列表页（list）、加载（loading）还是演奏中（live）；演奏中给出歌曲、难度、分数、连击和判定数。" },
				new Tool { Name = "list_songs", Run = (r, c) => r.ListSongs(c),
					Schema = Schema("{\"query\":{\"type\":\"string\",\"description\":\"编号，或歌名、读音、译名、别名、作词作曲编曲、歌手的一部分；空格隔开的几个词要都符合\"},\"limit\":{\"type\":\"integer\",\"default\":30},"
						+ "\"details\":{\"type\":\"boolean\",\"default\":false,\"description\":\"同时列出各难度等级、物量（音符数）和演唱版本\"}}"),
					Description = "在列表页查找歌曲，返回编号和歌名；details 时附难度（等级、物量（音符数）、本机最高分）和演唱版本。" },
				new Tool { Name = "play", Run = (r, c) => r.Play(c),
					Schema = Schema("{\"id\":{\"type\":\"integer\",\"description\":\"歌曲编号\"},\"difficulty\":{\"type\":\"string\",\"enum\":[\"easy\",\"normal\",\"hard\",\"expert\",\"master\",\"append\"],\"description\":\"不给就用列表页选中的\"},"
						+ "\"vocal\":{\"type\":\"integer\",\"description\":\"演唱版本编号（list_songs details），不给用默认\"},\"auto\":{\"type\":\"boolean\",\"default\":false,\"description\":\"游戏的自动演奏\"},"
						+ "\"perfect\":{\"type\":\"boolean\",\"default\":false,\"description\":\"完美演奏：自动演奏，但判定像正点按下（全 PERFECT、正常计分和技能，不计成绩）\"}}", "id"),
					Description = "从列表页开始演奏（缺资源会先下载）。立刻返回，用 status 看进度，screen 变成 live 即开始。" },
				new Tool { Name = "live", Run = (r, c) => r.Live(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"status\",\"notes\",\"pause\",\"frames\",\"clock\",\"retire\"],\"default\":\"status\",\"description\":\"notes 这一局的谱面（音符时间和位置）；pause 打开游戏的暂停菜单；frames 最近 seconds 秒里慢于 over_ms 的帧（找卡顿）；clock 最近 seconds 秒里演奏时间每帧怎么走（停住的帧数、最大一步、速率）；retire 直接退出这一局（同暂停菜单里的放弃）\"},\"seconds\":{\"type\":\"number\",\"default\":10},\"over_ms\":{\"type\":\"number\",\"default\":25}}"),
					Description = "演奏中：分数、连击、判定数、当前时间；谱面；暂停或退出。" },
				new Tool { Name = "keys", Run = (r, c) => r.Keys(c),
					Schema = Schema("{\"press\":{\"description\":\"现在按的键，如 \\\"F\\\" 或 [\\\"S\\\",\\\"R\\\"]\"},\"hold\":{\"type\":\"number\",\"default\":0.05,\"description\":\"press 按住几秒\"},"
						+ "\"script\":{\"type\":\"array\",\"items\":{\"type\":\"array\"},\"description\":\"按谱面时间按键：[[时间, 键, 按住秒数], …]，时间和 live notes 相同\"},"
						+ "\"clear\":{\"type\":\"boolean\",\"default\":false,\"description\":\"取消还没按的键并松开所有键\"}}"),
					Description = "演奏中按键盘（和人按键一样经过游戏的输入）：默认 S D F J K L 点按长按，W E R U I O 滑键（改过的看 settings 的 keys），Escape 暂停。立刻返回。演奏设置里等待新键时，press 就是按下那个新键。" },
				new Tool { Name = "charts", Run = (r, c) => r.Charts(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"list\",\"official\",\"add_official\",\"new\",\"edit\",\"play\",\"import\",\"export\",\"rename\",\"duplicate\",\"delete\",\"check\",\"check_official\"],\"default\":\"list\"},"
						+ "\"chart\":{\"type\":\"string\",\"description\":\"谱面编号（list 的 id）\"},\"score_id\":{\"type\":\"string\",\"description\":\"约稿谱面编号（official 的 score_id）\"},"
						+ "\"id\":{\"type\":\"integer\",\"description\":\"new：歌曲编号；import SUS、USC 时：谱面对应的歌曲编号\"},\"difficulty\":{\"type\":\"string\",\"description\":\"new：改编哪个难度的官方谱面；none 是空白谱面\"},"
						+ "\"auto\":{\"type\":\"boolean\",\"default\":false},\"path\":{\"type\":\"string\",\"description\":\"import / export：程序所在电脑上的文件路径\"},"
						+ "\"format\":{\"type\":\"string\",\"enum\":[\"json\",\"server\",\"sus\",\"usc\",\"zip\",\"sekai\"],\"default\":\"json\",\"description\":\"export 的格式\"},\"title\":{\"type\":\"string\"},"
						+ "\"from\":{\"type\":\"integer\",\"default\":0,\"description\":\"check_official：从第几首歌开始（按编号排序）\"},\"count\":{\"type\":\"integer\",\"default\":20,\"description\":\"check_official：查几首歌\"}}"),
					Description = "自制谱面库：列出、约稿谱面列表和下载、新建或打开游戏的谱面编辑器、游玩、导入导出、改名、复制、删除。只能在开始面板就绪时调用。" },
				new Tool { Name = "editor", Run = (r, c) => r.Editor(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"status\",\"save\",\"exit\"],\"default\":\"status\"}}"),
					Description = "谱面编辑器里：status 看谱面和是否有没保存的改动；save 保存到谱面库；exit 退出（有没保存的改动时会弹出游戏的确认框，用 ui 点）。" },
				new Tool { Name = "settings", Run = (r, c) => r.Settings(c),
					Schema = Schema("{\"power\":{\"type\":\"integer\",\"description\":\"卡组综合力，0 = 卡组本身的\"},"
						+ "\"skills\":{\"type\":\"array\",\"description\":\"5 个成员的技能 [[技能编号, 等级], …]，队长在前；编号 0 = 卡组自带，等级 0 = 最高\"},"
						+ "\"list_skills\":{\"type\":\"boolean\",\"description\":\"同时列出可选的技能（skill_choices）\"},"
						+ "\"play_speed\":{\"type\":\"number\",\"description\":\"演奏速度 0.5–2（变速不变调，不是 1 时不算最高纪录）\"},\"note_speed\":{\"type\":\"number\",\"description\":\"音符速度 1–12\"},\"timing\":{\"type\":\"number\",\"description\":\"判定时机 −20–20\"},"
						+ "\"note_skin\":{\"type\":\"integer\",\"description\":\"音符造型，从 1 开始\"},\"tap_sound\":{\"type\":\"integer\",\"description\":\"打击音效，从 1 开始\"},"
						+ "\"note_alpha\":{\"type\":\"integer\",\"description\":\"长条不透明度 10–100（%）\"},\"guide_alpha\":{\"type\":\"integer\",\"description\":\"导引条不透明度 10–100（%）\"},"
						+ "\"ap_effect\":{\"type\":\"boolean\",\"description\":\"AP 特效\"},\"skill_text\":{\"type\":\"boolean\",\"description\":\"技能提示\"},"
						+ "\"volume_song\":{\"type\":\"integer\",\"description\":\"演奏时歌曲音量 0–100\"},\"volume_tap\":{\"type\":\"integer\",\"description\":\"打击音音量 0–100\"},\"volume_voice\":{\"type\":\"integer\",\"description\":\"语音音量 0–100\"},"
						+ "\"note_effect\":{\"type\":\"integer\",\"description\":\"音符特效：1 标准，2 小巧\"},\"note_hidden\":{\"type\":\"integer\",\"description\":\"上隐 0–100（%）：轨道远端多少不显示音符\"},"
						+ "\"preview\":{\"type\":\"boolean\",\"description\":\"列表页的试听\"},"
						+ "\"brightness\":{\"type\":\"integer\",\"description\":\"背景亮度 50–100（%）\"},\"lane\":{\"type\":\"integer\",\"description\":\"轨道不透明度 0–100（%）\"},"
						+ "\"mirror\":{\"type\":\"boolean\",\"description\":\"镜像谱面\"},\"simultaneous_line\":{\"type\":\"boolean\",\"description\":\"双押线\"},\"fast_late_flick\":{\"type\":\"boolean\",\"description\":\"打偏时的 LATE / FAST / FLICK 提示\"},"
						+ "\"use_120fps\":{\"type\":\"boolean\",\"description\":\"120 帧（游戏的选项，手机上有效）\"},"
						+ "\"note_follows_speed\":{\"type\":\"boolean\",\"description\":\"音符流速跟着变速\"},"
						+ "\"offset_curves\":{\"type\":\"boolean\",\"description\":\"偏差图样式：true 曲线，false 柱状（分享图跟着它）\"},"
						+ "\"live_hud\":{\"type\":\"boolean\",\"description\":\"实时偏差面板\"},\"live_hud_side\":{\"type\":\"string\",\"enum\":[\"left\",\"right\"]},"
						+ "\"keys\":{\"description\":\"电脑上的演奏按键：{\\\"tap\\\":[6 个键],\\\"flick\\\":[6 个键]}，从左到右是 1–6 轨，可以只给一组；\\\"default\\\" 恢复默认。键名如 S、Digit1、Semicolon、Space、LeftShift、Numpad4\"}}"),
					Description = "读或改演奏设置（游戏自己的设置项，下一局生效）。不给参数就只读。" },
				new Tool { Name = "results", Run = (r, c) => r.Results(c),
					Schema = Schema("{\"id\":{\"type\":\"integer\",\"description\":\"歌曲编号：给了就列这首歌各难度的本机最高成绩\"}}"),
					Description = "上一局的成绩（判定数、连击、FAST/LATE），或一首歌各难度的本机最高成绩。" },
				new Tool { Name = "stats", Run = (r, c) => r.Stats(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"entries\",\"plays\",\"notes\",\"show\",\"share\",\"replay\"],\"default\":\"entries\",\"description\":\"entries 每首歌每个难度的次数和概况；plays 演奏记录（成绩、判定数、平均偏差、标准差）；notes 再加上每个音符的时间、偏差、判定和种类；show 在面板上打开统计页（key、scroll 页面滚动、from/to 歌曲时间窗口，秒；id 判定偏差只看这一局，pooled true = 最近几局叠加）；share 生成一局的成绩图（id，不给 = 最近一局；style 样式，layout landscape / portrait，theme light / dark，不给 = 面板里上次选的；close 默认 true）；replay 重放一局（id，不给 = 最近一局）\"},"
						+ "\"key\":{\"type\":\"string\",\"description\":\"只看一首歌的一个难度（entries 的 key，如 830:expert）；不给 = 全部\"},"
						+ "\"id\":{\"type\":\"integer\",\"description\":\"notes：只要这一局（plays 的 id）\"},\"limit\":{\"type\":\"integer\",\"default\":20,\"description\":\"最近几局（0 = 全部）\"},"
						+ "\"scroll\":{\"type\":\"number\"},\"from\":{\"type\":\"number\"},\"to\":{\"type\":\"number\"},"
						+ "\"style\":{\"type\":\"string\",\"enum\":[\"曲绘\",\"打点\",\"大字\",\"结算\"]},\"layout\":{\"type\":\"string\",\"enum\":[\"landscape\",\"portrait\"]},\"theme\":{\"type\":\"string\",\"enum\":[\"light\",\"dark\"]},\"close\":{\"type\":\"boolean\"}}"),
					Description = "本机的演奏统计，给分析用：哪些歌打了几次、每局成绩，以及每个音符按早或按晚了多少毫秒（正 = 早，负 = 晚，变速已换算成真实时间）。" },
				new Tool { Name = "screenshot", Run = (r, c) => r.Screenshot(c),
					Schema = Schema("{" + widthArg + ",\"ui\":{\"type\":\"boolean\",\"default\":false,\"description\":\"同时返回能点的界面元素（同 ui action=list）\"}}"),
					Description = "截取程序画面（JPG，含界面）。HTTP 返回图片地址，MCP 直接返回图片。" },
				new Tool { Name = "ui", Run = (r, c) => r.Ui(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"list\",\"tap\",\"long_press\",\"drag\",\"back\"],\"default\":\"list\"},"
						+ "\"target\":{\"description\":\"list 返回的编号，或界面上的文字；和 x、y 二选一\"},"
						+ "\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\",\"description\":\"画面坐标，左上角为原点\"},"
						+ "\"to\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"drag 的终点 [x,y]\"},"
						+ "\"duration\":{\"type\":\"number\",\"description\":\"秒：long_press 按住多久（默认 1），drag 移动用多久（默认 0.3）\"},"
						+ "\"wait\":{\"type\":\"number\",\"default\":0.5,\"description\":\"操作后等几秒再返回\"},\"shot\":{\"type\":\"boolean\",\"default\":false,\"description\":\"返回操作后的截图\"}," + widthArg + "}"),
					Description = "在游戏界面上（加载、演奏、暂停菜单）像人一样点按，走真实输入路径。列表页是程序自己的界面，用 play / settings。" }
			};
			return tools;
		}

		// ------------------------------------------------------------------ where are we

		private static SLBootDashboard Dashboard() => FindObjectOfType<SLBootDashboard>();

		private static SoloLiveController LiveController() => FindObjectOfType<SoloLiveController>();

		private static Sekai.MusicScoreMaker.Ingame.Presenters.ScreenLayerMusicScoreMaker EditorScreen() => FindObjectOfType<Sekai.MusicScoreMaker.Ingame.Presenters.ScreenLayerMusicScoreMaker>();

		private static string ScreenName()
		{
			if (Dashboard() != null) return "list";
			if (LiveController() != null) return "live";
			if (EditorScreen() != null) return "editor";
			return "loading";
		}

		/// <summary>Open dialogs and sub windows, by type name.</summary>
		private static JArray Dialogs()
		{
			var names = new SortedSet<string>();
			foreach (MonoBehaviour b in FindObjectsOfType<MonoBehaviour>())
			{
				string n = b.GetType().Name;
				if (b.isActiveAndEnabled && (n.EndsWith("Dialog", StringComparison.Ordinal) || n.EndsWith("SubWindow", StringComparison.Ordinal)))
				{
					names.Add(n);
				}
			}
			return new JArray(names.Cast<object>().ToArray());
		}

		private static SLBootDashboard ListScreen()
		{
			SLBootDashboard d = Dashboard();
			if (d == null || !d.IsReady) throw new InvalidOperationException("列表页还没准备好（等同步完成；status 的 ready 为 true）");
			return d;
		}

		private static LiveLogic Logic(SoloLiveController live)
		{
			return typeof(SoloLiveController).GetField("liveLogic", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(live) as LiveLogic;
		}

		/// <summary>The live's skills: still to come (the lottery's queue) and active now (card ids).</summary>
		private static JObject SkillsJson(LiveLogic logic)
		{
			const BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic;
			object skills = logic == null ? null : typeof(LiveLogic).GetField("skillLogic", F)?.GetValue(logic);
			if (!(skills is SkillLogic)) return null;
			var queue = typeof(SkillLogic).GetField("skillQueue", F)?.GetValue(skills) as System.Collections.Generic.Queue<Sekai.SkillData>;
			var active = typeof(SkillLogic).GetField("activeSkillArray", F)?.GetValue(skills) as System.Collections.Generic.List<ActiveSkill>;
			return new JObject { ["left"] = queue?.Count, ["active"] = active?.Count };
		}

		private static JObject ScoreJson(LiveScore s)
		{
			return new JObject
			{
				["score"] = s.totalScore, ["combo"] = s.combo, ["max_combo"] = s.maxCombo, ["life"] = s.life,
				["perfect"] = s.perfectCount, ["great"] = s.greatCount, ["good"] = s.goodCount, ["bad"] = s.badCount, ["miss"] = s.missCount,
				["fast"] = s.fastCount, ["late"] = s.lateCount, ["notes"] = s.totalComboCount
			};
		}

		private static JObject ResultJson(FreeLiveResultData r)
		{
			LivePersonalResultData my = r.myResult;
			bool fc = my.GoodCount == 0 && my.BadCount == 0 && my.MissCount == 0;
			return new JObject
			{
				["score"] = my.TotalScore, ["max_combo"] = my.MaxCombo, ["perfect"] = my.PerfectCount, ["great"] = my.GreatCount,
				["good"] = my.GoodCount, ["bad"] = my.BadCount, ["miss"] = my.MissCount, ["fast"] = my.FastCount, ["late"] = my.LateCount,
				["flick"] = my.FlickCount, ["full_combo"] = fc, ["all_perfect"] = fc && my.GreatCount == 0
			};
		}

		// ------------------------------------------------------------------ tools

		private IEnumerator Status(Call c)
		{
			var o = new JObject { ["screen"] = ScreenName(), ["dialogs"] = Dialogs(), ["update"] = ReSekaiUpdate.ToJson() };
			SLBootDashboard d = Dashboard();
			if (d != null)
			{
				o["ready"] = d.IsReady;
				o["busy"] = d.IsBusy;
				o["message"] = d.StatusLine;
				if (d.IsBusy) o["progress"] = Math.Round(d.Progress, 2);
				o["deck"] = SLMock.DeckInfo;
				o["plays"] = SLStats.All.Count; o["song_playing"] = CP.SingletonMonoBehaviour<SoundManager>.Instance.IsPlayingIngameBGM; o["favorites"] = SLFavorites.Count;
				o["preview"] = d.PreviewPlaying;
			}
			SoloLiveController live = LiveController();
			if (live != null)
			{
				o["song"] = new JObject { ["id"] = SLLaunch.MusicId, ["difficulty"] = SLLaunch.Difficulty, ["vocal"] = SLLaunch.VocalId, ["auto"] = SLLaunch.Auto };
				LiveLogic logic = Logic(live);
				if (logic != null) o["live"] = ScoreJson(logic.Score);
			}
			c.Json(o);
			yield break;
		}

		private IEnumerator ListSongs(Call c)
		{
			string query = (string)c.Args["query"] ?? string.Empty;
			int limit = Mathf.Clamp((int?)c.Args["limit"] ?? 30, 1, 500);
			bool details = (bool?)c.Args["details"] ?? false;
			var hits = new Dictionary<int, SLNames.Hit>();
			List<MasterMusicAll> found = ListScreen().FindMusics(query, hits);
			var list = new JArray();
			foreach (MasterMusicAll m in found.Take(limit))
			{
				var o = new JObject { ["id"] = m.id, ["title"] = m.music.title };
				string zh = SLNames.Chinese(m);
				if (zh != null) o["title_zh"] = zh;
				if (hits.TryGetValue(m.id, out SLNames.Hit hit) && hit.Why != null) o["match"] = hit.Why;
				if (details)
				{
					o["difficulties"] = new JArray((m.musicDifficulties ?? new MasterMusicDifficulty[0]).OrderBy(x => x.MusicDifficulty).Select(x =>
					{
						var dj = new JObject { ["difficulty"] = x.musicDifficulty, ["level"] = x.playLevel, ["notes"] = x.totalNoteCount };
						SLRecords.Record best = SLRecords.Get(m.id, x.musicDifficulty);
						if (best != null) dj["best"] = best.Score;
						return (object)dj;
					}).ToArray());
					o["vocals"] = new JArray((m.musicVocals ?? new MasterMusicVocal[0]).OrderBy(v => v.seq)
						.Select(v => (object)new JObject { ["id"] = v.id, ["name"] = SLBootDashboard.DescribeVocal(v) }).ToArray());
				}
				list.Add(o);
			}
			c.Json(new JObject { ["total"] = found.Count, ["shown"] = list.Count, ["songs"] = list });
			yield break;
		}

		private IEnumerator Play(Call c)
		{
			if (LiveController() != null) throw new InvalidOperationException("已经在演奏，先 live action=retire");
			string error = ListScreen().RemotePlay((int)c.Args["id"], (string)c.Args["difficulty"], (int?)c.Args["vocal"], (bool?)c.Args["auto"] ?? false, (bool?)c.Args["perfect"] ?? false);
			if (error != null) throw new InvalidOperationException(error);
			c.Text("已开始（缺资源会先下载），用 status 查看进度。");
			yield break;
		}

		private IEnumerator Live(Call c)
		{
			SoloLiveController live = LiveController() ?? throw new InvalidOperationException("不在演奏中");
			string action = (string)c.Args["action"] ?? "status";
			switch (action)
			{
			case "status":
				break;
			case "notes":
				c.Json(NotesJson(Logic(live)));
				yield break;
			case "pause":
				// The game's own pause (the button at the top right): pauses the song and opens the pause menu.
				typeof(SoloLiveController).GetMethod("OnPause", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(live, null);
				break;
			case "frames":
			{
				// Frames slower than over_ms (default 25) in the last seconds (default 10): the hitches around a pause or a resume.
				float seconds = (float?)c.Args["seconds"] ?? 10f, over = (float?)c.Args["over_ms"] ?? 25f;
				var slow = SLFrameLog.Slow(seconds, over, out int frames, out float worst);
				var arr = new JArray();
				foreach (var f in slow) arr.Add(new JObject { ["ago"] = Math.Round(f.ago, 3), ["ms"] = Math.Round(f.ms, 1) });
				var result = new JObject { ["frames"] = frames, ["worst_ms"] = Math.Round(worst, 1), ["slow"] = arr, ["dialogs"] = Dialogs() };
				if ((bool?)c.Args["raw"] == true)
				{
					// Every frame: seconds before now, the live's music time (s), CRI's song time (ms).
					var raw = SLFrameLog.Raw(seconds);
					result["ago"] = new JArray(raw.Select(f => Math.Round(f.ago, 4)));
					result["music"] = new JArray(raw.Select(f => float.IsNaN(f.music) ? (double?)null : Math.Round(f.music, 4)));
					result["cri"] = new JArray(raw.Select(f => f.cri));
				}
				c.Json(result);
				yield break;
			}
			case "clock":
			{
				// How the music time moves per frame: a smooth clock steps every frame; one fed in blocks stands still between them.
				var k = SLFrameLog.Clock((float?)c.Args["seconds"] ?? 5f);
				c.Json(new JObject { ["frames"] = k.frames, ["still_frames"] = k.still, ["jump_frames"] = k.jumps, ["max_step_ms"] = Math.Round(k.maxStepMs, 1), ["rate"] = Math.Round(k.rate, 3), ["speed"] = SLLaunch.Speed, ["dialogs"] = Dialogs() });
				yield break;
			}
			case "retire":
				// The pause menu's retire after its confirmation (SoloLiveController.OnRetireByMySelf).
				typeof(SoloLiveController).GetMethod("OnRetireByMySelf", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(live, null);
				break;
			default:
				throw new ArgumentException("action 只能是 status、notes、pause、frames、clock 或 retire");
			}
			LiveLogic logic = Logic(live);
			float? time = SLKeys.MusicTime;
			c.Json(new JObject
			{
				["done"] = action, ["time"] = time.HasValue ? Math.Round(time.Value, 3) : (double?)null, ["fps"] = Math.Round(1f / Mathf.Max(Time.smoothDeltaTime, 0.001f), 1),
				["live"] = logic != null ? ScoreJson(logic.Score) : null, ["skills"] = SkillsJson(logic), ["speed"] = SLLaunch.Speed, ["audio_scale"] = Math.Round(AudioSyncedUnityTimer.LastCriScale, 3),
				["keys_pending"] = SLKeys.Pending, ["dialogs"] = Dialogs()
			});
			yield break;
		}

		/// <summary>The chart as the live holds it: each note with its points (a hold's start, relay points and end), time in seconds, judgment lanes 0–11.</summary>
		private static JObject NotesJson(LiveLogic logic)
		{
			var notes = typeof(LiveLogic).GetField("noteArray", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(logic) as Sekai.Live.NoteBase[];
			var list = new JArray();
			foreach (Sekai.Live.NoteBase n in notes ?? new Sekai.Live.NoteBase[0])
			{
				if (n == null || n.ParentNote != null) continue;
				var points = new JArray();
				foreach (Sekai.Live.NoteBase p in n.NoteList != null && n.NoteList.Count > 0 ? n.NoteList : new List<Sekai.Live.NoteBase> { n })
				{
					points.Add(new JArray(Math.Round(p.MusicScoreInfo.time, 4), p.LaneStart, p.LaneEnd, p.Category.ToString(), p.Direction.ToString(), p.JudgeInfo.result.ToString()));
				}
				list.Add(new JObject { ["id"] = n.Id, ["kind"] = n.GetType().Name, ["points"] = points });
			}
			float? time = SLKeys.MusicTime;
			return new JObject { ["time"] = time.HasValue ? Math.Round(time.Value, 3) : (double?)null, ["count"] = list.Count, ["notes"] = list };
		}

		private static UnityEngine.InputSystem.Key KeyName(JToken t)
		{
			string name = (string)t;
			if (string.Equals(name, "Esc", StringComparison.OrdinalIgnoreCase)) name = "Escape";
			if (SLKeys.TryParse(name, out UnityEngine.InputSystem.Key key)
				&& (SLKeys.IsBound(key) || key == UnityEngine.InputSystem.Key.Escape))
			{
				return key;
			}
			throw new ArgumentException($"没有用到的键 {name}：只能是 {KeyNames(0)}（点按）、{KeyNames(SLKeys.Lanes)}（滑键）或 Escape");
		}

		private static string KeyNames(int first) => string.Join(" ", Enumerable.Range(first, SLKeys.Lanes).Select(i => SLKeys.KeyAt(i).ToString()));

		private static JObject KeysJson()
		{
			return new JObject { ["tap"] = new JArray(KeyNames(0).Split(' ')), ["flick"] = new JArray(KeyNames(SLKeys.Lanes).Split(' ')) };
		}

		private static void SetKeys(JToken keys)
		{
			if ((keys as JValue)?.Value as string == "default")
			{
				SLKeys.ResetKeys();
				return;
			}
			if (!(keys is JObject o)) throw new ArgumentException("keys 是 {\"tap\":[…],\"flick\":[…]} 或 \"default\"");
			JObject now = KeysJson();
			string[] Row(string name) => ((o[name] ?? now[name]) as JArray)?.Select(k => (string)k).ToArray() ?? new string[0];
			string[] tap = Row("tap"), flick = Row("flick");
			string error = tap.Length != SLKeys.Lanes || flick.Length != SLKeys.Lanes ? $"tap 和 flick 各要 {SLKeys.Lanes} 个键" : SLKeys.SetKeys(tap.Concat(flick).ToArray());
			if (error != null) throw new ArgumentException(error);
		}

		private IEnumerator Keys(Call c)
		{
			if (LiveController() == null)
			{
				SLBootDashboard d = Dashboard();
				if (d == null || !d.BindingKey || c.Args["press"] == null) throw new InvalidOperationException("不在演奏中");
				if (!SLKeys.TryParse((string)c.Args["press"], out UnityEngine.InputSystem.Key key)) throw new ArgumentException("不认识的键 " + c.Args["press"]);
				SLKeys.PressOnce(key);
				yield return new WaitForSecondsRealtime(0.3f);
				c.Json(new JObject { ["keys"] = KeysJson(), ["waiting"] = d.BindingKey });
				yield break;
			}
			if ((bool?)c.Args["clear"] ?? false) SLKeys.ClearScript();
			float? now = SLKeys.MusicTime;
			if (now == null) throw new InvalidOperationException("演奏还没开始");
			var presses = new List<(double, UnityEngine.InputSystem.Key, float)>();
			JToken press = c.Args["press"];
			if (press != null)
			{
				float hold = (float?)c.Args["hold"] ?? 0.05f;
				foreach (JToken k in press is JArray a ? (IEnumerable<JToken>)a : new[] { press }) presses.Add((now.Value, KeyName(k), hold));
			}
			if (c.Args["script"] is JArray script)
			{
				foreach (JToken row in script)
				{
					if (!(row is JArray r) || r.Count < 2) throw new ArgumentException("script 的每一项是 [时间, 键, 按住秒数]");
					presses.Add(((double)r[0], KeyName(r[1]), r.Count > 2 ? (float)r[2] : 0.05f));
				}
			}
			SLKeys.Schedule(presses);
			c.Json(new JObject { ["time"] = Math.Round(now.Value, 3), ["added"] = presses.Count, ["keys_pending"] = SLKeys.Pending });
			yield break;
		}

		private IEnumerator Settings(Call c)
		{
			SLBootDashboard d = Dashboard();
			LiveSettingData s = d != null ? d.Settings : LiveSettingData.LoadFromStorage();
			bool changed = false;
			if (c.Args["keys"] != null) SetKeys(c.Args["keys"]);
			if (c.Args["play_speed"] != null) SLLaunch.SpeedSetting = (float)c.Args["play_speed"];
			if (c.Args["live_hud"] != null) SLLiveHud.On = (bool)c.Args["live_hud"];
			if (c.Args["live_hud_side"] != null) SLLiveHud.Side = (string)c.Args["live_hud_side"] == "right" ? 1 : 0;
			if (c.Args["power"] != null || c.Args["skills"] != null)
			{
				SLDeck.Settings deck = SLDeck.Current;
				if (c.Args["power"] != null) deck.Power = (int)c.Args["power"];
				if (c.Args["skills"] is JArray skills)
				{
					for (int i = 0; i < SLDeck.Members; i++)
					{
						JToken one = i < skills.Count ? skills[i] : null;
						deck.Skills[i] = one is JArray pair && pair.Count > 0 ? (int)pair[0] : 0;
						deck.Levels[i] = one is JArray pair2 && pair2.Count > 1 ? (int)pair2[1] : 0;
					}
				}
				SLDeck.Save();
			}
			if (c.Args["note_speed"] != null) { s.NoteSpeed = Mathf.Clamp((float)c.Args["note_speed"], 1f, 12f); changed = true; }
			if (c.Args["timing"] != null) { s.TimingAdjustData = Mathf.Clamp((float)c.Args["timing"], -20f, 20f); changed = true; }
			if (c.Args["note_skin"] != null) { s.NoteSkinIndex = Mathf.Clamp((int)c.Args["note_skin"] - 1, 0, Mathf.Max(1, ClientConfig.Live.CustomNoteSkinCount) - 1); changed = true; }
			if (c.Args["tap_sound"] != null) { s.NoteSeIndex = Mathf.Clamp((int)c.Args["tap_sound"] - 1, 0, Mathf.Max(1, ClientConfig.Live.CustomNoteSeCount) - 1); changed = true; }
			if (c.Args["note_effect"] != null) { s.NoteEffect = Mathf.Clamp((int)c.Args["note_effect"], 1, 2) - 1; changed = true; }
			if (c.Args["note_hidden"] != null) { s.SetNoteShowRate(Mathf.Clamp((int)c.Args["note_hidden"], 0, 100)); changed = true; }
			if (c.Args["note_alpha"] != null) { s.NoteAlpha = Mathf.Clamp((int)c.Args["note_alpha"], 10, 100) / 100f; changed = true; }
			if (c.Args["guide_alpha"] != null) { s.GuideAlpha = Mathf.Clamp((int)c.Args["guide_alpha"], 10, 100) / 100f; changed = true; }
			if (c.Args["ap_effect"] != null) { s.UseAllPerfectEffect = (bool)c.Args["ap_effect"]; changed = true; }
			if (c.Args["skill_text"] != null) { s.HiddenSkillAndPraise = !(bool)c.Args["skill_text"]; changed = true; }
			VolumeSettingData volume = SLBootDashboard.SetLiveVolume(d, (int?)c.Args["volume_song"], (int?)c.Args["volume_tap"], (int?)c.Args["volume_voice"]);
			if (c.Args["preview"] != null) SLPreview.On = (bool)c.Args["preview"];
			if (c.Args["brightness"] != null) { s.Brightness = Mathf.Clamp((int)c.Args["brightness"], 50, 100) / 100f; changed = true; }
			if (c.Args["lane"] != null) { s.LaneTransparent = Mathf.Clamp((int)c.Args["lane"], 0, 100) / 100f; changed = true; }
			if (c.Args["mirror"] != null) { s.IsMirror = (bool)c.Args["mirror"]; changed = true; }
			if (c.Args["simultaneous_line"] != null) { s.UseSimultaneousPushingLine = (bool)c.Args["simultaneous_line"]; changed = true; }
			if (c.Args["fast_late_flick"] != null) { s.IsFastLateFlick = (bool)c.Args["fast_late_flick"]; changed = true; }
			if (c.Args["use_120fps"] != null) { s.Use120FPS = (bool)c.Args["use_120fps"]; changed = true; }
			if (c.Args["note_follows_speed"] != null) SLLaunch.NoteSpeedFollows = (bool)c.Args["note_follows_speed"];
			if (c.Args["offset_curves"] != null) SLBootDashboard.OffsetCurves = (bool)c.Args["offset_curves"];
			if (changed)
			{
				if (d != null) d.ApplySettings();
				else LiveSettingData.SaveToStorage(s);
			}
			c.Json(new JObject
			{
				["play_speed"] = Math.Round(SLLaunch.SpeedSetting, 2), ["note_speed"] = Math.Round(s.NoteSpeed, 2), ["timing"] = Math.Round(s.TimingAdjustData, 2), ["note_skin"] = s.NoteSkinIndex + 1,
				["note_skins"] = ClientConfig.Live.CustomNoteSkinCount, ["tap_sound"] = s.NoteSeIndex + 1, ["tap_sounds"] = ClientConfig.Live.CustomNoteSeCount,
				["note_alpha"] = Mathf.RoundToInt(s.GetNoteAlpha() * 100f), ["guide_alpha"] = Mathf.RoundToInt(s.GetGuideAlpha() * 100f), ["ap_effect"] = s.UseAllPerfectEffect, ["skill_text"] = !s.HiddenSkillAndPraise,
				["volume_song"] = Mathf.RoundToInt(volume.Bgm * 100f), ["volume_tap"] = Mathf.RoundToInt(volume.Se * 100f), ["volume_voice"] = Mathf.RoundToInt(volume.Voice * 100f),
				["note_effect"] = s.NoteEffect + 1, ["note_hidden"] = Mathf.RoundToInt((1f - s.NoteShowRate) * 100f), ["preview"] = SLPreview.On,
				["brightness"] = Mathf.RoundToInt(s.Brightness * 100f), ["lane"] = Mathf.RoundToInt(s.LaneTransparent * 100f), ["mirror"] = s.IsMirror,
				["simultaneous_line"] = s.UseSimultaneousPushingLine, ["fast_late_flick"] = s.IsFastLateFlick, ["changed"] = changed,
				["live_hud"] = SLLiveHud.On, ["live_hud_side"] = SLLiveHud.Side == 1 ? "right" : "left", ["keys"] = KeysJson(), ["use_120fps"] = s.Use120FPS, ["note_follows_speed"] = SLLaunch.NoteSpeedFollows, ["offset_curves"] = SLBootDashboard.OffsetCurves, ["refresh_120"] = SLAndroidFiles.RefreshRate(120f, false),
				["target_fps"] = Application.targetFrameRate, ["refresh_rate"] = Screen.currentResolution.refreshRate,
				["power"] = SLDeck.Current.Power, ["deck_power"] = SLMock.DeckPower,
				["skills"] = new JArray(Enumerable.Range(0, SLDeck.Members).Select(i => new JArray(SLDeck.Current.Skills[i], SLDeck.Current.Levels[i]))),
				["skill_choices"] = (bool?)c.Args["list_skills"] == true
					? new JArray(SLDeck.Choices.Select(k => new JObject { ["id"] = k.id, ["levels"] = SLDeck.MaxLevel(k), ["text"] = SLDeck.Describe(k, SLDeck.MaxLevel(k)) }))
					: null
			});
			yield break;
		}

		private IEnumerator Stats(Call c)
		{
			string action = (string)c.Args["action"] ?? "entries";
			string key = (string)c.Args["key"];
			int limit = (int?)c.Args["limit"] ?? 20;
			switch (action)
			{
			case "entries":
				c.Json(new JObject { ["plays"] = SLStats.All.Count, ["entries"] = SLStatsExport.Entries(), ["about"] = SLStatsExport.About });
				break;
			case "plays":
			case "notes":
			{
				long? id = (long?)c.Args["id"];
				if (id.HasValue)
				{
					SLStats.Play p = SLStats.All.FirstOrDefault(x => x.At == id.Value) ?? throw new ArgumentException("没有这一局（id 用 plays 返回的）");
					c.Json(new JObject { ["about"] = SLStatsExport.About, ["play"] = SLStatsExport.Play(p, action == "notes") });
				}
				else
				{
					c.Json(SLStatsExport.Export(key, action == "notes", limit));
				}
				break;
			}
			case "replay":
			{
				var dash = UnityEngine.Object.FindObjectOfType<SLBootDashboard>() ?? throw new InvalidOperationException("面板没有打开（在演奏或谱面编辑里）");
				long? id = (long?)c.Args["id"];
				SLStats.Play p = id.HasValue ? SLStats.All.FirstOrDefault(x => x.At == id.Value) : SLStats.All.LastOrDefault();
				if (p == null) throw new ArgumentException("没有这一局（id 用 plays 返回的）");
				string error = dash.StartReplay(p);
				if (error != null) throw new InvalidOperationException(error);
				c.Text($"开始重放 {p.Key} {p.At}（结束后面板的上一局显示和原局是否一致）");
				break;
			}
			case "share":
			{
				var dash = UnityEngine.Object.FindObjectOfType<SLBootDashboard>() ?? throw new InvalidOperationException("面板没有打开（在演奏或谱面编辑里）");
				long? id = (long?)c.Args["id"];
				SLStats.Play p = id.HasValue ? SLStats.All.FirstOrDefault(x => x.At == id.Value) : SLStats.All.LastOrDefault();
				if (p == null) throw new ArgumentException("没有这一局（id 用 plays 返回的）");
				SLBootDashboard.ShareLook look = SLBootDashboard.SavedShareLook;
				if (c.Args["style"] != null)
				{
					look.Style = Array.IndexOf(SLBootDashboard.ShareStyles, (string)c.Args["style"]);
					if (look.Style < 0) throw new ArgumentException("style 只能是 " + string.Join("、", SLBootDashboard.ShareStyles));
				}
				if (c.Args["layout"] != null) look.Portrait = (string)c.Args["layout"] == "portrait";
				if (c.Args["theme"] != null) look.Dark = (string)c.Args["theme"] == "dark";
				byte[] png = null;
				string error = null;
				yield return dash.RemoteShare(p, look, (bool?)c.Args["close"] ?? true, (b, e) => { png = b; error = e; });
				if (png == null) throw new InvalidOperationException(error ?? "生成失败");
				c.Image(png, true);
				c.Text($"成绩图 {p.Key} {SLBootDashboard.ShareStyles[look.Style]} {(look.Portrait ? "portrait" : "landscape")} {(look.Dark ? "dark" : "light")} {png.Length / 1024} KB");
				break;
			}
			case "show":
			{
				var dash = UnityEngine.Object.FindObjectOfType<SLBootDashboard>() ?? throw new InvalidOperationException("面板没有打开（在演奏或谱面编辑里）");
				c.Text(dash.ShowStats(key, (float?)c.Args["scroll"], (float?)c.Args["from"], (float?)c.Args["to"], (long?)c.Args["id"], (bool?)c.Args["pooled"]));
				break;
			}
			default:
				throw new ArgumentException("action 只能是 entries、plays、notes、show、share 或 replay");
			}
			yield break;
		}

		private IEnumerator Results(Call c)
		{
			int? id = (int?)c.Args["id"];
			if (id.HasValue)
			{
				var list = new JArray();
				foreach (string diff in new[] { "easy", "normal", "hard", "expert", "master", "append" })
				{
					SLRecords.Record r = SLRecords.Get(id.Value, diff);
					if (r == null) continue;
					list.Add(new JObject { ["difficulty"] = diff, ["score"] = r.Score, ["max_combo"] = r.MaxCombo, ["full_combo"] = r.FullCombo, ["all_perfect"] = r.AllPerfect });
				}
				c.Json(new JObject { ["id"] = id.Value, ["best"] = list });
				yield break;
			}
			SLBootDashboard d = Dashboard();
			SLLaunch.Outcome last = d != null ? d.LastOutcome : null;
			if (last == null)
			{
				c.Json(new JObject { ["last"] = null });
				yield break;
			}
			c.Json(new JObject
			{
				["last"] = new JObject
				{
					["id"] = last.MusicId, ["difficulty"] = last.Difficulty, ["vocal"] = last.VocalId, ["auto"] = last.Auto,
					["cleared"] = last.Result != null, ["result"] = last.Result != null && !last.Auto ? ResultJson(last.Result) : null,
					// 重放: the recorded result [score, perfect, great, good, bad, miss, max combo] to compare with
					["replay_of"] = last.Replayed?.Result != null ? new JArray(last.Replayed.Result) : null,
					["recorded"] = last.Recording != null ? new JObject { ["frames"] = last.Recording.Head.Frames, ["touches"] = last.Recording.Head.Touches, ["bytes"] = last.Recording.Size } : null
				}
			});
		}

		// ------------------------------------------------------------------ charts and the editor

		private static JObject ChartJson(SLCharts.Entry e)
		{
			return new JObject
			{
				["id"] = e.Id, ["title"] = e.Title, ["music_id"] = e.MusicId, ["difficulty"] = e.Difficulty, ["vocal"] = e.VocalId,
				["notes"] = e.NoteCount, ["source"] = e.Source, ["updated_at"] = e.UpdatedAt,
				["best"] = SLRecords.Get(SLRecords.ChartKey(e.Id))?.Score
			};
		}

		private static SLCharts.Entry ChartArg(Call c)
		{
			string id = (string)c.Args["chart"];
			return SLCharts.Find(id ?? string.Empty) ?? throw new ArgumentException($"没有这个谱面：{id}（charts action=list 看编号）");
		}

		private IEnumerator Charts(Call c)
		{
			string action = (string)c.Args["action"] ?? "list";
			SLBootDashboard d = ListScreen();
			switch (action)
			{
			case "list":
				SLCharts.Reload();
				d.RemoteShowCharts(false);
				c.Json(new JObject { ["folder"] = SLCharts.Root, ["charts"] = new JArray(SLCharts.All.Select(e => (object)ChartJson(e)).ToArray()) });
				yield break;
			case "official":
				d.RemoteShowCharts(true);
				c.Json(new JObject
				{
					["charts"] = new JArray(SLCharts.OfficialCreatorCharts().Select(o => (object)new JObject
					{
						["score_id"] = o.scoreId, ["title"] = o.title, ["music_id"] = o.musicId, ["difficulty"] = o.musicDifficultyType, ["level"] = o.playLevel,
						["author"] = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterCustomMusicScoreOfficialCreatorProfile(o.customMusicScoreOfficialCreatorProfileId)?.name,
						["in_library"] = SLCharts.All.FirstOrDefault(e => e.Source == "creator:" + o.scoreId)?.Id
					}).ToArray())
				});
				yield break;
			case "add_official":
			{
				string scoreId = (string)c.Args["score_id"];
				var o = SLCharts.OfficialCreatorCharts().FirstOrDefault(x => x.scoreId == scoreId) ?? throw new ArgumentException($"没有这个约稿谱面：{scoreId}");
				var task = SLCharts.AddOfficialCreatorChartAsync(o, CancellationToken.None).AsTask();
				while (!task.IsCompleted) yield return null;
				if (task.IsFaulted) throw new InvalidOperationException(task.Exception?.GetBaseException().Message ?? "下载失败");
				d.RemoteShowCharts(false, task.Result.Id);
				c.Json(ChartJson(task.Result));
				yield break;
			}
			case "new":
			{
				int musicId = (int?)c.Args["id"] ?? throw new ArgumentException("new 要给歌曲编号 id");
				string diff = ((string)c.Args["difficulty"] ?? "none").ToLowerInvariant();
				if (CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterMusicAll(musicId) == null) throw new ArgumentException($"没有这首歌：{musicId}");
				string error = d.OpenEditor(null, musicId, diff, 0);
				if (error != null) throw new InvalidOperationException(error);
				c.Text("正在打开编辑器，用 status 等 screen 变成 editor。");
				yield break;
			}
			case "edit":
			{
				string error = d.OpenEditor(ChartArg(c), 0, null, 0);
				if (error != null) throw new InvalidOperationException(error);
				c.Text("正在打开编辑器，用 status 等 screen 变成 editor。");
				yield break;
			}
			case "play":
			{
				string error = d.PlayChart(ChartArg(c), ((bool?)c.Args["auto"] ?? false) || ((bool?)c.Args["perfect"] ?? false), (bool?)c.Args["perfect"] ?? false);
				if (error != null) throw new InvalidOperationException(error);
				c.Text("已开始，用 status 查看进度。");
				yield break;
			}
			case "import":
			{
				string path = (string)c.Args["path"] ?? throw new ArgumentException("import 要给 path");
				var warnings = new List<string>();
				var task = SLCharts.ImportAsync(path, (int?)c.Args["id"] ?? 0, CancellationToken.None, warnings, (string)c.Args["difficulty"] ?? "master").AsTask();
				while (!task.IsCompleted) yield return null;
				if (task.IsFaulted) throw new InvalidOperationException(task.Exception?.GetBaseException().Message ?? "导入失败");
				SLCharts.Entry e = task.Result;
				d.RemoteShowCharts(false, e.Id);
				JObject imported = ChartJson(e);
				imported["warnings"] = new JArray(warnings.ToArray());
				c.Json(imported);
				yield break;
			}
			case "export":
			{
				SLCharts.Entry e = ChartArg(c);
				SLCharts.Format format = SLCharts.ParseFormat((string)c.Args["format"]);
				string path = (string)c.Args["path"] ?? SLCharts.FreeExportPath(SLCharts.ExportFileName(e, format));
				var warnings = new List<string>();
				string error = SLCharts.Export(e, path, format, warnings);
				if (error != null) throw new InvalidOperationException(error);
				c.Json(new JObject { ["path"] = path, ["bytes"] = new System.IO.FileInfo(path).Length, ["warnings"] = new JArray(warnings.ToArray()) });
				yield break;
			}
			case "rename":
			{
				SLCharts.Entry e = ChartArg(c);
				SLCharts.Rename(e, (string)c.Args["title"]);
				d.RemoteShowCharts(false, e.Id);
				c.Json(ChartJson(e));
				yield break;
			}
			case "duplicate":
			{
				SLCharts.Entry e = SLCharts.Duplicate(ChartArg(c));
				d.RemoteShowCharts(false, e.Id);
				c.Json(ChartJson(e));
				yield break;
			}
			case "check":
			{
				SLCharts.Entry e = ChartArg(c);
				var data = SLCharts.Load(e);
				var warnings = new List<string>();
				List<string> sus = SLSus.RoundTrip(data, warnings);
				List<string> usc = SLUsc.RoundTrip(data, new List<string>());
				c.Json(new JObject { ["notes"] = NoteAndComboCountInfo.Calculate(data).TotalComboCount, ["sus_diffs"] = new JArray(sus.ToArray()), ["usc_diffs"] = new JArray(usc.ToArray()), ["warnings"] = new JArray(warnings.ToArray()) });
				yield break;
			}
			case "check_official":
			{
				var result = new JObject();
				var run = CheckOfficialAsync((int?)c.Args["from"] ?? 0, (int?)c.Args["count"] ?? 20, result).AsTask();
				while (!run.IsCompleted) yield return null;
				if (run.IsFaulted) throw new InvalidOperationException(run.Exception?.GetBaseException().Message ?? "检查失败");
				c.Json(result);
				yield break;
			}
			case "dump_official":
			{
				var result = new JObject();
				var run = DumpOfficialAsync((int?)c.Args["id"] ?? throw new ArgumentException("要给 id"), (string)c.Args["difficulty"] ?? "master",
					(long?)c.Args["from"] ?? 0, (long?)c.Args["to"] ?? long.MaxValue, result).AsTask();
				while (!run.IsCompleted) yield return null;
				if (run.IsFaulted) throw new InvalidOperationException(run.Exception?.GetBaseException().Message ?? "读取失败");
				c.Json(result);
				yield break;
			}
			case "delete":
			{
				SLCharts.Entry e = ChartArg(c);
				SLCharts.Delete(e);
				c.Text("已删除 " + e.Title);
				yield break;
			}
			default:
				throw new ArgumentException("action 不认识：" + action);
			}
		}

		/// <summary>An official chart as the editor loads it (see CheckOfficialAsync).</summary>
		private static async UniTask<Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData> OfficialChartAsync(int id, string diff)
		{
			string bundle = AssetBundleNames.GetLiveMusicScoreName(id.ToString("0000") + "_01");
			List<string> missing = SLCdn.GetMissingBundles(new List<string> { bundle });
			if (missing.Count > 0) await SLCdn.DownloadBundlesAsync(missing, null, CancellationToken.None);
			var d0 = new Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData(Sekai.Live.MusicScoreFactory.CreateDifficultyOnly(id, diff, isNeedComboNote: false, false));
			d0.RemoveOverlappingTraceGuideSingleNotes();
			return d0;
		}

		/// <summary>
		/// For finding a round-trip difference: the notes of an official chart between two ticks as the editor holds them, the
		/// SUS lines and USC objects written for those bars / beats, and the notes read back from each.
		/// </summary>
		private static async UniTask DumpOfficialAsync(int id, string diff, long from, long to, JObject result)
		{
			var d0 = await OfficialChartAsync(id, diff);
			JArray Notes(IEnumerable<MusicScoreNoteBase> notes) => new JArray(notes.Where(n => n.ticks >= from && n.ticks <= to).OrderBy(n => n.ticks).ThenBy(n => n.laneStart)
				.Select(n => $"#{n.id} t={n.ticks} {n.laneStart}-{n.laneEnd} {n.noteBaseType}/{n.category} {n.type} {n.noteLineType} {n.direction}{(n.isSkip ? " skip" : "")} prev={n.previousConnectionId} next={n.nextConnectionId}").ToArray());
			result["notes"] = Notes(d0.NoteList);
			var warnings = new List<string>();
			string sus = SLSus.Write(d0, null, warnings);
			long barFrom = from / 1920, barTo = to == long.MaxValue ? long.MaxValue : to / 1920;
			result["sus"] = new JArray(sus.Split('\n').Select(l => l.TrimEnd('\r')).Where(l =>
				l.Length > 4 && l[0] == '#' && char.IsDigit(l[1]) && long.TryParse(l.Substring(1, 3), out long bar) && bar >= barFrom && bar <= barTo).ToArray());
			result["sus_notes"] = Notes(SLSus.Read(sus).NoteList);
			var uscWarnings = new List<string>();
			JObject usc = SLUsc.Write(d0, uscWarnings);
			double beatFrom = from / 480.0, beatTo = to / 480.0;
			bool InRange(JToken o) => o.SelectTokens("$..beat").Any(b => (double)b >= beatFrom && (double)b <= beatTo);
			result["usc"] = new JArray(((usc["usc"]?["objects"] as JArray) ?? new JArray()).Where(InRange).Select(o => o.ToString(Newtonsoft.Json.Formatting.None)).ToArray());
			(List<MusicScoreNoteBase> notes, List<MusicScoreEventData> events) = SLUsc.Read(usc, uscWarnings);
			result["usc_notes"] = Notes(SLSus.Read(SLSus.Write(notes, events, null, uscWarnings)).NoteList);
			result["warnings"] = new JArray(warnings.ToArray());
			result["usc_warnings"] = new JArray(uscWarnings.ToArray());
		}

		/// <summary>Official charts (as the editor loads them) to SUS and USC and back through the game's parser.</summary>
		private static async UniTask CheckOfficialAsync(int from, int count, JObject result)
		{
			var master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			List<int> ids = master.GetMasterMusicAllMap().Keys.OrderBy(i => i).Skip(Math.Max(0, from)).Take(Math.Max(1, count)).ToList();
			List<string> bundles = ids.Select(i => AssetBundleNames.GetLiveMusicScoreName(i.ToString("0000") + "_01")).ToList();
			List<string> missing = SLCdn.GetMissingBundles(bundles);
			if (missing.Count > 0) await SLCdn.DownloadBundlesAsync(missing, null, CancellationToken.None);
			int charts = 0, notes = 0, warned = 0;
			var failed = new JArray();
			foreach (int id in ids)
			{
				MasterMusicAll m = master.GetMasterMusicAll(id);
				foreach (string diff in new[] { "easy", "normal", "hard", "expert", "master", "append" })
				{
					if (m == null || !m.ExistDifficulty(CP.TextUtility.StringToEnum(diff, MusicDifficulty.none))) continue;
					Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData d0;
					try
					{
						d0 = new Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData(Sekai.Live.MusicScoreFactory.CreateDifficultyOnly(id, diff, isNeedComboNote: false, false));
						// As the editor holds an official chart: its load path drops the hidden trace singles that only carry a guide
						// point's critical / ease in the official SUS.
						d0.RemoveOverlappingTraceGuideSingleNotes();
					}
					catch (Exception ex)
					{
						failed.Add(new JObject { ["id"] = id, ["difficulty"] = diff, ["error"] = "官方谱面读取失败：" + ex.Message });
						continue;
					}
					charts++;
					notes += d0.NoteList.Count;
					var warnings = new List<string>();
					List<string> sus, usc;
					try
					{
						sus = SLSus.RoundTrip(d0, warnings);
						usc = SLUsc.RoundTrip(d0, new List<string>());
					}
					catch (Exception ex)
					{
						failed.Add(new JObject { ["id"] = id, ["difficulty"] = diff, ["error"] = ex.GetType().Name + ": " + ex.Message });
						continue;
					}
					if (sus.Count == 0 && usc.Count == 0)
					{
						if (warnings.Count > 0) warned++;
						continue;
					}
					failed.Add(new JObject
					{
						["id"] = id, ["difficulty"] = diff, ["sus_diffs"] = new JArray(sus.Take(12).ToArray()), ["usc_diffs"] = new JArray(usc.Take(12).ToArray()),
						["warnings"] = new JArray(warnings.Take(6).ToArray())
					});
				}
				await UniTask.Yield();
			}
			result["songs"] = ids.Count;
			result["charts"] = charts;
			result["notes"] = notes;
			result["not_same"] = failed.Count;
			result["same_with_warnings"] = warned;
			result["details"] = new JArray(failed.Take(30).ToArray());
		}

		private static Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel EditorModel()
		{
			var screen = EditorScreen() ?? throw new InvalidOperationException("不在谱面编辑器里");
			object presenter = typeof(Sekai.MusicScoreMaker.Ingame.Presenters.ScreenLayerMusicScoreMaker).GetField("_presenter", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(screen);
			return presenter == null ? null : typeof(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter).GetField("_model", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(presenter) as Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel;
		}

		private IEnumerator Editor(Call c)
		{
			string action = (string)c.Args["action"] ?? "status";
			var model = EditorModel();
			var events = CP.SingletonMonoBehaviour<Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			switch (action)
			{
			case "status":
				break;
			case "save":
				events.Publish(new Sekai.MusicScoreMaker.Ingame.Events.QuickSaveMusicScoreEvent());
				yield return new WaitForSecondsRealtime(0.5f);
				break;
			case "exit":
				events.Publish(new Sekai.MusicScoreMaker.Ingame.Events.BackKeyPressedEvent());
				yield return new WaitForSecondsRealtime(0.5f);
				break;
			default:
				throw new ArgumentException("action 只能是 status、save 或 exit");
			}
			var o = new JObject { ["done"] = action, ["screen"] = ScreenName(), ["dialogs"] = Dialogs(), ["chart"] = SLCharts.Editing?.Id };
			if (model != null)
			{
				o["music_id"] = model.MusicId;
				o["difficulty"] = model.Difficulty;
				o["notes"] = NoteAndComboCountInfo.Calculate(model.MusicScoreMakerData).TotalComboCount;
				o["unsaved"] = model.HasUnsavedChanges();
			}
			c.Json(o);
		}

		// ------------------------------------------------------------------ screen (from SekaiCP)

		private static float PictureHeight(int width) => Mathf.Round(width * (float)Screen.height / Screen.width);

		/// <summary>Screen rect (origin bottom left) to [x, y, w, h] in picture pixels (origin top left).</summary>
		private static JArray PictureRect(Rect r, int width)
		{
			float k = (float)width / Screen.width;
			return new JArray(Mathf.Round(r.xMin * k), Mathf.Round((Screen.height - r.yMax) * k), Mathf.Round(r.width * k), Mathf.Round(r.height * k));
		}

		private static Vector2 ScreenPoint(float x, float y, int width)
		{
			float k = Screen.width / (float)width;
			return new Vector2(x * k, Screen.height - y * k);
		}

		private static int Width(Call c) => Mathf.Clamp((int?)c.Args["width"] ?? DefaultWidth, 160, 3840);

		private IEnumerator Screenshot(Call c)
		{
			int width = Width(c);
			byte[] jpg = null;
			int w = 0, h = 0;
			yield return SLRemoteInput.Capture(width, null, (data, pw, ph) =>
			{
				jpg = data;
				w = pw;
				h = ph;
			});
			if (jpg == null)
			{
				throw new InvalidOperationException("截图失败（窗口最小化或用户会话断开时画不出来）");
			}
			c.Image(jpg);
			var o = new JObject { ["width"] = w, ["height"] = h, ["screen"] = ScreenName(), ["dialogs"] = Dialogs() };
			if ((bool?)c.Args["ui"] ?? false)
			{
				o["ui"] = ScanJson(width, null);
			}
			c.Json(o);
		}

		private JArray ScanJson(int width, string filter)
		{
			lastScan.Clear();
			lastScan.AddRange(SLRemoteInput.Scan());
			var items = new JArray();
			for (int i = 0; i < lastScan.Count; i++)
			{
				SLRemoteInput.Item item = lastScan[i];
				string name = item.Target.gameObject.name;
				if (!string.IsNullOrEmpty(filter) && item.Text.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 && name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				items.Add(new JObject { ["id"] = i + 1, ["kind"] = item.Kind, ["text"] = item.Text, ["name"] = name, ["rect"] = PictureRect(item.ScreenRect, width) });
			}
			return items;
		}

		/// <summary>The point to touch: x/y, or the centre of <c>target</c> (an id from the last list, or text on screen).</summary>
		private Vector2 TouchPoint(Call c, int width)
		{
			JToken t = c.Args["target"];
			if (t != null && t.Type != JTokenType.Null)
			{
				Component target;
				if (t.Type == JTokenType.Integer)
				{
					int id = (int)t;
					if (id < 1 || id > lastScan.Count || lastScan[id - 1].Target == null || !lastScan[id - 1].Target.gameObject.activeInHierarchy)
					{
						throw new ArgumentException($"没有编号 {id} 的元素（编号来自最近一次 ui list，画面变了就重新 list）");
					}
					target = lastScan[id - 1].Target;
				}
				else
				{
					string text = t.ToString();
					List<SLRemoteInput.Item> found = SLRemoteInput.Scan();
					SLRemoteInput.Item hit = found.FirstOrDefault(i => i.Text == text)
						?? found.FirstOrDefault(i => i.Text.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
						?? found.FirstOrDefault(i => i.Target.gameObject.name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
					target = hit?.Target ?? throw new ArgumentException($"画面上没有能点的“{text}”（ui list 看现有元素）");
				}
				return SLRemoteInput.ScreenRectOf((RectTransform)target.transform).center;
			}
			if (c.Args["x"] == null || c.Args["y"] == null)
			{
				throw new ArgumentException("要给 target，或者 x 和 y（画面坐标）");
			}
			return ScreenPoint((float)c.Args["x"], (float)c.Args["y"], width);
		}

		private IEnumerator Ui(Call c)
		{
			string action = (string)c.Args["action"] ?? "list";
			int width = Width(c);
			if (action == "list")
			{
				c.Json(new JObject { ["width"] = width, ["height"] = PictureHeight(width), ["screen"] = ScreenName(), ["dialogs"] = Dialogs(), ["items"] = ScanJson(width, (string)c.Args["filter"]) });
				yield break;
			}
			SLRemoteInput input = SLRemoteInput.Instance ?? throw new InvalidOperationException("输入模块没有启动");
			if (Dashboard() != null)
			{
				throw new InvalidOperationException("列表页是程序自己的界面，不能点：用 play、settings");
			}
			Vector2 p;
			switch (action)
			{
			case "tap":
				p = TouchPoint(c, width);
				yield return input.Tap(p);
				break;
			case "long_press":
				p = TouchPoint(c, width);
				yield return input.Hold(p, Mathf.Clamp((float?)c.Args["duration"] ?? 1f, 0.1f, 10f));
				break;
			case "drag":
			{
				p = TouchPoint(c, width);
				if (!(c.Args["to"] is JArray end) || end.Count != 2) throw new ArgumentException("drag 要给 to:[x,y]");
				Vector2 to = ScreenPoint((float)end[0], (float)end[1], width);
				yield return input.Drag(p, to, Mathf.Clamp((float?)c.Args["duration"] ?? 0.3f, 0f, 10f), 0f);
				break;
			}
			case "back":
			{
				Component back = ScreenManager.ExistsInstance ? ScreenManager.Instance.BackKeyChecker?.BackButton : null;
				if (back == null || !((MonoBehaviour)back).isActiveAndEnabled)
				{
					back = SLRemoteInput.Scan().FirstOrDefault(i => i.Target.gameObject.name.IndexOf("back", StringComparison.OrdinalIgnoreCase) >= 0)?.Target;
				}
				if (back == null) throw new InvalidOperationException("这个画面没有返回按钮（对话框请点它自己的按钮）");
				yield return input.Tap(SLRemoteInput.ScreenRectOf((RectTransform)back.transform).center);
				break;
			}
			default:
				throw new ArgumentException("不认识的 action：" + action);
			}
			float until = Time.unscaledTime + Mathf.Clamp((float?)c.Args["wait"] ?? 0.5f, 0f, 10f);
			while (Time.unscaledTime < until)
			{
				yield return null;
			}
			var o = new JObject { ["done"] = action, ["screen"] = ScreenName(), ["dialogs"] = Dialogs() };
			if ((bool?)c.Args["shot"] ?? false)
			{
				byte[] jpg = null;
				yield return SLRemoteInput.Capture(width, null, (data, pw, ph) => jpg = data);
				if (jpg != null) c.Image(jpg);
			}
			c.Json(o);
		}
	}
}
