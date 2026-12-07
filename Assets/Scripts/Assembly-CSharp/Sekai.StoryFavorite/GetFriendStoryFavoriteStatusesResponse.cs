using MessagePack;

namespace Sekai.StoryFavorite
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class GetFriendStoryFavoriteStatusesResponse
	{
		[global::MessagePack.KeyAttribute("friendStoryFavoriteStatuses")]
		public FriendStoryFavoriteStatus[] friendStoryFavoriteStatuses;
	}
}
