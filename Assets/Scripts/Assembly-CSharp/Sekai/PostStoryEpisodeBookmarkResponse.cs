using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PostStoryEpisodeBookmarkResponse
	{
		[global::MessagePack.KeyAttribute("userStoryEpisodeBookmark")]
		public UserStoryEpisodeBookmark userStoryEpisodeBookmark;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;
	}
}
