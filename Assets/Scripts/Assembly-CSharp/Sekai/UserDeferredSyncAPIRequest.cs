using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserDeferredSyncAPIRequest
	{
		[global::MessagePack.KeyAttribute("userUnprocessedOrders")]
		public global::System.Collections.Generic.List<global::Sekai.UserDeferredBillingAPIRequest> userUnprocessedOrders;
	}
}
