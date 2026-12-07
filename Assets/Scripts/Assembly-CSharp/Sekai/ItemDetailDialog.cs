using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class ItemDetailDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private UIPartsIcon icon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh descriptionText;

		public void Setup(UserResource resource, string description)
		{
			icon.Setup(resource, global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource), UIPartsIcon.IconSetting.ItemDetail);
			descriptionText.SetText(description);
		}
	}
}
