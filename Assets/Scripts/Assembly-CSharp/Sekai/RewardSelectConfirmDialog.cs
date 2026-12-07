using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class RewardSelectConfirmDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _itemName;

		public void Setup(MasterResourceBox box)
		{
			if (box.IsExistDetails() && box.resourceBoxType == "expand")
			{
				UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(box.details[0], _thumbnailRoot, UIPartsThumbnail.Size.LL);
				ResourceBoxDetail resourceBoxDetail = box.details[0];
				string resourceName = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resourceBoxDetail.resourceId, resourceBoxDetail.ResourceType);
				_itemName.text = string.Format(WordingManager.Get("MSG_CHALLENGE_PLAY_DAY_REWARD_SELECT_CONFIRM"), resourceName, uIPartsThumbnail.ItemQuantity);
			}
		}
	}
}
