using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBeforeBillingAPIRequest
	{
		[global::MessagePack.KeyAttribute("billingShopItemId")]
		public int billingShopItemId;
	}
}
