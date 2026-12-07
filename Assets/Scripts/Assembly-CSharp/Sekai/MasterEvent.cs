using System;
using CP;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterEvent : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("eventType")]
		public string eventType;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("bgmAssetbundleName")]
		public string bgmAssetbundleName;

		[global::MessagePack.KeyAttribute("eventOnlyComponentDisplayStartAt")]
		public long eventOnlyComponentDisplayStartAt;

		[global::MessagePack.KeyAttribute("eventOnlyComponentDisplayEndAt")]
		public long eventOnlyComponentDisplayEndAt;

		[global::MessagePack.KeyAttribute("eventPointAssetbundleName")]
		public string eventPointAssetbundleName;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("aggregateAt")]
		public long aggregateAt;

		[global::MessagePack.KeyAttribute("rankingAnnounceAt")]
		public long rankingAnnounceAt;

		[global::MessagePack.KeyAttribute("distributionStartAt")]
		public long distributionStartAt;

		[global::MessagePack.KeyAttribute("closedAt")]
		public long closedAt;

		[global::MessagePack.KeyAttribute("distributionEndAt")]
		public long distributionEndAt;

		[global::MessagePack.KeyAttribute("standbyScreenDisplayStartAt")]
		public long standbyScreenDisplayStartAt;

		[global::MessagePack.KeyAttribute("eventRankingRewardRanges")]
		public EventRankingRewardRange[] eventRankingRewardRanges;

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int? virtualLiveId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("eventBreakTimeId")]
		public int? eventBreakTimeId;

		[global::MessagePack.KeyAttribute("isCountLeaderCharacterPlay")]
		public bool isCountLeaderCharacterPlay;

		[global::MessagePack.IgnoreMemberAttribute]
		public GameEventType EventType;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime DisplayableStartTime;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime StartTime;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime AggregateTime;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime RankingAnnounceAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime EndTime;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime StandbyScreenDisplayStartAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType BonusUnitType => global::CP.TextUtility.StringToEnum(unit, UnitType.none);

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			EventType = eventType.TryGetEnum(GameEventType.undefined);
			global::System.DateTime displayableStartTime = TimeUtility.TimestampToDateTime(eventOnlyComponentDisplayStartAt);
			long timestamp = startAt;
			DisplayableStartTime = displayableStartTime;
			global::System.DateTime startTime = TimeUtility.TimestampToDateTime(timestamp);
			long timestamp2 = aggregateAt;
			StartTime = startTime;
			global::System.DateTime aggregateTime = TimeUtility.TimestampToDateTime(timestamp2);
			long timestamp3 = rankingAnnounceAt;
			AggregateTime = aggregateTime;
			global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(timestamp3);
			long timestamp4 = closedAt;
			RankingAnnounceAt = dateTime;
			global::System.DateTime endTime = TimeUtility.TimestampToDateTime(timestamp4);
			long timestamp5 = standbyScreenDisplayStartAt;
			EndTime = endTime;
			StandbyScreenDisplayStartAt = TimeUtility.TimestampToDateTime(timestamp5);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		public bool IsPlayableEvent()
		{
			return EventUtility.IsPlayableEvent(this);
		}

		public bool IsWorldBloomEvent()
		{
			return eventType == $"{GameEventType.world_bloom}";
		}

		public bool HasVirtualLive()
		{
			if (((int?)virtualLiveId).HasValue)
			{
				return virtualLiveId.Value != 0;
			}
			return false;
		}
	}
}
