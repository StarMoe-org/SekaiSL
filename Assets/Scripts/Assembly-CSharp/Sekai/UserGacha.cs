using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGacha
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("gachaBehaviorId")]
		public int gachaBehaviorId;

		[global::MessagePack.KeyAttribute("count")]
		public int count;

		[global::MessagePack.KeyAttribute("lastSpinAt")]
		public long lastSpinAt;
	}
}
