using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserShopItem
	{
		public const string STATUS_SALE = "sale";

		public const string STATUS_FORBIDDEN = "forbidden";

		public const string STATUS_SOLD_OUT = "sold_out";

		[global::MessagePack.KeyAttribute("shopItemId")]
		public int shopItemId;

		[global::MessagePack.KeyAttribute("level")]
		public int level;

		[global::MessagePack.KeyAttribute("status")]
		public string status;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsSale => status == "sale";
	}
}
