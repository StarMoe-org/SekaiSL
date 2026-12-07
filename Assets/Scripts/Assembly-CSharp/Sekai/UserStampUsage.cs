using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStampUsage
	{
		[global::MessagePack.KeyAttribute("stampId")]
		public int stampId;

		[global::MessagePack.KeyAttribute("count")]
		public int count;
	}
}
