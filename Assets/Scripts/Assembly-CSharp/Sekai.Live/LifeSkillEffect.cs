using Sekai.Core.Live;

namespace Sekai.Live
{
	public class LifeSkillEffect : global::Sekai.Core.Live.BaseSkillEffect
	{
		public int LifeRecovery { get; private set; }

		public override global::Sekai.Core.Live.SkillType Type => global::Sekai.Core.Live.SkillType.LifeRecovery;

		public override bool IsInstant => true;

		public LifeSkillEffect(global::Sekai.MasterSkillEffect skillEffect, int level)
		{
			Level = level;
			global::Sekai.MasterSkillEffectDetail[] skillEffectDetails = skillEffect.skillEffectDetails;
			int num = skillEffectDetails.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			global::Sekai.MasterSkillEffectDetail masterSkillEffectDetail;
			while (true)
			{
				masterSkillEffectDetail = skillEffectDetails[(nint)num2];
				if (masterSkillEffectDetail.level == level)
				{
					break;
				}
				if (num3 + 1 >= num)
				{
					return;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
			LifeRecovery = masterSkillEffectDetail.activateEffectValue;
		}
	}
}
