using System.Linq;
using ReSekai;
using UnityEngine;
using G = ReSekai.ReSekaiGui;

namespace Sekai.SLPlayer
{
	/// <summary>The 卡组 section of the settings column: total power and the five skills with their levels (SLDeck).</summary>
	public partial class SLBootDashboard
	{
		/// <summary>The member whose skill picker (a dialog over the page) is open, or −1.</summary>
		private int deckPick = -1;

		private Vector2 deckPickScroll;

		private string powerText;

		private static readonly string[] MemberNames = { "队长", "成员 2", "成员 3", "成员 4", "成员 5" };

		private void DrawDeck(ref G.Column col)
		{
			SLDeck.Settings set = SLDeck.Current;
			col.Take(10f, 0f);
			Heading(col.Take(24f, 8f), "卡组", "直接设定综合力和技能，无需选择角色");

			Rect r = col.Take(44f, 2f);
			float labelWidth = Mathf.Min(120f, r.width * 0.4f);
			FitLabel(new Rect(r.x, r.y, labelWidth - 6f, r.height), "综合力", 14, G.TextColor);
			if (powerText == null) powerText = set.Power > 0 ? set.Power.ToString() : string.Empty;
			string typed = G.TextField(new Rect(r.x + labelWidth, r.y + 2f, r.width - labelWidth, r.height - 4f), "sl-deck-power", powerText, 7,
				"自动 " + SLMock.DeckPower.ToString("N0"), ReSekaiIcon.None, ReSekaiFont.Mono);
			if (typed != powerText)
			{
				powerText = new string(typed.Where(char.IsDigit).ToArray());
				int.TryParse(powerText, out int power);
				set.Power = power;
				SLDeck.Save();
			}
			G.Line(col.Take(18f, 10f), set.Power > 0
				? $"分数按综合力 {Mathf.Clamp(set.Power, SLDeck.MinPower, SLDeck.MaxPower):N0} 计算（{SLDeck.MinPower:N0}–{SLDeck.MaxPower:N0}）"
				: "留空则使用卡组本身的综合力（5 张满养成的 4 星卡）", 12, G.TextFaint);

			for (int i = 0; i < SLDeck.Members; i++)
			{
				DrawDeckMember(ref col, set, i);
			}
			G.Line(col.Take(18f, 4f), "每个技能对应放入一张拥有该技能的卡牌；与成员相关的技能（同组合人数、角色等级等）按放入的卡牌计算", 12, G.TextFaint);
			if (set.Power > 0 || set.Skills.Any(s => s != 0) || set.Levels.Any(l => l != 0))
			{
				Rect reset = col.Take(G.ControlHeight, 6f);
				if (G.Button(new Rect(reset.x, reset.y, Mathf.Min(180f, reset.width), reset.height), "恢复默认卡组", ReSekaiIcon.None, G.Look.Outline))
				{
					set.Power = 0;
					set.Skills = new int[SLDeck.Members];
					set.Levels = new int[SLDeck.Members];
					powerText = string.Empty;
					deckPick = -1;
					SLDeck.Save();
				}
			}
		}

		private void DrawDeckMember(ref G.Column col, SLDeck.Settings set, int i)
		{
			int skillId = SLDeck.SkillOf(i);
			MasterSkill skill = Master.GetMasterSkill(skillId);
			int max = SLDeck.MaxLevel(skill);
			int level = set.Levels[i] > 0 ? Mathf.Min(set.Levels[i], max) : max;

			Rect r = col.Take(44f, 4f);
			float labelWidth = Mathf.Min(120f, r.width * 0.4f);
			FitLabel(new Rect(r.x, r.y, labelWidth - 6f, r.height), "技能 · " + MemberNames[i], 14, G.TextColor);
			string text = SkillKind(skill) + (set.Skills[i] == 0 ? "（默认）" : string.Empty) + " · " + SLDeck.Describe(skill, level);
			// The kit's button cuts the text to its room itself and then shows the whole of it as the tip.
			if (G.Button(new Rect(r.x + labelWidth, r.y + 2f, r.width - labelWidth, r.height - 4f), text,
				ReSekaiIcon.None, G.Look.Panel, false, null, null, 13, ReSekaiIcon.ChevronRight))
			{
				deckPick = i;
				deckPickScroll = Vector2.zero;
			}
			if (max > 1)
			{
				Rect lv = col.Take(36f, 6f);
				string[] labels = Enumerable.Range(1, max).Select(n => "Lv " + n).ToArray();
				int picked = G.Segmented(new Rect(lv.x + labelWidth, lv.y + 2f, lv.width - labelWidth, lv.height - 4f), labels, level - 1, 13);
				if (picked >= 0 && picked != level - 1)
				{
					set.Levels[i] = picked + 1;
					SLDeck.Save();
				}
			}
		}

