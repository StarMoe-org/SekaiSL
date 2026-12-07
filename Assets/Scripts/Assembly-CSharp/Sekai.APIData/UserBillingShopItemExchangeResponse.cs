using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBillingShopItemExchangeResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("userBillingShopExclusiveItems")]
		public global::System.Collections.Generic.List<global::Sekai.UserShopItemData> userBillingShopExclusiveItems;
	}
}
