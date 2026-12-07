using System;
using CP;





namespace Sekai
{
	public class InvitationJoinOrganizer
	{
		public enum ErrorReason
		{
			None,
			Cancel,
			JoinFailed,
			TotalPower,
			InvalidTeam,
			NotJoinedCheerfulCarnival,
			LivePenalty
		}

		public struct OptionalData
		{
			public bool ExistBackgroundScreen;

			public OptionalData(bool existBackgroundScreen)
			{
				this.ExistBackgroundScreen = existBackgroundScreen;
			}
		}

		private DialogBase matchingDialog;

		private OptionalData option;

		public void Join(UserInvitation userInvitation, global::System.Action onJoin, global::System.Action<global::Sekai.InvitationJoinOrganizer.ErrorReason> onFailed, OptionalData option = default(OptionalData))
		{
			ScreenManager.Instance.CloseDialogs();
			this.option = option;
			InvitationType invitationType = userInvitation.InvitationType;
			if ((uint)(invitationType + -2) >= 2u)
			{
				switch (invitationType)
				{
				case InvitationType.multi_live:
					JoinMultiLive(userInvitation, onJoin, onFailed);
					break;
				case InvitationType.cheerful_live:
					JoinCheerfulLive(userInvitation, onJoin, onFailed);
					break;
				}
			}
			else
			{
				JoinVirtualLive(userInvitation, onJoin, onFailed);
			}
		}

		private void JoinMultiLive(UserInvitation userInvitation, global::System.Action onJoin, global::System.Action<global::Sekai.InvitationJoinOrganizer.ErrorReason> onFailed)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.IsMultiLivePenalty)
			{
				onFailed?.Invoke(ErrorReason.LivePenalty);
				return;
			}
			UserInvitationOptionMultiLive userInvitationOptionMultiLive = InvitationUtility.DeserializeInviteOptionData<UserInvitationOptionMultiLive>(userInvitation.value);
			
			
			
			
			
			
			
			
			
		}

		private void JoinCheerfulLive(UserInvitation userInvitation, global::System.Action onJoin, global::System.Action<global::Sekai.InvitationJoinOrganizer.ErrorReason> onFailed)
		{
			
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.IsMultiLivePenalty)
			{
				onFailed?.Invoke(ErrorReason.LivePenalty);
			}
			else {
				onFailed?.Invoke(ErrorReason.NotJoinedCheerfulCarnival);
			}
		}

		private void JoinVirtualLive(UserInvitation userInvitation, global::System.Action onJoin, global::System.Action<global::Sekai.InvitationJoinOrganizer.ErrorReason> onFailed)
		{
			UserInvitationOptionVirtualLive userInvitationOptionVirtualLive = InvitationUtility.DeserializeInviteOptionData<UserInvitationOptionVirtualLive>(userInvitation.value);
			
			
			
			
		}

		private void OnFinishTutorialStoryPreTransition()
		{
			OptionalData optionalData = option;
			if (optionalData.ExistBackgroundScreen)
			{
				ScreenManager.Instance.ShowBackground();
			}
		}
	}
}
