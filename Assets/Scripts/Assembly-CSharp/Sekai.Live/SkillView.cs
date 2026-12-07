using System.Collections.Generic;
using CP;
using Sekai.Core.Live;
using UnityEngine;

namespace Sekai.Live
{
	public class SkillView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer life;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer score;

		private global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> lifeSkills = new global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill>();

		private global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> scoreSkills = new global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill>();

		private global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> judgeSkills = new global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill>();

		private global::UnityEngine.ParticleSystem judgeEffect;

		public void Setup()
		{
			life.enabled = false;
			score.enabled = false;
		}

		public void Load()
		{
			judgeEffect = LoadSkillParticle("fx_skill_JudgeLine");
			judgeEffect.Stop();
		}

		public void Unload()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(LiveConfig.SkillBundleName);
		}

		private global::UnityEngine.ParticleSystem LoadSkillParticle(string name)
		{
			return global::CP.GameObjectUtility.Instantiate(global::Sekai.AssetBundleUtility.LoadGameObject(LiveConfig.SkillBundleName, name), transform).GetComponentInChildren<global::UnityEngine.ParticleSystem>();
		}

		public void Clear()
		{
			global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> list = lifeSkills;
			int count = list.Count;
			list.Clear();
			global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> list2 = scoreSkills;
			int count2 = list2.Count;
			list2.Clear();
			global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> list3 = judgeSkills;
			int count3 = list3.Count;
			list3.Clear();
		}

		public void UpdateSkill(global::Sekai.SkillData skillData, float time)
		{
			global::Sekai.Core.Live.BaseSkillEffect[] skillEffects = skillData.SkillEffects;
			for (long num = 0L; num < skillEffects.Length; num++)
			{
				global::Sekai.Core.Live.BaseSkillEffect skillEffect = skillEffects[(nint)num];
				global::Sekai.Core.Live.ActiveSkill activeSkill = default;
				AddSkill(new global::Sekai.Core.Live.ActiveSkill(skillEffect, time, 0));
				skillEffects = skillData.SkillEffects;
			}
		}

		private void AddSkill(global::Sekai.Core.Live.ActiveSkill activeSkill)
		{
			global::Sekai.Core.Live.SkillType type = activeSkill.skillEffect.Type;
			if ((uint)type <= 4u)
			{
				global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> list;
				switch (type)
				{
				case global::Sekai.Core.Live.SkillType.JudgmentEasy:
					list = judgeSkills;
					break;
				case global::Sekai.Core.Live.SkillType.ScoreUp:
				case global::Sekai.Core.Live.SkillType.ScoreUpConditionLife:
				case global::Sekai.Core.Live.SkillType.ScoreUpKeep:
					list = scoreSkills;
					break;
				default:
					list = lifeSkills;
					break;
				}
				list.Add(activeSkill);
			}
		}

		public void OnUpdate(float time)
		{
			global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> list = lifeSkills;
			for (int num = 0; num < list.Count; num++)
			{
				if (list[num].lifeTime <= time)
				{
					lifeSkills.RemoveAt(num);
					num += -1;
				}
				list = lifeSkills;
			}
			global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> list2 = scoreSkills;
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				if (list2[num2].lifeTime <= time)
				{
					scoreSkills.RemoveAt(num2);
					num2 += -1;
				}
				list2 = scoreSkills;
			}
			global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> list3 = judgeSkills;
			for (int num3 = 0; num3 < list3.Count; num3++)
			{
				if (list3[num3].lifeTime <= time)
				{
					judgeSkills.RemoveAt(num3);
					num3 += -1;
				}
				list3 = judgeSkills;
			}
			global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> list4 = lifeSkills;
			life.enabled = list4.Count > 0;
			global::System.Collections.Generic.List<global::Sekai.Core.Live.ActiveSkill> list5 = scoreSkills;
			score.enabled = list5.Count > 0;
			if (!judgeEffect.isPlaying && judgeSkills.Count >= 1)
			{
				judgeEffect.Play();
			}
			if (judgeEffect.isPlaying && judgeSkills.Count == 0)
			{
				judgeEffect.Stop();
			}
		}
	}
}
