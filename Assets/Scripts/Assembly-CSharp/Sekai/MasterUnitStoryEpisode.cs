using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterUnitStoryEpisode :  global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("unitStoryEpisodeGroupId")]
		public int unitStoryEpisodeGroupId;

		[global::MessagePack.KeyAttribute("unitEpisodeCategory")]
		public string unitEpisodeCategory;

		[global::MessagePack.KeyAttribute("chapterNo")]
		public int chapterNo;

		[global::MessagePack.KeyAttribute("episodeNo")]
		public int episodeNo;

		[global::MessagePack.KeyAttribute("episodeNoLabel")]
		public string episodeNoLabel;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("scenarioId")]
		public string scenarioId;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("andReleaseConditionId")]
		public int andReleaseConditionId;

		[global::MessagePack.KeyAttribute("rewardResourceBoxIds")]
		public int[] rewardResourceBoxIds;

		[global::MessagePack.KeyAttribute("limitedReleaseStartAt")]
		public long limitedReleaseStartAt;

		[global::MessagePack.KeyAttribute("limitedReleaseEndAt")]
		public long limitedReleaseEndAt;

		

		[global::MessagePack.IgnoreMemberAttribute]
		public int Id => id;

		[global::MessagePack.IgnoreMemberAttribute]
		public int ChapterNo => chapterNo;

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
		public StoryType StoryType => StoryType.unit_story;

		[global::MessagePack.IgnoreMemberAttribute]
		public long LimitedReleaseStartAt => limitedReleaseStartAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public long LimitedReleaseEndAt => limitedReleaseEndAt;

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			
		}
	}
}
