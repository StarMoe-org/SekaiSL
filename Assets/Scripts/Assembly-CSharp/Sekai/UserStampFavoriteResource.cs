using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStampFavoriteResource
	{
		[global::MessagePack.KeyAttribute("userStampFavoriteTabs")]
		public UserStampFavoriteTabs[] UserStampFavoriteTabs;

		[global::MessagePack.KeyAttribute("userStampFavorites")]
		public UserStampFavorite[] userStampFavorites;
	}
}
