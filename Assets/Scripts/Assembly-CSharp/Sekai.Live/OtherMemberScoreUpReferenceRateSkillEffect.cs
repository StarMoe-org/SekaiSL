using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.Core.Live;

namespace Sekai.Live
{
	public class OtherMemberScoreUpReferenceRateSkillEffect : global::Sekai.Core.Live.BaseSkillEffect
	{
		private readonly float factor;

		private float addScore;

		private float referenceRate;

		private float maxReferenceRate;

		private float effectValue;

		private float effectValueEncore;

		public override global::Sekai.Core.Live.SkillType Type => global::Sekai.Core.Live.SkillType.ScoreUpOtherMemberReferenceRate;

		public OtherMemberScoreUpReferenceRateSkillEffect(global::Sekai.MasterSkillEffect refelenceSkillEffect, global::Sekai.LiveDeckMember refelenceTargetSkill, global::Sekai.LiveDeckMember refelenceTargetSkillEncore, global::Sekai.LiveDeckData deck, int level, bool isAuto, float factor = 1f)
		{
			ScoreFactorWeight = factor;
			this.factor = factor;
			Level = level;
			global::Sekai.MasterSkillEffectDetail masterSkillEffectDetail = refelenceSkillEffect.skillEffectDetails.FirstOrDefault((global::Sekai.MasterSkillEffectDetail x) => x.level == level);
			LifeTime = masterSkillEffectDetail.activateEffectDuration;
			int activateEffectValue = masterSkillEffectDetail.activateEffectValue;
			int activateEffectValue2 = masterSkillEffectDetail.activateEffectValue2;
			referenceRate = activateEffectValue;
			maxReferenceRate = activateEffectValue2;
			float referenceTargetSkillEffect = this.GetReferenceTargetSkillEffect(refelenceTargetSkill.MasterSkill, refelenceTargetSkill.SkillLv, isAuto);
			float num = referenceRate;
			float num2 = maxReferenceRate;
			effectValue = ((referenceTargetSkillEffect * (num / 100f) < 0f) ? 0f : ((!(referenceTargetSkillEffect * (num / 100f) > num2)) ? (referenceTargetSkillEffect * (num / 100f)) : num2));
			float referenceTargetSkillEffect2 = GetReferenceTargetSkillEffect(refelenceTargetSkillEncore.MasterSkill, refelenceTargetSkillEncore.SkillLv, isAuto);
			float num3 = referenceRate;
			float num4 = maxReferenceRate;
			effectValueEncore = ((referenceTargetSkillEffect2 * (num3 / 100f) < 0f) ? 0f : ((!(referenceTargetSkillEffect2 * (num3 / 100f) > num4)) ? (referenceTargetSkillEffect2 * (num3 / 100f)) : num4));
		}

		private float CalcReferenceEffectValue(float rawValue)
		{
			float num = referenceRate;
			float num2 = maxReferenceRate;
			return (num / 100f * rawValue < 0f) ? 0f : ((!(num / 100f * rawValue > num2)) ? (num / 100f * rawValue) : num2);
		}

