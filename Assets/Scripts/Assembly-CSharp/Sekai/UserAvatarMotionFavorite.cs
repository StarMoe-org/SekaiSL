using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAvatarMotionFavorite
	{
		[global::MessagePack.KeyAttribute("avatarMotionId")]
		public int avatarMotionId;

		[global::MessagePack.KeyAttribute("num")]
		public int num;
	}
}
