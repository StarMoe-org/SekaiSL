using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAdReward
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("lastPlayStartAt")]
		public long lastPlayStartAt;

		[global::MessagePack.KeyAttribute("lastRewardedAt")]
		public long lastRewardedAt;

		[global::MessagePack.KeyAttribute("dailyCount")]
		public int dailyCount;
	}
}
