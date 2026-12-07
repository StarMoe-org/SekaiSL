using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCategorizedGachaWishRequest
	{
		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("gachaDetailFixedIds")]
		public int[] gachaDetailFixedIds;

		[global::MessagePack.KeyAttribute("gachaDetailLimitedIds")]
		public int[] gachaDetailLimitedIds;

		[global::MessagePack.KeyAttribute("gachaDetailNormalIds")]
		public int[] gachaDetailNormalIds;
	}
}
