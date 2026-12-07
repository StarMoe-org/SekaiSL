using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserShop
	{
		[global::MessagePack.KeyAttribute("shopId")]
		public int shopId;

		[global::MessagePack.KeyAttribute("userShopItems")]
		public UserShopItem[] userShopItems;
	}
}
