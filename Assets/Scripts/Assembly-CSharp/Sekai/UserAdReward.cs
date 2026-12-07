using System;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAdReward : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("lastPlayStartAt")]
		public ulong lastPlayStartAt;

		[global::MessagePack.KeyAttribute("lastRewardedAt")]
		public ulong lastRewardedAt;

		[global::MessagePack.KeyAttribute("dailyCount")]
		public int dailyCount;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime LastPlayStartDateTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime LastRewardedDateTime { get; private set; }

		public bool IsDateChange()
		{
			return TimeUtility.IsDateChange((long)lastRewardedAt);
		}

		public void UpdateDateTime()
		{
			global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(lastPlayStartAt);
			ulong timeStamp = lastRewardedAt;
			LastPlayStartDateTime = dateTime;
			LastRewardedDateTime = TimeUtility.TimestampToDateTime(timeStamp);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(lastPlayStartAt);
			ulong timeStamp = lastRewardedAt;
			LastPlayStartDateTime = dateTime;
			LastRewardedDateTime = TimeUtility.TimestampToDateTime(timeStamp);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
