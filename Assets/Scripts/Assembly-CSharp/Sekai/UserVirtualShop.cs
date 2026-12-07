using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualShop
	{
		[global::MessagePack.KeyAttribute("virtualShopId")]
		public int virtualShopId;

		[global::MessagePack.KeyAttribute("userVirtualShopItems")]
		public UserVirtualShopItem[] userVirtualShopItems;
	}
}
