using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBillingHistory
	{
		[global::MessagePack.KeyAttribute("billingShopItemId")]
		public int billingShopItemId;

		[global::MessagePack.KeyAttribute("platform")]
		public string platform;

		[global::MessagePack.KeyAttribute("billingStatus")]
		public string billingStatus;

		[global::MessagePack.KeyAttribute("price")]
		public int price;

		[global::MessagePack.KeyAttribute("transactionId")]
		public string transactionId;

		[global::MessagePack.KeyAttribute("orderId")]
		public string orderId;
	}
}
