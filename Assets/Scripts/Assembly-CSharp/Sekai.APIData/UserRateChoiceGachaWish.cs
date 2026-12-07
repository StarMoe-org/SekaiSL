using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserRateChoiceGachaWish
	{
		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("gachaDetailId")]
		public int gachaDetailId;

		[global::MessagePack.KeyAttribute("rateChoiceGachaWishId")]
		public int rateChoiceGachaWishId;
	}
}
