using System;
using MessagePack;

namespace Sekai
{
	[global::System.ObsoleteAttribute("v2.5.0.より前の旧カラフルパスです。 v2.5.0リリース以降はUserColorfulPassV2を使ってください。")]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserColorfulPass : global::MessagePack.IMessagePackSerializationCallbackReceiver, IUserColorfulPass
	{
		[global::MessagePack.KeyAttribute("colorfulPassId")]
		public int colorfulPassId;

		[global::MessagePack.KeyAttribute("receiveDays")]
		public int receiveDays;

		[global::MessagePack.KeyAttribute("receivedAt")]
		public ulong receivedAt;

		[global::MessagePack.KeyAttribute("expiredAt")]
		public ulong expiredAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime ReceiveDateTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime ExpiredAt { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int ColorfulPassId => colorfulPassId;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool HasColorfulPass => ExpiredAt >= TimeUtility.GetCurrentTime();

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(receivedAt);
			ulong timeStamp = expiredAt;
			ReceiveDateTime = dateTime;
			ExpiredAt = TimeUtility.TimestampToDateTime(timeStamp);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
