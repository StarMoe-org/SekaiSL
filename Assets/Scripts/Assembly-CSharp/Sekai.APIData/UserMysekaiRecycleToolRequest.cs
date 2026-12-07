using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiRecycleToolRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiToolId")]
		public int mysekaiToolId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
