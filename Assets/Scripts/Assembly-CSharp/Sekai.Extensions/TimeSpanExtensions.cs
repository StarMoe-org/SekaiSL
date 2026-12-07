using System;

namespace Sekai.Extensions
{
	public static class TimeSpanExtensions
	{
		private static readonly global::System.TimeSpan dayTimeSpan;

		private static readonly global::System.TimeSpan hoursTimeSpan;

		private static readonly global::System.TimeSpan minutesTimeSpan;

		private static readonly global::System.TimeSpan ticksTimeSpan;

		public static string ToDisplayString(this global::System.TimeSpan time)
		{
			if (!(time > dayTimeSpan))
			{
				if (time > hoursTimeSpan)
				{
					global::System.TimeSpan timeSpan = time;
					return $"あと{timeSpan.Hours:00}時間{timeSpan.Minutes:00}分";
				}
				if (time > minutesTimeSpan)
				{
					return $"あと{((global::System.TimeSpan)time).Minutes}分";
				}
				if (time < ticksTimeSpan)
				{
					return string.Empty;
				}
				return "あと1分";
			}
			return $"あと{((global::System.TimeSpan)time).Days}日";
		}

		public static (TimeSpanType, int) ToDisplayTypeInt(this global::System.TimeSpan time)
		{
			int item;
			TimeSpanType item2;
			if (time > dayTimeSpan)
			{
				item = ((global::System.TimeSpan)time).Days;
				item2 = TimeSpanType.days;
			}
			else if (time > hoursTimeSpan)
			{
				item = ((global::System.TimeSpan)time).Hours;
				item2 = TimeSpanType.hours;
			}
			else if (time > minutesTimeSpan)
			{
				item = ((global::System.TimeSpan)time).Minutes;
				item2 = TimeSpanType.minutes;
			}
			else
			{
				item2 = ((!(time < ticksTimeSpan)) ? TimeSpanType.minutes : TimeSpanType.undefined);
				item = 0;
			}
			(TimeSpanType, int) tuple = default;
			return (item2, item);
		}

		public static string ToTimeString(this global::System.TimeSpan timeSpan)
		{
			global::System.TimeSpan timeSpan2 = timeSpan;
			double totalHours = timeSpan2.TotalHours;
			int num;
			if (totalHours == double.PositiveInfinity)
			{
				num = int.MinValue;
			}
			else
			{
				double num2 = totalHours;
				num = ((num2 == num2) ? ((!(num2 < 2147483648.0)) ? int.MaxValue : ((num2 > -2147483648.0) ? ((int)num2) : int.MinValue)) : 0);
			}
			string text = ((int)num).ToString("D2");
			string text2 = timeSpan2.Minutes.ToString("D2");
			string text3 = timeSpan2.Seconds.ToString("D2");
			return text + ":" + text2 + ":" + text3;
		}

		static TimeSpanExtensions()
		{
			global::System.TimeSpan timeSpan = default;
			dayTimeSpan = new global::System.TimeSpan(1, 0, 0, 0);
			global::System.TimeSpan timeSpan2 = default;
			hoursTimeSpan = new global::System.TimeSpan(1, 0, 0);
			global::System.TimeSpan timeSpan3 = default;
			minutesTimeSpan = new global::System.TimeSpan(0, 1, 0);
			ticksTimeSpan = default;
		}
	}
}
