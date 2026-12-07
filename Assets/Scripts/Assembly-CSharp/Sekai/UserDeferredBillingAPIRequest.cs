using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserDeferredBillingAPIRequest
	{
		[global::MessagePack.KeyAttribute("orderId")]
		public string orderId;

		[global::MessagePack.KeyAttribute("productId")]
		public string productId;
	}
}
