using MessagePack;

namespace Sekai.StoryFavorite
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStoryFavorite
	{
		[global::MessagePack.KeyAttribute("shareNo")]
		public int shareNo;

		[global::MessagePack.KeyAttribute("storyType")]
		public string storyType;

		[global::MessagePack.KeyAttribute("storyId")]
		public int storyId;

		[global::MessagePack.KeyAttribute("comment")]
		public string comment;

		[global::MessagePack.KeyAttribute("isSpoiler")]
		public bool isSpoiler;
	}
}
