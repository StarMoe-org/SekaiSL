using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBookmarkedStory
	{
		[global::MessagePack.KeyAttribute("storyId")]
		public int storyId;

		[global::MessagePack.KeyAttribute("storyType")]
		public string storyType;

		[global::MessagePack.IgnoreMemberAttribute]
		public StoryType BookMarkStoryType => storyType.TryGetEnum<StoryType>();
	}
}
