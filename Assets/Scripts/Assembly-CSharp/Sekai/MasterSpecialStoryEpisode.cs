using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterSpecialStoryEpisode 
	{
		public enum BehaviourType
		{
			none,
			area
		}

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("specialStoryId")]
		public int specialStoryId;

		[global::MessagePack.KeyAttribute("episodeNo")]
		public int episodeNo;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("scenarioId")]
		public string scenarioId;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("rewardResourceBoxIds")]
		public int[] rewardResourceBoxIds;

		[global::MessagePack.KeyAttribute("isAbleSkip")]
		public bool isAbleSkip;

		[global::MessagePack.KeyAttribute("specialStoryEpisodeType")]
		public string specialStoryEpisodeType = string.Empty;

		[global::MessagePack.KeyAttribute("specialStoryEpisodeTypeId")]
		public int specialStoryEpisodeTypeId;

		[global::MessagePack.KeyAttribute("isActionSetRefresh")]
		public bool isActionSetRefresh;

		[global::MessagePack.IgnoreMemberAttribute]
		public BehaviourType SpecialStoryEpisodeType => specialStoryEpisodeType.TryGetEnum(BehaviourType.none);

		[global::MessagePack.IgnoreMemberAttribute]
		public int Id => id;

		[global::MessagePack.IgnoreMemberAttribute]
		public int ChapterNo => 1;

		[global::MessagePack.IgnoreMemberAttribute]
		public int EpisodeNo => episodeNo;

		[global::MessagePack.IgnoreMemberAttribute]
		public string Title => title;

		[global::MessagePack.IgnoreMemberAttribute]
		public string AssetbundleName => assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public string ScenarioId => scenarioId;

		[global::MessagePack.IgnoreMemberAttribute]
		public int ReleaseConditionId => releaseConditionId;

		[global::MessagePack.IgnoreMemberAttribute]
		public int[] RewardResourceBoxIds => rewardResourceBoxIds;

		[global::MessagePack.IgnoreMemberAttribute]
		public StoryType StoryType => StoryType.special_story;

		[global::MessagePack.IgnoreMemberAttribute]
		public long LimitedReleaseStartAt => 0L;

		[global::MessagePack.IgnoreMemberAttribute]
		public long LimitedReleaseEndAt => 0L;
	}
}
