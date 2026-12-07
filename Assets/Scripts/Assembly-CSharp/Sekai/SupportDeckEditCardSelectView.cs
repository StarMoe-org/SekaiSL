using UnityEngine;

namespace Sekai
{
	public sealed class SupportDeckEditCardSelectView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private SupportDeckBonusView _currentDeckBonus;

		[global::UnityEngine.SerializeField]
		private SupportDeckBonusView _changedDeckBonus;

		public void Setup(MasterEvent masterEvent, SupportDeckData supportDeckData, CardDeckCutOutViewDataBase currentData, CardDeckCutOutViewDataBase changedData)
		{
			(decimal, decimal) supportDeckBonus = supportDeckData.GetSupportDeckBonus();
			int characterID = supportDeckData.CharacterID;
			(decimal, decimal)? tuple = null;
			tuple = supportDeckBonus;
			global::UnityEngine.Color fONT_COLOR_WHITE = ColorUtility.FONT_COLOR_WHITE;
			SupportDeckBonusView.ViewData viewData = new SupportDeckBonusView.ViewData(masterEvent, characterID, tuple, fONT_COLOR_WHITE, fONT_COLOR_WHITE);
			_currentDeckBonus.Setup(viewData);
			SupportDeckBonusView.ViewData viewData2;
			SupportDeckBonusView changedDeckBonus;
			if (changedData.ExistsCard())
			{
				SupportDeckData supportDeckData2 = new SupportDeckData(supportDeckData);
				supportDeckData2.SetMember(new CardDeckCutOutViewDataBase(changedData));
				(decimal, decimal) supportDeckBonus2 = supportDeckData2.GetSupportDeckBonus();
				int characterID2 = supportDeckData.CharacterID;
				(decimal, decimal)? tuple2 = null;
				viewData2 = new SupportDeckBonusView.ViewData(masterEvent, characterID2, supportDeckBonus2, ColorUtility.GetChangedValueTextColor((int)decimal.Truncate(supportDeckBonus.Item1), (int)decimal.Truncate(supportDeckBonus2.Item1)), ColorUtility.GetChangedValueTextColor((int)decimal.Truncate(supportDeckBonus.Item2), (int)decimal.Truncate(supportDeckBonus2.Item2)));
				changedDeckBonus = _changedDeckBonus;
			}
			else
			{
				int characterID3 = supportDeckData.CharacterID;
				global::UnityEngine.Color fONT_COLOR_WHITE2 = ColorUtility.FONT_COLOR_WHITE;
				viewData2 = new SupportDeckBonusView.ViewData(masterEvent, characterID3, null, fONT_COLOR_WHITE2, fONT_COLOR_WHITE2);
				changedDeckBonus = _changedDeckBonus;
			}
			changedDeckBonus.Setup(viewData2);
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
