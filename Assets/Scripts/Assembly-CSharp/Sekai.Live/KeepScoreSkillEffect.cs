using System.Collections.Generic;
using CP;
using Sekai.Core.Live;

namespace Sekai.Live
{
	public class KeepScoreSkillEffect : global::Sekai.Core.Live.BaseSkillEffect
	{
		public class SkillCondition
		{
			public NoteResult TargetResult { get; private set; }

			public float Value { get; private set; }

			public global::Sekai.ActivateEffectValueType ValueType { get; private set; }

			public SkillCondition(global::Sekai.MasterSkillEffect skillEffect, int level)
			{
				global::Sekai.ActivateNotesJudgmentType activateNotesJudgmentType = skillEffect.ActivateNotesJudgmentType;
				if ((uint)activateNotesJudgmentType <= 4u)
				{
					TargetResult = activateNotesJudgmentType switch
					{
						global::Sekai.ActivateNotesJudgmentType.perfect => NoteResult.Perfect, 
						global::Sekai.ActivateNotesJudgmentType.great => NoteResult.Great, 
						global::Sekai.ActivateNotesJudgmentType.good => NoteResult.Good, 
						global::Sekai.ActivateNotesJudgmentType.bad => NoteResult.Bad, 
						_ => NoteResult.Miss, 
					};
				}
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

		private float factor;

		private NoteResult minResult;

		private global::System.Collections.Generic.List<global::Sekai.Live.KeepScoreSkillEffect.SkillCondition> skillConditions = new global::System.Collections.Generic.List<global::Sekai.Live.KeepScoreSkillEffect.SkillCondition>();

		private SkillCondition _mostEffectiveCondition;

		public override global::Sekai.Core.Live.SkillType Type => global::Sekai.Core.Live.SkillType.ScoreUpKeep;

		public KeepScoreSkillEffect(float factor = 1f)
		{
			ScoreFactorWeight = factor;
			this.factor = factor;
			minResult = NoteResult.JustPerfect;
		}

		public override void Activate()
		{
			minResult = NoteResult.JustPerfect;
		}

		public void AddCondition(global::Sekai.MasterSkillEffect skillEffect, int level)
		{
			int level2 = level;
			SkillCondition skillCondition = new SkillCondition(skillEffect, level);
			SkillCondition mostEffectiveCondition = _mostEffectiveCondition;
			_mostEffectiveCondition = (((mostEffectiveCondition?.TargetResult ?? NoteResult.None) <= skillCondition.TargetResult) ? skillCondition : mostEffectiveCondition);
			skillConditions.Add(skillCondition);
			LifeTime = skillEffect.skillEffectDetails.First((global::Sekai.MasterSkillEffectDetail x) => x.level == level2).activateEffectDuration;
		}

		public override float CalculateAdditiveScore(INote note, global::Sekai.Core.Live.LiveScore score)
		{
			global::System.Collections.Generic.List<global::Sekai.Live.KeepScoreSkillEffect.SkillCondition> list;
			int num;
			if (note.Result != NoteResult.Auto)
			{
				if (note.Result == NoteResult.Pass)
				{
					list = skillConditions;
					num = 0;
				}
				else if (note.Result == NoteResult.None)
				{
					list = skillConditions;
					num = 0;
				}
				else if (note.Result >= minResult)
				{
					list = skillConditions;
					num = 0;
				}
				else
				{
					NoteResult result = note.Result;
					NoteResult noteResult;
					KeepScoreSkillEffect keepScoreSkillEffect;
					if (result >= NoteResult.Great)
					{
						noteResult = note.Result;
						keepScoreSkillEffect = ((result <= NoteResult.Good) ? null : this);
					}
					else
					{
						keepScoreSkillEffect = this;
						noteResult = NoteResult.Good;
					}
					keepScoreSkillEffect.minResult = noteResult;
					list = skillConditions;
					num = 0;
				}
			}
			else
			{
				list = skillConditions;
				num = 0;
			}
			while (num < list.Count)
			{
				if (list[num].ValueType == global::Sekai.ActivateEffectValueType.@fixed && (skillConditions[num].TargetResult <= minResult || note.Result == NoteResult.Auto))
				{
					return skillConditions[num].Value * factor;
				}
				list = skillConditions;
				num++;
			}
			return 0f;
		}

		public override float CalculateScoreFactor(INote note, global::Sekai.Core.Live.LiveScore score)
		{
			return CalculateRawScoreFactor(note, score) * factor;
		}

		public override float CalculateRawScoreFactor(INote note, global::Sekai.Core.Live.LiveScore score)
		{
			global::System.Collections.Generic.List<global::Sekai.Live.KeepScoreSkillEffect.SkillCondition> list;
			int num;
			if (note.Result != NoteResult.Auto)
			{
				if (note.Result == NoteResult.Pass)
				{
					list = skillConditions;
					num = 0;
				}
				else if (note.Result == NoteResult.None)
				{
					list = skillConditions;
					num = 0;
				}
				else if (note.Result >= minResult)
				{
					list = skillConditions;
					num = 0;
				}
				else
				{
					NoteResult result = note.Result;
					NoteResult noteResult;
					KeepScoreSkillEffect keepScoreSkillEffect;
					if (result >= NoteResult.Great)
					{
						noteResult = note.Result;
						keepScoreSkillEffect = ((result <= NoteResult.Good) ? null : this);
					}
					else
					{
						keepScoreSkillEffect = this;
						noteResult = NoteResult.Good;
					}
					keepScoreSkillEffect.minResult = noteResult;
					list = skillConditions;
					num = 0;
				}
			}
			else
			{
				list = skillConditions;
				num = 0;
			}
			while (num < list.Count)
			{
				if (list[num].ValueType == global::Sekai.ActivateEffectValueType.rate)
				{
					if (skillConditions[num].TargetResult <= minResult)
					{
						return skillConditions[num].Value * 0.01f;
					}
					if (note.Result == NoteResult.Auto)
					{
						return skillConditions[num].Value * 0.01f;
					}
				}
				list = skillConditions;
				num++;
			}
			return 0f;
		}

		public override float GetScoreFactor(global::Sekai.Core.Live.LiveScore score)
		{
			return GetRawScoreFactor(score) * factor;
		}

		public override float GetRawScoreFactor(global::Sekai.Core.Live.LiveScore score)
		{
			return _mostEffectiveCondition.Value;
		}
	}
}
