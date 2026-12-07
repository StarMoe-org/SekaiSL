using MessagePack;

namespace Sekai.StoryFavorite
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class GetStoryFavoriteCommentResponse
	{
		[global::MessagePack.KeyAttribute("userStoryFavorites")]
		public UserStoryComment[] userStoryFavorites;
	}
}
