using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStampFavoriteResource
	{
		[global::MessagePack.KeyAttribute("userStampFavoriteTabs")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserStampFavoriteTab> userStampFavoriteTabs;

		[global::MessagePack.KeyAttribute("userStampFavorites")]
		public global::System.Collections.Generic.List<global::Sekai.UserStampFavorite> userStampFavorites;
	}
}
