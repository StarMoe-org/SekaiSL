using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserEventRankingBorderResponse
	{
		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("borderRankings")]
		public UserRanking[] borderRankings;

		[global::MessagePack.KeyAttribute("isEventAggregate")]
		public bool isEventAggregate;

		[global::MessagePack.KeyAttribute("userWorldBloomChapterRankingBorders")]
		public UserWorldBloomChapterRankingBorderResponse[] userWorldBloomChapterRankingBorders;
	}
}
