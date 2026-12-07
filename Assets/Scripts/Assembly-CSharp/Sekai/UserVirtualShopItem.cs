using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualShopItem
	{
		public const string STATUS_SALE = "sale";

		public const string STATUS_SOLD_OUT = "sold_out";

		[global::MessagePack.KeyAttribute("virtualShopId")]
		public int virtualShopId;

		[global::MessagePack.KeyAttribute("virtualShopItemId")]
		public int virtualShopItemId;

		[global::MessagePack.KeyAttribute("status")]
		public string status;

		[global::MessagePack.KeyAttribute("buyCount")]
		public int buyCount;
	}
}
