using Sekai.Core.Live;

namespace Sekai.Live
{
	public class JudgmentSkillEffect : global::Sekai.Core.Live.BaseSkillEffect
	{
		public NoteResult BeforeResult { get; private set; }

		public NoteResult AfterResult { get; private set; }

		public override global::Sekai.Core.Live.SkillType Type => global::Sekai.Core.Live.SkillType.JudgmentEasy;

		public JudgmentSkillEffect(global::Sekai.MasterSkillEffect skillEffect, int level)
		{
			Level = level;
			AfterResult = NoteResult.JustPerfect;
			global::Sekai.MasterSkillEffectDetail[] skillEffectDetails = skillEffect.skillEffectDetails;
			int num = 0;
			long num2 = 0L;
			while (num < skillEffectDetails.Length)
			{
				global::Sekai.MasterSkillEffectDetail masterSkillEffectDetail = skillEffectDetails[(nint)num2];
				if (masterSkillEffectDetail.level == level)
				{
					LifeTime = masterSkillEffectDetail.activateEffectDuration;
					global::Sekai.ActivateNotesJudgmentType activateNotesJudgmentType = skillEffect.ActivateNotesJudgmentType;
					if ((uint)activateNotesJudgmentType <= 4u)
					{
						switch (activateNotesJudgmentType)
						{
						case global::Sekai.ActivateNotesJudgmentType.miss:
							BeforeResult = NoteResult.Miss;
							break;
						case global::Sekai.ActivateNotesJudgmentType.bad:
							BeforeResult = NoteResult.Bad;
							break;
						case global::Sekai.ActivateNotesJudgmentType.good:
							BeforeResult = NoteResult.Good;
							break;
						case global::Sekai.ActivateNotesJudgmentType.great:
							BeforeResult = NoteResult.Great;
							break;
						default:
							BeforeResult = NoteResult.Perfect;
							break;
						}
					}
				}
				skillEffectDetails = skillEffect.skillEffectDetails;
				num2 = (uint)(num + 1);
				num++;
			}
		}

		public override (NoteResult result, NoteResultDescription description) CalculateJudgementResult((NoteResult result, NoteResultDescription description) result)
		{
			(NoteResult, NoteResultDescription) result2;
			if (BeforeResult <= result.result)
			{
				NoteResult noteResult = AfterResult;
				if (noteResult <= result.result)
				{
					result2 = result;
				}
				else
				{
					result2 = default;
					result2 = (noteResult, NoteResultDescription.Just);
				}
			}
			else
			{
				result2 = result;
			}
			return result2;
		}
	}
}
