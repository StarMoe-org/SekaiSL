using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterFriendInvitationCampaignMission
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("missionType")]
		public string missionType;

		[global::MessagePack.KeyAttribute("missionCategoryId")]
		public int missionCategoryId;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("requirement")]
		public int requirement;

		[global::MessagePack.KeyAttribute("reward")]
		public MasterFriendInvitationCampaignMissionReward[] reward;

		[global::MessagePack.KeyAttribute("friendInvitationGuestMissionType")]
		public string friendInvitationGuestMissionType;

		[global::MessagePack.KeyAttribute("friendInvitationGuestMissionTypeId")]
		public int? friendInvitationGuestMissionTypeId;

		

		

		[global::MessagePack.IgnoreMemberAttribute]
		public int TargetId => ((int?)friendInvitationGuestMissionTypeId).GetValueOrDefault();
	}
}
