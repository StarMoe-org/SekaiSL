using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPlatformInherit
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;
	}
}
