using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiGate
	{
		[global::MessagePack.KeyAttribute("mysekaiGateId")]
		public int mysekaiGateId;

		[global::MessagePack.KeyAttribute("mysekaiGateSkinId")]
		public int mysekaiGateSkinId;

		[global::MessagePack.KeyAttribute("mysekaiGateLevel")]
		public int mysekaiGateLevel;

		[global::MessagePack.KeyAttribute("visitCount")]
		public int visitCount;

		[global::MessagePack.KeyAttribute("lastRefreshedAt")]
		public long lastRefreshedAt;

		[global::MessagePack.KeyAttribute("isSettingAtHomeSite")]
		public bool isSettingAtHomeSite;
	}
}
