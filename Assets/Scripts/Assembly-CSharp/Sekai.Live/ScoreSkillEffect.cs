using System;
using Sekai.Core.Live;

namespace Sekai.Live
{
	public class ScoreSkillEffect : global::Sekai.Core.Live.BaseSkillEffect
	{
		private NoteResult targetResult;

		private float defaultFactor;

		public float addScore;

		public float scoreFactor;

		private float rawScoreFactor;

		public override global::Sekai.Core.Live.SkillType Type => global::Sekai.Core.Live.SkillType.ScoreUp;

		public ScoreSkillEffect(global::Sekai.MasterSkillEffect skillEffect, int level, global::Sekai.Core.Live.SkillEnhance enhance, float factor = 1f)
		{
			Level = level;
			defaultFactor = factor;
			global::Sekai.MasterSkillEffectDetail[] skillEffectDetails = skillEffect.skillEffectDetails;
			int num = 4;
			long num2 = 4L;
			while (true)
			{
				int num3 = skillEffectDetails.Length;
				if (num + -4 >= num3)
				{
					break;
				}
				if ((uint)(num + -4) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.MasterSkillEffectDetail masterSkillEffectDetail = skillEffectDetails[(nint)(num2 + -4L)];
				if (Level == masterSkillEffectDetail.level)
				{
					LifeTime = masterSkillEffectDetail.activateEffectDuration;
					switch (masterSkillEffectDetail.ActivateEffectValueType)
					{
					case global::Sekai.ActivateEffectValueType.@fixed:
					{
						float num5 = (scoreFactor = enhance.FactorValue);
						global::Sekai.MasterSkillEffectDetail[] skillEffectDetails3 = skillEffect.skillEffectDetails;
						if ((uint)(num + -4) >= (uint)skillEffectDetails3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int activateEffectValue2 = skillEffectDetails3[(nint)(num2 + -4L)].activateEffectValue;
						float fixedValue2 = enhance.FixedValue;
						float num6 = defaultFactor;
						rawScoreFactor = num5;
						addScore = (fixedValue2 + (float)activateEffectValue2) * num6;
						ScoreFactorWeight = 1f;
						break;
					}
					case global::Sekai.ActivateEffectValueType.rate:
					{
						global::Sekai.MasterSkillEffectDetail[] skillEffectDetails2 = skillEffect.skillEffectDetails;
						if ((uint)(num + -4) >= (uint)skillEffectDetails2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int activateEffectValue = skillEffectDetails2[(nint)(num2 + -4L)].activateEffectValue;
						float factorValue = enhance.FactorValue;
						float num4 = defaultFactor;
						scoreFactor = (factorValue + (float)activateEffectValue * 0.01f) * num4;
						rawScoreFactor = factorValue + (float)activateEffectValue * 0.01f;
						float fixedValue = enhance.FixedValue;
						ScoreFactorWeight = num4;
						addScore = fixedValue;
						break;
					}
					}
				}
				skillEffectDetails = skillEffect.skillEffectDetails;
				num++;
				num2++;
			}
			global::Sekai.ActivateNotesJudgmentType activateNotesJudgmentType = skillEffect.ActivateNotesJudgmentType;
			if ((uint)activateNotesJudgmentType <= 4u)
			{
				targetResult = activateNotesJudgmentType switch
				{
					global::Sekai.ActivateNotesJudgmentType.perfect => NoteResult.Perfect, 
					global::Sekai.ActivateNotesJudgmentType.great => NoteResult.Great, 
					global::Sekai.ActivateNotesJudgmentType.good => NoteResult.Good, 
					global::Sekai.ActivateNotesJudgmentType.bad => NoteResult.Bad, 
					_ => NoteResult.Miss, 
				};
			}
		}

		public override float CalculateAdditiveScore(INote note, global::Sekai.Core.Live.LiveScore score)
		{
			if (targetResult > note.Result)
			{
				if (note.Result != NoteResult.Auto)
				{
					return 0f;
				}
				return addScore;
			}
			return addScore;
		}

		public override float CalculateScoreFactor(INote note, global::Sekai.Core.Live.LiveScore score)
		{
			if (targetResult > note.Result)
			{
				if (note.Result != NoteResult.Auto)
				{
					return 0f;
				}
				return scoreFactor;
			}
			return scoreFactor;
		}

		public override float GetScoreFactor(global::Sekai.Core.Live.LiveScore score)
		{
			return scoreFactor * 100f;
		}

		public override float CalculateRawScoreFactor(INote note, global::Sekai.Core.Live.LiveScore score)
		{
			if (targetResult > note.Result)
			{
				if (note.Result != NoteResult.Auto)
				{
					return 0f;
				}
				return rawScoreFactor;
			}
			return rawScoreFactor;
		}

		public override float GetRawScoreFactor(global::Sekai.Core.Live.LiveScore score)
		{
			return rawScoreFactor * 100f;
		}
	}
}
