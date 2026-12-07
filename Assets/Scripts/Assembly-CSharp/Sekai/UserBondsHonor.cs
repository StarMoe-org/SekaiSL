using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBondsHonor
	{
		[global::MessagePack.KeyAttribute("bondsHonorId")]
		public int bondsHonorId;

		[global::MessagePack.KeyAttribute("level")]
		public int level;

		[global::MessagePack.KeyAttribute("obtainedAt")]
		public long obtainedAt;

		[global::MessagePack.KeyAttribute("description")]
		public string description;
	}
}
