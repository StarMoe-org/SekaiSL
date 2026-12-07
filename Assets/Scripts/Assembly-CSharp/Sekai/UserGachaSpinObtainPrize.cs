using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaSpinObtainPrize
	{
		[global::MessagePack.KeyAttribute("card")]
		public UserResource card;

		[global::MessagePack.KeyAttribute("newFlg")]
		public bool newFlg;

		[global::MessagePack.KeyAttribute("gachaLotteryType")]
		public string gachaLotteryType;

		[global::MessagePack.KeyAttribute("costume3d")]
		public UserResource[] costume3d;

		[global::MessagePack.KeyAttribute("cardExtra")]
		public UserResource[] cardExtra;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsGachaBonusFixPrize => gachaLotteryType == "fixed_gacha_bonus";
	}
}
