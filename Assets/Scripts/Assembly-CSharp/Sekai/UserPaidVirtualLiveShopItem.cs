using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPaidVirtualLiveShopItem
	{
		[global::MessagePack.KeyAttribute("paidVirtualLiveShopItemIds")]
		public int[] paidVirtualLiveShopItemIds;
	}
}
