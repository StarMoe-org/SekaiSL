using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class StoryEpisodeBookmarkResponse
	{
		[global::MessagePack.KeyAttribute("userStoryEpisodeBookmarks")]
		public UserStoryEpisodeBookmark[] userStoryEpisodeBookmarks;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;
	}
}
