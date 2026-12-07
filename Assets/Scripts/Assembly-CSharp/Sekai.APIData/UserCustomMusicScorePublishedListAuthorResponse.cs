using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomMusicScorePublishedListAuthorResponse
	{
		[global::MessagePack.KeyAttribute("userCustomMusicScorePublishedList")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> userCustomMusicScorePublishedList;

		[global::MessagePack.KeyAttribute("userCustomMusicScoreAuthorProfile")]
		public global::Sekai.UserFriendProfile userCustomMusicScoreAuthorProfile;
	}
}
