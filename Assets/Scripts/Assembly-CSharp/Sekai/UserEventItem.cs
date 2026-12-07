using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserEventItem
	{
		[global::MessagePack.KeyAttribute("eventItemId")]
		public int eventItemId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
