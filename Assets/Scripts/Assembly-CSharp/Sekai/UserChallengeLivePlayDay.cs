using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserChallengeLivePlayDay
	{
		public const string REWARD_STATUS_SELECT = "select";

		public const string REWARD_STATUS_RECEIVED = "received";

		[global::MessagePack.KeyAttribute("playDays")]
		public int playDays;

		[global::MessagePack.KeyAttribute("challengeLivePlayDayRewardStatus")]
		public string challengeLivePlayDayRewardStatus;

		[global::MessagePack.KeyAttribute("playDaysResetAt")]
		public long playDaysResetAt;

		[global::MessagePack.KeyAttribute("lastPlayStartAt")]
		public long lastPlayStartAt;
	}
}
