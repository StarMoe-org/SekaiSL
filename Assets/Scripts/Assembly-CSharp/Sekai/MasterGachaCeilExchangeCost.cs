using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGachaCeilExchangeCost
	{
		[global::MessagePack.KeyAttribute("gachaCeilExchangeId")]
		public int gachaCeilExchangeId;

		[global::MessagePack.KeyAttribute("gachaCeilItemId")]
		public int gachaCeilItemId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		[global::MessagePack.KeyAttribute("resourceId")]
		public int resourceId;

		[global::MessagePack.KeyAttribute("substituteCostId")]
		public int substituteCostId;
	}
}
