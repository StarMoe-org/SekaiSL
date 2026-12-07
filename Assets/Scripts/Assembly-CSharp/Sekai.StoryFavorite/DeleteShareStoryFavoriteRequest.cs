using MessagePack;

namespace Sekai.StoryFavorite
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class DeleteShareStoryFavoriteRequest
	{
		[global::MessagePack.IgnoreMemberAttribute]
		public int shareNo;
	}
}
