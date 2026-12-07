using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;

using Sekai.Extensions;



namespace Sekai
{
	public static class CommunityReportUtility
	{
		public enum CommunityReportCategory
		{
			None,
			Profile,
			UserName,
			Mysekai
		}

		public enum CommunityReportType
		{
			harassment_myself,
			harassment_others,
			harassment_character,
			obscene,
			cheat,
			other
		}

		public enum MysekaiReportCategory
		{
			None,
			Housing,
			Competition
		}

		private static readonly string COMMUNITY_REPORT_LOCATION_TYPE_VIRTUAL_LIVE = "virtual_live";

		private static readonly string COMMUNITY_REPORT_LOCATION_TYPE_MULTI_LIVE = "multi_live";

		private static readonly string COMMUNITY_REPORT_LOCATION_TYPE_RANK_MATCH = "rank_match";

		private static readonly string COMMUNITY_REPORT_LOCATION_TYPE_CHEERFUL_LIVE = "cheerful_live";

		private static readonly string COMMUNITY_REPORT_LOCATION_TYPE_RANKING = "ranking";

		private static readonly string COMMUNITY_REPORT_LOCATION_TYPE_FRIEND = "friend";

		private static readonly string COMMUNITY_REPORT_LOCATION_TYPE_MYSEKAI = "mysekai";

		private static readonly string COMMUNITY_REPORT_LOCATION_TYPE_STORY = "story";

		public static bool CanReportUserId(long id)
		{
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			if (applicationLocalSettings.JustReportedUserIdTimesDictionary.ContainsKey(id))
			{
				long ticks = applicationLocalSettings.JustReportedUserIdTimesDictionary[id];
				global::System.DateTime dateTime = default;
				global::System.DateTime dateTime2 = new global::System.DateTime(ticks).AddDays(1.0);
				return TimeUtility.GetCurrentTime() > dateTime2;
			}
			return true;
		}

		public static void AddReportedUserId(long id)
		{
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			if (CanReportUserId(id))
			{
				bool flag = applicationLocalSettings.JustReportedUserIdTimesDictionary.ContainsKey(id);
				global::System.Collections.Generic.Dictionary<long, long> justReportedUserIdTimesDictionary = applicationLocalSettings.JustReportedUserIdTimesDictionary;
				long ticks = TimeUtility.GetCurrentTime().Ticks;
				if (flag)
				{
					justReportedUserIdTimesDictionary[id] = ticks;
				}
				else
				{
					justReportedUserIdTimesDictionary.Add(id, ticks);
				}
				ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			}
		}

		public static void UpdateReportedUserIdCache()
		{
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			global::System.Collections.Generic.Dictionary<long, long> justReportedUserIdTimesDictionary = new global::System.Collections.Generic.Dictionary<long, long>();
			applicationLocalSettings.JustReportedUserIdTimesDictionary.ForEach((global::System.Collections.Generic.KeyValuePair<long, long> item, int i) =>
			{
				global::System.DateTime dateTime = default;
				global::System.DateTime dateTime2 = new global::System.DateTime(item.Value).AddDays(1.0);
				if (TimeUtility.GetCurrentTime() <= dateTime2)
				{
					justReportedUserIdTimesDictionary.Add(item.Key, item.Value);
				}
			});
			applicationLocalSettings.JustReportedUserIdTimesDictionary = justReportedUserIdTimesDictionary;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}

		private static string[] ConvertCommunityReportTypeIndexList(CommunityReportType[] communityReportTypeList)
		{
			return communityReportTypeList.Select((CommunityReportType communityReportType) => communityReportType.ToString()).ToArray();
		}

