using MessagePack;
using Sekai.ApiData;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserFriendProfile
	{
		[global::MessagePack.KeyAttribute("name")]
		public string name = string.Empty;

		[global::MessagePack.KeyAttribute("userProfile")]
		public UserProfile userProfile;

		[global::MessagePack.KeyAttribute("userProfileHonors")]
		public UserProfileHonor[] userProfileHonors;

		[global::MessagePack.KeyAttribute("userCard")]
		public UserCard userCard;

		[global::MessagePack.KeyAttribute("userHonorMissions")]
		public UserHonorMission[] userHonorMissions;

		[global::MessagePack.KeyAttribute("userPlayerFrames")]
		public global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames;

		[global::MessagePack.KeyAttribute("isMysekaiOwnerAcceptVisitForFriend")]
		public bool isMysekaiOwnerAcceptVisitForFriend;
	}
}
