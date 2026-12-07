using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAvatarMotionFavoriteRequest
	{
		[global::MessagePack.KeyAttribute("userAvatarMotionFavorites")]
		public UserAvatarMotionFavorite[] userAvatarMotionFavorites;
	}
}
