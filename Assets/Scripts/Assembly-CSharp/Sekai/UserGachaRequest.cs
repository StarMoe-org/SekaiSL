using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaRequest
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("gachaBehaviorId")]
		public int gachaBehaviorId;
	}
}
