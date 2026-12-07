using System.Collections.Generic;
using CP;
using Sekai.Core.Live;

namespace Sekai.Live
{
	public class CharacterRankScoreUpSkillEffect : global::Sekai.Core.Live.BaseSkillEffect
	{
		private class SkillCondition
		{
			public global::Sekai.ConditionType Type { get; }

			public int RequiredCharacterRank { get; }

			public float Value { get; }

			public global::Sekai.ActivateEffectValueType ValueType { get; }

			public SkillCondition(global::Sekai.MasterSkillEffect skillEffect, int level)
			{
				RequiredCharacterRank = skillEffect.activateCharacterRank;
				Type = skillEffect.ConditionType;
				global::Sekai.MasterSkillEffectDetail masterSkillEffectDetail = skillEffect.skillEffectDetails.FirstOrDefault((global::Sekai.MasterSkillEffectDetail x) => x.level == level);
				if (masterSkillEffectDetail != null)
				{
					Value = masterSkillEffectDetail.activateEffectValue;
					ValueType = masterSkillEffectDetail.ActivateEffectValueType;
				}
				else
				{
					global::CP.LogUtility.LogError($"レベルに対応したSkillEffectDetailが設定されていません. level:{level}");
				}
			}
		}

		private readonly float factor;

		private global::System.Collections.Generic.Dictionary<global::Sekai.ActivateEffectValueType, global::Sekai.Live.CharacterRankScoreUpSkillEffect.SkillCondition> skillConditions = new global::System.Collections.Generic.Dictionary<global::Sekai.ActivateEffectValueType, global::Sekai.Live.CharacterRankScoreUpSkillEffect.SkillCondition>();

		private int charaRank;

		public override global::Sekai.Core.Live.SkillType Type => global::Sekai.Core.Live.SkillType.ScoreUpCharacterRank;

		public CharacterRankScoreUpSkillEffect(int charaRank, float factor = 1f)
		{
			ScoreFactorWeight = factor;
			this.factor = factor;
			this.charaRank = charaRank;
		}

		public void AddCondition(global::Sekai.MasterSkillEffect skillEffect, int level)
		{
			int level2 = level;
			SkillCondition skillCondition = new SkillCondition(skillEffect, level);
			LifeTime = skillEffect.skillEffectDetails.First((global::Sekai.MasterSkillEffectDetail x) => x.level == level2).activateEffectDuration;
			global::Sekai.ConditionType type = skillCondition.Type;
			if ((uint)type > 4u)
			{
				return;
			}
			switch (type)
			{
			case global::Sekai.ConditionType.equals:
				if (charaRank != skillCondition.RequiredCharacterRank)
				{
					return;
				}
				break;
			case global::Sekai.ConditionType.under:
				if (charaRank >= skillCondition.RequiredCharacterRank)
				{
					return;
				}
				break;
			case global::Sekai.ConditionType.equals_or_under:
				if (charaRank > skillCondition.RequiredCharacterRank)
				{
					return;
				}
				break;
			case global::Sekai.ConditionType.over:
				if (charaRank <= skillCondition.RequiredCharacterRank)
				{
					return;
				}
				break;
			default:
				if (charaRank >= skillCondition.RequiredCharacterRank)
				{
					break;
				}
				return;
			}
			UpdateSkillConditions(skillCondition);
		}

		public override float CalculateAdditiveScore(INote note, global::Sekai.Core.Live.LiveScore score)
		{
			if (note.Result < NoteResult.Auto)
			{
				return 0f;
			}
			SkillCondition value;
			return (skillConditions.TryGetValue(global::Sekai.ActivateEffectValueType.@fixed, out value) ? value.Value : 0f) * factor;
		}

		public override float CalculateScoreFactor(INote note, global::Sekai.Core.Live.LiveScore score)
		{
			return CalculateRawScoreFactor(note, score) * factor;
		}

		public override float CalculateRawScoreFactor(INote note, global::Sekai.Core.Live.LiveScore score)
		{
			if (note.Result < NoteResult.Auto)
			{
				return 0f;
			}
			if (!skillConditions.TryGetValue(global::Sekai.ActivateEffectValueType.rate, out var value))
			{
				return 0f;
			}
			return value.Value * 0.01f;
		}

		private void UpdateSkillConditions(SkillCondition skillCondition)
		{
			if ((skillConditions.TryGetValue(skillCondition.ValueType, out var value) ? value.Value : 0f) < skillCondition.Value)
			{
				skillConditions[skillCondition.ValueType] = skillCondition;
			}
		}

		public override float GetScoreFactor(global::Sekai.Core.Live.LiveScore score)
		{
			return GetRawScoreFactor(score) * factor;
		}

		public override float GetRawScoreFactor(global::Sekai.Core.Live.LiveScore score)
		{
			if (!skillConditions.TryGetValue(global::Sekai.ActivateEffectValueType.rate, out var value))
			{
				return 0f;
			}
			return value.Value;
		}
	}
}
