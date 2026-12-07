using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStoryEpisodeBookmark
	{
		[global::MessagePack.KeyAttribute("storyId")]
		public int storyId;

		[global::MessagePack.KeyAttribute("storyEpisodeId")]
		public int storyEpisodeId;

		[global::MessagePack.KeyAttribute("talkId")]
		public int talkId;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("thumbnailPath")]
		public string thumbnailPath;

		[global::MessagePack.KeyAttribute("createdAt")]
		public long createdAt;
	}
}
