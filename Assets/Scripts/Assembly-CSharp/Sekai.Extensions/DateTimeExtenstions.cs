using System;

namespace Sekai.Extensions
{
	public static class DateTimeExtenstions
	{
		public static string ToDisplayString(this global::System.DateTime time, DateTimeFormatType format = DateTimeFormatType.GameTime)
		{
			object arg;
			string format2;
			switch (format)
			{
			case DateTimeFormatType.GameTimeAndSecond:
				arg = time;
				format2 = "{0:yyyy/MM/dd HH:mm:ss}";
				break;
			default:
				arg = time;
				format2 = "{0:yyyy/MM/dd HH:mm}";
				break;
			case DateTimeFormatType.YearMonthDay:
				arg = time;
				format2 = "{0:yyyy/MM/dd}";
				break;
			}
			return string.Format(format2, arg);
		}

		public static string ToMonthAndDayString(this global::System.DateTime time)
		{
			return $"{time:MM/dd}";
		}

		public static string ToHourAndMinuteString(this global::System.DateTime time)
		{
			return $"{time:HH:mm}";
		}

		public static string ToYearString(this global::System.DateTime time)
		{
			return $"{time:yyyy}";
		}

		public static string ToMonthString(this global::System.DateTime time)
		{
			return $"{time:MM}";
		}

		public static string ToDayString(this global::System.DateTime time)
		{
			return $"{time:dd}";
		}

		public static string ToHourString(this global::System.DateTime time)
		{
			return $"{time:HH}";
		}

		public static string ToMinuteString(this global::System.DateTime time)
		{
			return $"{time:mm}";
		}

		public static string ToSecondString(this global::System.DateTime time)
		{
			return $"{time:ss}";
		}
	}
}
