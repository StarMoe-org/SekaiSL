using CP;
using Sekai.Constants;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class UIPartsThumbnailDialogCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _itemName;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _double;

		public void Setup(MasterResourceBox box, bool isDouble = false)
		{
			_itemName.text = box.name;
			if (box.IsExistDetails() && !(box.resourceBoxType != "expand"))
			{
				UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(box.details[0], _thumbnailRoot);
				SetupDouble(isDouble && box.details[0].ResourceType == global::Sekai.Constants.ResourceType.live_point);
			}
			else
			{
				global::CP.LogUtility.LogError($"無効なデータ > ID:{box.id}, タイプ：{box.resourceBoxType}");
			}
		}

		public void Setup(ResourceBoxDetail detail, bool isDouble = false)
		{
			UserResource userResource = new UserResource(detail);
			_itemName.text = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(userResource);
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(userResource, _thumbnailRoot);
			SetupDouble(isDouble && userResource.ResourceType == global::Sekai.Constants.ResourceType.live_point);
		}

		private void SetupDouble(bool isDouble)
		{
			_double.gameObject.SetActive(isDouble);
		}
	}
}
