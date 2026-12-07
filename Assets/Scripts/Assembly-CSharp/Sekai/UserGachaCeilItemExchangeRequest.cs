using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaCeilItemExchangeRequest
	{
		[global::MessagePack.KeyAttribute("gachaExchangeId")]
		public int gachaExchangeId;

		[global::MessagePack.KeyAttribute("exchangeCount")]
		public int exchangeCount;

		[global::MessagePack.KeyAttribute("gachaCeilExchangeSubstituteCostId")]
		public int gachaCeilExchangeSubstituteCostId;

		[global::MessagePack.KeyAttribute("substituteCostCount")]
		public int substituteCostCount;
	}
}
