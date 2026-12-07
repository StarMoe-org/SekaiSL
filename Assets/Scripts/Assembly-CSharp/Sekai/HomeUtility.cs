using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Constants;
using Sekai.Extensions;

namespace Sekai
{
	public class HomeUtility
	{
		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.APICore<global::Sekai.UserHomeRefreshRequest, global::Sekai.UserHomeRefreshResponse>> GetUserHomeRefreshRequestAsync(global::System.Collections.Generic.List<global::Sekai.RefreshableType> refreshableTypes)
		{
			APICore<UserHomeRefreshRequest, UserHomeRefreshResponse> apiCore = null;
			bool abort = false;
			
			
			
			return (!abort) ? apiCore : null;
		}

		public static global::System.Collections.Generic.List<global::Sekai.RefreshableType> GetHomeAPIRefreshableTypes()
		{
			global::System.Collections.Generic.List<global::Sekai.RefreshableType> list = new global::System.Collections.Generic.List<global::Sekai.RefreshableType>();
			RefreshableType[] refreshableTypes = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.refreshableTypes;
			AddGachaConvertCeilItem(list);
			AddEventMissionExpiredReward(list, refreshableTypes);
			list.Add(RefreshableType.new_pending_friend_request);
			AddFriendInvitationMissionReward(list, refreshableTypes);
			if (UserDataManager.LoginBonusStatus)
			{
				list.Add(RefreshableType.login_bonus);
				list.Add(RefreshableType.user_report_thanks_message);
			}
			AddAutoExchangeMusicVocal(list);
			if (OutGameController.BootData.IsCameFromTitle)
			{
				list.Add(RefreshableType.streaming_virtual_live_reward_status);
			}
			if (!OutGameController.BootData.IsCameFromTitle && !global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.IsForceAllReloadOnlyMysekai)
			{
				list.Add(RefreshableType.exit_from_mysekai);
			}
			list.Add(RefreshableType.web_payments);
			list.Add(RefreshableType.receivable_unprocessed_serial_code_campaign);
			list.Add(RefreshableType.get_displayable_offline_event_info);
			list.Add(RefreshableType.get_unread_custom_music_score_published_ban_info);
			return list;
		}

		private static void AddGachaConvertCeilItem(global::System.Collections.Generic.List<global::Sekai.RefreshableType> refreshableTypes)
		{
			UserGachaCeilItem[] gachaCeilItems = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetGachaCeilItems();
			if (gachaCeilItems == null)
			{
				return;
			}
			int num = gachaCeilItems.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				UserGachaCeilItem userGachaCeilItem = gachaCeilItems[(nint)num2];
				if (userGachaCeilItem.quantity >= 1)
				{
					MasterGachaCeilItem masterGachaCeilItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGachaCeilItem(userGachaCeilItem.gachaCeilItemId);
					if (masterGachaCeilItem == null)
					{
						break;
					}
					if (TimeUtility.IsPassedTime(TimeUtility.GetCurrentTimestamp(), masterGachaCeilItem.convertStartAt))
					{
						refreshableTypes.Add(RefreshableType.convert_gacha_ceil_item);
						break;
					}
					num = gachaCeilItems.Length;
				}
				if (num3 + 1 >= num)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		private static void AddEventMissionExpiredReward(global::System.Collections.Generic.List<global::Sekai.RefreshableType> refreshableTypes, RefreshableType[] userRefreshableTypes)
		{
			
			
		}

		private static void AddFriendInvitationMissionReward(global::System.Collections.Generic.List<global::Sekai.RefreshableType> refreshableTypes, RefreshableType[] userRefreshableTypes)
		{
			if (!userRefreshableTypes.IsNullOrEmpty() && userRefreshableTypes.Any((RefreshableType type) => type == RefreshableType.receive_friend_invitation_campaign_mission_reward))
			{
				refreshableTypes.Add(RefreshableType.receive_friend_invitation_campaign_mission_reward);
			}
		}

		private static void AddAutoExchangeMusicVocal(global::System.Collections.Generic.List<global::Sekai.RefreshableType> refreshableTypes)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MaterialList.Any((UserMaterial x) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMaterial(x.materialId).MaterialType == MaterialType.auto_exchange_music_vocal_ticket && x.quantity > 0))
			{
				refreshableTypes.Add(RefreshableType.material_auto_exchange_music_vocal);
			}
		}

		public static global::System.Collections.Generic.HashSet<int> CollectOwnedAutoExchangeMusicVocalIds(UserObtainedMaterialAutoExchangeMusicVocal[] exchanges)
		{
			global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
			if (!exchanges.IsNullOrEmpty())
			{
				if (exchanges.Length < 1)
				{
					return hashSet;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserObtainedMaterialAutoExchangeMusicVocal userObtainedMaterialAutoExchangeMusicVocal = exchanges[(nint)num];
					if (!userObtainedMaterialAutoExchangeMusicVocal.obtainedUserResources.IsNullOrEmpty())
					{
						UserResource[] obtainedUserResources = userObtainedMaterialAutoExchangeMusicVocal.obtainedUserResources;
						if (obtainedUserResources.Length >= 1)
						{
							long num3 = 0L;
							int num4 = 0;
							while (true)
							{
								UserResource userResource = obtainedUserResources[(nint)num3];
								if (userResource.ResourceType == global::Sekai.Constants.ResourceType.music_vocal && IsOwnedMusicVocal(userResource.resourceId))
								{
									bool flag = hashSet.Add(userResource.resourceId);
								}
								if (num4 + 1 >= obtainedUserResources.Length)
								{
									break;
								}
								num3 = (uint)(num4 + 1);
								num4++;
							}
						}
					}
					if (num2 + 1 >= exchanges.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return hashSet;
			}
			return hashSet;
		}

		private static bool IsOwnedMusicVocal(int musicVocalId)
		{
			MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(musicVocalId);
			if (masterMusicVocal != null)
			{
				return MusicUtility.IsOwnedMusicVocal(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMusicVocals(masterMusicVocal.musicId), musicVocalId);
			}
			return false;
		}
	}
}
