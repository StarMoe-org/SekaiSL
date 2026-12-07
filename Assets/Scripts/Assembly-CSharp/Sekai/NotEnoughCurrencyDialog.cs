using CP;
using Sekai.Constants;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class NotEnoughCurrencyDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private UIPartsNumberChanger currencyChanger;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage resourceIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText haveText;

		private MenuScreenType transitionScreenType;

		[global::UnityEngine.SerializeField]
		private UIPartsUseResourceAmount uiPartsUseResourceAmount;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText warningText;

		public void SetUp(int useCurrency, int nowCurrency, MenuScreenType type, global::Sekai.Constants.ResourceType costResourceType, int costResourceId, string resourceName)
		{
			UIPartsNumberChanger uIPartsNumberChanger = currencyChanger;
			transitionScreenType = type;
			uIPartsNumberChanger.SetUpChangeAfterColorFormat(nowCurrency, nowCurrency - useCurrency);
			
			global::Sekai.UI.CustomText customText = haveText;
			customText.UseWordingKey = false;
			
			UIPartsUseResourceAmount uIPartsUseResourceAmount = uiPartsUseResourceAmount;
			int paid = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.paid;
			int? num = null;
			uIPartsUseResourceAmount.Setup(useCurrency, nowCurrency, costResourceType, costResourceId, paid);
			warningText.SetWordingText("MSG_GACHA_SHORT_RESOURCE", resourceName);
			warningText.color = ColorUtility.FONT_COLOR_PINK2;
			if (transitionScreenType == MenuScreenType.None)
			{
				positiveButton.gameObject.SetActive(value: false);
				global::UnityEngine.Vector3 localPosition = negativeButton.transform.localPosition;
				negativeButton.transform.localPosition = new global::UnityEngine.Vector3
				{
					y = localPosition.y,
					z = localPosition.z
				};
			}
		}

		protected override void OnClickOK()
		{
			base.OnClickOK();
			if (transitionScreenType != MenuScreenType.None)
			{
				ScreenManager.Instance.PushUIScreen(transitionScreenType);
			}
		}
	}
}
