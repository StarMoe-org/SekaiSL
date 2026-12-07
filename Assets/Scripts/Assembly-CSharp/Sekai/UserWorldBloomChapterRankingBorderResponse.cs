using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserWorldBloomChapterRankingBorderResponse
	{
		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int gameCharacterId;

		[global::MessagePack.KeyAttribute("borderRankings")]
		public UserRanking[] borderRankings;

		[global::MessagePack.KeyAttribute("isWorldBloomChapterAggregate")]
		public bool isWorldBloomChapterAggregate;
	}
}
