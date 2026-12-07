using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiItem
	{
		[global::MessagePack.KeyAttribute("mysekaiItemId")]
		public int mysekaiItemId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.KeyAttribute("lastObtainedAt")]
		public long lastObtainedAt;
	}
}
