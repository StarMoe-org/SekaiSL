using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserFriendInvitationMission
	{
		[global::MessagePack.KeyAttribute("missionCategoryId")]
		public int missionCategoryId;

		[global::MessagePack.KeyAttribute("count")]
		public int count;
	}
}
