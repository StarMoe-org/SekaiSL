using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterRankMatchPenalty
	{
		public enum RankMatchPenaltyType
		{
			none,
			warning_pop_pop,
			minutes_ban,
			hours_ban,
			season_ban
		}

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("count")]
		public int count;

		[global::MessagePack.KeyAttribute("rankMatchPenaltyType")]
		public string rankMatchPenaltyType;

		[global::MessagePack.KeyAttribute("rankMatchPenaltyTypeValue")]
		public long rankMatchPenaltyTypeValue;

		[global::MessagePack.IgnoreMemberAttribute]
		public RankMatchPenaltyType PenaltyType => rankMatchPenaltyType.TryGetEnum(RankMatchPenaltyType.warning_pop_pop);
	}
}
