using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CustomMusicScoreOfficialCreatorPublishedBookmarkResponse
	{
		[global::MessagePack.KeyAttribute("customMusicScoreOfficialCreatorPublished")]
		public CustomMusicScoreOfficialCreatorPublishedResponse customMusicScoreOfficialCreatorPublished;

		[global::MessagePack.KeyAttribute("bookmarkedAt")]
		public long bookmarkedAt;
	}
}
