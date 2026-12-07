using System;
using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterVirtualLiveSchedule : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("noticeGroupId")]
		public string noticeGroupId;

		[global::MessagePack.KeyAttribute("isAfterEvent")]
		public bool isAfterEvent;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime StartTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime EndTime { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(startAt);
			long timestamp = endAt;
			StartTime = dateTime;
			EndTime = TimeUtility.TimestampToDateTime(timestamp);
			global::CP.TextUtility.Intern(ref noticeGroupId);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
