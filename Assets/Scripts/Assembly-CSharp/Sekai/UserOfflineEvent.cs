using System;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserOfflineEvent
	{
		[global::MessagePack.KeyAttribute("offlineEventId")]
		public int offlineEventId;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("displayStartAt")]
		public long displayStartAt;

		[global::MessagePack.KeyAttribute("entryEvaluationStartAt")]
		public long entryEvaluationStartAt;

		[global::MessagePack.KeyAttribute("entryEvaluationEndAt")]
		public long entryEvaluationEndAt;

		[global::MessagePack.KeyAttribute("entryStartAt")]
		public long entryStartAt;

		[global::MessagePack.KeyAttribute("entryEndAt")]
		public long entryEndAt;

		[global::MessagePack.KeyAttribute("conditionContinuousBuyHighTierCount")]
		public int conditionContinuousBuyHighTierCount;

		[global::MessagePack.KeyAttribute("url")]
		public string url;

		[global::MessagePack.KeyAttribute("offlineEventEntryStatus")]
		public string offlineEventEntryStatus;

		[global::MessagePack.IgnoreMemberAttribute]
		public OfflineEventEntryStatus OfflineEventEntryStatus => offlineEventEntryStatus.TryGetEnum<OfflineEventEntryStatus>();

		public global::System.DateTime GetDisplayStartAt()
		{
			return TimeUtility.TimestampToDateTime(displayStartAt);
		}

		public global::System.DateTime GetEntryEvaluationStartAt()
		{
			return TimeUtility.TimestampToDateTime(entryEvaluationStartAt);
		}

		public global::System.DateTime GetEntryEvaluationEndAt()
		{
			return TimeUtility.TimestampToDateTime(entryEvaluationEndAt);
		}

		public global::System.DateTime GetEntryStartAt()
		{
			return TimeUtility.TimestampToDateTime(entryStartAt);
		}

		public global::System.DateTime GetEntryEndAt()
		{
			return TimeUtility.TimestampToDateTime(entryEndAt);
		}

		public bool IsDisplay(long targetDateTime)
		{
			return TimeUtility.IsWithinTime(targetDateTime, displayStartAt, entryEndAt);
		}
	}
}
