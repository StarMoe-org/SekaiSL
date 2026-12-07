using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStamp
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("stampId")]
		public int stampId;

		[global::MessagePack.KeyAttribute("obtainedAt")]
		public ulong obtainedAt;
	}
}
