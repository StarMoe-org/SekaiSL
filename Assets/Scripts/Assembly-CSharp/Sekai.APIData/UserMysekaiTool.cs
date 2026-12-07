using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiTool
	{
		[global::MessagePack.KeyAttribute("mysekaiToolId")]
		public int mysekaiToolId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.KeyAttribute("durability")]
		public int durability;

		[global::MessagePack.KeyAttribute("lastObtainedAt")]
		public long lastObtainedAt;
	}
}
