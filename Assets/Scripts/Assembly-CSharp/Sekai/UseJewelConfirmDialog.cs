using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UseJewelConfirmDialog : Common2ButtonDialog
	{
		private static readonly global::UnityEngine.Vector2 NoWarningDialogSize = new global::UnityEngine.Vector2
		{
			x = 1120f,
			y = 536f
		};

		private static readonly global::UnityEngine.Vector2 WithWarningDialogSize = new global::UnityEngine.Vector2
		{
			x = 1120f,
			y = 600f
		};

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText requireCostText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText userHaveJewelText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText userHavePaidJewelText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject notEnoughJewelWarning;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(int requireJewel, string message, string positiveButtonText, global::System.Action onPositive, global::System.Action onLackJwel)
		{
			global::Sekai.UI.CustomText customText = requireCostText;
			int requiredJewel = requireJewel;
			customText.text = requiredJewel.ToString();
			userHaveJewelText.text = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentTotalJewel.ToString();
			userHavePaidJewelText.text = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentPaidJewel.ToString();
			messageBodyText.text = message;
			bool flag = CanSpin(requiredJewel);
			ChangeUserJewelTextColor(flag);
			positiveButtonLabel.text = ((!flag) ? WordingManager.Get("WORD_CRYSTAL_SHOP") : positiveButtonText);
			onClickOK = ((!flag) ? onLackJwel : onPositive);
			notEnoughJewelWarning.SetActive(!flag);
			AdjustSize(flag);
		}

		private void ChangeUserJewelTextColor(bool canSpin)
		{
			userHaveJewelText.color = ColorUtility.GetExchangeTextColor(canSpin);
		}

		private bool CanSpin(int requiredJewel)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentTotalJewel >= requiredJewel;
		}

		private void AdjustSize(bool canSpin)
		{
			global::UnityEngine.RectTransform component = windowObject.GetComponent<global::UnityEngine.RectTransform>();
			if (!(component == null))
			{
				global::UnityEngine.Vector2 noWarningDialogSize = NoWarningDialogSize;
				global::UnityEngine.Vector2 withWarningDialogSize = WithWarningDialogSize;
				component.sizeDelta = ((!canSpin) ? withWarningDialogSize : noWarningDialogSize);
				return;
			}
			throw new global::System.Exception("WindowObject must have RectTransform");
		}
	}
}
