using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGiftGachaWishRequest
	{
		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("giftGachaExchangeId")]
		public int giftGachaExchangeId;
	}
}
