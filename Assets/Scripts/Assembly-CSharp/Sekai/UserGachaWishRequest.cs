using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaWishRequest
	{
		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("gachaDetailIds")]
		public int[] gachaDetailIds;
	}
}
