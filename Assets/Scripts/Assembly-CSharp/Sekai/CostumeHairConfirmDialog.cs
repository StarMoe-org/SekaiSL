using Sekai.Constants;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CostumeHairConfirmDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private ThumbnailRoot thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh message1;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh message2;

		private UIPartsItemThumbnail thumbnail;

		public void Setup(int costumeId, bool isHairChange, UnitType selectUnitType)
		{
			UserResource resource = new UserResource(costumeId, global::Sekai.Constants.ResourceType.costume_3d, 1, 1);
			UnitType? unitType = null;
			unitType = selectUnitType;
			ThumbnailRoot.UserResourceData userResourceData = new ThumbnailRoot.UserResourceData(resource, new UserResourceFactory.ResourceSetting.Setting
			{
				CostumeModelUnit = unitType
			});
			thumbnailRoot.SetThumbnail(new ThumbnailRoot.UserResourceData[1] { userResourceData }, visibleInnerText: false);
			message1.SetWordingText((!isHairChange) ? "WORD_ACCESSORIES_CHANGE_CONFIRM_MESSAGE_1" : "WORD_HAIR_CHANGE_CONFIRM_MESSAGE_1");
			message2.SetWordingText((!isHairChange) ? "WORD_ACCESSORIES_CHANGE_CONFIRM_MESSAGE_2" : "WORD_HAIR_CHANGE_CONFIRM_MESSAGE_2");
		}
	}
}
