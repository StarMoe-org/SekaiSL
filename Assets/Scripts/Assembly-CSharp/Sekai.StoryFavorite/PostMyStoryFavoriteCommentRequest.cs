using MessagePack;

namespace Sekai.StoryFavorite
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class PostMyStoryFavoriteCommentRequest
	{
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
