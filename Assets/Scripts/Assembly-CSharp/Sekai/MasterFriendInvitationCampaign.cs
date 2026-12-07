using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterFriendInvitationCampaign
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("progressEndAt")]
		public long progressEndAt;

		[global::MessagePack.KeyAttribute("receiveRewardEndAt")]
		public long rewardReceiveEndAt;

		[global::MessagePack.KeyAttribute("closedAt")]
		public long closedAt;

		[global::MessagePack.KeyAttribute("missions")]
		public MasterFriendInvitationCampaignMission[] missions;

		[global::MessagePack.KeyAttribute("informationId")]
		public int informationId;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool HasInformation => informationId > 0;
	}
}
