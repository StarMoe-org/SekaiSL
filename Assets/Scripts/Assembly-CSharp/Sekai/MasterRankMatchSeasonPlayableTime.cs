using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterRankMatchSeasonPlayableTime : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public class TimeData
		{
			public int Hour { get; }

			public int Minutes { get; }

			public int Seconds { get; }

			public long TotalSeconds => Hour * 3600 + Minutes * 60 + Seconds + TimeOffsetSeconds;

			public int TimeOffsetSeconds { get; set; }

			public TimeData(string text)
			{
				string[] array = text.Split(':');
				Hour = ((array.Length != 0) ? (int.TryParse(array[0], out var result) ? result : 0) : 0);
				Minutes = ((array.Length >= 2) ? (int.TryParse(array[1], out var result2) ? result2 : 0) : 0);
				Seconds = ((array.Length > 2) ? (int.TryParse(array[2], out var result3) ? result3 : 0) : 0);
			}
		}

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("rankMatchSeasonId")]
		public int rankMatchSeasonId;

		[global::MessagePack.KeyAttribute("startTime")]
		public string startTime;

		[global::MessagePack.KeyAttribute("endTime")]
		public string endTime;

		[global::MessagePack.IgnoreMemberAttribute]
		public TimeData StartTimeData { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public TimeData EndTimeData { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			StartTimeData = new TimeData(startTime);
			EndTimeData = new TimeData(endTime);
			TimeData timeData = StartTimeData;
			TimeData timeData2 = EndTimeData;
			if (timeData.Hour > timeData2.Hour)
			{
				timeData2.TimeOffsetSeconds = 86400;
			}
		}
	}
}
