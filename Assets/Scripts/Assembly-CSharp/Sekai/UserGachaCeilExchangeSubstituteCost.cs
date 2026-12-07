using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaCeilExchangeSubstituteCost
	{
		[global::MessagePack.KeyAttribute("gachaCeilExchangeId")]
		public int gachaCeilExchangeId;

		[global::MessagePack.KeyAttribute("substituteCostUsedCount")]
		public int substituteCostUsedCount;
	}
}
