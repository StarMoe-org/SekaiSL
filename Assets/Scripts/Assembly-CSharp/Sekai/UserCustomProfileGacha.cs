using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomProfileGacha
	{
		[global::MessagePack.KeyAttribute("customProfileGachaId")]
		public int customProfileGachaId;

		[global::MessagePack.KeyAttribute("customProfileGachaBehaviorId")]
		public int customProfileGachaBehaviorId;

		[global::MessagePack.KeyAttribute("count")]
		public int count;

		[global::MessagePack.KeyAttribute("lastSpinAt")]
		public long lastSpinAt;
	}
}
