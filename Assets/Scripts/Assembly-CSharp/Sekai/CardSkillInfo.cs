using CP;
using CP.Extensions;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CardSkillInfo : global::UnityEngine.MonoBehaviour
	{
		private const int DEFAULT_SKILL_LEVEL = 1;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh skillNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh descriptionText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject doubleSkillRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject skillScoreUpLimitNoticeRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh skillScoreUpLimitNoticeText;

		public void Setup(CardViewDataBase cardViewData)
		{
			bool isIllustNormal = cardViewData.IsIllustNormal;
			SetupInternal(cardViewData.MasterCard, cardViewData.SkillLv, !isIllustNormal);
			SetSkillScoreUpLimitNotice(IsOverSkillScoreUpLimit(cardViewData.MasterCard, cardViewData.SkillLv, !isIllustNormal, out var scoreUpRateLimit), scoreUpRateLimit);
		}

		public void Setup(MasterCard masterCard, bool isShowSkillMax = false, bool isTrained = false)
		{
			SetupInternal(masterCard, (!isShowSkillMax) ? CardUtility.GetCurrentSkillLevel(masterCard) : CardUtility.GetSkillLvMax(masterCard), isTrained, isShowSkillMax);
			SetSkillScoreUpLimitNotice(isActive: false, 0);
		}

		private void SetupInternal(MasterCard masterCard, int skillLevel, bool isTrained, bool isShowSkillMax = false)
		{
			doubleSkillRoot.SetActive(masterCard.HasSpecialTrainingSkill);
			string skillName;
			int id;
			if (masterCard.HasSpecialTrainingSkill && isTrained)
			{
				skillName = masterCard.specialTrainingSkillName;
				id = masterCard.specialTrainingSkillId.Value;
			}
			else
			{
				skillName = masterCard.cardSkillName;
				id = masterCard.skillId;
			}
			MasterSkill masterSkill = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSkill(id);
			UpdateView(skillName, CardUtility.GetDisplaySkillDescription(masterSkill, masterSkill.description, skillLevel, masterCard.characterId, isShowSkillMax));
		}

		private void UpdateView(string skillName, string description)
		{
			skillNameText.text = skillName;
			descriptionText.text = description.ChangeNonBreakingSpace();
		}

		private void SetSkillScoreUpLimitNotice(bool isActive, int scoreUpRateLimit)
		{
			if (skillScoreUpLimitNoticeRoot != null)
			{
				skillScoreUpLimitNoticeRoot.SetActive(isActive);
			}
			if (isActive && skillScoreUpLimitNoticeText != null)
			{
				global::Sekai.UI.CustomTextMesh customTextMesh = skillScoreUpLimitNoticeText;
				object[] array = new object[1];
				object obj = scoreUpRateLimit;
				if (obj != null)
				{
					array[0] = obj;
					customTextMesh.SetWordingText("MSG_CARD_SKILL_SCORE_UP_LIMIT_NOTICE", array);
				}
				else
				{
					array[0] = obj;
					customTextMesh.SetWordingText("MSG_CARD_SKILL_SCORE_UP_LIMIT_NOTICE", array);
				}
			}
		}

		private bool IsOverSkillScoreUpLimit(MasterCard masterCard, int skillLv, bool isTrained, out int scoreUpRateLimit)
		{
			scoreUpRateLimit = 0;
			if (!EventUtility.IsSkillScoreUpLimitEventInSession())
			{
				return false;
			}
			MasterEvent masterEventInSession = EventUtility.GetMasterEventInSession();
			global::Sekai.ApiData.MasterEventSkillScoreUpLimit masterEventSkillScoreUpLimit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventSkillScoreUpLimit(masterEventInSession.id);
			if (masterEventSkillScoreUpLimit == null)
			{
				return false;
			}
			scoreUpRateLimit = masterEventSkillScoreUpLimit.scoreUpRateLimit;
			bool hasSpecialTrainingSkill = masterCard.HasSpecialTrainingSkill;
			int id = masterCard.skillId;
			if (hasSpecialTrainingSkill && isTrained && ((int?)masterCard.specialTrainingSkillId).HasValue)
			{
				id = masterCard.specialTrainingSkillId.Value;
			}
			return CardUtility.GetScoreUpEffectValue(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSkill(id), skillLv, masterCard.characterId) > masterEventSkillScoreUpLimit.scoreUpRateLimit;
		}
	}
}
