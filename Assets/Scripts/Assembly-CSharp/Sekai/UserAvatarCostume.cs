using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAvatarCostume
	{
		[global::MessagePack.KeyAttribute("avatarCostumeId")]
		public int avatarCostumeId;
	}
}
