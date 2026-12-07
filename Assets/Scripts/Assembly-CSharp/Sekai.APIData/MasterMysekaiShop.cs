using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiShop
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiShopType")]
		public string mysekaiShopType;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("mysekaiShopExchangeLimitType")]
		public string mysekaiShopExchangeLimitType;

		[global::MessagePack.KeyAttribute("mysekaiShopExchangeLimitValue")]
		public int mysekaiShopExchangeLimitValue;
	}
}
