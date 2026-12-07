using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAvatarSkinColor
	{
		[global::MessagePack.KeyAttribute("avatarSkinColorId")]
		public int avatarSkinColorId;
	}
}
