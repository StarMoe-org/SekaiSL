using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAvatarCoordinate
	{
		[global::MessagePack.KeyAttribute("avatarCoordinateId")]
		public int avatarCoordinateId;
	}
}
