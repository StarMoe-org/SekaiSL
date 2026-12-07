using System;
using System.Collections.Generic;
using CP;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.CustomProfile;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai.Utility
{
	public static class ResourceBoxUtility
	{
		public static global::Sekai.UIPartsThumbnail CreateThumbnail(global::Sekai.UserResource resource, global::UnityEngine.Transform transform, global::Sekai.UIPartsThumbnail.Size thumbnailSize = global::Sekai.UIPartsThumbnail.Size.L, global::Sekai.UserResourceFactory.ResourceSetting.Setting resourceSetting = default(global::Sekai.UserResourceFactory.ResourceSetting.Setting))
		{
			return global::Sekai.UserResourceFactory.CreateThumbnail(resource, transform, thumbnailSize, resourceSetting);
		}

		public static global::Sekai.UIPartsThumbnail CreateThumbnail(global::Sekai.ResourceBoxDetail detail, global::UnityEngine.Transform transform, global::Sekai.UIPartsThumbnail.Size thumbnailSize = global::Sekai.UIPartsThumbnail.Size.L)
		{
			return global::Sekai.UserResourceFactory.CreateThumbnail(detail, transform, thumbnailSize);
		}

		public static global::Sekai.UIPartsThumbnail CreateThumbnail(string assetBundleName, string fileName, global::UnityEngine.Transform transform, global::Sekai.UIPartsThumbnail.Size thumbnailSize = global::Sekai.UIPartsThumbnail.Size.L)
		{
			return global::Sekai.UserResourceFactory.CreateThumbnail(assetBundleName, fileName, transform, thumbnailSize);
		}

		public static global::Sekai.UIPartsThumbnail CreateThumbnail(global::Sekai.MasterResourceBox box, global::UnityEngine.Transform transform, global::Sekai.UIPartsThumbnail.Size thumbnailSize = global::Sekai.UIPartsThumbnail.Size.L)
		{
			return global::Sekai.UserResourceFactory.CreateThumbnail(box, transform, thumbnailSize);
		}

		public static void CreateCostumeThumbnail(int costume3dID, global::UnityEngine.RectTransform createRoot, global::Sekai.UserResourceFactory.ResourceSetting.Setting setting, global::UnityEngine.Vector2 thumbnailSize)
		{
			global::Sekai.UserResourceFactory.CreateThumbnail(new global::Sekai.UserResource(costume3dID, "costume_3d", 1, 1), createRoot, global::Sekai.UIPartsThumbnail.Size.L, setting).SetSizeDelta(thumbnailSize);
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> GetResources(int resourceBoxId, string purpose)
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			global::Sekai.MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox(purpose, resourceBoxId);
			if (masterResourceBox != null)
			{
				if (!masterResourceBox.IsExistDetails())
				{
					return list;
				}
				global::Sekai.ResourceBoxDetail[] details = masterResourceBox.details;
				if (details.Length < 1)
				{
					return list;
				}
				long num = 0L;
				while (true)
				{
					list.Add(new global::Sekai.UserResource(details[(nint)num]));
					if (num + 1L >= details.Length)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> GetResourcesByViewType(int resourceBoxId, string purpose)
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			global::Sekai.MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox(purpose, resourceBoxId);
			if (masterResourceBox != null)
			{
				if (!masterResourceBox.IsExistDetails())
				{
					return list;
				}
				if (masterResourceBox.resourceBoxType == "expand")
				{
					global::Sekai.ResourceBoxDetail[] details = masterResourceBox.details;
					if (details.Length < 1)
					{
						return list;
					}
					long num = 0L;
					while (true)
					{
						list.Add(new global::Sekai.UserResource(details[(nint)num]));
						if (num + 1L >= details.Length)
						{
							break;
						}
						num++;
					}
				}
				else
				{
					list.Add(new global::Sekai.UserResource(masterResourceBox.id, masterResourceBox.resourceBoxType, 0, 0));
				}
			}
			return list;
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> GetResources(int resourceBoxId, string purpose, int exchangeCount)
		{
			return GetResources(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox(purpose, resourceBoxId), exchangeCount);
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserResource> GetResources(global::Sekai.MasterResourceBox box, int exchangeCount)
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			if (box != null)
			{
				if (!box.IsExistDetails())
				{
					return list;
				}
				global::Sekai.ResourceBoxDetail[] details = box.details;
				if (details.Length < 1)
				{
					return list;
				}
				long num = 0L;
				while (true)
				{
					list.Add(new global::Sekai.UserResource(details[(nint)num], exchangeCount));
					if (num + 1L >= details.Length)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		public static string GetResourceName(global::Sekai.UserResource resource, bool useFreeJewelText = false)
		{
			if (resource.resourceType == "honor_background")
			{
				return string.Format(global::Sekai.WordingManager.Get("WORD_HONOR_BG_GET_HOLDER"), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorBackground(resource.resourceId).name);
			}
			if (resource.resourceType == "honor_word")
			{
				return string.Format(global::Sekai.WordingManager.Get("WORD_HONOR_WORD_GET_HOLDER"), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorWord(resource.resourceId).name);
			}
			string text = GetResourceName(resource.resourceId, resource.ResourceType, useFreeJewelText);
			if (resource.resourceType == "honor")
			{
				
			}
			if (resource.resourceType == "bonds_honor")
			{
				
			}
			return text;
		}

		public static string GetResourceName(int resourceId, Sekai.Constants.ResourceType resourceType, bool useFreeJewelText = false)
		{
			string empty = default;
			string text;
			global::Sekai.MasterVirtualItem masterVirtualItem;
			global::Sekai.ApiData.MasterMysekaiTool mysekaiTool;
			global::Sekai.ApiData.MasterMysekaiItem mysekaiItem;
			global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial;
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture;
			global::Sekai.ApiData.MasterVirtualLiveTransitionItem masterVirtualLiveTransitionItem;
			global::Sekai.ApiData.MasterPlayerFrameGroup masterPlayerFrameGroup;
			global::Sekai.ApiData.MasterSerialCodeItem serialCodeItem;
			global::Sekai.MasterVirtualLivePamphlet masterVirtualLivePamphlet;
			global::Sekai.MasterStreamingLiveTicket streamingLiveTicket;
			global::Sekai.CustomProfile.MasterResource masterResource;
			global::Sekai.MasterEventItem masterEventItem;
			global::Sekai.MasterPenlight masterPenlight;
			global::Sekai.MasterAvatarCoordinate masterAvatarCoordinate;
			global::Sekai.MasterAvatarMotion masterAvatarMotion;
			global::Sekai.MasterAvatarAccessory masterAvatarAccessory;
			global::Sekai.MasterAvatarCostume masterAvatarCostume;
			global::Sekai.MasterGachaTicket gachaTicket;
			global::Sekai.MasterGachaCeilItem masterGachaCeilItem;
			global::Sekai.MasterBoostItem masterBoostItem;
			global::Sekai.MasterStamp masterStamp;
			global::Sekai.MasterSkillPracticeTicket masterSkillPracticeTicket;
			global::Sekai.MasterPracticeTicket masterPracticeTicket;
			global::Sekai.MasterCostume3D masterCostume3D;
			global::Sekai.MasterMusic music;
			global::Sekai.MasterAreaItem masterAreaItem;
			try
			{
				int resourceId2 = resourceId;
				empty = string.Empty;
				if (resourceType > Sekai.Constants.ResourceType.boost_present)
				{
					switch (resourceType)
					{
					default:
						text = empty;
						goto end_IL_000f;
					case Sekai.Constants.ResourceType.another_cut_in:
					{
						global::Sekai.MasterAnother3dmvCutIn another3DMVCutIn = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAnother3DMVCutIn(resourceId2);
						if (another3DMVCutIn == null)
						{
							text = empty;
						}
						else
						{
							global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(another3DMVCutIn.musicId);
							if (masterMusicAll == null)
							{
								text = empty;
							}
							else
							{
								global::Sekai.MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(another3DMVCutIn.cardId);
								if (masterCard == null)
								{
									text = empty;
								}
								else
								{
									global::Sekai.MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId);
									text = ((masterGameCharacter != null) ? global::Sekai.WordingManager.GetFormat("WORD_3DMV_ANOTHER_CUT_IN", masterGameCharacter.givenName, masterMusicAll.music.title) : empty);
								}
							}
						}
						goto end_IL_000f;
					}
					case Sekai.Constants.ResourceType.total_power:
						text = string.Format(global::Sekai.WordingManager.Get("WORD_TOTAL_POWER_CARD_BASE_TOTAL_POWER_PLUS"), resourceId2);
						goto end_IL_000f;
					case Sekai.Constants.ResourceType.master_lesson:
						break;
					}
				}
				else
				{
					if ((uint)resourceType <= 50u)
					{
						switch (resourceType)
						{
						case Sekai.Constants.ResourceType.music_vocal:
							text = empty;
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.avatar_skin_color:
							text = empty;
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.colorful_pass:
							text = empty;
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.colorful_pass_v2:
							text = empty;
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.live_mission_pass:
							text = empty;
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.paid_virtual_live:
							text = empty;
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.colorful_pass_benefit:
							text = empty;
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.music_variant:
							text = empty;
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.mysekai_photo_film:
							text = empty;
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.mysekai_photo:
							text = empty;
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.honor_background:
							text = empty;
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.honor_word:
							text = empty;
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.virtual_item:
							masterVirtualItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterVirtualItem(resourceId2);
							goto IL_0f42;
						case Sekai.Constants.ResourceType.mysekai_music_record:
							try
							{
								text = string.Empty; // SekaiMV: MySekai cropped (same value as the catch branch)
							}
							catch (global::System.Exception exception)
							{
								global::CP.LogUtility.LogException(exception);
								text = string.Empty;
							}
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.mysekai_tool:
							mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(resourceId2);
							goto IL_0f7b;
						case Sekai.Constants.ResourceType.mysekai_item:
							mysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(resourceId2);
							goto IL_0f8e;
						case Sekai.Constants.ResourceType.mysekai_material:
							masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(resourceId2);
							goto IL_0fa1;
						case Sekai.Constants.ResourceType.mysekai_blueprint:
							text = string.Empty; // SekaiMV: MySekai cropped (same value as the catch branch)
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.mysekai_fixture:
							masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(resourceId2);
							goto IL_0fba;
						case Sekai.Constants.ResourceType.virtual_live_transition_item:
							masterVirtualLiveTransitionItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterVirtualLiveTransitionItem(resourceId2);
							goto IL_0fed;
						case Sekai.Constants.ResourceType.player_frame:
						{
							global::Sekai.ApiData.MasterPlayerFrame masterPlayerFrame = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPlayerFrame(resourceId2);
							if (masterPlayerFrame != null)
							{
								masterPlayerFrameGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPlayerFrameGroup(masterPlayerFrame.playerFrameGroupId);
								goto IL_101b;
							}
							text = empty;
							goto end_IL_000f;
						}
						case Sekai.Constants.ResourceType.serial_code_item:
							serialCodeItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetSerialCodeItem(resourceId2);
							goto IL_1049;
						case Sekai.Constants.ResourceType.character_rank_exp:
							text = string.Format(global::Sekai.WordingManager.Get("WORD_CHARACTER_RANKUP_EXP_PLUS"), resourceId2);
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.bonds_honor_word:
						{
							global::Sekai.MasterBondsHonorWord masterBondsHonorWord = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonorWord(resourceId2);
							text = ((masterBondsHonorWord != null) ? string.Format(global::Sekai.WordingManager.Get("WORD_HONOR_WORD_GET_HOLDER"), masterBondsHonorWord.name) : empty);
							goto end_IL_000f;
						}
						case Sekai.Constants.ResourceType.bonds_honor:
						{
							global::Sekai.MasterBondsHonor masterBondsHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonor(resourceId2);
							text = ((masterBondsHonor != null) ? string.Format(global::Sekai.WordingManager.Get("WORD_HONOR_GET_HOLDER"), masterBondsHonor.name) : empty);
							goto end_IL_000f;
						}
						case Sekai.Constants.ResourceType.virtual_live_pamphlet:
							masterVirtualLivePamphlet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterVirtualLivePamphlet(resourceId2);
							goto IL_1091;
						case Sekai.Constants.ResourceType.virtual_live_ticket:
							streamingLiveTicket = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetStreamingLiveTicket(resourceId2);
							goto IL_10c7;
						case Sekai.Constants.ResourceType.custom_profile_collection_resource:
							masterResource = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable[Sekai.CustomProfile.ResourceType.collection].FirstOrDefault((global::Sekai.CustomProfile.MasterResource i) => i.id == resourceId2);
							goto IL_10f5;
						case Sekai.Constants.ResourceType.live_point:
							text = global::Sekai.WordingManager.Get("WORD_LIVE_POINT");
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.event_item:
							masterEventItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventItem(resourceId2);
							goto IL_1129;
						case Sekai.Constants.ResourceType.penlight:
							masterPenlight = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlight(resourceId2);
							goto IL_1168;
						case Sekai.Constants.ResourceType.avatar_coordinate:
							masterAvatarCoordinate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCoordinate(resourceId2);
							goto IL_119b;
						case Sekai.Constants.ResourceType.avatar_motion:
							masterAvatarMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(resourceId2);
							goto IL_11c9;
						case Sekai.Constants.ResourceType.avatar_accessory:
							masterAvatarAccessory = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarAccessory(resourceId2);
							goto IL_11fc;
						case Sekai.Constants.ResourceType.avatar_costume:
							masterAvatarCostume = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCostume(resourceId2);
							goto IL_122f;
						case Sekai.Constants.ResourceType.honor:
						{
							global::Sekai.MasterHonor masterHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(resourceId2);
							text = ((masterHonor != null) ? string.Format("{0}「{1}」", global::Sekai.WordingManager.Get("WORD_HONOR"), masterHonor.name) : empty);
							goto end_IL_000f;
						}
						case Sekai.Constants.ResourceType.gacha_ticket:
							gachaTicket = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetGachaTicket(resourceId2);
							goto IL_1263;
						case Sekai.Constants.ResourceType.gacha_ceil_item:
							masterGachaCeilItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGachaCeilItem(resourceId2);
							goto IL_1291;
						case Sekai.Constants.ResourceType.boost_item:
							masterBoostItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBoostItem(resourceId2);
							goto IL_12ef;
						case Sekai.Constants.ResourceType.stamp:
							masterStamp = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(resourceId2);
							goto IL_134d;
						case Sekai.Constants.ResourceType.skill_practice_ticket:
							masterSkillPracticeTicket = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSkillPracticeTicket(resourceId2);
							goto IL_13b7;
						case Sekai.Constants.ResourceType.practice_ticket:
							masterPracticeTicket = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPracticeTicket(resourceId2);
							goto IL_13e5;
						case Sekai.Constants.ResourceType.costume_3d:
							masterCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(resourceId2);
							goto IL_1413;
						case Sekai.Constants.ResourceType.card:
						{
							global::Sekai.MasterCard masterCard2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(resourceId2);
							if (masterCard2 == null)
							{
								text = empty;
							}
							else
							{
								global::Sekai.MasterGameCharacter masterGameCharacter2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard2.characterId);
								text = ((masterGameCharacter2 != null) ? ("[" + masterCard2.prefix + "] " + masterGameCharacter2.FullName) : empty);
							}
							goto end_IL_000f;
						}
						case Sekai.Constants.ResourceType.paid_jewel:
							text = global::Sekai.WordingManager.Get("WORD_PAID_JEWEL");
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.jewel:
							text = ((!useFreeJewelText) ? global::Sekai.WordingManager.Get("WORD_JEWEL") : global::Sekai.WordingManager.Get("WORD_FREE_JEWEL"));
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.music:
						{
							global::Sekai.MasterMusicAll masterMusicAll2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(resourceId2);
							if (masterMusicAll2 != null)
							{
								music = masterMusicAll2.music;
								goto IL_1458;
							}
							text = empty;
							goto end_IL_000f;
						}
						case Sekai.Constants.ResourceType.area_item:
							masterAreaItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaItem(resourceId2);
							goto IL_146b;
						case Sekai.Constants.ResourceType.virtual_coin:
							text = global::Sekai.WordingManager.Get("WORD_VIRTUAL_COIN");
							goto end_IL_000f;
						default:
							text = global::Sekai.WordingManager.Get("WORD_COIN");
							goto end_IL_000f;
						case Sekai.Constants.ResourceType.material:
							break;
						}
						goto IL_0e6b;
					}
					text = empty;
					goto end_IL_000f;
				}
				IL_0e6b:
				global::Sekai.MasterMaterial masterMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMaterial(resourceId2);
				if (masterMaterial == null)
				{
					text = empty;
				}
				else
				{
					global::Sekai.MaterialType materialType = masterMaterial.MaterialType;
					text = masterMaterial.name;
					if (materialType == global::Sekai.MaterialType.vocal_card_ticket)
					{
						text = text.Replace("\n", string.Empty).Replace(" ", "\u00a0");
					}
				}
				end_IL_000f:;
			}
			catch (global::System.Exception exception2)
			{
				global::CP.LogUtility.LogException(exception2);
				text = empty;
			}
			return text;
			IL_146b:
			if (masterAreaItem == null)
			{
				text = empty;
				return text;
			}
			text = masterAreaItem.name;
			return text;
			IL_1458:
			text = music.title;
			return text;
			IL_1413:
			text = ((masterCostume3D != null) ? masterCostume3D.name : empty);
			return text;
			IL_0f42:
			text = ((masterVirtualItem != null) ? masterVirtualItem.name : empty);
			return text;
			IL_0f7b:
			text = mysekaiTool.name;
			return text;
			IL_13e5:
			if (masterPracticeTicket == null)
			{
				text = empty;
				return text;
			}
			text = masterPracticeTicket.name;
			return text;
			IL_0f8e:
			text = mysekaiItem.name;
			return text;
			IL_13b7:
			if (masterSkillPracticeTicket == null)
			{
				text = empty;
				return text;
			}
			text = masterSkillPracticeTicket.name;
			return text;
			IL_0fa1:
			text = masterMysekaiMaterial.name;
			return text;
			IL_134d:
			if (masterStamp == null)
			{
				text = string.Empty;
			}
			else
			{
				text = masterStamp.name;
				if (text == null)
				{
					text = string.Empty;
				}
			}
			return text;
			IL_1091:
			text = masterVirtualLivePamphlet?.name;
			return text;
			IL_0fba:
			text = ((masterFixture != null) ? masterFixture.name : empty);
			return text;
			IL_11c9:
			text = ((masterAvatarMotion != null) ? masterAvatarMotion.name : empty);
			return text;
			IL_12ef:
			if (masterBoostItem == null)
			{
				text = string.Empty;
			}
			else
			{
				text = masterBoostItem.name;
				if (text == null)
				{
					text = string.Empty;
				}
			}
			return text;
			IL_0fed:
			if (masterVirtualLiveTransitionItem == null)
			{
				text = empty;
				return text;
			}
			text = masterVirtualLiveTransitionItem.name;
			return text;
			IL_1291:
			if (masterGachaCeilItem == null)
			{
				text = string.Empty;
			}
			else
			{
				text = masterGachaCeilItem.name;
				if (text == null)
				{
					text = string.Empty;
				}
			}
			return text;
			IL_101b:
			if (masterPlayerFrameGroup == null)
			{
				text = empty;
				return text;
			}
			text = masterPlayerFrameGroup.name;
			return text;
			IL_1129:
			if (masterEventItem == null)
			{
				text = null;
				return text;
			}
			text = masterEventItem.name;
			return text;
			IL_119b:
			if (masterAvatarCoordinate == null)
			{
				text = empty;
				return text;
			}
			text = masterAvatarCoordinate.name;
			return text;
			IL_1263:
			if (gachaTicket == null)
			{
				text = empty;
				return text;
			}
			text = gachaTicket.name;
			return text;
			IL_1168:
			text = ((masterPenlight != null) ? masterPenlight.name : empty);
			return text;
			IL_122f:
			if (masterAvatarCostume == null)
			{
				text = empty;
				return text;
			}
			text = masterAvatarCostume.name;
			return text;
			IL_1049:
			text = serialCodeItem?.name;
			return text;
			IL_11fc:
			text = ((masterAvatarAccessory != null) ? masterAvatarAccessory.name : empty);
			return text;
			IL_10c7:
			if (streamingLiveTicket == null)
			{
				text = null;
				return text;
			}
			text = streamingLiveTicket.name;
			return text;
			IL_10f5:
			if (masterResource == null)
			{
				text = null;
				return text;
			}
			text = masterResource.name;
			return text;
		}

		public static string GetResourceDescription(global::Sekai.UserResource resource)
		{
			return GetResourceDescription(resource.resourceId, resource.ResourceType);
		}

		public static string GetResourceDescription(int resourceId, Sekai.Constants.ResourceType resourceType)
		{
			string empty = default;
			global::Sekai.MasterBoostItem masterBoostItem;
			global::Sekai.ApiData.MasterMysekaiTool mysekaiTool;
			try
			{
				empty = string.Empty;
				if (resourceType <= Sekai.Constants.ResourceType.mysekai_blueprint)
				{
					if ((uint)resourceType > 13u)
					{
						return empty;
					}
					switch (resourceType)
					{
					case Sekai.Constants.ResourceType.area_item:
						return empty;
					case Sekai.Constants.ResourceType.music:
						return empty;
					case Sekai.Constants.ResourceType.music_vocal:
						return empty;
					case Sekai.Constants.ResourceType.jewel:
						return empty;
					case Sekai.Constants.ResourceType.paid_jewel:
						return empty;
					case Sekai.Constants.ResourceType.card:
						return empty;
					case Sekai.Constants.ResourceType.costume_3d:
						return empty;
					case Sekai.Constants.ResourceType.stamp:
						return empty;
					case Sekai.Constants.ResourceType.boost_item:
						masterBoostItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBoostItem(resourceId);
						break;
					case Sekai.Constants.ResourceType.skill_practice_ticket:
						return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSkillPracticeTicket(resourceId).flavorText;
					case Sekai.Constants.ResourceType.practice_ticket:
						return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPracticeTicket(resourceId).flavorText;
					case Sekai.Constants.ResourceType.material:
					{
						global::Sekai.MasterMaterialModel masterMaterialModel = new global::Sekai.MasterMaterialModel(resourceId);
						if (masterMaterialModel.IsPassChangeTextTime(global::Sekai.TimeUtility.GetCurrentTimestamp()))
						{
							return masterMaterialModel.FlavorText2;
						}
						return masterMaterialModel.FlavorText;
					}
					case Sekai.Constants.ResourceType.virtual_coin:
						return global::Sekai.WordingManager.Get("MSG_VIRTUAL_COIN_DESCRIPTION");
					default:
						return global::Sekai.WordingManager.Get("MSG_COIN_DESCRIPTION");
					}
					goto IL_034d;
				}
				switch (resourceType)
				{
				default:
					return empty;
				case Sekai.Constants.ResourceType.mysekai_tool:
					mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(resourceId);
					break;
				case Sekai.Constants.ResourceType.mysekai_item:
					return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(resourceId).description;
				case Sekai.Constants.ResourceType.mysekai_material:
					return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(resourceId).description;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return empty;
			}
			return mysekaiTool.description;
			IL_034d:
			return masterBoostItem.flavorText;
		}
	}
}
