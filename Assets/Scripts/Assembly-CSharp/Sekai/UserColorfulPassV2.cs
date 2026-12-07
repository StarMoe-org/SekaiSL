using System;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserColorfulPassV2 : global::MessagePack.IMessagePackSerializationCallbackReceiver, IUserColorfulPass
	{
		[global::MessagePack.KeyAttribute("colorfulPassId")]
		public int colorfulPassId;

		[global::MessagePack.KeyAttribute("continuousBuyHighTierCount")]
		public int continuousBuyHighTierCount;

		[global::MessagePack.KeyAttribute("expiredAt")]
		public ulong expiredAt;

		[global::MessagePack.KeyAttribute("continuousBuyHighTierExpiredAt")]
		public ulong continuousBuyHighTierExpiredAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public int ColorfulPassId => colorfulPassId;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime ExpiredAt { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime ContinuousBuyHighTierExpiredAt { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool HasColorfulPass => ExpiredAt >= TimeUtility.GetCurrentTime();

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsBeforeContinuousExpiredAt => ContinuousBuyHighTierExpiredAt >= TimeUtility.GetCurrentTime();

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsUnPurchased => continuousBuyHighTierExpiredAt == 0L;

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(expiredAt);
			ulong timeStamp = continuousBuyHighTierExpiredAt;
			ExpiredAt = dateTime;
			ContinuousBuyHighTierExpiredAt = TimeUtility.TimestampToDateTime(timeStamp);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
