using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserEventExchange
	{
		public const string STATUS_EXCHANGEABLE = "exchangeable";

		public const string STATUS_OUT_PERIOD = "out_period";

		public const string STATUS_NOT_EXCHANGEABLE = "not_exchangeable";

		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("eventExchangeId")]
		public int eventExchangeId;

		[global::MessagePack.KeyAttribute("exchangeRemaining")]
		public int exchangeRemaining;

		[global::MessagePack.KeyAttribute("exchangeStatus")]
		public string exchangeStatus;
	}
}
