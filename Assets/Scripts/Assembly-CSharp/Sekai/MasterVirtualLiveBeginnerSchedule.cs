using System;
using System.Globalization;
using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterVirtualLiveBeginnerSchedule : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("dayOfWeek")]
		public string dayOfWeek;

		[global::MessagePack.KeyAttribute("startTime")]
		public string startTime;

		[global::MessagePack.KeyAttribute("endTime")]
		public string endTime;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DayOfWeek DayOfWeek => global::CP.TextUtility.StringToEnum(global::System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dayOfWeek), global::System.DayOfWeek.Sunday);

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.TimeSpan StartTimeSpan { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.TimeSpan EndTimeSpan { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime FirstLiveStartTime => TimeUtility.GetNearestDayOfWeekFromTutorialEndTime(DayOfWeek) + StartTimeSpan;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime FirstLiveEndTime => TimeUtility.GetNearestDayOfWeekFromTutorialEndTime(DayOfWeek) + EndTimeSpan;

		[global::MessagePack.IgnoreMemberAttribute]
		public long FirstLiveStartTimeStamp => TimeUtility.DateTimeToTimestamp(FirstLiveStartTime);

		[global::MessagePack.IgnoreMemberAttribute]
		public long FirstLiveEndTimeStamp => TimeUtility.DateTimeToTimestamp(FirstLiveEndTime);

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			string[] array = startTime.Split(':');
			int hours = int.Parse(array[0]);
			int minutes = int.Parse(array[1]);
			int seconds = int.Parse(array[2]);
			global::System.TimeSpan timeSpan = default;
			timeSpan = new global::System.TimeSpan(hours, minutes, seconds);
			string text = endTime;
			StartTimeSpan = timeSpan;
			string[] array2 = text.Split(':');
			int hours2 = int.Parse(array2[0]);
			int minutes2 = int.Parse(array2[1]);
			int seconds2 = int.Parse(array2[2]);
			global::System.TimeSpan timeSpan2 = default;
			EndTimeSpan = new global::System.TimeSpan(hours2, minutes2, seconds2);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
