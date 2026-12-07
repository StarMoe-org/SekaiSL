using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterPaidVirtualLiveShopItem
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("paidVirtualLiveShopItemPurchaseType")]
		public string paidVirtualLiveShopItemPurchaseType;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("paidVirtualLiveShopItemGroupId")]
		public int? paidVirtualLiveShopItemGroupId;

		[global::MessagePack.KeyAttribute("paidVirtualLiveShopCosts")]
		public MasterPaidVirtualLiveShopCost[] paidVirtualLiveShopCosts;

		
	}
}
