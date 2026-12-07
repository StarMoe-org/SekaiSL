using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMaterialExchange
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("materialExchangeId")]
		public int materialExchangeId;

		[global::MessagePack.KeyAttribute("exchangeCount")]
		public int exchangeCount;

		[global::MessagePack.KeyAttribute("totalExchangeCount")]
		public int totalExchangeCount;

		[global::MessagePack.KeyAttribute("lastExchangedAt")]
		public long lastExchangedAt;

		[global::MessagePack.KeyAttribute("exchangeStatus")]
		public string exchangeStatus;

		[global::MessagePack.KeyAttribute("exchangeRemaining")]
		public int exchangeRemaining;

		[global::MessagePack.KeyAttribute("refreshedAt")]
		public long refreshedAt;
	}
}
