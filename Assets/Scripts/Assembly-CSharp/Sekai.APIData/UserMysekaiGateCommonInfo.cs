using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiGateCommonInfo
	{
		[global::MessagePack.KeyAttribute("lastMysekaiGateChangedAt")]
		public long lastMysekaiGateChangedAt;

		[global::MessagePack.KeyAttribute("lastMysekaiGateCharacterReservedAt")]
		public long lastMysekaiGateCharacterReservedAt;
	}
}
