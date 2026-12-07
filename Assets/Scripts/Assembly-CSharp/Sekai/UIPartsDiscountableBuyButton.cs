using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class UIPartsDiscountableBuyButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _discountPriceText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _beforeDiscountPriceText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _buttonLabel;

		public void Initialize(global::System.Action onClickButton, int beforePrice, int afterPrice, string label)
		{
			_button.RemoveAllAndAddListener(onClickButton);
			_discountPriceText.text = string.Format(WordingManager.Get("WORD_SHOP_PRICE"), PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_wh), afterPrice);
			_beforeDiscountPriceText.text = string.Format(WordingManager.Get("WORD_SHOP_PRICE"), PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_wh), beforePrice);
			_buttonLabel.text = label;
		}

		public void SetEnable(bool enable)
		{
			global::Sekai.UI.CustomButton button = _button;
			if (enable)
			{
				button.HideCover();
			}
			else
			{
				button.ShowCover();
			}
			_button.enabled = enable;
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}
	}
}
