using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStampUseHistory
	{
		[global::MessagePack.KeyAttribute("stampId")]
		public int stampId;

		[global::MessagePack.KeyAttribute("useCount")]
		public int useCount;
	}
}
