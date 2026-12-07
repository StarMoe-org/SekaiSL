using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class UIPartsCostBeforeAfterNumber : global::UnityEngine.MonoBehaviour
	{
		private const string TextFormat = "<color={0}>{1}</color>";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _numberBeforeTextMesh;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _numberAfterTextMesh;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _itemNameTextMesh;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _itemImage;

		public void SetUp(int numBefore, int numAfter)
		{
			string colorCode = PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.base_dbl);
			string colorCode2 = PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.base_dbl);
			if ((numAfter | numBefore) != 0)
			{
				if (numBefore < numAfter)
				{
					colorCode2 = PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_pk);
				}
				else if (numBefore > numAfter)
				{
					colorCode2 = PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_lbl);
				}
			}
			else
			{
				colorCode = PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_rd);
			}
			_numberBeforeTextMesh.SetText($"<color={colorCode}>{numBefore}</color>");
			_numberAfterTextMesh.SetText($"<color={colorCode2}>{numAfter}</color>");
		}

		public void SetItemName(string itemName)
		{
			if (_itemNameTextMesh != null)
			{
				_itemNameTextMesh.SetText(itemName);
			}
		}

		public void SetItemImage(string imageName)
		{
			if (_itemImage != null)
			{
				_itemImage.SpriteName = imageName;
			}
		}
	}
}
