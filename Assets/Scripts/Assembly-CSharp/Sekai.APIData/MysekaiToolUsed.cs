using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiToolUsed
	{
		[global::MessagePack.KeyAttribute("mysekaiToolId")]
		public int mysekaiToolId;

		[global::MessagePack.KeyAttribute("useCount")]
		public int useCount;

		[global::MessagePack.KeyAttribute("durability")]
		public int durability;
	}
}
