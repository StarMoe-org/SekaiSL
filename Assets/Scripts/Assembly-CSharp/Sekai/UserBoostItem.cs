using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBoostItem
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("boostItemId")]
		public int boostItemId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
