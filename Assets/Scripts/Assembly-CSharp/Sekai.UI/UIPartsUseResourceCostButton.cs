using System;
using Beebyte.Obfuscator;
using Sekai.Constants;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class UIPartsUseResourceCostButton : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		private class CostView
		{
			public global::UnityEngine.GameObject content;

			public CustomTextMesh quantityText;
		}

		[global::UnityEngine.SerializeField]
		private CustomButton button;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh text;

		[global::UnityEngine.SerializeField]
		private ResourceIconLoader costIconLoader;

		[global::UnityEngine.SerializeField]
		private UIPartsCommonButton uiPartsCommonButton;

		[global::UnityEngine.SerializeField]
		private CostView costFree;

		[global::UnityEngine.SerializeField]
		private CostView costPaid;

		public global::UnityEngine.UI.Button.ButtonClickedEvent OnClick => button.onClick;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(global::Sekai.Constants.ResourceType costResourceType, int costResourceId, int costResourceQuantity, string buttonText, bool highlight)
		{
			costIconLoader.Load(costResourceType, costResourceId);
			text.SetText(buttonText);
			uiPartsCommonButton.SetImage(highlight ? UIPartsCommonButton.DisplayTypeEnum.Primary : UIPartsCommonButton.DisplayTypeEnum.Normal);
			GetCostQuantityText(costResourceType == global::Sekai.Constants.ResourceType.paid_jewel).SetText(((int)costResourceQuantity).ToString());
			costPaid.content.SetActive(costResourceType == global::Sekai.Constants.ResourceType.paid_jewel);
			costFree.content.SetActive(costResourceType != global::Sekai.Constants.ResourceType.paid_jewel);
		}

		private CustomTextMesh GetCostQuantityText(bool isCostPaid)
		{
			return ((!isCostPaid) ? costFree : costPaid).quantityText;
		}
	}
}
