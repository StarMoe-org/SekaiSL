using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PatchStoryEpisodeBookmarkRequest
	{
		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("bookmarkNameEditStatus")]
		public string bookmarkNameEditStatus;
	}
}
