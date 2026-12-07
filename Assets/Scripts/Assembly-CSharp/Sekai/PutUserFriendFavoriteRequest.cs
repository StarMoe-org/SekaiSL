using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PutUserFriendFavoriteRequest
	{
		[global::MessagePack.KeyAttribute("favoriteUserIds")]
		public global::System.Collections.Generic.List<long> favoriteUserIds;
	}
}
