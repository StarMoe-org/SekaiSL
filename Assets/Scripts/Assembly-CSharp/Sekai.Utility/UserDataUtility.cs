using System;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;


namespace Sekai.Utility
{
	public static class UserDataUtility
	{
		[MethodImpl((MethodImplOptions)256)]
		public static int CurrentPaidJewels()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentPaidJewel;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int CurrentTotalJewel()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentTotalJewel;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static global::Sekai.UserGacha GetGacha(int gachaId, int gachaBehaviorId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetGacha(gachaId, gachaBehaviorId);
		}

		public static int GetHaveCoinQuantity()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.coin;
		}

		public static int GetHaveQuantity(global::Sekai.UserResource resource)
		{
			return GetHaveQuantity(resource.resourceId, resource.ResourceType);
		}

		public static int GetHaveQuantity(int resourceId, global::Sekai.Constants.ResourceType resourceType)
		{
			global::Sekai.ApiData.UserMysekaiItem userMysekaiItem;
			global::Sekai.UserGachaTicket userGachaTicket;
			global::Sekai.UserBoostItem userBoostItem;
			global::Sekai.UserSkillPracticeTicket userSkillPracticeTicket;
			global::Sekai.UserPracticeTicket userPracticeTicket;
			global::Sekai.ChargedCurrency chargedCurrency2;
			global::Sekai.ChargedCurrency chargedCurrency;
			global::Sekai.UserMaterial userMaterial;
			global::Sekai.UserGamedata userGamedata;
			global::Sekai.ApiData.UserMysekaiMaterial userMysekaiMaterial;
			try
			{
				int resourceId2 = resourceId;
				if (resourceType > global::Sekai.Constants.ResourceType.mysekai_material)
				{
					if (resourceType == global::Sekai.Constants.ResourceType.mysekai_item)
					{
						global::Sekai.ApiData.UserMysekaiItem[] userMysekaiItems = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiItems;
						if (userMysekaiItems != null)
						{
							userMysekaiItem = userMysekaiItems.FirstOrDefault((global::Sekai.ApiData.UserMysekaiItem x) => x.mysekaiItemId == resourceId2);
							goto IL_0674;
						}
					}
				}
				else
				{
					if ((uint)resourceType <= 15u)
					{
						switch (resourceType)
						{
						case global::Sekai.Constants.ResourceType.area_item:
							return 0;
						case global::Sekai.Constants.ResourceType.music:
							return 0;
						case global::Sekai.Constants.ResourceType.music_vocal:
							return 0;
						case global::Sekai.Constants.ResourceType.card:
							return 0;
						case global::Sekai.Constants.ResourceType.costume_3d:
							return 0;
						case global::Sekai.Constants.ResourceType.stamp:
							return 0;
						case global::Sekai.Constants.ResourceType.gacha_ceil_item:
							return 0;
						case global::Sekai.Constants.ResourceType.gacha_ticket:
							if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userGachaTickets == null)
							{
								return 0;
							}
							if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userGachaTickets == null)
							{
								return 0;
							}
							userGachaTicket = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userGachaTickets.Where((global::Sekai.UserGachaTicket x) => x.gachaTicketId == resourceId2).FirstOrDefault();
							goto IL_069f;
						case global::Sekai.Constants.ResourceType.boost_item:
							if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.BoostItemList == null)
							{
								return 0;
							}
							userBoostItem = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.BoostItemList.FirstOrDefault((global::Sekai.UserBoostItem x) => x.boostItemId == resourceId2);
							goto IL_06ca;
						case global::Sekai.Constants.ResourceType.skill_practice_ticket:
							if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.SkillPracticeTicketList == null)
							{
								return 0;
							}
							if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.SkillPracticeTicketList.userSkillPracticeTickets == null)
							{
								return 0;
							}
							userSkillPracticeTicket = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.SkillPracticeTicketList.userSkillPracticeTickets.Where((global::Sekai.UserSkillPracticeTicket x) => x.skillPracticeTicketId == resourceId2).FirstOrDefault();
							goto IL_06f5;
						case global::Sekai.Constants.ResourceType.practice_ticket:
							if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.PracticeTicketList == null)
							{
								return 0;
							}
							if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.PracticeTicketList.userPracticeTickets == null)
							{
								return 0;
							}
							userPracticeTicket = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.PracticeTicketList.userPracticeTickets.Where((global::Sekai.UserPracticeTicket x) => x.practiceTicketId == resourceId2).FirstOrDefault();
							goto IL_0720;
						case global::Sekai.Constants.ResourceType.paid_jewel:
							chargedCurrency2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency;
							goto IL_074b;
						case global::Sekai.Constants.ResourceType.jewel:
							chargedCurrency = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency;
							goto IL_075e;
						case global::Sekai.Constants.ResourceType.material:
							if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MaterialList == null)
							{
								return 0;
							}
							userMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MaterialList.Where((global::Sekai.UserMaterial x) => x.materialId == resourceId2).FirstOrDefault();
							goto IL_0771;
						case global::Sekai.Constants.ResourceType.virtual_coin:
							userGamedata = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata;
							break;
						default:
							return GetHaveCoinQuantity();
						}
						goto IL_079c;
					}
					if (resourceType != global::Sekai.Constants.ResourceType.mysekai_material)
					{
						return 0;
					}
					global::Sekai.ApiData.UserMysekaiMaterial[] userMysekaiMaterials = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMaterials;
					if (userMysekaiMaterials != null)
					{
						userMysekaiMaterial = userMysekaiMaterials.FirstOrDefault((global::Sekai.ApiData.UserMysekaiMaterial x) => x.mysekaiMaterialId == resourceId2);
						goto IL_07b5;
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			return 0;
			IL_07b5:
			if (userMysekaiMaterial == null)
			{
				return 0;
			}
			return userMysekaiMaterial.quantity;
			IL_06ca:
			if (userBoostItem == null)
			{
				return 0;
			}
			return userBoostItem.quantity;
			IL_079c:
			return userGamedata.virtualCoin;
			IL_0771:
			if (userMaterial == null)
			{
				return 0;
			}
			return userMaterial.quantity;
			IL_075e:
			return chargedCurrency.free;
			IL_074b:
			return chargedCurrency2.paid;
			IL_0720:
			if (userPracticeTicket == null)
			{
				return 0;
			}
			return userPracticeTicket.quantity;
			IL_069f:
			if (userGachaTicket == null)
			{
				return 0;
			}
			return userGachaTicket.quantity;
			IL_06f5:
			if (userSkillPracticeTicket == null)
			{
				return 0;
			}
			return userSkillPracticeTicket.quantity;
			IL_0674:
			if (userMysekaiItem == null)
			{
				return 0;
			}
			return userMysekaiItem.quantity;
		}

		public static bool IsOwnBlockedUser(string userId)
		{
			if (userId.IsNullOrEmpty())
			{
				return false;
			}
			return IsOwnBlockedUser(global::CP.TextUtility.StringToLong(userId));
		}

		public static bool IsOwnBlockedUser(long userId)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserBlockList.IsNullOrEmpty())
			{
				return false;
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserBlockList.Any((global::Sekai.UserBlockData data) => data.opponentUserId == userId && data.BlockStatus == global::Sekai.BlockStatus.standard_block);
		}

		public static string GetDisplayUserName(long userId, string userName)
		{
			if (IsOwnBlockedUser(userId))
			{
				return global::Sekai.WordingManager.Get("WORD_DEFAULT_USER_NAME");
			}
			return userName;
		}

		public static string GetResolvedDisplayUserName(long userId, string userName)
		{
			global::Sekai.UserAccountManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance;
			string userName2;
			if (instance is null)
			{
				userName2 = userName;
			}
			else
			{
				global::Sekai.UserAccountData data = instance.Data;
				if (data == null)
				{
					return GetDisplayUserName(userId, userName);
				}
				long userId2 = data.UserId;
				long? num = null;
				num = userId2;
				if (!num.HasValue)
				{
					return GetDisplayUserName(userId, userName);
				}
				if (num.GetValueOrDefault() != userId)
				{
					return GetDisplayUserName(userId, userName);
				}
				global::Sekai.UserDataManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				if (instance2 is null)
				{
					string text = null;
					userName2 = ((text != null) ? text : userName);
				}
				else
				{
					global::Sekai.UserInformationModel information = instance2.Information;
					if (information == null)
					{
						string text = null;
						userName2 = ((text != null) ? text : userName);
					}
					else
					{
						string text = information.UserName;
						userName2 = ((text != null) ? text : userName);
					}
				}
			}
			return GetDisplayUserName(userId, userName2);
		}

		public static int GetBoostCount()
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings;
			try
			{
				applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return 0;
			}
			if (applicationLocalSettings == null)
			{
				return 0;
			}
			return global::CP.MathUtility.ClampMax(applicationLocalSettings.EventBoostConsumeCount, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentBoost);
		}
	}
}
