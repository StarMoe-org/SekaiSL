using System.Collections.Generic;
using CP;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.CustomProfile;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsCardBonusCardExtra : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh title;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh itemName;

		[global::UnityEngine.SerializeField]
		private IconLayout bonusContentView;

		public void Setup(ResourceBoxDetail resourceBoxDetail)
		{
			global::System.Collections.Generic.List<global::Sekai.IconLayout.IconData> list = new global::System.Collections.Generic.List<global::Sekai.IconLayout.IconData>();
			list.Add(new IconLayout.IconData(new UserResource(resourceBoxDetail.resourceId, resourceBoxDetail.ResourceType, 1, 1)));
			bonusContentView.SetIcon(list.ToArray());
			itemName.text = GetItemName(resourceBoxDetail);
			Sekai.Constants.ResourceType resourceType = resourceBoxDetail.ResourceType;
			title.SetWordingText(GetTitleWordingKey(resourceType));
		}

		private string GetTitleWordingKey(Sekai.Constants.ResourceType resourceType)
		{
			switch (resourceType)
			{
			case Sekai.Constants.ResourceType.mysekai_fixture:
				return "WORD_FIXTURE";
			case Sekai.Constants.ResourceType.custom_profile_collection_resource:
				return "WORD_BONUS_DETAIL_CUSTOM_PROFILE";
			case Sekai.Constants.ResourceType.avatar_accessory:
				return "WORD_BONUS_DETAIL_AVATAR_ACCESSORY";
			default:
				global::CP.LogUtility.LogError($"未対応のリソースタイプです. {resourceType}");
				return "";
			case Sekai.Constants.ResourceType.stamp:
				return "WORD_BONUS_DETAIL_STAMP";
			}
		}

		private string GetItemName(ResourceBoxDetail resourceBoxDetail)
		{
			Sekai.Constants.ResourceType resourceType = resourceBoxDetail.ResourceType;
			switch (resourceType)
			{
			case Sekai.Constants.ResourceType.mysekai_fixture:
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(resourceBoxDetail.resourceId);
				if (masterFixture == null)
				{
					return "";
				}
				return masterFixture.name;
			}
			case Sekai.Constants.ResourceType.custom_profile_collection_resource:
				
			case Sekai.Constants.ResourceType.avatar_accessory:
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarAccessory(resourceBoxDetail.resourceId).name;
			default:
				global::CP.LogUtility.LogError($"未対応のリソースタイプです. {resourceType}");
				return "";
			case Sekai.Constants.ResourceType.stamp:
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(resourceBoxDetail.resourceId).name;
			}
		}
	}
}
