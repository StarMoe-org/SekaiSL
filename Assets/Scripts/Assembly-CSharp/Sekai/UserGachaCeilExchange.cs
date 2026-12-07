using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaCeilExchange
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("gachaCeilExchangeId")]
		public int gachaCeilExchangeId;

		[global::MessagePack.KeyAttribute("exchangeStatus")]
		public string exchangeStatus;

		[global::MessagePack.KeyAttribute("exchangeRemaining")]
		public int exchangeRemaining;

		
	}
}