		private float GetReferenceTargetSkillEffect(global::Sekai.MasterSkill traceSkill, int level, bool isAuto)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterSkillEffect> list = new global::System.Collections.Generic.List<global::Sekai.MasterSkillEffect>();
			list.AddRange(traceSkill.skillEffects);
			global::System.Collections.Generic.List<global::Sekai.MasterSkillEffect> list2 = traceSkill.skillEffects.Where((global::Sekai.MasterSkillEffect x) => x.SkillEffectType == global::Sekai.SkillEffectType.score_up_condition_life).ToList();
			if (list2.Count >= 1)
			{
				bool flag = list2.Remove(list2.OrderByDescending((global::Sekai.MasterSkillEffect x) => x.activateCharacterRank).FirstOrDefault());
			}
			global::System.Collections.Generic.List<global::Sekai.MasterSkillEffect> list3 = traceSkill.skillEffects.Where((global::Sekai.MasterSkillEffect x) => x.SkillEffectType == global::Sekai.SkillEffectType.score_up_character_rank).ToList();
			if (list3.Count >= 1)
			{
				bool flag2 = list3.Remove(list3.OrderByDescending((global::Sekai.MasterSkillEffect x) => x.activateCharacterRank).FirstOrDefault());
			}
			global::System.Collections.Generic.List<global::Sekai.MasterSkillEffect> list4 = traceSkill.skillEffects.Where((global::Sekai.MasterSkillEffect x) => x.SkillEffectType == global::Sekai.SkillEffectType.score_up_unit_count).ToList();
			if (list4.Count >= 1)
			{
				bool flag3 = list4.Remove(list4.OrderByDescending((global::Sekai.MasterSkillEffect x) => x.activateUnitCount).FirstOrDefault());
			}
			global::System.Collections.Generic.List<global::Sekai.MasterSkillEffect> list5 = traceSkill.skillEffects.Where((global::Sekai.MasterSkillEffect x) => x.SkillEffectType == global::Sekai.SkillEffectType.score_up_keep).ToList();
			if (list5.Count >= 1)
			{
				bool flag4 = list5.Remove(list5.FirstOrDefault());
			}
			foreach (global::Sekai.MasterSkillEffect item in list2)
			{
				bool flag5 = list.Remove(item);
			}
			foreach (global::Sekai.MasterSkillEffect item2 in list3)
			{
				bool flag6 = list.Remove(item2);
			}
			foreach (global::Sekai.MasterSkillEffect item3 in list4)
			{
				bool flag7 = list.Remove(item3);
			}
			foreach (global::Sekai.MasterSkillEffect item4 in list5)
			{
				bool flag8 = list.Remove(item4);
			}
			global::System.Collections.Generic.List<global::Sekai.MasterSkillEffect>.Enumerator enumerator5 = list.GetEnumerator();
			float num = 0f;
			try
			{
				global::System.Func<global::Sekai.MasterSkillEffectDetail, bool> func8 = default;
				global::System.Func<global::Sekai.MasterSkillEffectDetail, bool> func4 = default;
				global::System.Func<global::Sekai.MasterSkillEffectDetail, bool> func6 = default;
				global::System.Func<global::Sekai.MasterSkillEffectDetail, bool> func2 = default;
				while (enumerator5.MoveNext())
				{
					global::Sekai.MasterSkillEffect current = enumerator5.Current;
					global::Sekai.SkillEffectType skillEffectType = current.SkillEffectType;
					if ((uint)skillEffectType > 9u)
					{
						continue;
					}
					int num3;
					float num2;
					switch (skillEffectType)
					{
					case global::Sekai.SkillEffectType.judgment_up:
					case global::Sekai.SkillEffectType.life_recovery:
					case global::Sekai.SkillEffectType.score_up_multi_live_others:
						continue;
					case global::Sekai.SkillEffectType.other_member_score_up_reference_rate:
					{
						global::System.Func<global::Sekai.MasterSkillEffectDetail, bool> func7 = func8;
						global::Sekai.MasterSkillEffectDetail[] skillEffectDetails4 = current.skillEffectDetails;
						if (func7 == null)
						{
							func7 = (func8 = (global::Sekai.MasterSkillEffectDetail x) => x.level == level);
						}
						num3 = skillEffectDetails4.FirstOrDefault(func7).activateEffectValue2;
						goto IL_09a2;
					}
					case global::Sekai.SkillEffectType.score_up_auto_play:
					{
						if (!isAuto)
						{
							continue;
						}
						global::System.Func<global::Sekai.MasterSkillEffectDetail, bool> func3 = func4;
						global::Sekai.MasterSkillEffectDetail[] skillEffectDetails2 = current.skillEffectDetails;
						if (func3 == null)
						{
							func3 = (func4 = (global::Sekai.MasterSkillEffectDetail x) => x.level == level);
						}
						num3 = skillEffectDetails2.FirstOrDefault(func3).activateEffectValue;
						goto IL_09a2;
					}
					case global::Sekai.SkillEffectType.score_up_keep:
					case global::Sekai.SkillEffectType.score_up_condition_life:
					case global::Sekai.SkillEffectType.score_up_character_rank:
					case global::Sekai.SkillEffectType.score_up_unit_count:
					{
						global::System.Func<global::Sekai.MasterSkillEffectDetail, bool> func5 = func6;
						global::Sekai.MasterSkillEffectDetail[] skillEffectDetails3 = current.skillEffectDetails;
						if (func5 == null)
						{
							func5 = (func6 = (global::Sekai.MasterSkillEffectDetail x) => x.level == level);
						}
						num3 = skillEffectDetails3.FirstOrDefault(func5).activateEffectValue;
						goto IL_09a2;
					}
					default:
						{
							global::System.Func<global::Sekai.MasterSkillEffectDetail, bool> func = func2;
							global::Sekai.MasterSkillEffectDetail[] skillEffectDetails = current.skillEffectDetails;
							if (func == null)
							{
								func = (func2 = (global::Sekai.MasterSkillEffectDetail x) => x.level == level);
							}
							int activateEffectValue = skillEffectDetails.FirstOrDefault(func).activateEffectValue;
							global::Sekai.MasterSkillEnhance skillEnhance = current.skillEnhance;
							if (skillEnhance == null)
							{
								num += (float)activateEffectValue;
								continue;
							}
							if (skillEnhance.SkillEnhanceType != global::Sekai.SkillEnhanceType.sub_unit_score_up)
							{
								num += (float)activateEffectValue;
								continue;
							}
							int activateEffectValue2 = skillEnhance.activateEffectValue;
							num += (float)activateEffectValue;
							num2 = activateEffectValue2 * 5;
							break;
						}
						IL_09a2:
						num2 = num3;
						break;
					}
					num += num2;
				}
				return num;
			}
			finally
			{
				enumerator5.Dispose();
			}
		}

		public override float CalculateAdditiveScore(INote note, global::Sekai.Core.Live.LiveScore score)
		{
			return 0f;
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
			bool isEncore = IsEncore;
			float num = effectValue;
			float num2 = effectValueEncore;
			return (isEncore ? num2 : num) * 0.01f;
		}

		public override float GetScoreFactor(global::Sekai.Core.Live.LiveScore score)
		{
			return GetRawScoreFactor(score) * factor;
		}

		public override float GetRawScoreFactor(global::Sekai.Core.Live.LiveScore score)
		{
			bool isEncore = IsEncore;
			float num = effectValue;
			float num2 = effectValueEncore;
			return isEncore ? num2 : num;
		}

		private float GetEffectValue()
		{
			bool isEncore = IsEncore;
			float num = effectValue;
			float num2 = effectValueEncore;
			return isEncore ? num2 : num;
		}
	}
}
