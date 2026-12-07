using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;


namespace Sekai
{
	public static class InvitationUtility
	{
		public static void RequestList(APICoreParam.AfterErrorDetectionType detectionType, APICore<EmptyRequest, GetUserInvitationResponse>.OnAPIEventHandler onFinish = null, global::System.Action onInterruption = null)
		{
			
			
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserInvitation> GetReceivedList()
		{
			global::System.Collections.Generic.List<global::Sekai.UserInvitation> list = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserInvitations;
			if (list == null)
			{
				list = new global::System.Collections.Generic.List<global::Sekai.UserInvitation>();
			}
			return list;
		}

		public static int GetReceivedCount()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserInvitations?.Count ?? 0;
		}

		public static void Send(long opponentUserId, InvitationType invitationType, string roomId, string optionalData, APICore<PostUserInvitationRequest, SuiteUserCommonResponse>.OnAPIEventHandler onFinish = null)
		{
			
			
		}

		public static void Delete(string invitationId, bool isApprove, APICore<EmptyRequest, SuiteUserCommonResponse>.OnAPIEventHandler onFinish = null, bool showIndicator = true)
		{
			
			
		}

		public static void TransitionInviteContent(UserInvitation userInvitation)
		{
			if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.Scenario))
			{
				
				
			}
			ScreenManager.Instance.CloseDialogs();
			InvitationType invitationType = userInvitation.InvitationType;
			if ((uint)(invitationType + -2) >= 2u)
			{
				MenuScreenType roomSelectScreen;
				MenuScreenType matchingScreen;
				switch (invitationType)
				{
				default:
					return;
				case InvitationType.multi_live:
					roomSelectScreen = MenuScreenType.MultiRoomSelect;
					matchingScreen = MenuScreenType.MultiLiveMatchingRoom;
					break;
				case InvitationType.cheerful_live:
					roomSelectScreen = MenuScreenType.CheerfulCarnivalRoomSelect;
					matchingScreen = MenuScreenType.CheerfulCarnivalMatchingRoom;
					break;
				}
				
			}
			else
			{
				
			}
		}

		public static string SerializeInviteOptionData<T>(T option)
		{
			return global::CP.JsonSerializer.ToJson(option);
		}

		public static T DeserializeInviteOptionData<T>(string optionData)
		{
			return global::CP.JsonSerializer.FromJson<T>(optionData);
		}

		public static void ShowInviteJoinFailedDialog(InvitationType invitationType, InvitationJoinOrganizer.ErrorReason reason, global::System.Action onFinished = null)
		{
			if ((uint)(reason + -1) <= 5u)
			{
				string titleKey = (((uint)invitationType >= 4u) ? string.Empty : (invitationType switch
				{
					InvitationType.multi_live => "WORD_INVITE_MULTI_LIVE", 
					InvitationType.cheerful_live => "WORD_INVITE_CHEERFUL_LIVE", 
					InvitationType.virtual_live => "WORD_INVITE_VIRTUAL_LIVE", 
					_ => "WORD_INVITE_CONNECT_LIVE", 
				}));
				switch (reason + -1)
				{
				case InvitationJoinOrganizer.ErrorReason.NotJoinedCheerfulCarnival:
					
					break;
				case InvitationJoinOrganizer.ErrorReason.InvalidTeam:
				{
					Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, titleKey, "MSG_INVITE_FAILED_CHEERFUL_NOT_JOIN", "WORD_OK", onFinished);
					break;
				}
				case InvitationJoinOrganizer.ErrorReason.TotalPower:
				{
					Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, titleKey, "MSG_INVITE_FAILED_CHEERFUL_INVALID_TEAM", "WORD_OK", onFinished);
					break;
				}
				case InvitationJoinOrganizer.ErrorReason.JoinFailed:
				{
					Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, titleKey, "MSG_MULTIPLAY_ERROR_LACK_POWER", "WORD_OK", onFinished);
					break;
				}
				case InvitationJoinOrganizer.ErrorReason.Cancel:
				{
					Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, titleKey, "MSG_MULTIPLAY_ERROR_NOTFOUND", "WORD_OK", onFinished);
					break;
				}
				default:
					onFinished?.Invoke();
					break;
				}
			}
		}

		public static void CancelNoticeView()
		{
			if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.InsertNoti))
			{
				
				
			}
		}
	}
}
