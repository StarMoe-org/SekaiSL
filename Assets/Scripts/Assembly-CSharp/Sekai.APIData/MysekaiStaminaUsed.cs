using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiStaminaUsed
	{
		[global::MessagePack.KeyAttribute("mysekaiStaminaType")]
		public string mysekaiStaminaType;

		[global::MessagePack.KeyAttribute("rest")]
		public int rest;
	}
}
