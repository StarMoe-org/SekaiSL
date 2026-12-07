using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterChallengeLivePlayDayRewardPeriod
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("priority")]
		public int priority;

		[global::MessagePack.KeyAttribute("challengeLivePlayDayRewards")]
		public MasterChallengeLivePlayDayReward[] challengeLivePlayDayRewards;
	}
}
