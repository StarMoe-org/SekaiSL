using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class UserWorldBloomRanking
	{
		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int gameCharacterId;

		[global::MessagePack.KeyAttribute("userRankingStatus")]
		public string userRankingStatus;

		[global::MessagePack.KeyAttribute("isWorldBloomChapterAggregate")]
		public bool isWorldBloomChapterAggregate;

		[global::MessagePack.KeyAttribute("rankings")]
		public UserRanking[] rankings;

		[global::MessagePack.IgnoreMemberAttribute]
		public UserRankingStatus RankingStatus => global::CP.TextUtility.StringToEnum(userRankingStatus, UserRankingStatus.normal);
	}
}
