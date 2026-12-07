using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserHonor
	{
		[global::MessagePack.KeyAttribute("honorId")]
		public int honorId;

		[global::MessagePack.KeyAttribute("level")]
		public int level;

		[global::MessagePack.KeyAttribute("obtainedAt")]
		public long obtainedAt;
	}
}