		/// <summary>The community's names for the kinds of skill: 判卡 (judgments raised to PERFECT), 奶卡 (life), P分卡 (score only on PERFECT), 分卡.</summary>
		private static string SkillKind(MasterSkill s)
		{
			if (s == null) return "技能";
			if (s.SkillSpriteType == SkillSpriteType.judgment_up) return "判卡";
			if (s.SkillSpriteType == SkillSpriteType.life_recovery) return "奶卡";
			return SLDeck.PerfectOnly(s) ? "P分卡" : "分卡";
		}

		/// <summary>
		/// The skill picker of member <see cref="deckPick"/>, over the darkened page (the launcher's app dialog): picking a
		/// skill or tapping outside closes it.
		/// </summary>
		private void DrawSkillPicker()
		{
			SLDeck.Settings set = SLDeck.Current;
			int i = deckPick;
			// Rows of the kit's least list-row height, and the gap under each.
			const float row = G.ListRowMinHeight + 4f, head = 52f;
			var choices = SLDeck.Choices;
			Rect full = G.Area;
			float w = Mathf.Min(620f, full.width - 32f);
			float h = Mathf.Min(head + (choices.Count + 1) * row + 16f, full.height - 48f);
			Rect panel = new Rect(full.center.x - w / 2f, full.center.y - h / 2f, w, h);
			Event e = Event.current;
			if (e.type == EventType.MouseDown && !panel.Contains(e.mousePosition))
			{
				deckPick = -1;
				e.Use();
				return;
			}
			G.FloatingPanel(panel, 20f);
			G.Text(new Rect(panel.x + 20f, panel.y, panel.width - 80f, head), "选择技能 · " + MemberNames[i], 16, G.TextColor, true);
			if (G.Button(new Rect(panel.xMax - 48f, panel.y + 10f, 36f, 32f), null, ReSekaiIcon.Close, G.Look.Ghost, false, "关闭"))
			{
				deckPick = -1;
				return;
			}
			int level = set.Levels[i] > 0 ? set.Levels[i] : 99;
			Rect view = new Rect(panel.x + 10f, panel.y + head, panel.width - 20f, panel.height - head - 10f);
			float width = G.BeginScroll(31, view, ref deckPickScroll, (choices.Count + 1) * row);
			MasterSkill def = Master.GetMasterSkill(SLDeck.DefaultSkill);
			if (PickRow(new Rect(0f, 0f, width, row - 4f), "默认 · " + SkillKind(def) + " · " + SLDeck.Describe(def, Mathf.Min(level, SLDeck.MaxLevel(def))), set.Skills[i] == 0, 0x5D00 + i * 0x100))
			{
				set.Skills[i] = 0;
				deckPick = -1;
				SLDeck.Save();
			}
			for (int k = 0; k < choices.Count; k++)
			{
				MasterSkill c = choices[k];
				string text = SkillKind(c) + " · " + SLDeck.Describe(c, Mathf.Min(level, SLDeck.MaxLevel(c)));
				if (PickRow(new Rect(0f, (k + 1) * row, width, row - 4f), text, set.Skills[i] == c.id, 0x5D01 + i * 0x100 + k))
				{
					set.Skills[i] = c.id;
					deckPick = -1;
					SLDeck.Save();
				}
			}
			G.EndScroll();
		}

		private static bool PickRow(Rect r, string text, bool on, int hint)
		{
			bool hit = G.ListRow(r, on, hint);
			if (Event.current.type == EventType.Repaint) G.Line(new Rect(r.x + 12f, r.y, r.width - 24f, r.height), text, 13, on ? G.TextColor : G.TextDim, on);
			return hit;
		}
	}
}
