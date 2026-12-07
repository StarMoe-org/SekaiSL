using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class UIPartsRewardConfirmDialogCellItem : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh nameText;

		public void Setup(ResourceBoxDetail detail)
		{
			UserResource resource = new UserResource(detail);
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(detail, thumbnailRoot);
			nameText.text = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource);
		}
	}
}
