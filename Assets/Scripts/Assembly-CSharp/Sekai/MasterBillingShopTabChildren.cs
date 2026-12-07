using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBillingShopTabChildren
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("billingShopTabParentId")]
		public int billingShopTabParentId;

		[global::MessagePack.KeyAttribute("billingShopItemType")]
		public string billingShopItemType;

		[global::MessagePack.KeyAttribute("name")]
		public string name;
	}
}
