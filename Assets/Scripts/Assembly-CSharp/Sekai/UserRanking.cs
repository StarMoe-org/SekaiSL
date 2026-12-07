using MessagePack;
using Sekai.ApiData;


namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserRanking
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("score")]
		public long score;

		[global::MessagePack.KeyAttribute("rank")]
		public long rank;

		[global::MessagePack.KeyAttribute("isOwn")]
		public bool isOwn;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("userCard")]
		public UserCard userCard;

		[global::MessagePack.KeyAttribute("userProfile")]
		public UserProfile userProfile;

		[global::MessagePack.KeyAttribute("userProfileHonors")]
		public UserProfileHonor[] userProfileHonors;

		

		[global::MessagePack.KeyAttribute("userRankMatchSeason")]
		public UserRankMatchSeason userRankMatchSeason;

		[global::MessagePack.KeyAttribute("userHonorMissions")]
		public UserHonorMission[] userHonorMissions;

		[global::MessagePack.KeyAttribute("userPlayerFrames")]
		public global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames;
	}
}
