using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiShop
	{
		[global::MessagePack.KeyAttribute("mysekaiShopId")]
		public int mysekaiShopId;

		[global::MessagePack.KeyAttribute("count")]
		public int count;

		[global::MessagePack.KeyAttribute("totalCount")]
		public int totalCount;
	}
}
