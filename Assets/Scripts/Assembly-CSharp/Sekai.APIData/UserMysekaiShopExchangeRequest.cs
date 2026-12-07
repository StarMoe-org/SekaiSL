using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiShopExchangeRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiShopId")]
		public int mysekaiShopId;

		[global::MessagePack.KeyAttribute("count")]
		public int count;
	}
}
