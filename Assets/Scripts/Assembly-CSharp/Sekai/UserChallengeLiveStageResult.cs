using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserChallengeLiveStageResult
	{
		[global::MessagePack.KeyAttribute("addPoint")]
		public int addPoint;

		[global::MessagePack.KeyAttribute("beforeRank")]
		public int beforeRank;

		[global::MessagePack.KeyAttribute("afterRank")]
		public int afterRank;

		[global::MessagePack.KeyAttribute("beforePoint")]
		public int beforePoint;

		[global::MessagePack.KeyAttribute("afterPoint")]
		public int afterPoint;

		[global::MessagePack.KeyAttribute("challengeStageRewards")]
		public UserResource[] challengeStageRewards;

		[global::MessagePack.KeyAttribute("characterExpResult")]
		public UpdateExpResult characterExpResult;

		[global::MessagePack.KeyAttribute("characterRankUpRewards")]
		public UserResource[] characterRankUpRewards;
	}
}
