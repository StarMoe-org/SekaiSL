using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterVirtualShop
	{
		public enum VirtualShopType
		{
			@event,
			birthday,
			special_live,
			virtual_live_ticket,
			other
		}

		public enum VirtualShopDisplayType
		{
			out_of_scope,
			normal,
			divide_bonus_info
		}

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("virtualShopType")]
		public string virtualShopType;

		[global::MessagePack.KeyAttribute("virtualShopItems")]
		public MasterVirtualShopItem[] virtualShopItems;

		[global::MessagePack.KeyAttribute("virtualShopDisplayType")]
		public string virtualShopDisplayType;

		[global::MessagePack.IgnoreMemberAttribute]
		public VirtualShopType ShopType => global::CP.TextUtility.StringToEnum(virtualShopType, VirtualShopType.other);

		[global::MessagePack.IgnoreMemberAttribute]
		public VirtualShopDisplayType DisplayType => global::CP.TextUtility.StringToEnum(virtualShopDisplayType, VirtualShopDisplayType.normal);
	}
}
