using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CustomMusicScoreBookmarkListResponse
	{
		[global::MessagePack.KeyAttribute("userCustomMusicScoreBookmarkList")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse> userCustomMusicScoreBookmarkList;

		[global::MessagePack.KeyAttribute("customMusicScoreOfficialCreatorBookmarkList")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse> customMusicScoreOfficialCreatorBookmarkList;
	}
}
