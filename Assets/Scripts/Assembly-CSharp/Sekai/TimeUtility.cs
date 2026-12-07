using System;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai
{
	public class TimeUtility
	{
		private static readonly global::System.DateTime UNIX_EPOCH;

		public static global::System.DateTime GetCurrentTime()
		{
			return TimestampToDateTime(GetCurrentTimestamp());
		}

		public static long GetCurrentTimestamp()
		{
			long lastGotServerDate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.LastGotServerDate;
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			float applicationTimeAtLastGotServerDate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.ApplicationTimeAtLastGotServerDate;
			long num;
			if ((realtimeSinceStartup - applicationTimeAtLastGotServerDate) * 1000f == float.PositiveInfinity)
			{
				num = long.MinValue;
			}
			else
			{
				float num2 = (realtimeSinceStartup - applicationTimeAtLastGotServerDate) * 1000f;
				num = ((num2 != num2) ? 0L : ((!(num2 < 9.223372E+18f)) ? long.MaxValue : ((num2 > -9.223372E+18f) ? ((long)num2) : long.MinValue)));
			}
			return num + lastGotServerDate;
		}

		public static long GetCurrentTimestampForNews()
		{
			long lastGotServerDateForNews = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.LastGotServerDateForNews;
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			float applicationTimeAtLastGotServerDate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.ApplicationTimeAtLastGotServerDate;
			long num;
			if ((realtimeSinceStartup - applicationTimeAtLastGotServerDate) * 1000f == float.PositiveInfinity)
			{
				num = long.MinValue;
			}
			else
			{
				float num2 = (realtimeSinceStartup - applicationTimeAtLastGotServerDate) * 1000f;
				num = ((num2 != num2) ? 0L : ((!(num2 < 9.223372E+18f)) ? long.MaxValue : ((num2 > -9.223372E+18f) ? ((long)num2) : long.MinValue)));
			}
			return num + lastGotServerDateForNews;
		}

		public static bool IsPassedCurrentTime(long passedAt)
		{
			return GetCurrentTimestamp() >= passedAt;
		}

		public static bool IsPassedCurrentTime(global::System.DateTime passedTime)
		{
			return IsPassedCurrentTime(DateTimeToTimestamp(passedTime));
		}

		public static bool IsPassedTime(long checkAt, long passedAt)
		{
			return passedAt <= checkAt;
		}

		public static bool IsWithinCurrentTime(long startAt, long endAt)
		{
			return IsWithinTime(GetCurrentTimestamp(), startAt, endAt);
		}

		public static bool IsWithinCurrentTime(global::System.DateTime startTime, global::System.DateTime endTime)
		{
			return IsWithinCurrentTime(DateTimeToTimestamp(startTime), DateTimeToTimestamp(endTime));
		}

		public static bool IsWithinTime(long checkAt, long startAt, long endAt)
		{
			long num = endAt;
			if (num.Equals(0L))
			{
				long num2 = startAt;
				if (!num2.Equals(0L))
				{
					return num2 <= checkAt;
				}
			}
			else if (startAt <= checkAt)
			{
				return num > checkAt;
			}
			return false;
		}

		public static bool IsWithinTime(long checkAt, long startAt, long? endAt)
		{
			if (endAt.HasValue)
			{
				return IsWithinTime(checkAt, startAt, ((long?)endAt).Value);
			}
			return startAt <= checkAt;
		}

		public static long SecToTimestamp(int sec)
		{
			return sec * 1000L;
		}

		public static long MinuteToTimestamp(int minute)
		{
			return minute * 60 * 1000L;
		}

		public static long HourToTimestamp(int hour)
		{
			return MinuteToTimestamp(hour * 60);
		}

		public static long TimestampToSec(long timestamp)
		{
			return timestamp / 1000L;
		}

		public static long TimestampToMinute(long timestamp)
		{
			return timestamp / 60000L;
		}

		public static long TimestampToHour(long timestamp)
		{
			return TimestampToMinute(timestamp) / 60L;
		}

		public static long TimestampToDay(long timestamp)
		{
			return TimestampToHour(timestamp) / 24L;
		}

		public static long TimestampToWeek(long timestamp)
		{
			return TimestampToDay(timestamp) / 7L;
		}

		public static long ExtractTimestampSec(long timestamp)
		{
			return timestamp / 1000L % 60L;
		}

		public static long ExtractTimestampMinute(long timestamp)
		{
			return TimestampToMinute(timestamp) % 60L;
		}

		public static long ExtractTimestampHour(long timestamp)
		{
			return TimestampToHour(timestamp) % 24L;
		}

		public static long ExtractTimestampWeek(long timestamp)
		{
			long num = TimestampToWeek(timestamp);
			return num + (num / 7L - (((num / 7L) & 0x1FFFFFFFFFFFFFFFL) << 3));
		}

		public static long DateTimeToTimestamp(global::System.DateTime dateTime)
		{
			return DateTimeToUnixTime(dateTime);
		}

		private static long DateTimeToUnixTime(global::System.DateTime unixTime)
		{
			double totalSeconds = (unixTime - UNIX_EPOCH.ToLocalTime()).TotalSeconds;
			long result;
			if (totalSeconds * 1000.0 == double.PositiveInfinity)
			{
				result = long.MinValue;
			}
			else
			{
				double num = totalSeconds * 1000.0;
				result = ((num != num) ? 0L : ((!(num < 9.223372036854776E+18)) ? long.MaxValue : ((num > -9.223372036854776E+18) ? ((long)num) : long.MinValue)));
			}
			return result;
		}

		public static global::System.DateTime TimestampToDateTime(ulong timeStamp)
		{
			return UnixTimeToDateTime((long)timeStamp);
		}

		public static string TimestampToDateString(long timeStamp, bool isWithDayOfWeek = false)
		{
			global::System.DateTime time = UnixTimeToDateTime(timeStamp);
			return string.Concat(str1: (!isWithDayOfWeek) ? "" : GetDayOfWeekString(time.DayOfWeek), str0: time.ToMonthAndDayString());
		}

		public static string GetDayOfWeekString(global::System.DayOfWeek week)
		{
			return WordingManager.Get(((uint)week > 6u) ? "" : (week switch
			{
				global::System.DayOfWeek.Sunday => "WORD_WEEK_SUN", 
				global::System.DayOfWeek.Monday => "WORD_WEEK_MON", 
				global::System.DayOfWeek.Tuesday => "WORD_WEEK_TUE", 
				global::System.DayOfWeek.Wednesday => "WORD_WEEK_WED", 
				global::System.DayOfWeek.Thursday => "WORD_WEEK_THU", 
				global::System.DayOfWeek.Friday => "WORD_WEEK_FRY", 
				_ => "WORD_WEEK_SAT", 
			}));
		}

		public static string TimestampToHourMinuteString(long timeStamp)
		{
			return UnixTimeToDateTime(timeStamp).ToString("HH:mm");
		}

		public static global::System.DateTime TimestampToDateTime(long timestamp)
		{
			return UnixTimeToDateTime(timestamp);
		}

		private static global::System.DateTime UnixTimeToDateTime(long unixTime)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.BaseUtcOffset.HasValue)
			{
				long value = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.BaseUtcOffset.Value;
				return UNIX_EPOCH.AddSeconds((value + unixTime) / 1000L);
			}
			return UNIX_EPOCH.AddSeconds(unixTime / 1000L).ToLocalTime();
		}

		public static global::System.DateTime ConvertMMDDHHtoDateTime(string mmddhh)
		{
			global::System.DateTime dateTime;
			try
			{
				global::System.DateTime currentTime = GetCurrentTime();
				bool flag = int.TryParse(mmddhh.Substring(0, 2), out var result);
				bool flag2 = int.TryParse(mmddhh.Substring(2, 2), out var result2);
				bool flag3 = int.TryParse(mmddhh.Substring(4, 2), out var result3);
				int year = currentTime.Year;
				dateTime = default;
				dateTime = new global::System.DateTime(year, result, result2, result3, 0, 0);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				dateTime = default;
				dateTime = new global::System.DateTime(0, 0, 0, 0, 0, 0, 0);
			}
			return dateTime;
		}

		public static global::System.DateTime ConvertYYYYMMDDHHmmssToDateTime(string YYYYMMDDHHmmss)
		{
			global::System.DateTime dateTime;
			try
			{
				bool flag = int.TryParse(YYYYMMDDHHmmss.Substring(0, 4), out var result);
				bool flag2 = int.TryParse(YYYYMMDDHHmmss.Substring(5, 2), out var result2);
				bool flag3 = int.TryParse(YYYYMMDDHHmmss.Substring(8, 2), out var result3);
				bool flag4 = int.TryParse(YYYYMMDDHHmmss.Substring(11, 2), out var result4);
				bool flag5 = int.TryParse(YYYYMMDDHHmmss.Substring(14, 2), out var result5);
				bool flag6 = int.TryParse(YYYYMMDDHHmmss.Substring(17, 2), out var result6);
				dateTime = default;
				dateTime = new global::System.DateTime(result, result2, result3, result4, result5, result6);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				dateTime = default;
				dateTime = new global::System.DateTime(0, 0, 0, 0, 0, 0, 0);
			}
			return dateTime;
		}

		public static long ConvertDateTimeToToUnixTimeSeconds(global::System.DateTime dateTime)
		{
			global::System.DateTimeOffset dateTimeOffset = default;
			return new global::System.DateTimeOffset(dateTime).ToUnixTimeSeconds() * 1000L;
		}

		public static bool IsWithinTime(long timestamp, string fromMMDDHH, string toMMDDHH)
		{
			global::System.DateTime dateTime = TimestampToDateTime(timestamp);
			global::System.DateTime dateTime2 = ConvertMMDDHHtoDateTime(fromMMDDHH);
			global::System.DateTime dateTime3 = ConvertMMDDHHtoDateTime(toMMDDHH).AddHours(1.0);
			int year = dateTime2.Year;
			if (year == 0)
			{
				return (byte)(year & 0xFF) != 0;
			}
			int year2 = dateTime3.Year;
			if (year2 == 0)
			{
				return (byte)(year2 & 0xFF) != 0;
			}
			if (dateTime2 > dateTime3)
			{
				dateTime3 = dateTime3.AddYears(1);
			}
			if (dateTime >= dateTime2)
			{
				if (!(dateTime < dateTime3))
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public static bool IsDateChange()
		{
			return IsDateChangeInternal(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.LoginServerDate);
		}

		public static bool IsDateChange(long last)
		{
			return IsDateChangeInternal(last);
		}

		private static bool IsDateChangeInternal(long last)
		{
			int masterConfigToInt = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("date_change_hour");
			global::System.DateTime dateTime = TimestampToDateTime(last);
			global::System.DateTime currentTime = GetCurrentTime();
			global::System.DateTime dateTime2;
			if (masterConfigToInt <= currentTime.Hour && currentTime.Hour <= 23)
			{
				int year = currentTime.Year;
				int month = currentTime.Month;
				int day = currentTime.Day;
				dateTime2 = default;
				dateTime2 = new global::System.DateTime(year, month, day, masterConfigToInt, 0, 0);
			}
			else
			{
				int year2 = currentTime.Year;
				int month2 = currentTime.Month;
				int day2 = currentTime.Day;
				global::System.DateTime dateTime3 = default;
				dateTime2 = new global::System.DateTime(year2, month2, day2, masterConfigToInt, 0, 0).AddDays(-1.0);
			}
			if (dateTime2 > dateTime)
			{
				return true;
			}
			return false;
		}

		public static global::System.DateTime GetNextChangeWeekDateTime(global::System.DateTime dateTime)
		{
			int masterConfigToInt = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("date_change_hour");
			global::System.DateTime day = dateTime;
			if (day.DayOfWeek == global::System.DayOfWeek.Monday && day.Hour >= masterConfigToInt)
			{
				day = day.AddDays(1.0);
			}
			global::System.DateTime nearestDayOfWeek = GetNearestDayOfWeek(day, global::System.DayOfWeek.Monday);
			int year = nearestDayOfWeek.Year;
			int month = nearestDayOfWeek.Month;
			int day2 = nearestDayOfWeek.Day;
			global::System.DateTime dateTime2 = default;
			return new global::System.DateTime(year, month, day2, masterConfigToInt, 0, 0);
		}

		public static string SecToTimeString(long secTime)
		{
			return $"{secTime / 3600L:D2}:{(long)(short)(ushort)((ushort)(((uint)((int)((ulong)((short)(ushort)((ushort)(secTime & 0xFFFFL) - (ushort)((ushort)((secTime / 3600L) & 0xFFFFL) * (ushort)3600)) * -2004318071L) >> 32) + (short)(ushort)((ushort)(secTime & 0xFFFFL) - (ushort)((ushort)((secTime / 3600L) & 0xFFFFL) * (ushort)3600))) >> 5) & 0xFFFF) + (ushort)((uint)((int)((ulong)((short)(ushort)((ushort)(secTime & 0xFFFFL) - (ushort)((ushort)((secTime / 3600L) & 0xFFFFL) * (ushort)3600)) * -2004318071L) >> 32) + (short)(ushort)((ushort)(secTime & 0xFFFFL) - (ushort)((ushort)((secTime / 3600L) & 0xFFFFL) * (ushort)3600))) >> 31)):D2}:{secTime % 60L:D2}";
		}

		public static global::System.DateTime GetNearestDayOfWeek(global::System.DateTime day, global::System.DayOfWeek wantDayOfWeek)
		{
			global::System.DateTime result = day;
			if (result.DayOfWeek != wantDayOfWeek)
			{
				global::System.DayOfWeek dayOfWeek = result.DayOfWeek;
				uint num = (uint)((int)((ulong)((wantDayOfWeek - dayOfWeek + 6) * -1840700269L) >> 32) + (wantDayOfWeek - dayOfWeek + 6));
				uint num2 = num >> 2;
				num >>= 31;
				result = result.AddDays(wantDayOfWeek - dayOfWeek + 6 + (((int)(num2 << 2) >> 2) + (int)num - (int)((((num2 & 0x1FFFFFFF) + num) & 0x1FFFFFFF) << 3)) + 1);
			}
			return result;
		}

		public static global::System.DateTime GetNearestDayOfWeekFromTutorialEndTime(global::System.DayOfWeek dayOfWeek)
		{
			global::System.DateTime dateTime = TimestampToDateTime(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Tutorial.tutorialEndAt);
			int year = dateTime.Year;
			int month = dateTime.Month;
			int day = dateTime.Day;
			global::System.DateTime dateTime2 = default;
			return GetNearestDayOfWeek(new global::System.DateTime(year, month, day), dayOfWeek);
		}

		public static bool IsSameDay(params global::System.DateTime[] times)
		{
			int num = times.Length;
			global::System.DateTime dateTime = times[0];
			if (num >= 2)
			{
				long num2 = 1L;
				long num3 = 0L;
				while (true)
				{
					int year = dateTime.Year;
					if ((uint)num2 >= (uint)times.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (year != times[(nint)(num3 + 1L)].Year)
					{
						break;
					}
					int month = dateTime.Month;
					if ((uint)num2 >= (uint)times.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (month != times[(nint)(num3 + 1L)].Month)
					{
						return false;
					}
					int day = dateTime.Day;
					if ((uint)num2 >= (uint)times.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (day != times[(nint)(num3 + 1L)].Day)
					{
						return false;
					}
					if (num2 + 1L < times.Length)
					{
						num2++;
						num3++;
						continue;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		public static float GeAvailableTimeRemain(float expireTime, long targetTime)
		{
			float num = expireTime + (float)(GetCurrentTimestamp() - targetTime) / -1000f;
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))));
		}

		public static global::System.DateTime GetNextMonthFirst()
		{
			global::System.DateTime currentTime = GetCurrentTime();
			int year = currentTime.Year;
			int month = currentTime.Month;
			global::System.DateTime dateTime = default;
			return new global::System.DateTime(year, month, 1).AddMonths(1);
		}

		public static global::System.DateTime GetNextWeekFirst()
		{
			return GetNextWeekFirst(GetFirstDayOfThisWeek());
		}

		public static global::System.DateTime GetNextWeekFirst(global::System.DayOfWeek refreshDayOfWeek, int refreshHour)
		{
			global::System.DateTime currentTime = GetCurrentTime();
			int num = global::System.Enum.GetNames(typeof(global::System.DayOfWeek)).Length;
			global::System.DayOfWeek dayOfWeek = currentTime.DayOfWeek;
			int num2 = num + refreshDayOfWeek - dayOfWeek;
			int num3 = num + refreshDayOfWeek - dayOfWeek;
			int num4 = num;
			int num5 = num3;
			int num10;
			if (num2 - num4 switch
			{
				0 => 0, 
				-1 => -num5, 
				_ => num5 / num4, 
			} * num != 0)
			{
				int num6 = num + refreshDayOfWeek - dayOfWeek;
				int num7 = num + refreshDayOfWeek - dayOfWeek;
				int num8 = num;
				int num9 = num7;
				num10 = num6 - num8 switch
				{
					0 => 0, 
					-1 => -num9, 
					_ => num9 / num8, 
				} * num;
			}
			else
			{
				num10 = ((currentTime.Hour >= refreshHour) ? num : 0);
			}
			return currentTime.AddDays(num10).Date.AddHours(refreshHour);
		}

		public static global::System.DateTime GetNextWeekFirst(global::System.DateTime dateTime)
		{
			global::System.DateTime dateTime2 = dateTime;
			int year = dateTime2.Year;
			int month = dateTime2.Month;
			int day = dateTime2.Day;
			global::System.DateTime dateTime3 = default;
			return new global::System.DateTime(year, month, day, 0, 0, 0).AddDays(7.0);
		}

		public static global::System.DateTime GetFirstDayOfThisWeek()
		{
			return GetFirstDayOfThisWeek(global::System.DayOfWeek.Monday);
		}

		public static global::System.DateTime GetFirstDayOfThisWeek(global::System.DayOfWeek dayOfWeek)
		{
			global::System.DateTime currentTime = GetCurrentTime();
			global::System.DayOfWeek dayOfWeek2 = currentTime.DayOfWeek;
			return currentTime.AddDays((currentTime.DayOfWeek == global::System.DayOfWeek.Sunday) ? (dayOfWeek - dayOfWeek2 - global::System.Enum.GetNames(typeof(global::System.DayOfWeek)).Length) : (dayOfWeek - dayOfWeek2));
		}

		public static int GetMaxDay(int year, int month)
		{
			return global::System.DateTime.DaysInMonth(year, month);
		}

		public static void AddOnlyMonth(ref global::System.DateTime dateTime, int month)
		{
			global::System.DateTime dateTime2 = dateTime.AddMonths(month);
			int year = dateTime.Year;
			int month2 = dateTime2.Month;
			int day = dateTime2.Day;
			int hour = dateTime.Hour;
			int minute = dateTime.Minute;
			int second = dateTime.Second;
			global::System.DateTime dateTime3 = default;
			dateTime = new global::System.DateTime(year, month2, day, hour, minute, second);
		}

		public static void AddOnlyDay(ref global::System.DateTime dateTime, int days)
		{
			global::System.DateTime dateTime2 = dateTime.AddDays(days);
			int day = GetMaxDay(dateTime.Year, dateTime.Month);
			if (dateTime.Day + days >= 1)
			{
				day = dateTime2.Day;
			}
			int year = dateTime.Year;
			int month = dateTime.Month;
			int hour = dateTime.Hour;
			int minute = dateTime.Minute;
			int second = dateTime.Second;
			global::System.DateTime dateTime3 = default;
			dateTime = new global::System.DateTime(year, month, day, hour, minute, second);
		}

		public static void AddOnlyHour(ref global::System.DateTime dateTime, int hours)
		{
			global::System.DateTime dateTime2 = dateTime.AddHours(hours);
			int year = dateTime.Year;
			int month = dateTime.Month;
			int day = dateTime.Day;
			int hour = dateTime2.Hour;
			int minute = dateTime.Minute;
			int second = dateTime.Second;
			global::System.DateTime dateTime3 = default;
			dateTime = new global::System.DateTime(year, month, day, hour, minute, second);
		}

		public static void AddOnlyMinutes(ref global::System.DateTime dateTime, int minutes)
		{
			global::System.DateTime dateTime2 = dateTime.AddMinutes(minutes);
			int year = dateTime.Year;
			int month = dateTime.Month;
			int day = dateTime.Day;
			int hour = dateTime.Hour;
			int minute = dateTime2.Minute;
			int second = dateTime.Second;
			global::System.DateTime dateTime3 = default;
			dateTime = new global::System.DateTime(year, month, day, hour, minute, second);
		}

		public static void AddOnlySeconds(ref global::System.DateTime dateTime, int seconds)
		{
			global::System.DateTime dateTime2 = dateTime.AddSeconds(seconds);
			int year = dateTime.Year;
			int month = dateTime.Month;
			int day = dateTime.Day;
			int hour = dateTime.Hour;
			int minute = dateTime.Minute;
			int second = dateTime2.Second;
			global::System.DateTime dateTime3 = default;
			dateTime = new global::System.DateTime(year, month, day, hour, minute, second);
		}

		public static bool HasCrossedWeeklyRefresh(long targetAt, int refreshHour, global::System.DayOfWeek weeklyReference)
		{
			global::System.DateTime dateTime = TimestampToDateTime(targetAt);
			int year = dateTime.Year;
			int month = dateTime.Month;
			int day = dateTime.Day;
			global::System.DateTime dateTime2 = default;
			dateTime2 = new global::System.DateTime(year, month, day, refreshHour, 0, 0);
			return dateTime2.AddDays(weeklyReference - dateTime2.DayOfWeek).AddDays(global::System.Enum.GetValues(typeof(global::System.DayOfWeek)).Length) <= GetCurrentTime();
		}

		public static bool HasCrossedMonthlyRefresh(long targetAt, int refreshHour)
		{
			global::System.DateTime dateTime = TimestampToDateTime(targetAt);
			int year = dateTime.Year;
			int month = dateTime.Month;
			int day = dateTime.Day;
			global::System.DateTime dateTime2 = default;
			dateTime2 = new global::System.DateTime(year, month, day, refreshHour, 0, 0);
			int year2 = dateTime2.Year;
			int month2 = dateTime2.Month;
			global::System.DateTime dateTime3 = default;
			return new global::System.DateTime(year2, month2, 1).AddMonths(1) <= GetCurrentTime();
		}

		static TimeUtility()
		{
			global::System.DateTime dateTime = default;
			UNIX_EPOCH = new global::System.DateTime(1970, 1, 1, 0, 0, 0, 0, global::System.DateTimeKind.Utc);
		}
	}
}
