using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGachaCeilExchange : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const int GACHA_CEIL_TICKET_MATERIAL_ID = 47;

		public const int GACHA_CEIL_TICKET_LIMITED_MATERIAL_ID = 48;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("gachaCeilExchangeSummaryId")]
		public int gachaCeilExchangeSummaryId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("exchangeLimit")]
		public int exchangeLimit;

		[global::MessagePack.KeyAttribute("gachaCeilExchangeLabelType")]
		public string gachaCeilExchangeLabelType;

		[global::MessagePack.KeyAttribute("gachaCeilExchangeCost")]
		public MasterGachaCeilExchangeCost gachaCeilExchangeCost;

		[global::MessagePack.KeyAttribute("substituteLimit")]
		public int substituteLimit;

		[global::MessagePack.KeyAttribute("gachaCeilExchangeSubstituteCosts")]
		public MasterGachaCeilExchangeSubstituteCost[] substituteCosts;

		

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			
		}
	}
}
