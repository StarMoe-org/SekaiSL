using System;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class TimeHourMinute
	{
		public int Hour;

		public int Minute;

		public TimeHourMinute()
		{
		}

		public TimeHourMinute(int hour, int minute)
		{
			Hour = hour;
			Minute = minute;
		}
	}
}
