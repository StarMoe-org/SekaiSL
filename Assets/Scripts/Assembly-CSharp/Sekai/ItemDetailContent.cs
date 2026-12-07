using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class ItemDetailContent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh useItemName;

		[global::UnityEngine.SerializeField]
		private UIPartsIcon icon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh itemDescription;

		public void Setup(UserResource resource)
		{
			useItemName.SetText(global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource));
			itemDescription.SetText(global::Sekai.Utility.ResourceBoxUtility.GetResourceDescription(resource));
			icon.Setup(resource);
		}
	}
}
