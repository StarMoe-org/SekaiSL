using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserLivePoint
	{
		[global::MessagePack.KeyAttribute("addNormalProgress")]
		public int addNormalProgress;

		[global::MessagePack.KeyAttribute("addDailyBonusProgress")]
		public int addDailyBonusProgress;

		[global::MessagePack.KeyAttribute("livePointBonusRemaining")]
		public int livePointBonusRemaining;

		[global::MessagePack.KeyAttribute("liveMissionPeriodId")]
		public int liveMissionPeriodId;
	}
}
