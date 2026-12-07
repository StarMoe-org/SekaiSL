using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserUnprocessedOrder
	{
		public const string STATUS_UNPROCESSED = "unprocessed";

		public const string STATUS_PROCESSED = "processed";

		[global::MessagePack.KeyAttribute("orderId")]
		public string orderId;

		[global::MessagePack.KeyAttribute("productId")]
		public string productId;

		[global::MessagePack.KeyAttribute("unprocessedOrderStatus")]
		public string unprocessedOrderStatus;
	}
}
