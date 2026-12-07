using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStoryRecommendResponse
	{
		[global::MessagePack.MessagePackObjectAttribute(false)]
		public class UserStoryRecommend
		{
			[global::MessagePack.KeyAttribute("storyType")]
			public string storyType;

			[global::MessagePack.KeyAttribute("storyId")]
			public int storyId;

			[global::MessagePack.KeyAttribute("reason")]
			public string reason;

			[global::MessagePack.KeyAttribute("category")]
			public string category;

			[global::MessagePack.KeyAttribute("seq")]
			public int seq;

			[global::MessagePack.IgnoreMemberAttribute]
			public ReasonType ReasonType => reason.TryGetEnum<ReasonType>();

			[global::MessagePack.IgnoreMemberAttribute]
			public StoryType StoryType => storyType.TryGetEnum<StoryType>();

			[global::MessagePack.IgnoreMemberAttribute]
			public CategoryType Category => category.TryGetEnum<CategoryType>();
		}

		public enum CategoryType
		{
			continuously,
			random
		}

		public enum ReasonType
		{
			continuously,
			recommend,
			friend_favorite,
			main_story,
			latest_story,
			bookmark,
			once_again,
			next_story
		}

		[global::MessagePack.KeyAttribute("userStoryRecommends")]
		public UserStoryRecommend[] userStoryRecommends;
	}
}
