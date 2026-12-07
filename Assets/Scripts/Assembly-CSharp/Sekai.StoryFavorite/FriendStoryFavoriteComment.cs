using MessagePack;

namespace Sekai.StoryFavorite
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class FriendStoryFavoriteComment
	{
		[global::MessagePack.KeyAttribute("friendUserId")]
		public long friendUserId;

		[global::MessagePack.KeyAttribute("friendName")]
		public string friendName;

		[global::MessagePack.KeyAttribute("comment")]
		public string comment;

		[global::MessagePack.KeyAttribute("isSpoiler")]
		public bool isSpoiler;
	}
}
