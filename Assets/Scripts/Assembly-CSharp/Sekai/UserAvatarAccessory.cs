using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAvatarAccessory
	{
		[global::MessagePack.KeyAttribute("avatarAccessoryId")]
		public int avatarAccessoryId;
	}
}
