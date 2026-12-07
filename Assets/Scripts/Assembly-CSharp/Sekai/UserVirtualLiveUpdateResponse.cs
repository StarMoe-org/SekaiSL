using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualLiveUpdateResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("totalCheerPoint")]
		public long totalCheerPoint;

		[global::MessagePack.KeyAttribute("virtualLiveRewards")]
		public UserResource[] virtualLiveRewards;

		[global::MessagePack.KeyAttribute("cheerPointRewards")]
		public UserResource[] cheerPointRewards;

		[global::MessagePack.KeyAttribute("privateRoomMemberCountRewards")]
		public UserResource[] privateRoomMemberCountRewards;

		[global::MessagePack.KeyAttribute("connectLiveRewards")]
		public UserResource[] connectLiveRewards;

		[global::MessagePack.KeyAttribute("topRankings")]
		public UserRanking[] topRankings;

		[global::MessagePack.KeyAttribute("isRankingOutOfPeriod")]
		public bool isRankingOutOfPeriod;

		[global::MessagePack.KeyAttribute("isCheerPointHighScore")]
		public bool isCheerPointHighScore;
	}
}
