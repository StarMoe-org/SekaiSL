using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterShopItemCost
	{
		[global::MessagePack.KeyAttribute("shopItemId")]
		public int shopItemId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("cost")]
		public UserResource cost;
	}
}
