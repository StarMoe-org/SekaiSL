using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserRankMatchSeason
	{
		[global::MessagePack.KeyAttribute("rankMatchSeasonId")]
		public int rankMatchSeasonId;

		[global::MessagePack.KeyAttribute("rankMatchTierId")]
		public int rankMatchTierId;

		[global::MessagePack.KeyAttribute("tierPoint")]
		public int tierPoint;

		[global::MessagePack.KeyAttribute("totalTierPoint")]
		public int totalTierPoint;

		[global::MessagePack.KeyAttribute("rank")]
		public int rank;

		[global::MessagePack.KeyAttribute("playCount")]
		public int playCount;

		[global::MessagePack.KeyAttribute("consecutiveWinCount")]
		public int consecutiveWinCount;

		[global::MessagePack.KeyAttribute("winCount")]
		public int winCount;

		[global::MessagePack.KeyAttribute("loseCount")]
		public int loseCount;

		[global::MessagePack.KeyAttribute("drawCount")]
		public int drawCount;

		[global::MessagePack.KeyAttribute("penaltyCount")]
		public int penaltyCount;

		[global::MessagePack.KeyAttribute("bonusPoint")]
		public int bonusPoint;

		[global::MessagePack.KeyAttribute("maxConsecutiveWinCount")]
		public int maxConsecutiveWinCount;

		[global::MessagePack.KeyAttribute("playableAt")]
		public long playableAt;
	}
}
