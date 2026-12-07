using MessagePack;

namespace Sekai.StoryFavorite
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class GetFriendStoryFavoriteCommentsResponse
	{
		[global::MessagePack.KeyAttribute("friendStoryFavoriteComments")]
		public FriendStoryFavoriteComment[] friendStoryFavoriteComments;
	}
}
