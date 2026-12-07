using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserEventRankingResponse
	{
		[global::MessagePack.KeyAttribute("rankings")]
		public UserRanking[] rankings;

		[global::MessagePack.KeyAttribute("userRankingStatus")]
		public string userRankingStatus;

		[global::MessagePack.KeyAttribute("isEventAggregate")]
		public bool isEventAggregate;

		[global::MessagePack.KeyAttribute("userWorldBloomChapterRankings")]
		public UserWorldBloomRanking[] userWorldBloomChapterRankings;

		[global::MessagePack.KeyAttribute("userEventBreakTime")]
		public UserEventBreakTime userEventBreakTime;

		[global::MessagePack.IgnoreMemberAttribute]
		public UserRankingStatus RankingStatus => global::CP.TextUtility.StringToEnum(userRankingStatus, UserRankingStatus.normal);
	}
}
