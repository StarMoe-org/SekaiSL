using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PostStoryEpisodeBookmarkRequest
	{
		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("thumbnail")]
		public string thumbnail;

		[global::MessagePack.KeyAttribute("bookmarkNameEditStatus")]
		public string bookmarkNameEditStatus;
	}
}
