using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterChallengeLivePlayDayReward
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("challengeLivePlayDayRewardPeriodId")]
		public int challengeLivePlayDayRewardPeriodId;

		[global::MessagePack.KeyAttribute("playDays")]
		public int playDays;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;
	}
}
