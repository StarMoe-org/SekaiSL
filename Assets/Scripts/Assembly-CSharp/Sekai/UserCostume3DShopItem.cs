using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCostume3DShopItem
	{
		[global::MessagePack.KeyAttribute("costume3dShopItemId")]
		public int costume3dShopItemId;

		[global::MessagePack.KeyAttribute("status")]
		public string status;

		[global::MessagePack.IgnoreMemberAttribute]
		public SaleStatus Status => global::CP.TextUtility.StringToEnum(status, SaleStatus.sale);
	}
}
