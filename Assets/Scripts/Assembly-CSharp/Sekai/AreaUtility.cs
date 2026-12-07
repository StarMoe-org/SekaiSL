using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public static class AreaUtility
	{
		private static readonly global::System.Collections.Generic.Dictionary<int, bool> areaEvolvedSnapshotMap = new global::System.Collections.Generic.Dictionary<int, bool>();

		public static int BootAreaId => 1;

		private static global::System.Collections.Generic.List<global::Sekai.MasterArea> GetAvailableAreaOf(string areaType)
		{
			MasterArea[] array = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaMap().Values.Where((MasterArea x) => x.areaType == areaType).ToArray();
			global::System.Collections.Generic.List<global::Sekai.MasterArea> list = new global::System.Collections.Generic.List<global::Sekai.MasterArea>(array.Length);
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					MasterArea masterArea = array[(nint)num];
					if (masterArea.isBaseArea)
					{
						long startAt = masterArea.startAt;
						if (startAt < 1L)
						{
							list.Add(masterArea);
							goto IL_01d5;
						}
						long endAt = masterArea.endAt;
						if (endAt >= 1L)
						{
							if (TimeUtility.IsWithinCurrentTime(startAt, endAt))
							{
								list.Add(masterArea);
							}
						}
						else if (TimeUtility.IsPassedCurrentTime(startAt))
						{
							list.Add(masterArea);
						}
					}
					IL_01d5:
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			list.Sort((MasterArea a, MasterArea b) => a.seq - b.seq);
			return list;
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterArea> GetAvailableAreaOf(string areaType, AreaTimeType areaTimeType)
		{
			return (from x in GetAvailableAreaOf(areaType)
				where CanExistArea(x.id, areaTimeType)
				select x).ToList();
		}

		public static bool IsLimitedArea(MasterAreaModel area)
		{
			if (area.AdditionalAreaType == AdditionalAreaType.out_of_ring)
			{
				return true;
			}
			return area.IsLimitedArea;
		}

		public static bool IsLimitedArea(int areaId)
		{
			MasterArea masterArea = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(areaId);
			if (masterArea != null)
			{
				return IsLimitedArea(new MasterAreaModel(masterArea));
			}
			return false;
		}

		public static string GetAssetBundleName(MasterArea area)
		{
			return AssetBundleNames.GetWorldMapContentName((!IsLimitedArea(new MasterAreaModel(area))) ? "normal" : ("collaboration/" + area.assetbundleName));
		}

		public static bool IsShopReleased(MasterShop shop)
		{
			if (shop != null)
			{
				MasterReleaseCondition masterReleaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(shop.releaseConditionId);
				if (masterReleaseCondition != null)
				{
					return masterReleaseCondition.ReleaseConditionType switch
					{
						ReleaseConditionType.none => true, 
						ReleaseConditionType.user_rank => global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.rank >= masterReleaseCondition.releaseConditionTypeLevel, 
						_ => ReleaseConditionUtility.IsClearOrReleasedByDate(shop.releaseConditionId), 
					};
				}
				return true;
			}
			return false;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> IsExistsUnreadHistory(int shopId, bool async)
		{
			int index = 0;
			ReadHistoryData readHistory = ReadHistoryData.LoadFromStorage();
			MasterShop masterShop = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShop(shopId);
			bool result;
			if (masterShop != null)
			{
				bool existsUnreadHistory = false;
				string shopType = masterShop.shopType;
				switch (shopType)
				{
				case "stamp":
				{
					long currentAt = TimeUtility.GetCurrentTimestamp();
					UserShopItem[] userShopItems = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetShop(shopId).userShopItems;
					int num = 0;
					int num6 = 0;
					long num7 = 0L;
					while (true)
					{
						UserShopItem[] array2 = userShopItems;
						if (num6 >= array2.Length)
						{
							break;
						}
						UserShopItem userShopItem = array2[(nint)num7];
						if (userShopItem.status == "sale")
						{
							MasterShopItem masterShopItem2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopItem(shopId, userShopItem.shopItemId);
							if (TimeUtility.IsWithinTime(currentAt, masterShopItem2.startAt, masterShopItem2.endAt))
							{
								MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("shop_item", masterShopItem2.resourceBoxId);
								if (masterResourceBox.IsExistDetails())
								{
									ResourceBoxDetail resourceBoxDetail = masterResourceBox.details[0];
									MasterStamp masterStamp = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(resourceBoxDetail.resourceId);
									if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetStamp(masterStamp.id) == null && !readHistory.ShopItemIds.Contains(masterShopItem2.id))
									{
										existsUnreadHistory = true;
										break;
									}
								}
							}
						}
						if (async)
						{
							int num8 = index;
							index = num8 + 1;
							if ((((num8 & 0x1FF) + 1) & 0x1FF) == 0)
							{
								await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1);
							}
						}
						int num9 = num;
						num = num9 + 1;
						num6 = num9 + 1;
						num7 = (uint)(num9 + 1);
					}
					break;
				}
				default:
					_ = shopType == "live_costume";
					break;
				case "music":
				case "music_vocal":
				{
					long currentAt = TimeUtility.GetCurrentTimestamp();
					MasterShopItem[] masterShopItems = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopItems(shopId);
					int num = 0;
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						MasterShopItem[] array = masterShopItems;
						if (num2 >= array.Length)
						{
							break;
						}
						MasterShopItem masterShopItem = array[(nint)num3];
						if (TimeUtility.IsWithinTime(currentAt, masterShopItem.startAt, masterShopItem.endAt) && !readHistory.ShopItemIds.Contains(masterShopItem.id))
						{
							existsUnreadHistory = true;
							break;
						}
						if (async)
						{
							int num4 = index;
							index = num4 + 1;
							if ((((num4 & 0x1FF) + 1) & 0x1FF) == 0)
							{
								await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1);
							}
						}
						int num5 = num;
						num = num5 + 1;
						num2 = num5 + 1;
						num3 = (uint)(num5 + 1);
					}
					break;
				}
				}
				result = existsUnreadHistory;
			}
			else
			{
				result = false;
			}
			return result;
		}

		public static void TransitionMusicShop()
		{
			try
			{
				MasterShop masterShop = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopMap()?.Values.Where((MasterShop x) => x.shopType == "music").FirstOrDefault();
				ScreenManager.Instance.ClearScreenStack();
				ScreenManager.Instance.ChangeUIScreen(MenuScreenType.Home);
				
				
				
				
				int areaId = masterShop.areaId;
				int id = masterShop.id;
				{
					
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public static bool IsMatchAreaTimeType(MasterActionSet masterActionSet, AreaTimeType areaTimeType)
		{
			switch (areaTimeType)
			{
			case AreaTimeType.Current:
				return masterActionSet.isNextGrade;
			default:
				global::UnityEngine.Debug.LogError($"invalid area time type: {areaTimeType}");
				return false;
			case AreaTimeType.Memory:
				return !masterActionSet.isNextGrade;
			}
		}

		public static AreaTimeType GetCurrentAreaTimeType()
		{
			return (AreaTimeType)(ApplicationLocalSettings.LoadFromStorage()?.LastAreaTimeType ?? 1);
		}

		public static bool IsExistGroupArea(int areaGroupId)
		{
			return (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreas()
				where TimeUtility.IsPassedCurrentTime(x.startAt)
				select x.groupId).Count((int x) => areaGroupId == x) > 1;
		}

		public static bool IsExistAvailableGroupArea(int areaGroupId, AreaTimeType areaTimeType)
		{
			return (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreas()
				where CanDisplayArea(x.id, areaTimeType)
				select x).Count((MasterArea x) => x.groupId == areaGroupId) > 1;
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterArea> GetGroupAreas(int areaId)
		{
			int groupId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(areaId).groupId;
			return (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreas()
				where x.groupId == groupId && x.id != areaId
				select x).ToList();
		}

		public static bool CanDisplayArea(int areaId, AreaTimeType areaTimeType)
		{
			MasterArea masterArea = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(areaId);
			if (masterArea != null)
			{
				if (!IsValidPeriod(masterArea))
				{
					return false;
				}
				return (areaTimeType == AreaTimeType.Current) | (masterArea.DisplayTimelineType != DisplayTimelineType.next_grade);
			}
			return false;
		}

		public static bool CanExistArea(int areaId, AreaTimeType areaTimeType)
		{
			MasterArea masterArea = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(areaId);
			if (masterArea != null)
			{
				if (!IsValidPeriod(masterArea))
				{
					return false;
				}
				UserReleaseCondition releaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(masterArea.releaseConditionId);
				UserReleaseCondition releaseCondition2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(masterArea.releaseConditionId2);
				if (releaseCondition == null && releaseCondition2 == null)
				{
					return false;
				}
				return CheckDisplayTimeLineType(areaId, areaTimeType);
			}
			return false;
		}

		public static bool CheckDisplayTimeLineType(int areaId, AreaTimeType areaTimeType)
		{
			return (areaTimeType == AreaTimeType.Current) | (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(areaId).DisplayTimelineType != DisplayTimelineType.next_grade);
		}

		public static void CaptureAreaEvolvedSnapshot(int areaId, int displayedAreaId)
		{
			bool flag = areaEvolvedSnapshotMap.TryGetValue(displayedAreaId, out var value);
			areaEvolvedSnapshotMap.Clear();
			if (flag)
			{
				areaEvolvedSnapshotMap[displayedAreaId] = value;
			}
			MasterArea masterArea = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(areaId);
			if (masterArea != null)
			{
				areaEvolvedSnapshotMap[areaId] = IsAreaEvolvedNow(masterArea);
			}
		}

		public static void PruneAreaEvolvedSnapshot(int areaId)
		{
			bool flag = areaEvolvedSnapshotMap.TryGetValue(areaId, out var value);
			areaEvolvedSnapshotMap.Clear();
			if (!flag)
			{
				MasterArea masterArea = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(areaId);
				if (masterArea != null)
				{
					areaEvolvedSnapshotMap[areaId] = IsAreaEvolvedNow(masterArea);
				}
			}
			else
			{
				areaEvolvedSnapshotMap[areaId] = value;
			}
		}

		public static bool IsAreaEvolved(MasterArea area)
		{
			if (area != null)
			{
				if (areaEvolvedSnapshotMap.TryGetValue(area.id, out var value))
				{
					return value;
				}
				return IsAreaEvolvedNow(area);
			}
			return false;
		}

		public static bool IsAreaEvolved(int areaId)
		{
			if (areaEvolvedSnapshotMap.TryGetValue(areaId, out var value))
			{
				return value;
			}
			MasterArea masterArea = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(areaId);
			if (masterArea == null)
			{
				return false;
			}
			return IsAreaEvolvedNow(masterArea);
		}

		private static bool IsAreaEvolvedNow(MasterArea area)
		{
			int evolveReleaseConditionId = area.evolveReleaseConditionId1;
			if (evolveReleaseConditionId == 0 || !ReleaseConditionUtility.IsClearOrReleasedByDate(evolveReleaseConditionId))
			{
				int evolveReleaseConditionId2 = area.evolveReleaseConditionId2;
				if (evolveReleaseConditionId2 != 0)
				{
					if (ReleaseConditionUtility.IsClearOrReleasedByDate(evolveReleaseConditionId2))
					{
						return true;
					}
					return false;
				}
				return false;
			}
			return true;
		}

		public static string GetAreaName(MasterArea area)
		{
			if (area != null)
			{
				if (IsAreaEvolved(area))
				{
					if (string.IsNullOrEmpty(area.name2))
					{
						return area.name;
					}
					return area.name2;
				}
				return area.name;
			}
			return string.Empty;
		}

		private static bool ShouldUseEvolvedAreaBgm(int areaId, MasterAreaPlaylist playlist)
		{
			if (!string.IsNullOrEmpty(playlist.assetbundleName2))
			{
				if (string.IsNullOrEmpty(playlist.bgmName2))
				{
					return false;
				}
				return IsAreaEvolved(areaId);
			}
			return false;
		}

		public static (string assetbundleName, string bgmName) GetAreaBgmInfo(int areaId, MasterAreaPlaylist playlist)
		{
			string item;
			string item2;
			if (playlist != null)
			{
				if (ShouldUseEvolvedAreaBgm(areaId, playlist))
				{
					item = playlist.assetbundleName2;
					item2 = playlist.bgmName2;
				}
				else
				{
					item = playlist.assetbundleName;
					item2 = playlist.bgmName;
				}
			}
			else
			{
				item = null;
				item2 = null;
			}
			(string, string) tuple = default;
			return (assetbundleName: item, bgmName: item2);
		}

		public static bool IsValidPeriod(int areaId)
		{
			return IsValidPeriod(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(areaId));
		}

		public static bool IsValidPeriod(MasterArea masterArea)
		{
			long startAt = masterArea.startAt;
			long endAt = masterArea.endAt;
			if (startAt != 0L)
			{
				if (endAt != 0L)
				{
					return TimeUtility.IsWithinCurrentTime(startAt, endAt);
				}
				return TimeUtility.IsPassedCurrentTime(startAt);
			}
			if (endAt != 0L)
			{
				return !TimeUtility.IsPassedCurrentTime(endAt);
			}
			return true;
		}
	}
}
