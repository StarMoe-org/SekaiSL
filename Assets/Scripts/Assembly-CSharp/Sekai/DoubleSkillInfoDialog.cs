using CP;
using CP.Extensions;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DoubleSkillInfoDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh skillNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh descriptionText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh doubleSkillNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh doubleDescriptionText;

		public void Setup(CardViewDataBase cardViewData)
		{
			SetupInternal(cardViewData.MasterCard, cardViewData.SkillLv);
		}

		public void Setup(MasterCard masterCard, bool isShowSkillMax = false)
		{
			SetupInternal(masterCard, (!isShowSkillMax) ? CardUtility.GetCurrentSkillLevel(masterCard) : CardUtility.GetSkillLvMax(masterCard), isShowSkillMax);
		}

		private void SetupInternal(MasterCard masterCard, int skillLevel, bool isShowSkillMax = false)
		{
			positiveButton.RemoveAllAndAddListener(Close);
			MasterSkill masterSkill = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSkill(masterCard.skillId);
			string cardSkillName = masterCard.cardSkillName;
			string displaySkillDescription = CardUtility.GetDisplaySkillDescription(masterSkill, masterSkill.description, skillLevel, masterCard.characterId, isShowSkillMax);
			MasterSkill masterSkill2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSkill(masterCard.specialTrainingSkillId.Value);
			UpdateView(cardSkillName, displaySkillDescription, masterCard.specialTrainingSkillName, CardUtility.GetDisplaySkillDescription(masterSkill2, masterSkill2.description, skillLevel, masterCard.characterId, isShowSkillMax));
		}

		private void UpdateView(string skillName, string description, string doubleSkillName, string doubleSkillDescription)
		{
			skillNameText.text = skillName;
			descriptionText.text = description.ChangeNonBreakingSpace();
			doubleSkillNameText.text = doubleSkillName;
			doubleDescriptionText.text = doubleSkillDescription.ChangeNonBreakingSpace();
		}
	}
}
