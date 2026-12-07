using JetBrains.Annotations;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class TotalPowerDetailDialog : Common1ButtonDialog
	{
		public class ViewData
		{
			public int BasicCardTotalPower { get; }

			public int AreaItemBonus { get; }

			public int DivaRankBonus { get; }

			public int AwardBonus { get; }

			public int GateBonus { get; }

			public int FixtureBonus { get; }

			public TotalPowerDataModel TotalPowerData { get; private set; }

			public ViewData(int basicCardTotalPower, int areItemBonus, int divaRankBonus, int awardBonus, int gateBonus, int fixtureBonus, [global::JetBrains.Annotations.NotNullAttribute] TotalPowerDataModel totalPowerData)
			{
				TotalPowerData = totalPowerData;
				BasicCardTotalPower = basicCardTotalPower;
				AreaItemBonus = areItemBonus;
				DivaRankBonus = divaRankBonus;
				AwardBonus = awardBonus;
				GateBonus = gateBonus;
				FixtureBonus = fixtureBonus;
			}

			public void UpdateTotalPowerData([global::JetBrains.Annotations.NotNullAttribute] TotalPowerDataModel totalPowerData)
			{
				TotalPowerData = totalPowerData;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _noLimitTotalPowerRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh finalTotalPowerText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _limitedTotalPowerRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _limitedTotalPowerText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _baseTotalPowerText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh cardBaseTotalPowerText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh areaItemBonusText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh divaRankBonusText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh awardBonusText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh gateBonusText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh fixutreBonusText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _totalPowerLimitCautionText;

		public void Initialize(ViewData data)
		{
			TotalPowerDataModel totalPowerData = data.TotalPowerData;
			global::UnityEngine.RectTransform noLimitTotalPowerRoot = _noLimitTotalPowerRoot;
			bool isTotalPowerLimited = totalPowerData.IsTotalPowerLimited;
			noLimitTotalPowerRoot.gameObject.SetActive(!isTotalPowerLimited);
			_limitedTotalPowerRoot.gameObject.SetActive(isTotalPowerLimited);
			TotalPowerDataModel totalPowerData2;
			if (isTotalPowerLimited)
			{
				_limitedTotalPowerText.text = totalPowerData.TotalPower.ToString();
				int totalPowerWithoutLimit = totalPowerData.TotalPowerWithoutLimit;
				_baseTotalPowerText.text = totalPowerWithoutLimit.ToString();
				finalTotalPowerText.text = string.Empty;
				totalPowerData2 = data.TotalPowerData;
			}
			else
			{
				finalTotalPowerText.text = totalPowerData.TotalPower.ToString();
				_limitedTotalPowerText.text = string.Empty;
				_baseTotalPowerText.text = string.Empty;
				totalPowerData2 = data.TotalPowerData;
			}
			global::Sekai.UI.CustomTextMesh totalPowerLimitCautionText2;
			bool active;
			if (totalPowerData2.IsExistsLimitMaster)
			{
				string totalPowerLimitCautionText = EventUtility.GetTotalPowerLimitCautionText(data.TotalPowerData.UpperTotalPowerLimit);
				_totalPowerLimitCautionText.SetText(totalPowerLimitCautionText);
				totalPowerLimitCautionText2 = _totalPowerLimitCautionText;
				active = true;
			}
			else
			{
				totalPowerLimitCautionText2 = _totalPowerLimitCautionText;
				active = false;
			}
			totalPowerLimitCautionText2.SetActive(active);
			int basicCardTotalPower = data.BasicCardTotalPower;
			cardBaseTotalPowerText.text = basicCardTotalPower.ToString();
			int areaItemBonus = data.AreaItemBonus;
			areaItemBonusText.text = areaItemBonus.ToString();
			int divaRankBonus = data.DivaRankBonus;
			divaRankBonusText.text = divaRankBonus.ToString();
			int awardBonus = data.AwardBonus;
			awardBonusText.text = awardBonus.ToString();
			int gateBonus = data.GateBonus;
			gateBonusText.text = gateBonus.ToString();
			int fixtureBonus = data.FixtureBonus;
			fixutreBonusText.text = fixtureBonus.ToString();
		}
	}
}
