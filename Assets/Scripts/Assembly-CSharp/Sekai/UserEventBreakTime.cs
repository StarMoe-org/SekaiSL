using System;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserEventBreakTime : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime LastDecreaseAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime? LastIncreaseAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime? PlayTimeUsedUpdatedAt;

		[global::MessagePack.KeyAttribute("eventId")]
		public int eventId;

		[global::MessagePack.KeyAttribute("worldBloomId")]
		public int? worldBloomId;

		[global::MessagePack.KeyAttribute("currentPoint")]
		public int currentPoint;

		[global::MessagePack.KeyAttribute("lastDecreaseAt")]
		public long lastDecreaseAt;

		[global::MessagePack.KeyAttribute("lastIncreaseAt")]
		public long? lastIncreaseAt;

		[global::MessagePack.KeyAttribute("playTimeUsedMillis")]
		public long playTimeUsedMillis;

		[global::MessagePack.KeyAttribute("playTimeUsedUpdatedAt")]
		public long? playTimeUsedUpdatedAt;

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(lastDecreaseAt);
			bool hasValue = ((long?)lastIncreaseAt).HasValue;
			LastDecreaseAt = dateTime;
			global::System.DateTime? dateTime2;
			if (hasValue)
			{
				global::System.DateTime value = TimeUtility.TimestampToDateTime(lastIncreaseAt.Value);
				dateTime2 = null;
				dateTime2 = value;
			}
			else
			{
				dateTime2 = null;
			}
			bool hasValue2 = ((long?)playTimeUsedUpdatedAt).HasValue;
			LastIncreaseAt = dateTime2;
			global::System.DateTime? dateTime3;
			if (hasValue2)
			{
				global::System.DateTime value2 = TimeUtility.TimestampToDateTime(playTimeUsedUpdatedAt.Value);
				dateTime3 = null;
				dateTime3 = value2;
			}
			else
			{
				dateTime3 = null;
			}
			PlayTimeUsedUpdatedAt = dateTime3;
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
