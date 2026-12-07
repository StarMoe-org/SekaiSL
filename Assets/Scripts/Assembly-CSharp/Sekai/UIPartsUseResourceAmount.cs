using Sekai.Constants;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UIPartsUseResourceAmount : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject costPaidLabelObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ResourceIconLoader costIconLoader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.HorizontalLayoutGroup costLayoutGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh costAmountText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject possessionPaidLabelObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ResourceIconLoader costPossessionIconLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh possessionAmountText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject paidPossessionLabelObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.HorizontalLayoutGroup possessionLayoutGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh paidPossessionText;

		public void Setup(int costAmount, int possessionAmount, global::Sekai.Constants.ResourceType resourceType, int resourceId, int? paidPossession = null)
		{
			costIconLoader.Load(resourceType, resourceId);
			costPossessionIconLoader.Load(resourceType, resourceId);
			global::Sekai.UI.CustomTextMesh customTextMesh = costAmountText;
			int num = costAmount;
			customTextMesh.text = num.ToString();
			global::Sekai.UI.CustomTextMesh customTextMesh2 = possessionAmountText;
			int num2 = possessionAmount;
			customTextMesh2.text = num2.ToString();
			costPaidLabelObject.SetActive(resourceType == global::Sekai.Constants.ResourceType.paid_jewel);
			possessionPaidLabelObject.SetActive(resourceType == global::Sekai.Constants.ResourceType.paid_jewel);
			if (costLayoutGroup != null)
			{
				costLayoutGroup.padding.left = (((resourceType != global::Sekai.Constants.ResourceType.paid_jewel) ? 1 : 0) & 1) << 5;
			}
			if (possessionLayoutGroup != null)
			{
				possessionLayoutGroup.padding.left = (((resourceType != global::Sekai.Constants.ResourceType.paid_jewel) ? 1 : 0) & 1) << 5;
			}
			paidPossessionLabelObject.SetActive(resourceType == global::Sekai.Constants.ResourceType.jewel);
			paidPossessionText.text = ((!paidPossession.HasValue) ? "0" : ((int?)paidPossession).Value.ToString());
			global::Sekai.UI.CustomTextMesh customTextMesh3 = possessionAmountText;
			global::UnityEngine.Color fONT_COLOR_PINK = ColorUtility.FONT_COLOR_PINK2;
			global::UnityEngine.Color fONT_COLOR_BLACK = ColorUtility.FONT_COLOR_BLACK;
			customTextMesh3.color = ((num2 >= num) ? fONT_COLOR_BLACK : fONT_COLOR_PINK);
			costAmountText.color = ColorUtility.FONT_COLOR_BLACK;
		}
	}
}
