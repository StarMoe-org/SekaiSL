using MessagePack;

namespace Sekai.StoryFavorite
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class FriendStoryFavoriteStatus
	{
		[global::MessagePack.KeyAttribute("storyId")]
		public int storyId;

		[global::MessagePack.KeyAttribute("favoriteFriendNames")]
		public string[] favoriteFriendNames;

		[global::MessagePack.KeyAttribute("isExistComment")]
		public bool isExistComment;
	}
}
