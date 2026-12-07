using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomMusicScorePublishedBookmarkResponse
	{
		[global::MessagePack.KeyAttribute("userCustomMusicScorePublished")]
		public UserCustomMusicScorePublishedResponse userCustomMusicScorePublished;

		[global::MessagePack.KeyAttribute("bookmarkedAt")]
		public long bookmarkedAt;
	}
}
