using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserRateChoiceGachaWishRequest
	{
		[global::MessagePack.MessagePackObjectAttribute(false)]
		public class RateChoiceGachaDetail
		{
			[global::MessagePack.KeyAttribute("rateChoiceGachaWishId")]
			public int rateChoiceGachaWishId;

			[global::MessagePack.KeyAttribute("gachaDetailId")]
			public int gachaDetailId;
		}

		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("rateChoiceGachaDetails")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserRateChoiceGachaWishRequest.RateChoiceGachaDetail> rateChoiceGachaDetails;
	}
}
