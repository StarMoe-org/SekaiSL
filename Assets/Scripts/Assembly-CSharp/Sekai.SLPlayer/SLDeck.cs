using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The 卡组 settings: the deck's total power and its five skills with their levels, set directly instead of picking cards.
	/// The live still reads a real deck (LiveDeckData): SLMock puts in, for each skill, a card that has it (its skill, or its
	/// trained skill for cards that switch skills when trained) at that skill level, and the power replaces the deck's own
	/// (LiveDeckData.TotalPowerIncludeBuff, what ScoreLogic scores with). Skills whose effect depends on the members
	/// (characters, units) count the cards SLMock picked, as the game does.
	/// </summary>
	public static class SLDeck
	{
		public sealed class Settings
		{
			/// <summary>Total power; 0 = the deck's own (five fully grown cards).</summary>
			public int Power;

			/// <summary>Skill of each member, leader first; 0 = the default (<see cref="DefaultSkill"/>, a 分卡).</summary>
			public int[] Skills = new int[5];

			/// <summary>Skill level of each member; 0 = the highest.</summary>
			public int[] Levels = new int[5];
		}

		public const int Members = 5;

		public const int MinPower = 1000;

		public const int MaxPower = 2000000;

		private const string Pref = "SL_DECK";

		private static Settings current;

		private static List<MasterSkill> choices;

		/// <summary>Bumped whenever the settings change: SLMock builds the deck again before the next live.</summary>
		public static int Version { get; private set; }

		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		/// <summary>The deck a replay plays with (SLReplay.Begin), over the player's settings; null otherwise.</summary>
		private static Settings replayDeck;

		public static void SetOverride(Settings s)
		{
			replayDeck = s;
			Version++;
		}

		public static Settings Current
		{
			get
			{
				if (replayDeck != null) return replayDeck;
				if (current != null) return current;
				try
				{
					current = JsonConvert.DeserializeObject<Settings>(PlayerPrefs.GetString(Pref, string.Empty));
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
				}
				current = current ?? new Settings();
				if (current.Skills == null || current.Skills.Length != Members) current.Skills = new int[Members];
				if (current.Levels == null || current.Levels.Length != Members) current.Levels = new int[Members];
				return current;
			}
		}

		public static void Save()
		{
			if (replayDeck != null) return; // a replay's deck is never the player's
			Settings s = Current;
			s.Power = s.Power <= 0 ? 0 : Mathf.Clamp(s.Power, MinPower, MaxPower);
			PlayerPrefs.SetString(Pref, JsonConvert.SerializeObject(s));
			PlayerPrefs.Save();
			Version++;
		}

		/// <summary>Every skill a card has (its skill and its trained skill), by kind and then id.</summary>
		public static List<MasterSkill> Choices
		{
			get
			{
				if (choices != null) return choices;
				var ids = new HashSet<int>();
				foreach (MasterCard c in M.GetMasterCardMap().Values)
				{
					ids.Add(c.skillId);
					if (c.HasSpecialTrainingSkill) ids.Add(c.specialTrainingSkillId.Value);
				}
				choices = ids.Select(id => M.GetMasterSkill(id)).Where(s => s != null && s.skillEffects != null && s.skillEffects.Length > 0)
					.OrderBy(s => s.descriptionSpriteName).ThenBy(s => s.id).ToList();
				return choices;
			}
		}

		private static int defaultSkill = -1;

		/// <summary>
		/// The skill a member has when none is chosen: the strongest that only raises the score, at every judgment and with no
		/// condition (what the community calls a 分卡). The strongest cards' own skills are mostly 判卡 (judgments raised to
		/// PERFECT), which hide the player's own timing in a practice tool.
		/// </summary>
		public static int DefaultSkill
		{
			get
			{
				if (defaultSkill >= 0) return defaultSkill;
				MasterSkill best = Choices.Where(IsPlainScoreUp).OrderByDescending(TopValue).ThenBy(x => x.id).FirstOrDefault();
				defaultSkill = best?.id ?? 0;
				return defaultSkill;
			}
		}

		/// <summary>The skill member <paramref name="i"/> plays with.</summary>
		public static int SkillOf(int i)
		{
			int chosen = i < Members ? Current.Skills[i] : 0;
			return chosen != 0 ? chosen : DefaultSkill;
		}

		/// <summary>A score up that counts only PERFECT notes (P分卡).</summary>
		public static bool PerfectOnly(MasterSkill s) =>
			s?.skillEffects != null && s.skillEffects.Any(e => e.SkillEffectType == SkillEffectType.score_up && e.activateNotesJudgmentType == "perfect");

		/// <summary>A plain 分卡: only score up, on every judgment (not a P分卡).</summary>
		private static bool IsPlainScoreUp(MasterSkill s) =>
			s.descriptionSpriteName == "score_up" && s.skillEffects.All(e => e.SkillEffectType == SkillEffectType.score_up) && !PerfectOnly(s);

		private static int TopValue(MasterSkill s) => s.skillEffects.Max(e => e.skillEffectDetails?.Max(d => d.activateEffectValue) ?? 0);

		/// <summary>The forgotten choices after the master data changed.</summary>
		public static void Reset()
		{
			choices = null;
			defaultSkill = -1;
		}

		/// <summary>Levels the skill has (the effect with the most level rows).</summary>
		public static int MaxLevel(MasterSkill s)
		{
			int max = s?.skillEffects?.Max(e => e.skillEffectDetails?.Length ?? 0) ?? 0;
			return Mathf.Max(1, max);
		}

		/// <summary>A card that has the skill, preferring 4-star cards and cards not taken; null when there is none.</summary>
		public static MasterCard CardWith(int skillId, ICollection<int> takenCards, ICollection<int> takenCharacters)
		{
			IEnumerable<MasterCard> cards = M.GetMasterCardMap().Values.Where(c => c.skillId == skillId || c.specialTrainingSkillId == skillId);
			return cards.Where(c => !takenCards.Contains(c.id))
				.OrderBy(c => takenCharacters.Contains(c.characterId) ? 1 : 0)
				.ThenBy(c => c.RarityType == CardRarityType.rarity_4 ? 0 : c.RarityType == CardRarityType.rarity_birthday ? 1 : 2)
				.ThenByDescending(c => c.id)
				.FirstOrDefault();
		}

		/// <summary>The skill's description at a level, as the game's card screens write it.</summary>
		public static string Describe(MasterSkill s, int level)
		{
			if (s == null) return "未知技能";
			try
			{
				int character = M.GetMasterCardMap().Values.FirstOrDefault(c => c.skillId == s.id || c.specialTrainingSkillId == s.id)?.characterId ?? 0;
				return OneLine(CardUtility.GetDisplaySkillDescription(s, s.description, Mathf.Clamp(level, 1, MaxLevel(s)), character));
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return OneLine(string.IsNullOrEmpty(s.shortDescription) ? s.description : s.shortDescription);
			}
		}

		/// <summary>The game's descriptions break lines and pad with double spaces; one line for a row.</summary>
		private static string OneLine(string text) => System.Text.RegularExpressions.Regex.Replace(text ?? string.Empty, @"\s+", " ").Trim();
	}
}
