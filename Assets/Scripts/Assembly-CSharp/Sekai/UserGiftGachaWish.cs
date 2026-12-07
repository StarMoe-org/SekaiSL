using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGiftGachaWish
	{
		[global::MessagePack.KeyAttribute("userId")]
		public int userId;

		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("giftGachaExchangeId")]
		public int giftGachaExchangeId;

		[global::MessagePack.KeyAttribute("createdAt")]
		public long createdAt;

		[global::MessagePack.KeyAttribute("updatedAt")]
		public long updatedAt;
	}
}
