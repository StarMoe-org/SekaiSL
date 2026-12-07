using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class EventRankingRewardRange
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("fromRank")]
		public int fromRank;

		[global::MessagePack.KeyAttribute("toRank")]
		public int toRank;

		[global::MessagePack.KeyAttribute("eventRankingRewards")]
		public EventRankingReward[] eventRankingRewards;
	}
}
