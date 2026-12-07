using UnityEngine;

namespace Sekai.UI
{
	public class TotalPowerInfoView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private CustomTextMesh totalPowerText;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh maxPerformanceText;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh maxTechniqueText;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh maxStaminaText;

		public void Setup(global::Sekai.MasterCard masterCard, int cardLv)
		{
			totalPowerText.text = global::Sekai.CardUtility.GetTotalPowerWithoutCanvasBonus(masterCard, cardLv).ToString();
			if (maxPerformanceText != null)
			{
				int defaultParameterBy = global::Sekai.CardUtility.GetDefaultParameterBy(masterCard, cardLv, global::Sekai.CardParameterType.param1);
				int specialTrainingBonusBy = global::Sekai.CardUtility.GetSpecialTrainingBonusBy(masterCard, global::Sekai.CardParameterType.param1);
				CustomTextMesh customTextMesh = maxPerformanceText;
				string text = (specialTrainingBonusBy + defaultParameterBy).ToString();
				customTextMesh.text = ((text != null) ? text : "");
			}
			if (maxTechniqueText != null)
			{
				int defaultParameterBy2 = global::Sekai.CardUtility.GetDefaultParameterBy(masterCard, cardLv, global::Sekai.CardParameterType.param2);
				int specialTrainingBonusBy2 = global::Sekai.CardUtility.GetSpecialTrainingBonusBy(masterCard, global::Sekai.CardParameterType.param2);
				CustomTextMesh customTextMesh2 = maxTechniqueText;
				string text2 = (specialTrainingBonusBy2 + defaultParameterBy2).ToString();
				customTextMesh2.text = ((text2 != null) ? text2 : "");
			}
			if (maxStaminaText != null)
			{
				int defaultParameterBy3 = global::Sekai.CardUtility.GetDefaultParameterBy(masterCard, cardLv, global::Sekai.CardParameterType.param3);
				int specialTrainingBonusBy3 = global::Sekai.CardUtility.GetSpecialTrainingBonusBy(masterCard, global::Sekai.CardParameterType.param3);
				CustomTextMesh customTextMesh3 = maxStaminaText;
				string text3 = (specialTrainingBonusBy3 + defaultParameterBy3).ToString();
				customTextMesh3.text = ((text3 != null) ? text3 : "");
			}
		}
	}
}
