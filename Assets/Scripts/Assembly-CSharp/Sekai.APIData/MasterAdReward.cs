using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterAdReward
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("adRewardPlayType")]
		public string adRewardPlayType;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("liveBonusCount")]
		public int liveBonusCount;

		[global::MessagePack.KeyAttribute("dailyLimitCount")]
		public int dailyLimitCount;

		[global::MessagePack.KeyAttribute("displayFlg")]
		public bool displayFlg;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;
	}
}
