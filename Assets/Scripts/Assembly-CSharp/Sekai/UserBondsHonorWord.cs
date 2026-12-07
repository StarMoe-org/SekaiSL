using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBondsHonorWord
	{
		[global::MessagePack.KeyAttribute("bondsHonorWordId")]
		public int bondsHonorWordId;

		[global::MessagePack.KeyAttribute("obtainedAt")]
		public long obtainedAt;
	}
}
