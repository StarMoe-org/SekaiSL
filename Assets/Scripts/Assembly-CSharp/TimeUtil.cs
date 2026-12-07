using System;

public static class TimeUtil
{
	private static global::System.DateTime UnixEpoch;

	public static long GetUnixTime(global::System.DateTime dateTime)
	{
		double totalSeconds = (dateTime - UnixEpoch).TotalSeconds;
		long result;
		if (totalSeconds == double.PositiveInfinity)
		{
			result = long.MinValue;
		}
		else
		{
			double num = totalSeconds;
			result = ((num != num) ? 0L : ((!(num < 9.223372036854776E+18)) ? long.MaxValue : ((num > -9.223372036854776E+18) ? ((long)num) : long.MinValue)));
		}
		return result;
	}

	public static global::System.DateTime GetDateTime(long unixTime)
	{
		return UnixEpoch.AddSeconds(unixTime);
	}

	public static long SecToTicks(float sec)
	{
		long result;
		if (sec * 10000000f == float.PositiveInfinity)
		{
			result = long.MinValue;
		}
		else
		{
			float num = sec * 10000000f;
			result = ((num != num) ? 0L : ((!(num < 9.223372E+18f)) ? long.MaxValue : ((num > -9.223372E+18f) ? ((long)num) : long.MinValue)));
		}
		return result;
	}

	public static float TicksToSec(long ticks)
	{
		return (float)((double)ticks / 10000000.0);
	}

	static TimeUtil()
	{
		global::System.DateTime dateTime = default;
		UnixEpoch = new global::System.DateTime(1970, 1, 1, 0, 0, 0, 0);
	}
}