		private static string GetLocationTypeByScreen()
		{
			switch (ScreenManager.Instance.GetPrevUIScreenType())
			{
			default:
				if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.Friend))
				{
					return COMMUNITY_REPORT_LOCATION_TYPE_FRIEND;
				}
				if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.MultiLiveResult))
				{
					return COMMUNITY_REPORT_LOCATION_TYPE_MULTI_LIVE;
				}
				if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.RankLiveResult))
				{
					return COMMUNITY_REPORT_LOCATION_TYPE_RANK_MATCH;
				}
				if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.CheerfulCarnivalResult))
				{
					return COMMUNITY_REPORT_LOCATION_TYPE_CHEERFUL_LIVE;
				}
				if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.SuperVirtualLiveLobby))
				{
					return COMMUNITY_REPORT_LOCATION_TYPE_VIRTUAL_LIVE;
				}
				if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.EventRanking))
				{
					return COMMUNITY_REPORT_LOCATION_TYPE_RANKING;
				}
				if (!ScreenManager.Instance.IsActiveScreen(MenuScreenType.RankLiveRanking))
				{
					return COMMUNITY_REPORT_LOCATION_TYPE_FRIEND;
				}
				return COMMUNITY_REPORT_LOCATION_TYPE_RANKING;
			case MenuScreenType.Friend:
				return COMMUNITY_REPORT_LOCATION_TYPE_FRIEND;
			case MenuScreenType.RankLiveResult:
				return COMMUNITY_REPORT_LOCATION_TYPE_RANK_MATCH;
			case MenuScreenType.EventRanking:
				return COMMUNITY_REPORT_LOCATION_TYPE_RANKING;
			case MenuScreenType.SuperVirtualLiveLobby:
				return COMMUNITY_REPORT_LOCATION_TYPE_VIRTUAL_LIVE;
			case MenuScreenType.CheerfulCarnivalResult:
				return COMMUNITY_REPORT_LOCATION_TYPE_CHEERFUL_LIVE;
			case MenuScreenType.RankLiveRanking:
				return COMMUNITY_REPORT_LOCATION_TYPE_RANKING;
			case MenuScreenType.MultiLiveResult:
				return COMMUNITY_REPORT_LOCATION_TYPE_MULTI_LIVE;
			}
		}

		private static string GetStoryFavoriteLocationTypeByScreen()
		{
			if (!new MenuScreenType[3]
			{
				MenuScreenType.StorySelect,
				MenuScreenType.ArchiveEventStorySelect,
				MenuScreenType.ArchiveEventSelect
			}.Contains(ScreenManager.Instance.GetCurrentUIScreenType()))
			{
				return GetLocationTypeByScreen();
			}
			return COMMUNITY_REPORT_LOCATION_TYPE_STORY;
		}

		public static CommunityReportDialog ShowCommunityReportDialog(CommunityReportCategory[] additionalCategories = null, global::System.Action onCancel = null)
		{
			CommunityReportDialog communityReportDialog = ScreenManager.Instance.Show2ButtonDialog<CommunityReportDialog>(DialogType.CommunityReportDialog, "WORD_COMMUNITY_REPORT_DIALOG_TITLE", null, "WORD_COMMUNITY_REPORT", "WORD_CANCEL", null, () =>
			{
				onCancel?.Invoke();
			});
			global::System.Collections.Generic.List<global::Sekai.CommunityReportUtility.CommunityReportCategory> list = new global::System.Collections.Generic.List<global::Sekai.CommunityReportUtility.CommunityReportCategory>();
			list.Add(CommunityReportCategory.Profile);
			if (!additionalCategories.IsNullOrEmpty())
			{
				list.AddRange(additionalCategories);
			}
			communityReportDialog.Setup(list.ToArray());
			return communityReportDialog;
		}

		public static void ShowCommunityReportCompleteDialog()
		{
			ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(WordingManager.Get("MSG_COMMUNITY_REPORT_COMPLETE_DIALOG"));
		}

		public static ThanksCommunityReportSubWindowDialog ShowThanksCommunityReportSubWindow(string message)
		{
			ThanksCommunityReportSubWindowDialog thanksCommunityReportSubWindowDialog = ScreenManager.Instance.ShowSubWindowDialog<ThanksCommunityReportSubWindowDialog>(message.Replace("\\n", "\n"), null, allowCloseExternal: true, DialogType.ThanksCommunityReportSubWindowDialog);
			thanksCommunityReportSubWindowDialog.SetUp();
			return thanksCommunityReportSubWindowDialog;
		}

		public static void ExecuteFriendRequestCommunityReport(long userId, CommunityReportType[] communityReportTypeList, global::System.Action onFinish)
		{
			AddReportedUserId(userId);
			PostFriendCommunityReportRequest postFriendCommunityReportRequest = new PostFriendCommunityReportRequest();
			UserReportReason userReportReason = new UserReportReason();
			userReportReason.userReportReasonTypes = ConvertCommunityReportTypeIndexList(communityReportTypeList);
			userReportReason.userReportLocation = COMMUNITY_REPORT_LOCATION_TYPE_FRIEND;
			postFriendCommunityReportRequest.userReportReason = userReportReason;
			
			
		}

		public static void ExecuteUserNameCommunityReport(long userId, CommunityReportType[] communityReportTypeList, global::System.Action onFinish, string locationType = null)
		{
			AddReportedUserId(userId);
			PostUserNameCommunityReportRequest postUserNameCommunityReportRequest = new PostUserNameCommunityReportRequest();
			UserReportReason userReportReason = new UserReportReason();
			userReportReason.userReportReasonTypes = ConvertCommunityReportTypeIndexList(communityReportTypeList);
			userReportReason.userReportLocation = (locationType.IsNullOrEmpty() ? GetLocationTypeByScreen() : locationType);
			postUserNameCommunityReportRequest.userReportReason = userReportReason;
			PostUserNameCommunityReport caller = new PostUserNameCommunityReport(postUserNameCommunityReportRequest, ((long)userId).ToString());
			global::CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(APIExecutor.Instance.Execute(caller, (APICore<PostUserNameCommunityReportRequest, EmptyResponse> apiCore) =>
			{
				if (apiCore.CurrentState == APIState.SuccessComplete)
				{
					ShowCommunityReportCompleteDialog();
					onFinish?.Invoke();
				}
			}, null, APICoreParam.AfterErrorDetectionType.Ok, APICoreParam.AfterInterruptionType.Restart), ErrorHandledCommunityReport);
		}

		public static void ExecuteStoryFavoriteCommunityReport(long userId, string storyType, int storyId, CommunityReportType[] communityReportTypeList, global::System.Action onFinish)
		{
			AddReportedUserId(userId);
			PostStoryFavoriteCommunityReportRequest postStoryFavoriteCommunityReportRequest = new PostStoryFavoriteCommunityReportRequest();
			UserReportReason userReportReason = new UserReportReason();
			userReportReason.userReportReasonTypes = ConvertCommunityReportTypeIndexList(communityReportTypeList);
			userReportReason.userReportLocation = GetStoryFavoriteLocationTypeByScreen();
			postStoryFavoriteCommunityReportRequest.userReportReason = userReportReason;
			PostStoryFavoriteCommunityReport caller = new PostStoryFavoriteCommunityReport(postStoryFavoriteCommunityReportRequest, ((long)userId).ToString(), storyType, storyId);
			global::CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(APIExecutor.Instance.Execute(caller, (APICore<PostStoryFavoriteCommunityReportRequest, EmptyResponse> apiCore) =>
			{
				if (apiCore.CurrentState == APIState.SuccessComplete)
				{
					onFinish?.Invoke();
				}
			}, null, APICoreParam.AfterErrorDetectionType.Ok, APICoreParam.AfterInterruptionType.Restart), ErrorHandledCommunityReport);
		}

		public static void ExecuteCustomProfileCommunityReport(long userId, int customProfileId, CommunityReportType[] communityReportTypeList, global::System.Action onFinish)
		{
			AddReportedUserId(userId);
			PostCustomProfileCommunityReportRequest postCustomProfileCommunityReportRequest = new PostCustomProfileCommunityReportRequest();
			UserReportReason userReportReason = new UserReportReason();
			userReportReason.userReportReasonTypes = ConvertCommunityReportTypeIndexList(communityReportTypeList);
			userReportReason.userReportLocation = GetLocationTypeByScreen();
			postCustomProfileCommunityReportRequest.userReportReason = userReportReason;
			PostCustomProfileCommunityReport caller = new PostCustomProfileCommunityReport(postCustomProfileCommunityReportRequest, ((long)userId).ToString(), customProfileId);
			global::CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(APIExecutor.Instance.Execute(caller, (APICore<PostCustomProfileCommunityReportRequest, EmptyResponse> apiCore) =>
			{
				if (apiCore.CurrentState == APIState.SuccessComplete)
				{
					ShowCommunityReportCompleteDialog();
					onFinish?.Invoke();
				}
			}, null, APICoreParam.AfterErrorDetectionType.Ok, APICoreParam.AfterInterruptionType.Restart), ErrorHandledCommunityReport);
		}

		public static void ExecuteProfileCommunityReport(long userId, CommunityReportType[] communityReportTypeList, global::System.Action onFinish, string locationType = null)
		{
			AddReportedUserId(userId);
			PostProfileCommunityReportRequest postProfileCommunityReportRequest = new PostProfileCommunityReportRequest();
			UserReportReason userReportReason = new UserReportReason();
			userReportReason.userReportReasonTypes = ConvertCommunityReportTypeIndexList(communityReportTypeList);
			userReportReason.userReportLocation = (locationType.IsNullOrEmpty() ? GetLocationTypeByScreen() : locationType);
			postProfileCommunityReportRequest.userReportReason = userReportReason;
			PostProfileCommunityReport caller = new PostProfileCommunityReport(postProfileCommunityReportRequest, ((long)userId).ToString());
			global::CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(APIExecutor.Instance.Execute(caller, (APICore<PostProfileCommunityReportRequest, EmptyResponse> apiCore) =>
			{
				if (apiCore.CurrentState == APIState.SuccessComplete)
				{
					ShowCommunityReportCompleteDialog();
					onFinish?.Invoke();
				}
			}, null, APICoreParam.AfterErrorDetectionType.Ok, APICoreParam.AfterInterruptionType.Restart), ErrorHandledCommunityReport);
		}

		

		

		public static void ExecutePostChekiCommunityReport(string roomId, long userId, long mysekaiOwnerUserId, CommunityReportType[] communityReportTypeList, global::Sekai.ApiData.UserReportChat[] userReportChats, global::System.Action onFinish)
		{
			AddReportedUserId(userId);
			global::Sekai.ApiData.UserReportMysekaiChatRequest userReportMysekaiChatRequest = new global::Sekai.ApiData.UserReportMysekaiChatRequest();
			userReportMysekaiChatRequest.roomId = roomId;
			userReportMysekaiChatRequest.userReportChats = userReportChats.ToList();
			UserReportReason userReportReason = new UserReportReason();
			userReportReason.userReportLocation = COMMUNITY_REPORT_LOCATION_TYPE_MYSEKAI;
			userReportReason.userReportReasonTypes = ConvertCommunityReportTypeIndexList(communityReportTypeList);
			userReportMysekaiChatRequest.userReportReason = userReportReason;
			global::Sekai.Api.PostUserReportMysekaiRoomChatApi caller = new global::Sekai.Api.PostUserReportMysekaiRoomChatApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId, userId, mysekaiOwnerUserId, userReportMysekaiChatRequest);
			global::CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(APIExecutor.Instance.Execute(caller, (APICore<global::Sekai.ApiData.UserReportMysekaiChatRequest, EmptyResponse> apiCore) =>
			{
				if (apiCore.CurrentState == APIState.SuccessComplete)
				{
					ShowCommunityReportCompleteDialog();
					onFinish?.Invoke();
				}
			}, null, APICoreParam.AfterErrorDetectionType.Ok, APICoreParam.AfterInterruptionType.Restart), ErrorHandledCommunityReport);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> ExecuteMysekaiHousingReportAsync(long reportedUserId, CommunityReportType[] reportTypes, UserMysekaiHousingReportPartType[] reportPartTypes)
		{
			bool result;
			{
				result = false;
			}
			return result;
		}

		

		public static string GetLocationTypeMysekai()
		{
			return COMMUNITY_REPORT_LOCATION_TYPE_MYSEKAI;
		}

		private static APIErrorHandleActionAssign ErrorHandledCommunityReport(global::CP.UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
		{
			if (httpInfo.ResultInfo.StatusCode == 409)
			{
				return new APIErrorHandleActionAssign(WordingManager.Get("MSG_BEFORE_REPORTABLE_DATE_ERROR"), APICoreParam.AfterErrorDetectionType.Ok, APICoreParam.AfterInterruptionType.Stay);
			}
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_ERROR_TO_TITLE", string.Empty, () =>
			{
				ShowGoToTitleDialog().Forget();
			}, DisplayLayerType.Layer_Overlay);
			return new APIErrorHandleActionAssign("", APICoreParam.AfterErrorDetectionType.Through, APICoreParam.AfterInterruptionType.Stay);
		}

		private static async global::Cysharp.Threading.Tasks.UniTask ShowGoToTitleDialog()
		{
			
			
			
			ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_API_ERROR", "MSG_TO_TITLE", "WORD_OK", () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}, DisplayLayerType.Layer_Overlay);
		}
	}
}
