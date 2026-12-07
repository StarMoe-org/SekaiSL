using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAvatarMotionUsage
	{
		[global::MessagePack.KeyAttribute("avatarMotionId")]
		public int avatarMotionId;

		[global::MessagePack.KeyAttribute("count")]
		public int count;
	}
}
