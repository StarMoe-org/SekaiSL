using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserFriendInvitationCampaignResponse
	{
		[global::MessagePack.KeyAttribute("invitationHostUserId")]
		public long invitationHostUserId;

		[global::MessagePack.KeyAttribute("invitationHostUserName")]
		public string invitationHostUserName;
	}
}
