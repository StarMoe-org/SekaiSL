using System.Collections.Generic;
using CP;
using Sekai.Core.Live;

namespace Sekai.Live
{
	public class LifeConditionScoreSkillEffect : global::Sekai.Core.Live.BaseSkillEffect
	{
		public class SkillCondition
		{
			public global::Sekai.ConditionType Type { get; private set; }

			public int Life { get; private set; }

			public float Value { get; private set; }

			public global::Sekai.ActivateEffectValueType ValueType { get; private set; }

			public SkillCondition(global::Sekai.MasterSkillEffect skillEffect, int level)
			{
				Life = skillEffect.activateLife;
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

		private float factor;

		private global::System.Collections.Generic.List<global::Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition> skillConditions = new global::System.Collections.Generic.List<global::Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition>();

		private int startlife;

		public override global::Sekai.Core.Live.SkillType Type => global::Sekai.Core.Live.SkillType.ScoreUpConditionLife;

		public LifeConditionScoreSkillEffect(float factor = 1f)
		{
			ScoreFactorWeight = factor;
			this.factor = factor;
			startlife = -1;
		}

		public override void Activate()
		{
			startlife = -1;
		}

		public void AddCondition(global::Sekai.MasterSkillEffect skillEffect, int level)
		{
			int level2 = level;
			skillConditions.Add(new SkillCondition(skillEffect, level));
			LifeTime = skillEffect.skillEffectDetails.First((global::Sekai.MasterSkillEffectDetail x) => x.level == level2).activateEffectDuration;
		}

		public override float CalculateAdditiveScore(INote note, global::Sekai.Core.Live.LiveScore score)
		{
			startlife = ((startlife != -1) ? startlife : score.life);
			if (note.Result < NoteResult.Auto)
			{
				return 0f;
			}
			global::System.Collections.Generic.List<global::Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition> list = skillConditions;
			int num = 0;
			while (true)
			{
				if (num >= list.Count)
				{
					return 0f;
				}
				if (list[num].ValueType == global::Sekai.ActivateEffectValueType.@fixed)
				{
					global::Sekai.ConditionType type = skillConditions[num].Type;
					if ((uint)type <= 4u)
					{
						switch (type)
						{
						case global::Sekai.ConditionType.equals:
						{
							global::System.Collections.Generic.List<global::Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition> list6 = skillConditions;
							if (startlife == list6[num].Life)
							{
								break;
							}
							goto IL_036c;
						}
						case global::Sekai.ConditionType.under:
						{
							global::System.Collections.Generic.List<global::Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition> list5 = skillConditions;
							if (startlife < list5[num].Life)
							{
								break;
							}
							goto IL_036c;
						}
						case global::Sekai.ConditionType.equals_or_under:
						{
							global::System.Collections.Generic.List<global::Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition> list4 = skillConditions;
							if (startlife <= list4[num].Life)
							{
								break;
							}
							goto IL_036c;
						}
						case global::Sekai.ConditionType.over:
						{
							global::System.Collections.Generic.List<global::Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition> list3 = skillConditions;
							if (startlife > list3[num].Life)
							{
								break;
							}
							goto IL_036c;
						}
						default:
						{
							global::System.Collections.Generic.List<global::Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition> list2 = skillConditions;
							if (startlife >= list2[num].Life)
							{
								break;
							}
							goto IL_036c;
						}
						}
						break;
					}
				}
				IL_036c:
				list = skillConditions;
				num++;
			}
			return skillConditions[num].Value * factor;
		}

		public override float CalculateScoreFactor(INote note, global::Sekai.Core.Live.LiveScore score)
		{
			return CalculateRawScoreFactor(note, score) * factor;
		}

		public override float CalculateRawScoreFactor(INote note, global::Sekai.Core.Live.LiveScore score)
		{
			startlife = ((startlife != -1) ? startlife : score.life);
			if (note.Result < NoteResult.Auto)
			{
				return 0f;
			}
			global::System.Collections.Generic.List<global::Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition> list = skillConditions;
			for (int num = 0; num < list.Count; num++)
			{
				if (list[num].ValueType == global::Sekai.ActivateEffectValueType.rate)
				{
					global::Sekai.ConditionType type = skillConditions[num].Type;
					if ((uint)type <= 4u)
					{
						switch (type)
						{
						case global::Sekai.ConditionType.equals:
						{
							global::System.Collections.Generic.List<global::Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition> list3 = skillConditions;
							if (startlife != list3[num].Life)
							{
								break;
							}
							return skillConditions[num].Value * 0.01f;
						}
						case global::Sekai.ConditionType.under:
						{
							global::System.Collections.Generic.List<global::Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition> list5 = skillConditions;
							if (startlife >= list5[num].Life)
							{
								break;
							}
							return skillConditions[num].Value * 0.01f;
						}
						case global::Sekai.ConditionType.equals_or_under:
						{
							global::System.Collections.Generic.List<global::Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition> list6 = skillConditions;
							if (startlife > list6[num].Life)
							{
								break;
							}
							return skillConditions[num].Value * 0.01f;
						}
						case global::Sekai.ConditionType.over:
						{
							global::System.Collections.Generic.List<global::Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition> list4 = skillConditions;
							if (startlife <= list4[num].Life)
							{
								break;
							}
							return skillConditions[num].Value * 0.01f;
						}
						default:
						{
							global::System.Collections.Generic.List<global::Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition> list2 = skillConditions;
							if (startlife < list2[num].Life)
							{
								break;
							}
							return skillConditions[num].Value * 0.01f;
						}
						}
					}
				}
				list = skillConditions;
			}
			return 0f;
		}

		public override float GetScoreFactor(global::Sekai.Core.Live.LiveScore score)
		{
			return GetRawScoreFactor(score) * factor;
		}

		public override float GetRawScoreFactor(global::Sekai.Core.Live.LiveScore score)
		{
			global::System.Collections.Generic.List<global::Sekai.Live.LifeConditionScoreSkillEffect.SkillCondition> list = skillConditions;
			for (int num = 0; num < list.Count; num++)
			{
				if (list[num].ValueType == global::Sekai.ActivateEffectValueType.rate)
				{
					global::Sekai.ConditionType type = skillConditions[num].Type;
					if ((uint)type <= 4u)
					{
						switch (type)
						{
						case global::Sekai.ConditionType.equals:
						{
							int life2 = skillConditions[num].Life;
							if (score.life != life2)
							{
								break;
							}
							return skillConditions[num].Value;
						}
						case global::Sekai.ConditionType.under:
						{
							int life4 = skillConditions[num].Life;
							if (score.life >= life4)
							{
								break;
							}
							return skillConditions[num].Value;
						}
						case global::Sekai.ConditionType.equals_or_under:
						{
							int life5 = skillConditions[num].Life;
							if (score.life > life5)
							{
								break;
							}
							return skillConditions[num].Value;
						}
						case global::Sekai.ConditionType.over:
						{
							int life3 = skillConditions[num].Life;
							if (score.life <= life3)
							{
								break;
							}
							return skillConditions[num].Value;
						}
						default:
						{
							int life = skillConditions[num].Life;
							if (score.life < life)
							{
								break;
							}
							return skillConditions[num].Value;
						}
						}
					}
				}
				list = skillConditions;
			}
			return 0f;
		}
	}
}
