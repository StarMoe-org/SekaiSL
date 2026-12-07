using System;
using System.Collections.Generic;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.CustomProfile;
using Sekai.Extensions;
using Sekai.Mysekai;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UIPartsItemThumbnail : UIPartsThumbnail
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		protected global::CP.ClickDetector clickDetector;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Mask frameMask;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage thumbnailBase;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _zoomIcon;

		private global::Sekai.UI.SeType mysekaiHashTagSEType = global::Sekai.UI.SeType.MysekaiSelect;

		public MasterResourceBox resourceBox;

		public global::UnityEngine.UI.Mask FrameMask => frameMask;

		public bool VisibleMask
		{
			set
			{
				frameMask.enabled = value;
			}
		}

		public bool VisibleFrame
		{
			get
			{
				return frameImage.gameObject.activeSelf;
			}
			set
			{
				frameImage.gameObject.SetActive(value);
				frameMask.enabled = value;
			}
		}

		public bool Interactable
		{
			get
			{
				return button.interactable;
			}
			set
			{
				button.interactable = value;
				clickDetector.enabled = value;
			}
		}

		public bool VisibleZoomIcon
		{
			get
			{
				if (_zoomIcon != null)
				{
					return _zoomIcon.activeSelf;
				}
				return false;
			}
			set
			{
				if (!(_zoomIcon == null))
				{
					_zoomIcon.SetActive(value);
				}
			}
		}

		protected virtual void Awake()
		{
			button.OnLongPressEvent = OnLongPress;
			global::Sekai.UI.CustomButton customButton = button;
			if (customButton.EnableLongPress)
			{
				customButton.SetPressScaleRatio(0.95f);
			}
		}

		public void SetupCountText(int count)
		{
			innerText.text = $"×{count}";
		}

		public void SetSeName(string seName)
		{
			button.ChangeOtherSE(seName);
		}

		public void SetupInnerTextFontAsset()
		{
			innerText.SetDefaultFontDB();
		}

		public void Setup(UserResource userResource, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess, global::System.Action<global::Sekai.AssetManager.BundleElement> onError)
		{
			base.userResource = userResource;
			thumbnailBase.gameObject.SetActive(value: false);
			try
			{
				Sekai.Constants.ResourceType resourceType = userResource.ResourceType;
				if ((uint)resourceType <= 50u)
				{
					switch (resourceType)
					{
					case Sekai.Constants.ResourceType.virtual_item:
					{
						MasterVirtualItem masterVirtualItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterVirtualItem(userResource.resourceId);
						if (masterVirtualItem != null)
						{
							Load(AssetBundleNames.GetVirtualLiveItemThumbnailName(), masterVirtualItem.assetbundleName, onSuccess, onError);
							VisibleInnerText = false;
							VisibleFrame = false;
						}
						return;
					}
					case Sekai.Constants.ResourceType.honor_background:
					case Sekai.Constants.ResourceType.honor_word:
						Load(AssetBundleNames.GetCommonMaterialThumbnailName(), "honor_1", onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.music_variant:
					{
						MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
						int resourceId = userResource.resourceId;
						int? num2 = null;
						Load(AssetBundleNames.GetMusicJacketThumbnailName(), instance.GetMasterMusicAssetVariant(resourceId).assetbundleName, onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					}
					case Sekai.Constants.ResourceType.mysekai_tool:
					{
						global::Sekai.ApiData.MasterMysekaiTool mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(userResource.resourceId);
						SetQuantity(userResource.quantity);
						string mysekaiToolThumbnail = AssetBundleNames.GetMysekaiToolThumbnail(mysekaiTool.assetbundleName);
						string assetbundleName = mysekaiTool.assetbundleName;
						Load(mysekaiToolThumbnail, (assetbundleName != null) ? assetbundleName : "", onSuccess, onError);
						VisibleInnerText = userResource.quantity > 0;
						VisibleFrame = false;
						return;
					}
					case Sekai.Constants.ResourceType.mysekai_item:
					{
						global::Sekai.ApiData.MasterMysekaiItem mysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(userResource.resourceId);
						SetQuantity(userResource.quantity);
						string mysekaiItemThumbnail = AssetBundleNames.GetMysekaiItemThumbnail(mysekaiItem.iconAssetbundleName);
						string iconAssetbundleName2 = mysekaiItem.iconAssetbundleName;
						Load(mysekaiItemThumbnail, (iconAssetbundleName2 != null) ? iconAssetbundleName2 : "", onSuccess, onError);
						VisibleInnerText = userResource.quantity > 0;
						VisibleFrame = false;
						return;
					}
					case Sekai.Constants.ResourceType.mysekai_material:
					{
						global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(userResource.resourceId);
						SetQuantity(userResource.quantity);
						string mysekaiMaterialThumbnail = AssetBundleNames.GetMysekaiMaterialThumbnail(masterMysekaiMaterial.iconAssetbundleName);
						string iconAssetbundleName = masterMysekaiMaterial.iconAssetbundleName;
						Load(mysekaiMaterialThumbnail, (iconAssetbundleName != null) ? iconAssetbundleName : "", onSuccess, onError);
						VisibleInnerText = userResource.quantity > 0;
						VisibleFrame = false;
						return;
					}
					case Sekai.Constants.ResourceType.mysekai_blueprint:
						SetupMysekaiBlueprintThumbnail(userResource.resourceId, onSuccess);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.virtual_live_transition_item:
						Load(AssetBundleNames.GetVirtualLiveTransitionItemAssetBundleName(), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterVirtualLiveTransitionItem(userResource.resourceId).assetbundleName, onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.player_frame:
					{
						PlayerFrameModel playerFrameModel = new PlayerFrameModel(userResource.resourceId, PlayerFrameAttachStatus.none);
						Load(playerFrameModel.GetThumbnailAssetBundleName(), playerFrameModel.GetThumbnailAssetName(), onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					}
					case Sekai.Constants.ResourceType.serial_code_item:
						Load(AssetBundleNames.GetSerialCodeItemThumbnailName(), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetSerialCodeItem(userResource.resourceId).assetbundleName, onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.character_rank_exp:
						Load(AssetBundleNames.GetCharacterRankExpThumbnailName(), "character_rank_exp", onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.bonds_honor_word:
						Load(AssetBundleNames.GetCommonMaterialThumbnailName(), "honor_1", onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.bonds_honor:
						
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.virtual_live_pamphlet:
						Load(AssetBundleNames.GetVirtualLivePamphletThumbnailName(), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterVirtualLivePamphlet(userResource.resourceId).assetbundleName, onSuccess, onError);
						SetQuantity(userResource.quantity);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.virtual_live_ticket:
						Load(AssetBundleNames.GetStreamingLiveItemThumbnailName(), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetStreamingLiveTicket(userResource.resourceId).assetbundleName, onSuccess, onError);
						SetQuantity(userResource.quantity);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.custom_profile_collection_resource:
						Load(AssetBundleNames.GetCustomProfileCollectionThumbnailName(), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable[Sekai.CustomProfile.ResourceType.collection].FirstOrDefault((global::Sekai.CustomProfile.MasterResource i) =>
						{
							UserResource userResource2 = userResource;
							return i.id == userResource2.resourceId;
						})?.fileName, onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						thumbnailBase.gameObject.SetActive(value: true);
						return;
					case Sekai.Constants.ResourceType.live_point:
					{
						int num = ((!global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserColorfulPassV2.HasColorfulPass) ? 1 : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterColorfulPassV2(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserColorfulPassV2.colorfulPassId).livePointRate);
						SetQuantity(userResource.quantity * num);
						Load(AssetBundleNames.GetCommonMaterialThumbnailName(), "live_point", onSuccess, onError);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					}
					case Sekai.Constants.ResourceType.event_item:
						Load(AssetBundleNames.GetCommonEventThumbnailName(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventItem(userResource.resourceId).assetbundleName), "icon_eventBadge_3", onSuccess, onError);
						SetQuantity(userResource.quantity);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.penlight:
						Load(AssetBundleNames.GetPenglitThumbnailName(), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlight(userResource.resourceId).assetbundleName, onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.avatar_coordinate:
					{
						MasterAvatarCoordinate masterAvatarCoordinate = ((userResource.resourceId <= 0) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCoordinate(userResource.resourceId));
						Load(AssetBundleNames.GetAvatarCoordinateThumbnailName(), (masterAvatarCoordinate != null) ? masterAvatarCoordinate.assetbundleName : "default", onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					}
					case Sekai.Constants.ResourceType.avatar_motion:
						Load(AssetBundleNames.GetAvatarMotionThumbnailName(), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(userResource.resourceId).assetbundleName, onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.avatar_accessory:
					{
						MasterAvatarAccessory masterAvatarAccessory = ((userResource.resourceId <= 0) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarAccessory(userResource.resourceId));
						Load(AssetBundleNames.GetAvatarAccessoryThumbnailName(), (masterAvatarAccessory != null) ? masterAvatarAccessory.assetbundleName : "default", onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					}
					case Sekai.Constants.ResourceType.avatar_costume:
					{
						MasterAvatarCostume masterAvatarCostume = ((userResource.resourceId <= 0) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCostume(userResource.resourceId));
						string avatarCostumeThumbnailName = AssetBundleNames.GetAvatarCostumeThumbnailName();
						string text = masterAvatarCostume?.assetbundleName;
						Load(avatarCostumeThumbnailName, (text != null) ? text : "default", onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					}
					case Sekai.Constants.ResourceType.honor:
						
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.gacha_ticket:
					{
						MasterGachaTicket gachaTicket = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetGachaTicket(userResource.resourceId);
						SetQuantity(userResource.quantity);
						Load(AssetBundleNames.GetGachaTicketThumbnailName(), gachaTicket.assetbundleName, onSuccess, onError);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					}
					case Sekai.Constants.ResourceType.gacha_ceil_item:
						Load(AssetBundleNames.GetGachaItemThumbnailName(), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGachaCeilItem(userResource.resourceId).assetbundleName + "_big", onSuccess, onError);
						SetQuantity(userResource.quantity);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.boost_item:
						SetQuantity(userResource.quantity);
						Load(AssetBundleNames.GetBoostItemBundleName(), $"boost_item{userResource.resourceId}", onSuccess, onError);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.stamp:
					{
						MasterStamp masterStamp = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(userResource.resourceId);
						Load(AssetBundleNames.GetStampBundleName(masterStamp.assetbundleName), masterStamp.assetbundleName, onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					}
					case Sekai.Constants.ResourceType.skill_practice_ticket:
						SetQuantity(userResource.quantity);
						Load(AssetBundleNames.GetSkillPracticeTicketThumbnailName(), $"ticket{userResource.resourceId}", onSuccess, onError);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.practice_ticket:
						SetQuantity(userResource.quantity);
						Load(AssetBundleNames.GetPracticeTicketThumbnailName(), $"ticket{userResource.resourceId}", onSuccess, onError);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.costume_3d:
						Load(AssetBundleNames.GetCostumeThumbnailName(), AssetBundleNames.GetCostumeThumbnailFileName(new MasterCostume3DDataModel(userResource.resourceId)), onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.card:
					case Sekai.Constants.ResourceType.mysekai_fixture:
						
						return;
					case Sekai.Constants.ResourceType.jewel:
					case Sekai.Constants.ResourceType.paid_jewel:
						SetQuantity(userResource.quantity);
						Load(AssetBundleNames.GetCommonMaterialThumbnailName(), "jewel", onSuccess, onError);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.music_vocal:
					{
						MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(userResource.resourceId);
						Load(AssetBundleNames.GetMusicJacketThumbnailName(), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(masterMusicVocal.musicId).music.assetbundleName, onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					}
					case Sekai.Constants.ResourceType.music:
						Load(AssetBundleNames.GetMusicJacketThumbnailName(), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(userResource.resourceId).music.assetbundleName, onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.area_item:
						Load(AssetBundleNames.GetAreaitemThumbnailName(), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaItem(userResource.resourceId).assetbundleName, onSuccess, onError);
						SetQuantity(userResource.quantity);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.material:
						Load(AssetBundleNames.GetMaterialThumbnailName(), $"material{(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMaterial(userResource.resourceId).id)}", onSuccess, onError);
						SetQuantity(userResource.quantity);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.virtual_coin:
						SetQuantity(userResource.quantity);
						Load(AssetBundleNames.GetCommonMaterialThumbnailName(), "virtual_coin", onSuccess, onError);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					default:
						SetQuantity(userResource.quantity);
						Load(AssetBundleNames.GetCommonMaterialThumbnailName(), "coin", onSuccess, onError);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.avatar_skin_color:
					case Sekai.Constants.ResourceType.colorful_pass:
					case Sekai.Constants.ResourceType.colorful_pass_v2:
					case Sekai.Constants.ResourceType.live_mission_pass:
					case Sekai.Constants.ResourceType.paid_virtual_live:
					case Sekai.Constants.ResourceType.colorful_pass_benefit:
					case Sekai.Constants.ResourceType.mysekai_music_record:
					case Sekai.Constants.ResourceType.mysekai_photo_film:
					case Sekai.Constants.ResourceType.mysekai_photo:
						break;
					}
				}
				else if ((uint)(resourceType + -995) <= 6u)
				{
					switch (resourceType + -995)
					{
					case Sekai.Constants.ResourceType.jewel:
						Load(AssetBundleNames.GetAnother3DMVCutInThumbnailBundleName(), "another_cut_in", onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.music:
						Load(AssetBundleNames.GetTotalPowerThumbnailName(), "total_power", onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.area_item:
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.material:
						Load(AssetBundleNames.GetMaterialThumbnailName(), $"material{(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMaterial(userResource.resourceId).id)}", onSuccess, onError);
						SetQuantity(userResource.quantity);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.virtual_coin:
						SetQuantity(userResource.quantity);
						Load(AssetBundleNames.GetBoostPresentBundleName(), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBoostPresent(userResource.resourceId).assetbundleName, onSuccess, onError);
						VisibleInnerText = true;
						VisibleFrame = false;
						return;
					default:
						Load(AssetBundleNames.GetCommonMaterialThumbnailName(), AssetBundleNames.GetInGameVoiceFileName(), onSuccess, onError);
						VisibleInnerText = false;
						VisibleFrame = false;
						return;
					case Sekai.Constants.ResourceType.music_vocal:
						break;
					}
				}
				throw new global::System.ArgumentOutOfRangeException();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void Setup(UserResource userResource, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null, global::System.Action<global::Sekai.UserResource> onClick = null)
		{
			Setup(userResource, onSuccess, onError);
			Interactable = onClick != null;
			button.RemoveAllAndAddListener(() =>
			{
				onClick?.Invoke(base.userResource);
			});
		}

		public void Setup(string assetbundleName, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null)
		{
			Load(AssetBundleNames.GetResourceBoxThumbnailName(), assetbundleName, onSuccess);
			VisibleInnerText = false;
			VisibleFrame = false;
		}

		public void Setup(string assetBundleName, string fileName, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			Load(assetBundleName, fileName, onSuccess, onError);
			VisibleInnerText = false;
			VisibleFrame = false;
		}

		public void Setup(UserResource userResource, bool isTapToDetail)
		{
			Setup(userResource);
			Interactable = isTapToDetail;
			if (isTapToDetail)
			{
				VisibleZoomIcon = userResource.ResourceType == Sekai.Constants.ResourceType.player_frame;
				button.RemoveAllAndAddListener(OpenDetailDialog);
			}
			else
			{
				VisibleZoomIcon = false;
			}
		}

		public void Setup(MasterResourceBox resourceBox, bool isTapToDetail = false)
		{
			Load(AssetBundleNames.GetResourceBoxThumbnailName(), resourceBox.assetbundleName);
			VisibleInnerText = false;
			VisibleFrame = false;
			this.resourceBox = resourceBox;
			if (isTapToDetail)
			{
				button.RemoveAllAndAddListener(OpenDetailDialog);
			}
		}

		public void Setup(string assetBundleName, string fileName, bool isTapToDetail)
		{
			Load(assetBundleName, fileName);
			VisibleInnerText = false;
			VisibleFrame = false;
			Interactable = isTapToDetail;
			if (isTapToDetail)
			{
				button.RemoveAllAndAddListener(OpenDetailDialog);
			}
		}

		public void Setup(MasterCostume3DModel costume3DModel)
		{
			Load(AssetBundleNames.GetCostumeThumbnailName(), AssetBundleNames.GetCostumeThumbnailFileName(costume3DModel));
			VisibleInnerText = false;
			VisibleFrame = false;
		}

		private void SetupMysekaiFixture(int textureId, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess, global::System.Action<global::Sekai.AssetManager.BundleElement> onError)
		{
			SetQuantity(userResource.quantity);
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(userResource.resourceId);
			string fileName = $"{masterFixture.assetbundleName}_{textureId}";
			string bundleName;
			string fileName2;
			{
				
				bundleName = AssetBundleNames.GetMysekaiFixturePlantThumbnail(masterFixture.assetbundleName, masterFixture.id, textureId);
				fileName2 = string.Format("{0}_{1}_{2}", masterFixture.assetbundleName, masterFixture.id, textureId);
			}
			Load(bundleName, fileName2, onSuccess, onError);
			VisibleInnerText = true;
			VisibleFrame = false;
		}

		public void SetupMysekaiFixture(UserResource userResource, int textureId, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess, global::System.Action<global::Sekai.AssetManager.BundleElement> onError)
		{
			base.userResource = userResource;
			thumbnailBase.gameObject.SetActive(value: false);
			try
			{
				SetupMysekaiFixture(textureId, onSuccess, onError);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void ShowInnerText(bool isShow)
		{
			innerText.SetActive(isShow);
		}

		public void SetInnerColor(global::UnityEngine.Color color)
		{
			innerText.color = color;
		}

		public void SetButtonSE(global::Sekai.UI.SeType seType)
		{
			button.SE = seType;
		}

		public void SetHashTagSE(global::Sekai.UI.SeType seType)
		{
			UserResource userResource = base.userResource;
			if (userResource == null)
			{
				return;
			}
			if (userResource.ResourceType != Sekai.Constants.ResourceType.mysekai_fixture)
			{
				if (base.userResource.ResourceType == Sekai.Constants.ResourceType.card)
				{
					mysekaiHashTagSEType = seType;
				}
			}
			else
			{
				mysekaiHashTagSEType = seType;
			}
		}

		public void RegisterCallbackOnClickThumbnail(global::System.Action onClick)
		{
			button.RemoveAllAndAddListener(onClick);
		}

		public void EnableTap()
		{
			button.interactable = true;
			clickDetector.raycastTarget = true;
		}

		public void DisableTap()
		{
			button.interactable = false;
			clickDetector.raycastTarget = false;
		}

		public void SetClickDetectorRaycastPaddng(global::UnityEngine.Vector4 raycastPadding)
		{
			clickDetector.raycastPadding = raycastPadding;
		}

		protected void OnLongPress()
		{
			OpenDetailDialog();
		}

		private void OpenDetailDialog()
		{
			UserResource userResource = base.userResource;
			if (userResource != null)
			{
				switch (userResource.ResourceType)
				{
				default:
					OpenItemDetailDialog();
					break;
				case Sekai.Constants.ResourceType.player_frame:
				{
					
					
					break;
				}
				case Sekai.Constants.ResourceType.card:
				case Sekai.Constants.ResourceType.mysekai_fixture:
					OpenFixtureDescriptionDialog();
					break;
				}
			}
			else if (resourceBox != null)
			{
				OpenResourceBoxDetailDialog();
			}
			else
			{
				global::CP.LogUtility.LogError("userResourceがない");
			}
		}

		private void OpenFixtureDescriptionDialog()
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(userResource.resourceId);
			
			
			int num;
			bool flag2;
			
			bool flag3;
			{
				num = 0;
				flag2 = true;
				
				flag3 = false;
			}
			global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus mysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId(masterFixture.id);
			MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel masterFixtureBonus;
			if (mysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId != null)
			{
				masterFixtureBonus = new MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel(mysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId);
				if (num == 0)
				{
					
				}
			}
			else
			{
				if (num == 0)
				{
					masterFixtureBonus = null;
					
				}
				masterFixtureBonus = null;
			}
			global::Cysharp.Threading.Tasks.UniTask task;
			{
				
			}
			
			
			
		}

		private void OpenItemDetailDialog()
		{
			string resourceDescription = global::Sekai.Utility.ResourceBoxUtility.GetResourceDescription(userResource);
			if (resourceDescription.IsNullOrEmpty())
			{
				return;
			}
			if (userResource.ResourceType == Sekai.Constants.ResourceType.mysekai_material)
			{
				global::System.Collections.Generic.List<int> mysekaiSiteIds = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(userResource.resourceId).mysekaiSiteIds;
				if (!mysekaiSiteIds.IsNullOrEmpty())
				{
					
					return;
				}
			}
			ScreenManager.Instance.Show1ButtonDialog<ItemDetailDialog>(DialogType.ItemDetailDialog, null).Setup(userResource, resourceDescription);
		}

		private void OpenResourceBoxDetailDialog()
		{
			ItemDetailListDialog dialog = ScreenManager.Instance.InstantiateDialog<ItemDetailListDialog>(DialogType.ItemDetailListDialog, DisplayLayerType.Layer_Dialog);
			dialog.Initialize(null, null, "WORD_CLOSE", () =>
			{
				dialog.Close();
			});
			dialog.Open();
			dialog.Setup(resourceBox);
		}

		protected void SetupMysekaiBlueprintThumbnail(int blueprintId, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			global::Sekai.ApiData.MasterMysekaiBlueprint mysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint(blueprintId);
			
			
		}
	}
}
