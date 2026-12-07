using System;
using System.Collections.Generic;
using System.Linq;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;

using Sekai.Extensions;
using Sekai.Mysekai;

using Sekai.Service;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class HomeBannerList : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform root;

		private global::System.Collections.Generic.List<global::Sekai.UserHomeBanner> cellDatas;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.PageChanger pageChanger;

		public void Setup(HomeBannerType homeBannerType = HomeBannerType.all)
		{
			int pageIndex = this.pageChanger.PageIndex;
			CreateData(homeBannerType);
			global::Sekai.UI.PageChanger pageChanger = this.pageChanger;
			global::System.Action<global::Sekai.UI.PageChangerCell> onInstantiateCell = OnInstantiateCell;
			global::System.Action<global::Sekai.UI.PageChangerCell, int> onCreateCell = OnCreateCell;
			int count = cellDatas.Count;
			pageChanger.Setup(onInstantiateCell, onCreateCell, count, global::CP.MathUtility.ClampMax(pageIndex, count + -1));
			if (homeBannerType == HomeBannerType.@event)
			{
				global::System.Collections.Generic.List<global::Sekai.UserHomeBanner> list = cellDatas;
				this.pageChanger.PageCarouselSetActive(list.Count > 1);
			}
		}

		public void Pause()
		{
			pageChanger.Pause();
		}

		public void Resume()
		{
			pageChanger.Resume();
		}

		public void VisibleCover(bool visible)
		{
			foreach (global::Sekai.UI.CustomImage item in from x in transform.GetComponentsInChildren<global::Sekai.UI.CustomImage>(includeInactive: true)
				where x.name == "Cover"
				select x)
			{
				item.gameObject.SetActive(visible);
			}
		}

		private void OnInstantiateCell(global::Sekai.UI.PageChangerCell cell)
		{
			global::System.Action<global::Sekai.UserHomeBanner> onClick = OnClickCell;
			HomeBannerCell homeBannerCell = cell as HomeBannerCell;
			homeBannerCell.OnClick = onClick;
			HomeBannerCell homeBannerCell2 = homeBannerCell;
		}

		private void OnCreateCell(global::Sekai.UI.PageChangerCell cell, int dataIndex)
		{
			(cell as HomeBannerCell).Setup(cellDatas[dataIndex]);
		}

		private void CreateData(HomeBannerType homeBannerType)
		{
			global::System.Collections.Generic.List<global::Sekai.UserHomeBanner> list = cellDatas;
			if (list != null)
			{
				int count = list.Count;
				list.Clear();
			}
			else
			{
				cellDatas = new global::System.Collections.Generic.List<global::Sekai.UserHomeBanner>();
			}
			HomeBannerType homeBannerType2 = homeBannerType;
			UserHomeBanner[] array = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.HomeBanners;
			if (homeBannerType2 != HomeBannerType.all)
			{
				array = array.Where((UserHomeBanner x) => x.HomeBannerType == homeBannerType).ToArray();
			}
			if (array.IsNullOrEmpty())
			{
				return;
			}
			long currentTimestamp = TimeUtility.GetCurrentTimestamp();
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserHomeBanner userHomeBanner = array[(nint)num];
					if (userHomeBanner.IsValid && PublishedData(currentTimestamp, userHomeBanner))
					{
						cellDatas.Add(userHomeBanner);
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			if (!cellDatas.IsNullOrEmpty())
			{
				cellDatas = cellDatas.OrderBy((UserHomeBanner x) => x.seq).ToList();
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public async void OnClickCell(UserHomeBanner data)
		{
			global::Sekai.Service.HomeBannerService homeBannerService = new global::Sekai.Service.HomeBannerService();
			ScreenManager.Instance.DisableTapScreen(this);
			await homeBannerService.Execute(data.homeBannerId);
			ScreenManager.Instance.EnableTapScreen(this);
			TransitionDestinationType transitionDestinationType = data.TransitionDestinationType;
			if ((uint)transitionDestinationType <= 12u)
			{
				switch (transitionDestinationType)
				{
				case TransitionDestinationType.mysekai:
					
					break;
				case TransitionDestinationType.web:
					ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "MSG_WEB_LINK_BANNER_CONFIRM_DIALOG_BODY", "WORD_MOVE", "WORD_CANCEL", () =>
					{
						global::UnityEngine.Application.OpenURL(data.url);
					}, null);
					break;
				case TransitionDestinationType.friend_invitation_campaign:
					ScreenManager.Instance.PushUIScreen(MenuScreenType.FriendInvite);
					break;
				case TransitionDestinationType.billing_shop_for_live_costume:
					
					ScreenManager.Instance.PushUIScreen(MenuScreenType.CrystalShop);
					break;
				case TransitionDestinationType.gacha_tab_parent:
					
					ScreenManager.Instance.PushUIScreen(MenuScreenType.GachaSelect);
					break;
				case TransitionDestinationType.billing_shop_for_colorful_pass:
					
					ScreenManager.Instance.PushUIScreen(MenuScreenType.CrystalShop);
					break;
				case TransitionDestinationType.billing_shop_for_live_mission_pass:
					
					ScreenManager.Instance.PushUIScreen(MenuScreenType.CrystalShop);
					break;
				case TransitionDestinationType.billing_shop_for_value_set:
					
					ScreenManager.Instance.PushUIScreen(MenuScreenType.CrystalShop);
					break;
				case TransitionDestinationType.billing_shop_for_jewel:
					
					ScreenManager.Instance.PushUIScreen(MenuScreenType.CrystalShop);
					break;
				case TransitionDestinationType.virtual_live:
				{
					ScreenManager.Instance.ClearScreenStack();
					ScreenManager.Instance.PushScreenStack(MenuScreenType.Home);
					ScreenManager.Instance.PushScreenStack(MenuScreenType.LiveTop);
					ScreenManager.Instance.ChangeUIScreen(MenuScreenType.VirtualLiveSelect);
					
					
					break;
				}
				case TransitionDestinationType.information:
					
					
					break;
				case TransitionDestinationType.@event:
					EventUtility.TryPushTopScreenForEventInSession();
					break;
				default:
					ScreenManager.Instance.BootArgObject = data.transitionDestinationId;
					ScreenManager.Instance.PushUIScreen(MenuScreenType.GachaSelect);
					break;
				}
			}
			else
			{
				global::CP.LogUtility.LogError("未実装の遷移先です. homeBannerId.{0} transitionDestinationType.{1}", data.homeBannerId, data.transitionDestinationType);
			}
		}

		private bool PublishedData(long currentAt, UserHomeBanner data)
		{
			UserHomeBanner userHomeBanner = data;
			if (TimeUtility.IsWithinTime(currentAt, userHomeBanner.startAt, userHomeBanner.endAt))
			{
				if (data.TransitionDestinationType != TransitionDestinationType.gacha)
				{
					if (data.TransitionDestinationType == TransitionDestinationType.billing_shop_for_live_mission_pass)
					{
						MasterLiveMissionPeriod masterLiveMissionPeriodNow = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLiveMissionPeriodNow();
						if (masterLiveMissionPeriodNow == null)
						{
							return true;
						}
						UserLiveMission liveMission = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetLiveMission(masterLiveMissionPeriodNow.id);
						if (liveMission == null)
						{
							return IsVisibleUserRank(data);
						}
						if (!(liveMission.liveMissionStatus == "premium"))
						{
							return IsVisibleUserRank(data);
						}
					}
					else
					{
						if (data.TransitionDestinationType != TransitionDestinationType.gacha_tab_parent)
						{
							return IsVisibleUserRank(data);
						}
						MasterGachaTabParent[] masterGachaTabParents = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGachaTabParents();
						if (!masterGachaTabParents.IsNullOrEmpty())
						{
							MasterGachaTabParent masterGachaTabParent = masterGachaTabParents.FirstOrDefault((MasterGachaTabParent parentMaster) =>
							{
								UserHomeBanner userHomeBanner2 = data;
								return parentMaster.id == userHomeBanner2.transitionDestinationId;
							});
							if (masterGachaTabParent != null)
							{
								
								
							}
							global::CP.LogUtility.LogError($"【ホームバナー】MasterGachaTabParentが存在しません transitionDestinationId: {data.transitionDestinationId}");
						}
					}
				}
				else
				{
					MasterGacha masterGacha = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGacha(data.transitionDestinationId);
					if (masterGacha != null)
					{
						
					}
					else
					{
						global::CP.LogUtility.LogError($"【ホームバナー】MasterGachaが存在しません transitionDestinationId: {data.transitionDestinationId}");
					}
				}
			}
			return false;
		}

		private bool IsVisibleUserRank(UserHomeBanner userData)
		{
			UserGamedata userGamedata = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata;
			int fromUserRank = userData.fromUserRank;
			int rank = userGamedata.rank;
			if (fromUserRank != 0)
			{
				if (fromUserRank >= 1)
				{
					int toUserRank = userData.toUserRank;
					if (toUserRank != 0)
					{
						if (toUserRank < 1)
						{
							return false;
						}
						return rank.IsBetWeen(fromUserRank, toUserRank);
					}
					return rank >= fromUserRank;
				}
				return false;
			}
			int toUserRank2 = userData.toUserRank;
			if (toUserRank2 != 0)
			{
				return toUserRank2 > 0 && rank <= toUserRank2;
			}
			return true;
		}
	}
}
