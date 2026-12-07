using System;
using CP;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class UIPartsThumbnailRewardListCell : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform[] thumbnailRoots;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh nameText;

		public global::System.Action<global::Sekai.ChangeLiveCostumeColorCell> OnClick { get; set; }

		public void Setup(UserResource resource)
		{
			try
			{
				foreach (global::UnityEngine.Transform item in thumbnailRoots[0].transform)
				{
					UnityEngine.Object.Destroy(item.gameObject);
				}
				if (resource.resourceType == "costume_3d")
				{
					UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, thumbnailRoots[0]);
					nameText.SetText(CostumeUtility.GetCostumeName(resource.resourceId));
				}
				else if (resource.resourceType == "challenge_slot")
				{
					UIPartsThumbnail uIPartsThumbnail2 = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(AssetBundleNames.GetCommonMaterialThumbnailName(), "slot", thumbnailRoots[0], UIPartsThumbnail.Size.S);
					nameText.SetText(WordingManager.Get("WORD_CHALLENGE_LIVE_SLOT") + "+1");
				}
				else if (resource.resourceType == "character_rank_exp")
				{
					UIPartsThumbnail uIPartsThumbnail3 = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, thumbnailRoots[0], UIPartsThumbnail.Size.Manual, UserResourceFactory.ResourceSetting.RewardDialogSetting);
					MasterGameCharacter masterGameCharacter = CharacterUtility.GetMasterGameCharacter(resource.resourceId);
					nameText.SetText(string.Format(WordingManager.Get("WORD_CHARACTER_RANK_EXP_NAME"), masterGameCharacter.givenName));
					uIPartsThumbnail3.SetQuantity(resource.quantity);
					uIPartsThumbnail3.VisibleInnerText = true;
				}
				else if (resource.resourceType == "gacha_ticket")
				{
					UIPartsThumbnail uIPartsThumbnail4 = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, thumbnailRoots[0], UIPartsThumbnail.Size.Manual, UserResourceFactory.ResourceSetting.RewardDialogSetting);
					uIPartsThumbnail4.Stretch();
					uIPartsThumbnail4.SetQuantity(resource.quantity);
					nameText.SetText(global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource));
					uIPartsThumbnail4.VisibleInnerText = true;
				}
				else if (resource.resourceType == "master_lesson")
				{
					UIPartsThumbnail uIPartsThumbnail5 = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, thumbnailRoots[0], UIPartsThumbnail.Size.L, UserResourceFactory.ResourceSetting.RewardDialogSetting);
					uIPartsThumbnail5.SetQuantity(resource.quantity);
					nameText.text = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource);
					uIPartsThumbnail5.VisibleInnerText = true;
				}
				else if (resource.resourceType == "mysekai_blueprint")
				{
					global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, thumbnailRoots[0], UIPartsThumbnail.Size.Manual).Stretch();
					nameText.SetText(global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource));
				}
				else if (resource.resourceType == "cut_in_voice")
				{
					MasterBondsReward masterBondReward = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondReward(resource.resourceId);
					UIPartsThumbnail uIPartsThumbnail6 = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(AssetBundleNames.GetCommonMaterialThumbnailName(), AssetBundleNames.GetInGameVoiceFileName(), thumbnailRoots[0], UIPartsThumbnail.Size.S);
					nameText.SetText(masterBondReward.description);
				}
				else if (resource.resourceType == "player_frame")
				{
					PlayerFrameModel playerFrameModel = new PlayerFrameModel(resource.resourceId, PlayerFrameAttachStatus.none);
					UIPartsThumbnail uIPartsThumbnail7 = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(playerFrameModel.GetThumbnailAssetBundleName(), playerFrameModel.GetThumbnailAssetName(), thumbnailRoots[0], UIPartsThumbnail.Size.S);
					nameText.SetText(playerFrameModel.FrameName);
				}
				else
				{
					global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, thumbnailRoots[0], UIPartsThumbnail.Size.Manual).Stretch();
					nameText.SetText(global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource));
				}
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError("UIPartsThumbnailRewardListCellのSetupに失敗しました。\n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public void Setup(MasterResourceBox box)
		{
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(box, thumbnailRoots[0], UIPartsThumbnail.Size.S);
			nameText.SetText(box.name);
		}
	}
}
