using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserFriendInvitationCampaignMissionRewardCounts
	{
		[global::MessagePack.KeyAttribute("friendInvitationCampaignGroupId")]
		public int friendInvitationCampaignGroupId;

		[global::MessagePack.KeyAttribute("countGroupId")]
		public int countGroupId;

		[global::MessagePack.KeyAttribute("count")]
		public int count;
	}
}
