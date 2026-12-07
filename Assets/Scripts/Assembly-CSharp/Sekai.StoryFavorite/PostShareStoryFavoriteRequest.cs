using MessagePack;

namespace Sekai.StoryFavorite
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class PostShareStoryFavoriteRequest
	{
		[global::MessagePack.IgnoreMemberAttribute]
		public int shareNo;

		[global::MessagePack.IgnoreMemberAttribute]
		public string storyType;

		[global::MessagePack.IgnoreMemberAttribute]
		public int storyId;
	}
}
