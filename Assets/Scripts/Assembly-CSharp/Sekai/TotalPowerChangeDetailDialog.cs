using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class TotalPowerChangeDetailDialog : Common1ButtonDialog
	{
		public class ViewData
		{
			public TotalPowerData DataBefore { get; set; }

			public TotalPowerData DataAfter { get; set; }

			public ViewData(TotalPowerData dataBefore, TotalPowerData dataAfter)
			{
				DataBefore = dataBefore;
				DataAfter = dataAfter;
			}
		}

		public class TotalPowerData
		{
			public bool IsEmpty { get; }

			public int CardBaseTotalPower { get; }

			public int AreaItemBonus { get; }

			public int DivaRankBonus { get; }

			public int AwardBonus { get; }

			public int FixtureBonus { get; }

			public int GateBonus { get; }

			public TotalPowerDataModel TotalPowerDataModel { get; }

			public TotalPowerData(bool isEmpty, int cardBaseTotalPower, int areItemBonus, int divaRankBonus, int awardBonus, int fixtureBonus, int gateBonus, TotalPowerDataModel totalPowerDataModel)
			{
				TotalPowerDataModel = totalPowerDataModel;
				IsEmpty = isEmpty;
				CardBaseTotalPower = cardBaseTotalPower;
				AreaItemBonus = areItemBonus;
				DivaRankBonus = divaRankBonus;
				AwardBonus = awardBonus;
				FixtureBonus = fixtureBonus;
				GateBonus = gateBonus;
				TotalPowerDataModel.UpdateTotalPower(CardBaseTotalPower + AreaItemBonus + DivaRankBonus + AwardBonus + FixtureBonus + GateBonus);
			}

			private int GetFinalTotalPower()
			{
				return CardBaseTotalPower + AreaItemBonus + DivaRankBonus + AwardBonus + FixtureBonus + GateBonus;
			}
		}

		[global::UnityEngine.SerializeField]
		private UIPartsNumberChanger finalTotalPowerNumberChager;

		[global::UnityEngine.SerializeField]
		private UIPartsNumberChanger cardBaseTotalPowerNumberChager;

		[global::UnityEngine.SerializeField]
		private UIPartsNumberChanger areaItemBonusNumberChager;

		[global::UnityEngine.SerializeField]
		private UIPartsNumberChanger divaRankBonusNumberChager;

		[global::UnityEngine.SerializeField]
		private UIPartsNumberChanger awardBonusNumberChager;

		[global::UnityEngine.SerializeField]
		private DeckTotalPowerView _totalPowerViewBefore;

		[global::UnityEngine.SerializeField]
		private DeckTotalPowerView _totalPowerViewAfter;

		[global::UnityEngine.SerializeField]
		private UIPartsNumberChanger fixtureBonusBonusNumberChager;

		[global::UnityEngine.SerializeField]
		private UIPartsNumberChanger gateBonusNumberChager;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _totalPowerLimitCautionText;

		public void Initialize(ViewData data)
		{
			DeckTotalPowerView.ViewData viewData = CreateDeckTotalPowerViewData(data.DataBefore);
			_totalPowerViewBefore.Setup(viewData);
			DeckTotalPowerView.ViewData viewData2 = CreateDeckTotalPowerViewData(data.DataAfter);
			_totalPowerViewAfter.Setup(viewData2);
			TotalPowerData dataBefore = data.DataBefore;
			TotalPowerDataModel totalPowerDataModel = dataBefore.TotalPowerDataModel;
			TotalPowerData dataAfter = data.DataAfter;
			TotalPowerDataModel totalPowerDataModel2 = dataAfter.TotalPowerDataModel;
			finalTotalPowerNumberChager.SetUpChangeAfterColorFormat(totalPowerDataModel.TotalPowerWithoutLimit, isEmptyAfter: dataAfter.IsEmpty, isEmptyBefore: dataBefore.IsEmpty, numAfter: totalPowerDataModel2.TotalPowerWithoutLimit, activeEmptyFormat: true);
			TotalPowerData dataBefore2 = data.DataBefore;
			TotalPowerData dataAfter2 = data.DataAfter;
			cardBaseTotalPowerNumberChager.SetUpChangeAfterColorFormat(dataBefore2.CardBaseTotalPower, isEmptyAfter: dataAfter2.IsEmpty, isEmptyBefore: dataBefore2.IsEmpty, numAfter: dataAfter2.CardBaseTotalPower, activeEmptyFormat: true);
			TotalPowerData dataBefore3 = data.DataBefore;
			TotalPowerData dataAfter3 = data.DataAfter;
			areaItemBonusNumberChager.SetUpChangeAfterColorFormat(dataBefore3.AreaItemBonus, isEmptyAfter: dataAfter3.IsEmpty, isEmptyBefore: dataBefore3.IsEmpty, numAfter: dataAfter3.AreaItemBonus, activeEmptyFormat: true);
			TotalPowerData dataBefore4 = data.DataBefore;
			TotalPowerData dataAfter4 = data.DataAfter;
			divaRankBonusNumberChager.SetUpChangeAfterColorFormat(dataBefore4.DivaRankBonus, isEmptyAfter: dataAfter4.IsEmpty, isEmptyBefore: dataBefore4.IsEmpty, numAfter: dataAfter4.DivaRankBonus, activeEmptyFormat: true);
			TotalPowerData dataBefore5 = data.DataBefore;
			TotalPowerData dataAfter5 = data.DataAfter;
			awardBonusNumberChager.SetUpChangeAfterColorFormat(dataBefore5.AwardBonus, isEmptyAfter: dataAfter5.IsEmpty, isEmptyBefore: dataBefore5.IsEmpty, numAfter: dataAfter5.AwardBonus, activeEmptyFormat: true);
			TotalPowerData dataBefore6 = data.DataBefore;
			TotalPowerData dataAfter6 = data.DataAfter;
			fixtureBonusBonusNumberChager.SetUpChangeAfterColorFormat(dataBefore6.FixtureBonus, isEmptyAfter: dataAfter6.IsEmpty, isEmptyBefore: dataBefore6.IsEmpty, numAfter: dataAfter6.FixtureBonus, activeEmptyFormat: true);
			TotalPowerData dataBefore7 = data.DataBefore;
			TotalPowerData dataAfter7 = data.DataAfter;
			gateBonusNumberChager.SetUpChangeAfterColorFormat(dataBefore7.GateBonus, isEmptyAfter: dataAfter7.IsEmpty, isEmptyBefore: dataBefore7.IsEmpty, numAfter: dataAfter7.GateBonus, activeEmptyFormat: true);
			global::Sekai.UI.CustomTextMesh totalPowerLimitCautionText2;
			bool active;
			if (data.DataBefore.TotalPowerDataModel.IsExistsLimitMaster)
			{
				string totalPowerLimitCautionText = EventUtility.GetTotalPowerLimitCautionText(data.DataBefore.TotalPowerDataModel.UpperTotalPowerLimit);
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
		}

		private DeckTotalPowerView.ViewData CreateDeckTotalPowerViewData(TotalPowerData data)
		{
			if (data.IsEmpty)
			{
				return new DeckTotalPowerView.ViewData(isTotalPowerLimited: false, WordingManager.Get("WORD_CARD_SELECT_DIALOG_CARD_EMPTY"));
			}
			return data.TotalPowerDataModel.CreateTotalPowerViewData();
		}
	}
}
