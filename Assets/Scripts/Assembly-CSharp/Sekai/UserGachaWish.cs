using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaWish
	{
		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("gachaDetailId")]
		public int gachaDetailId;
	}
}
