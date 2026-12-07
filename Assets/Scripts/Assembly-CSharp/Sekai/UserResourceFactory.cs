using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.CustomProfile;
using Sekai.Extensions;
using Sekai.Mysekai;

using UnityEngine;

namespace Sekai
{
	public class UserResourceFactory
	{
		public class ResourceSetting
		{
			public struct Setting
			{
				public bool Interactable;

				public UnitType? CostumeModelUnit;

				public Setting(bool interactable)
				{
					Interactable = interactable;
					CostumeModelUnit = null;
				}
			}

			public static readonly Setting RewardDialogSetting = default;
		}

		public const string ITEM_THUMBNAIL_PATH = "UI/UIParts/UIPartsItemThumbnail";

		private const string CARD_THUMBNAIL_PATH = "UI/UIParts/UIPartsCardThumbnail";

		private const float STAMP_THUMBNAIL_SIZE = 0.475f;

		public static UIPartsThumbnail CreateThumbnail(UserResource resource, global::UnityEngine.Transform transform, UIPartsThumbnail.Size thumbnailSize = UIPartsThumbnail.Size.L, ResourceSetting.Setting resourceSetting = default(ResourceSetting.Setting))
		{
			UIPartsThumbnail uIPartsThumbnail;
			try
			{
				Sekai.Constants.ResourceType resourceType = resource.ResourceType;
				if ((uint)resourceType <= 50u)
				{
					
					
					UIPartsItemThumbnail item;
					UIPartsCardThumbnail uIPartsCardThumbnail;
					switch (resourceType)
					{
					case Sekai.Constants.ResourceType.avatar_skin_color:
						break;
					case Sekai.Constants.ResourceType.colorful_pass:
						uIPartsThumbnail = null;
						goto IL_0584;
					case Sekai.Constants.ResourceType.colorful_pass_v2:
						uIPartsThumbnail = null;
						goto IL_0584;
					case Sekai.Constants.ResourceType.live_mission_pass:
						uIPartsThumbnail = null;
						goto IL_0584;
					case Sekai.Constants.ResourceType.paid_virtual_live:
						uIPartsThumbnail = null;
						goto IL_0584;
					case Sekai.Constants.ResourceType.colorful_pass_benefit:
						uIPartsThumbnail = null;
						goto IL_0584;
					case Sekai.Constants.ResourceType.music_variant:
						uIPartsThumbnail = null;
						goto IL_0584;
					case Sekai.Constants.ResourceType.mysekai_photo_film:
						uIPartsThumbnail = null;
						goto IL_0584;
					case Sekai.Constants.ResourceType.mysekai_photo:
						uIPartsThumbnail = null;
						goto IL_0584;
					case Sekai.Constants.ResourceType.mysekai_music_record:
						// SekaiMV: MySekai thumbnails are cropped.
						uIPartsThumbnail = null;
						goto IL_0584;
					case Sekai.Constants.ResourceType.mysekai_blueprint:
						// SekaiMV: MySekai thumbnails are cropped.
						uIPartsThumbnail = null;
						goto IL_0584;
					case Sekai.Constants.ResourceType.stamp:
						item = global::CP.GameObjectUtility.Instantiate<UIPartsItemThumbnail>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/UIPartsItemThumbnail"), transform);
						item.Setup(resource, (AssetManager.BundleElement _) =>
						{
							item.SetNativeSize();
							global::UnityEngine.RectTransform rectTransform = item.ThumbnailImage.rectTransform;
							global::UnityEngine.Vector2 sizeDelta = rectTransform.sizeDelta;
							rectTransform.sizeDelta = new global::UnityEngine.Vector2
							{
								x = sizeDelta.x * 0.475f,
								y = sizeDelta.y * 0.475f
							};
							global::UnityEngine.RectTransform rectTransform2 = item.ThumbnailImage.rectTransform;
							float x = global::UnityEngine.Vector2.one.x;
							float y = global::UnityEngine.Vector2.one.y;
							rectTransform2.anchorMax = new global::UnityEngine.Vector2
							{
								x = x * 0.5f,
								y = y * 0.5f
							};
							global::UnityEngine.RectTransform rectTransform3 = item.ThumbnailImage.rectTransform;
							float x2 = global::UnityEngine.Vector2.one.x;
							float y2 = global::UnityEngine.Vector2.one.y;
							rectTransform3.anchorMin = new global::UnityEngine.Vector2
							{
								x = x2 * 0.5f,
								y = y2 * 0.5f
							};
							item.ThumbnailImage.rectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
						});
						item.Interactable = false;
						uIPartsThumbnail = item;
						goto IL_0584;
					case Sekai.Constants.ResourceType.card:
						uIPartsCardThumbnail = global::CP.GameObjectUtility.Instantiate<UIPartsCardThumbnail>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/UIPartsCardThumbnail"), transform);
						uIPartsCardThumbnail.Setup(resource);
						uIPartsCardThumbnail.Interactable = resourceSetting.Interactable;
						uIPartsThumbnail = uIPartsCardThumbnail;
						goto IL_0584;
					default:
						goto IL_0435;
					}
					uIPartsThumbnail = null;
				}
				else if ((uint)(resourceType + -995) > 6u)
				{
					uIPartsThumbnail = null;
				}
				else
				{
					if (resourceType + -995 != Sekai.Constants.ResourceType.music_vocal)
					{
						goto IL_0435;
					}
					uIPartsThumbnail = null;
				}
				goto IL_0584;
				IL_0435:
				UIPartsItemThumbnail uIPartsItemThumbnail = global::CP.GameObjectUtility.Instantiate<UIPartsItemThumbnail>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/UIPartsItemThumbnail"), transform);
				if (((UnitType?)resourceSetting.CostumeModelUnit).HasValue)
				{
					MasterCostume3DModel masterCostume3DModel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DModel(resource.resourceId, ((UnitType?)resourceSetting.CostumeModelUnit).Value);
					if (masterCostume3DModel != null)
					{
						if (string.IsNullOrEmpty(masterCostume3DModel.thumbnailAssetbundleName))
						{
							uIPartsItemThumbnail.Setup(resource);
						}
						else
						{
							uIPartsItemThumbnail.Setup(masterCostume3DModel);
						}
					}
					else
					{
						uIPartsItemThumbnail.Setup(resource);
					}
				}
				else
				{
					uIPartsItemThumbnail.Setup(resource);
				}
				uIPartsItemThumbnail.Interactable = false;
				uIPartsThumbnail = uIPartsItemThumbnail;
				IL_0584:
				if (uIPartsThumbnail != null)
				{
					uIPartsThumbnail.SetSize(thumbnailSize);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				uIPartsThumbnail = null;
			}
			return uIPartsThumbnail;
		}

		public static UIPartsThumbnail CreateThumbnail(ResourceBoxDetail detail, global::UnityEngine.Transform transform, UIPartsThumbnail.Size thumbnailSize = UIPartsThumbnail.Size.L)
		{
			return CreateThumbnail(new UserResource(resourceType: detail.ResourceType, id: detail.resourceId, level: detail.resourceLevel, amount: detail.resourceQuantity), transform, thumbnailSize);
		}

		public static UIPartsThumbnail CreateThumbnail(string assetBundleName, string fileName, global::UnityEngine.Transform transform, UIPartsThumbnail.Size thumbnailSize = UIPartsThumbnail.Size.L)
		{
			UIPartsItemThumbnail uIPartsItemThumbnail = global::CP.GameObjectUtility.Instantiate<UIPartsItemThumbnail>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/UIPartsItemThumbnail"), transform);
			uIPartsItemThumbnail.Setup(assetBundleName, fileName);
			uIPartsItemThumbnail.Interactable = false;
			return uIPartsItemThumbnail;
		}

		public static UIPartsThumbnail CreateThumbnail(MasterResourceBox box, global::UnityEngine.Transform transform, UIPartsThumbnail.Size thumbnailSize = UIPartsThumbnail.Size.L)
		{
			UIPartsItemThumbnail uIPartsItemThumbnail = global::CP.GameObjectUtility.Instantiate<UIPartsItemThumbnail>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/UIPartsItemThumbnail"), transform);
			uIPartsItemThumbnail.Setup(box.assetbundleName);
			return uIPartsItemThumbnail;
		}

		

		

		private static global::System.Collections.Generic.HashSet<int> CreateOwnedBlueprintIdSet()
		{
			global::Sekai.ApiData.UserMysekaiBlueprint[] userMysekaiBlueprints = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiBlueprints;
			global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
			if (userMysekaiBlueprints != null)
			{
				if (userMysekaiBlueprints.Length < 1)
				{
					return hashSet;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					bool flag = hashSet.Add(userMysekaiBlueprints[(nint)num].mysekaiBlueprintId);
					if (num2 + 1 >= userMysekaiBlueprints.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				return hashSet;
			}
			return hashSet;
		}

		

		

		

		

		

		private static bool IsLimitedTermBlueprintShownOnNormalTab(global::Sekai.ApiData.MasterMysekaiBlueprint masterBlueprint)
		{
			
		 return default; }

		

		

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> ToUserResources(global::Sekai.ApiData.UserMysekaiMusicRecord[] userResources)
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> masterMusicAllMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAllMap();
			if (userResources.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiMusicRecord userMysekaiMusicRecord = userResources[(nint)num];
					global::Sekai.ApiData.MasterMysekaiMusicRecord masterMysekaiMusicRecord = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMusicRecord(userMysekaiMusicRecord.mysekaiMusicRecordId);
					string formatMessage;
					if (masterMysekaiMusicRecord != null)
					{
						
					}
					else
					{
						formatMessage = $"楽曲マスタが見つかりません。楽曲ID: {userMysekaiMusicRecord.mysekaiMusicRecordId}";
						goto IL_0302;
					}
					IL_031e:
					if (num2 + 1 >= userResources.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
					continue;
					IL_0302:
					global::CP.LogUtility.LogError(formatMessage);
					goto IL_031e;
				}
			}
			return list;
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> ToUserResources(global::System.Collections.Generic.IEnumerable<global::Sekai.CustomProfile.UserCustomProfileResource> userResources)
		{
			return (from v in userResources
				where v.ResourceType == Sekai.CustomProfile.ResourceType.collection
				select new UserResource
				{
					resourceId = v.customProfileResourceId,
					resourceType = "custom_profile_collection_resource",
					resourceLevel = 0,
					quantity = v.quantity
				}).ToList();
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> ToUserResources(global::System.Collections.Generic.IEnumerable<global::Sekai.UserPenlight> userResources)
		{
			return userResources.Select((UserPenlight v) => new UserResource
			{
				resourceId = v.penlightId,
				resourceType = "penlight",
				resourceLevel = 0,
				quantity = 0
			}).ToList();
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> ToUserResources(UserCardList userResources)
		{
			return userResources.userCards.Select((UserCard v) => new UserResource
			{
				resourceId = v.cardId,
				resourceType = "card",
				resourceLevel = 1,
				quantity = 1
			}).ToList();
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> ToUserResources(global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor> userHonors, global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonor> userBondsHonors)
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			UserResourceAddHonor(userHonors, list);
			UserResourceAddBondsHonor(userBondsHonors, list);
			return list;
		}

		private static void UserResourceAddHonor(global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor> userHonors, global::System.Collections.Generic.List<global::Sekai.UserResource> userResources)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor> masterHonors = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorMap();
			foreach (MasterHonorGroup value in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorGroupAll().Values)
			{
				MasterHonorGroup group = value;
				if (!(group.honorType == "achievement") && !(group.honorType == "event"))
				{
					
					continue;
				}
				using global::System.Collections.Generic.IEnumerator<global::Sekai.UserHonor> enumerator2 = userHonors.Values.Where((UserHonor honor) =>
				{
					if (masterHonors.ContainsKey(honor.honorId))
					{
						MasterHonor masterHonor = masterHonors[honor.honorId];
						MasterHonorGroup masterHonorGroup = group;
						return masterHonor.groupId == masterHonorGroup.id;
					}
					return false;
				}).GetEnumerator();
				while (enumerator2.MoveNext())
				{
					AddHonor(userResources, masterHonors, enumerator2.Current);
				}
			}
		}

		private static void AddHonor(global::System.Collections.Generic.List<global::Sekai.UserResource> userResources, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor> masterHonors, UserHonor honor)
		{
			if (honor != null)
			{
				UserResource userResource = new UserResource();
				userResource.resourceId = masterHonors[honor.honorId].id;
				userResource.resourceType = "honor";
				userResource.resourceLevel = honor.level;
				userResource.quantity = 1;
				userResources.Add(userResource);
			}
		}

		private static void UserResourceAddBondsHonor(global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonor> userBondsHonors, global::System.Collections.Generic.List<global::Sekai.UserResource> userResources)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonor> masterBondsHonors = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.bondsHonors;
			foreach (global::System.Linq.IGrouping<int, global::Sekai.UserBondsHonor> item in from bondsHonor in userBondsHonors.Values
				group bondsHonor by masterBondsHonors[bondsHonor.bondsHonorId].bondsGroupId)
			{
				UserBondsHonor userBondsHonor = item.OrderByDescending((UserBondsHonor bondsHonor) => bondsHonor.level).FirstOrDefault();
				if (userBondsHonor != null)
				{
					UserResource userResource = new UserResource();
					userResource.resourceId = masterBondsHonors[userBondsHonor.bondsHonorId].id;
					userResource.resourceType = "bonds_honor";
					userResource.resourceLevel = userBondsHonor.level;
					userResource.quantity = 1;
					userResources.Add(userResource);
				}
			}
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> ToUserResources(global::Sekai.ApiData.UserMysekaiFixture[] userResources)
		{
			return userResources.Select((global::Sekai.ApiData.UserMysekaiFixture v) => new UserResource
			{
				resourceId = v.mysekaiFixtureId,
				resourceType = "mysekai_fixture",
				quantity = v.quantity
			}).ToList();
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> ToUserResources(global::Sekai.ApiData.UserMysekaiMaterial[] userResources)
		{
			return userResources.Select((global::Sekai.ApiData.UserMysekaiMaterial v) => new UserResource
			{
				resourceId = v.mysekaiMaterialId,
				resourceType = "mysekai_material",
				quantity = v.quantity
			}).ToList();
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> ToUserResources(global::Sekai.ApiData.UserMysekaiItem[] userResources)
		{
			return userResources.Select((global::Sekai.ApiData.UserMysekaiItem v) => new UserResource
			{
				resourceId = v.mysekaiItemId,
				resourceType = "mysekai_item",
				quantity = v.quantity
			}).ToList();
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> ToUserResources(global::Sekai.ApiData.UserMysekaiTool[] userResources)
		{
			return userResources.Select((global::Sekai.ApiData.UserMysekaiTool v) => new UserResource
			{
				resourceId = v.mysekaiToolId,
				resourceType = "mysekai_tool",
				quantity = v.quantity
			}).ToList();
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> ToUserResources(UserAvatarCostume[] userResources)
		{
			return userResources.Select((UserAvatarCostume v) => new UserResource
			{
				resourceId = v.avatarCostumeId,
				resourceType = "avatar_costume",
				quantity = 1
			}).ToList();
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> ToUserResources(UserAvatarCoordinate[] userResources)
		{
			return userResources.Select((UserAvatarCoordinate v) => new UserResource
			{
				resourceId = v.avatarCoordinateId,
				resourceType = "avatar_coordinate",
				quantity = 1
			}).ToList();
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> ToUserResources(UserAvatarAccessory[] userResources)
		{
			return userResources.Select((UserAvatarAccessory v) => new UserResource
			{
				resourceId = v.avatarAccessoryId,
				resourceType = "avatar_accessory",
				quantity = 1
			}).ToList();
		}
	}
}
