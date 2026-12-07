namespace Sekai.Core.Live
{
	public struct ActiveSkill
	{
		public float lifeTime;

		public BaseSkillEffect skillEffect;

		public int skillGroupId;

		public ActiveSkill(BaseSkillEffect skillEffect, float time, int skillGroupId)
		{
			this.skillEffect = skillEffect;
			float num = skillEffect.LifeTime;
			this.skillGroupId = skillGroupId;
			lifeTime = num + time;
		}
	}
}
