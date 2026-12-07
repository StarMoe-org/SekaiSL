using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAvatarMotion
	{
		[global::MessagePack.KeyAttribute("avatarMotionId")]
		public int avatarMotionId;
	}
}
