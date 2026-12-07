using System;
using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class MasterWorldBloom : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int gameCharacterId;

		[global::MessagePack.KeyAttribute("chapterNo")]
		public int chapterNo;

		[global::MessagePack.KeyAttribute("chapterStartAt")]
		public long chapterStartAt;

		[global::MessagePack.KeyAttribute("aggregateAt")]
		public long aggregateAt;

		[global::MessagePack.KeyAttribute("chapterEndAt")]
		public long chapterEndAt;

		[global::MessagePack.KeyAttribute("costume2dId")]
		public int costume2dId;

		[global::MessagePack.KeyAttribute("isSupplemental")]
		public bool isSupplemental;

		[global::MessagePack.KeyAttribute("worldBloomChapterType")]
		public string worldBloomChapterType;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime ChapterStartAt => global::Sekai.TimeUtility.TimestampToDateTime(chapterStartAt);

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime AggregateAt => global::Sekai.TimeUtility.TimestampToDateTime(aggregateAt);

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime ChapterEndAt => global::Sekai.TimeUtility.TimestampToDateTime(chapterEndAt);

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsPlayable => global::Sekai.TimeUtility.IsWithinCurrentTime(chapterStartAt, aggregateAt);

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsInHolding => global::Sekai.TimeUtility.IsWithinCurrentTime(chapterStartAt, chapterEndAt);

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
		}
	}
}
