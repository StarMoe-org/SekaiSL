using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAvatarRequest
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("avatarCostumeId")]
		public int? avatarCostumeId;

		[global::MessagePack.KeyAttribute("avatarAccessoryId")]
		public int? avatarAccessoryId;

		[global::MessagePack.KeyAttribute("avatarSkinColorId")]
		public int? avatarSkinColorId;

		[global::MessagePack.KeyAttribute("avatarCoordinateId")]
		public int? avatarCoordinateId;
	}
}
