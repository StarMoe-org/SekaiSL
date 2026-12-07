using System;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterRankMatchSeason : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("aggregatedAt")]
		public long aggregatedAt;

		[global::MessagePack.KeyAttribute("rankingPublishedAt")]
		public long rankingPublishedAt;

		[global::MessagePack.KeyAttribute("batchExecutionAt")]
		public long batchExecutionAt;

		[global::MessagePack.KeyAttribute("distributionStartAt")]
		public long distributionStartAt;

		[global::MessagePack.KeyAttribute("distributionEndAt")]
		public long distributionEndAt;

		[global::MessagePack.KeyAttribute("closedAt")]
		public long closedAt;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("isDisplayResult")]
		public bool isDisplayResult;

		[global::MessagePack.KeyAttribute("rankMatchSeasonPlayableTimes")]
		public MasterRankMatchSeasonPlayableTime[] rankMatchSeasonPlayableTime;

		[global::MessagePack.KeyAttribute("rankMatchSeasonTierMusics")]
		public MasterRankMatchSeasonTierMusic[] rankMatchSeasonTierMusic;

		[global::MessagePack.KeyAttribute("rankMatchSeasonTierRewards")]
		public MasterRankMatchSeasonTierReward[] rankMatchSeasonTierReward;

		[global::MessagePack.KeyAttribute("rankMatchSeasonTierMusicPlayLevels")]
		public MasterRankMatchSeasonTierMusicPlayLevels[] rankMatchSeasonTierMusicPlayLevels;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime StartTime;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime AggregateTime;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime EndTime;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime RankingPublishedTime;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime BatchExecutionTime;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime DistributionStartTime;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime DistributionEndTime;

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			global::System.DateTime startTime = TimeUtility.TimestampToDateTime(startAt);
			long timestamp = aggregatedAt;
			StartTime = startTime;
			global::System.DateTime aggregateTime = TimeUtility.TimestampToDateTime(timestamp);
			long timestamp2 = closedAt;
			AggregateTime = aggregateTime;
			global::System.DateTime endTime = TimeUtility.TimestampToDateTime(timestamp2);
			long timestamp3 = rankingPublishedAt;
			EndTime = endTime;
			global::System.DateTime rankingPublishedTime = TimeUtility.TimestampToDateTime(timestamp3);
			long timestamp4 = batchExecutionAt;
			RankingPublishedTime = rankingPublishedTime;
			global::System.DateTime batchExecutionTime = TimeUtility.TimestampToDateTime(timestamp4);
			long timestamp5 = distributionStartAt;
			BatchExecutionTime = batchExecutionTime;
			global::System.DateTime distributionStartTime = TimeUtility.TimestampToDateTime(timestamp5);
			long timestamp6 = distributionEndAt;
			DistributionStartTime = distributionStartTime;
			DistributionEndTime = TimeUtility.TimestampToDateTime(timestamp6);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
