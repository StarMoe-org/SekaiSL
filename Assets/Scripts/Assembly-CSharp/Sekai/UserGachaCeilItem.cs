using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaCeilItem
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("gachaCeilItemId")]
		public int gachaCeilItemId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
