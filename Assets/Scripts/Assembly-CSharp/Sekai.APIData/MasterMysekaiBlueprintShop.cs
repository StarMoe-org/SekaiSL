using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiBlueprintShop
	{
		[global::MessagePack.KeyAttribute("mysekaiBlueprintShopItemLotteryType")]
		public string mysekaiBlueprintShopItemLotteryType;

		[global::MessagePack.KeyAttribute("consumeJewelQuantity")]
		public int consumeJewelQuantity;

		[global::MessagePack.KeyAttribute("purchaseLimit")]
		public int purchaseLimit;
	}
}
