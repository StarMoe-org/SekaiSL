using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiBlueprintShopItem : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("mysekaiBlueprintId")]
		public int mysekaiBlueprintId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintShopItemLotteryType")]
		public string mysekaiBlueprintShopItemLotteryType;

		[global::MessagePack.KeyAttribute("isBought")]
		public bool isBought;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
		}
	}
}
