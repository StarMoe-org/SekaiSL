using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai
{
	public class AreaClock : global::UnityEngine.MonoBehaviour
	{
		public delegate void ClockEventHandler(int areaClockHour, int areaClockMinute);

		public const int DAILY_START_HOUR = 0;

		public const int DAILY_START_MINUTE = 0;

		public const float DAILY_START_TIME = 0f;

		public const int DAILY_END_HOUR = 23;

		public const int DAILY_END_MINUTE = 59;

		public const float DAILY_END_TIME = 86340f;

		public const float TICK_UNIT = 300f;

		private float timeSpeed = 600f;

		private float timeScale;

		private float currentTime;

		private float beforeTime;

		private float clockTime;

		private float beforeClockTime;

		private int currentEventKey;

		private int beforeEventKey;

		private global::System.Action hourlyEvent;

		private float progressTime;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaClock.ClockEventHandler> events;

		private int hour;

		private int minute;

		private int beforeHour;

		private int beforeMinute;

		public float TimeScale
		{
			get
			{
				return timeScale;
			}
			set
			{
				float num;
				float num2;
				if (value > 0f)
				{
					if (!(timeScale <= 0f))
					{
						num = currentTime;
						num2 = beforeTime;
					}
					else
					{
						num = (beforeTime = (currentTime = global::UnityEngine.Time.realtimeSinceStartup));
						num2 = num;
					}
				}
				else
				{
					num = currentTime;
					num2 = beforeTime;
				}
				float num3 = timeSpeed;
				timeScale = value;
				progressTime = (num - num2) * num3 * value;
			}
		}

		public float TimeSpeed
		{
			get
			{
				return timeSpeed;
			}
			set
			{
				float num = currentTime;
				float num2 = beforeTime;
				float num3 = timeScale;
				timeSpeed = value;
				progressTime = num3 * ((num - num2) * value);
			}
		}

		public int Hour => hour;

		public int Minute => minute;

		public float ClockTime => clockTime;

		public float ProgressTime => progressTime;

		public static float TickToTime(float tick)
		{
			return tick * 300f;
		}

		public static float TimeToTick(float time)
		{
			return time / 300f;
		}

		public void Init(float initTime, global::System.Action hourlyEvent)
		{
			events.Clear();
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			this.hourlyEvent = hourlyEvent;
			int num;
			if (initTime == float.PositiveInfinity)
			{
				num = -596523;
			}
			else
			{
				num = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
			}
			hour = num;
			int num2;
			if (initTime == float.PositiveInfinity)
			{
				num2 = -596523;
			}
			else
			{
				num2 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
			}
			int num3;
			if (initTime - (float)(num2 * 3600) == float.PositiveInfinity)
			{
				num3 = -35791394;
			}
			else
			{
				int num4;
				if (initTime == float.PositiveInfinity)
				{
					num4 = -596523;
				}
				else
				{
					num4 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
				}
				float num5 = initTime - (float)(num4 * 3600);
				uint num6 = (uint)((ulong)(((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num7;
				if (initTime == float.PositiveInfinity)
				{
					num7 = -596523;
				}
				else
				{
					num7 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
				}
				float num8 = initTime - (float)(num7 * 3600);
				int num9 = (int)((uint)((int)num6 + ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
				int num10;
				if (initTime == float.PositiveInfinity)
				{
					num10 = -596523;
				}
				else
				{
					num10 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
				}
				float num11 = initTime - (float)(num10 * 3600);
				uint num12 = (uint)((ulong)(((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num13;
				if (initTime == float.PositiveInfinity)
				{
					num13 = -596523;
				}
				else
				{
					num13 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
				}
				float num14 = initTime - (float)(num13 * 3600);
				num3 = num9 + (int)((uint)((int)num12 + ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0)) >> 31);
			}
			minute = num3;
			beforeTime = realtimeSinceStartup;
			clockTime = initTime;
			int num15;
			if (initTime == float.PositiveInfinity)
			{
				num15 = -596523;
			}
			else
			{
				num15 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
			}
			int num16;
			if (initTime - (float)(num15 * 3600) == float.PositiveInfinity)
			{
				num16 = -35791394;
			}
			else
			{
				int num17;
				if (initTime == float.PositiveInfinity)
				{
					num17 = -596523;
				}
				else
				{
					num17 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
				}
				float num18 = initTime - (float)(num17 * 3600);
				uint num19 = (uint)((ulong)(((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num20;
				if (initTime == float.PositiveInfinity)
				{
					num20 = -596523;
				}
				else
				{
					num20 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
				}
				float num21 = initTime - (float)(num20 * 3600);
				int num22 = (int)((uint)((int)num19 + ((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
				int num23;
				if (initTime == float.PositiveInfinity)
				{
					num23 = -596523;
				}
				else
				{
					num23 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
				}
				float num24 = initTime - (float)(num23 * 3600);
				uint num25 = (uint)((ulong)(((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num26;
				if (initTime == float.PositiveInfinity)
				{
					num26 = -596523;
				}
				else
				{
					num26 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
				}
				float num27 = initTime - (float)(num26 * 3600);
				num16 = num22 + (int)((uint)((int)num25 + ((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0)) >> 31);
			}
			int num28 = num16;
			int num29;
			if (initTime == float.PositiveInfinity)
			{
				num29 = -596523;
			}
			else
			{
				num29 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
			}
			currentEventKey = num28 + num29 * 100;
			int num30;
			if (initTime == float.PositiveInfinity)
			{
				num30 = -596523;
			}
			else
			{
				num30 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
			}
			int num31;
			if (initTime - (float)(num30 * 3600) == float.PositiveInfinity)
			{
				num31 = -35791394;
			}
			else
			{
				int num32;
				if (initTime == float.PositiveInfinity)
				{
					num32 = -596523;
				}
				else
				{
					num32 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
				}
				float num33 = initTime - (float)(num32 * 3600);
				uint num34 = (uint)((ulong)(((num33 == num33) ? ((!(num33 < 2.1474836E+09f)) ? int.MaxValue : ((num33 > -2.1474836E+09f) ? ((int)num33) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num35;
				if (initTime == float.PositiveInfinity)
				{
					num35 = -596523;
				}
				else
				{
					num35 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
				}
				float num36 = initTime - (float)(num35 * 3600);
				int num37 = (int)((uint)((int)num34 + ((num36 == num36) ? ((!(num36 < 2.1474836E+09f)) ? int.MaxValue : ((num36 > -2.1474836E+09f) ? ((int)num36) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
				int num38;
				if (initTime == float.PositiveInfinity)
				{
					num38 = -596523;
				}
				else
				{
					num38 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
				}
				float num39 = initTime - (float)(num38 * 3600);
				uint num40 = (uint)((ulong)(((num39 == num39) ? ((!(num39 < 2.1474836E+09f)) ? int.MaxValue : ((num39 > -2.1474836E+09f) ? ((int)num39) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num41;
				if (initTime == float.PositiveInfinity)
				{
					num41 = -596523;
				}
				else
				{
					num41 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
				}
				float num42 = initTime - (float)(num41 * 3600);
				num31 = num37 + (int)((uint)((int)num40 + ((num42 == num42) ? ((!(num42 < 2.1474836E+09f)) ? int.MaxValue : ((num42 > -2.1474836E+09f) ? ((int)num42) : int.MinValue)) : 0)) >> 31);
			}
			int num43 = num31;
			int num44;
			if (initTime == float.PositiveInfinity)
			{
				num44 = -596523;
			}
			else
			{
				num44 = ((int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((initTime == initTime) ? ((!(initTime < 2.1474836E+09f)) ? int.MaxValue : ((initTime > -2.1474836E+09f) ? ((int)initTime) : int.MinValue)) : 0)) >> 31);
			}
			beforeEventKey = num43 + num44 * 100;
		}

		public void AddTimeEvent(int hour, int minute, ClockEventHandler timeEventCallBack)
		{
			bool flag = events.ContainsKey(minute + hour * 100);
			global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaClock.ClockEventHandler> dictionary = events;
			if (flag)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(dictionary[minute + hour * 100], timeEventCallBack);
				if (obj is not null && !(obj is ClockEventHandler))
				{
					throw new global::System.InvalidCastException();
				}
				dictionary[minute + hour * 100] = obj as ClockEventHandler;
			}
			else
			{
				dictionary.Add(minute + hour * 100, timeEventCallBack);
			}
		}

		public void RemoveTimeEvent(int hour, int minute, ClockEventHandler timeEventCallBack)
		{
			bool flag = events.ContainsKey(minute + hour * 100);
			global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaClock.ClockEventHandler> dictionary = events;
			if (flag)
			{
				global::System.Delegate obj = global::System.Delegate.Remove(dictionary[minute + hour * 100], timeEventCallBack);
				if (obj is not null && !(obj is ClockEventHandler))
				{
					throw new global::System.InvalidCastException();
				}
				dictionary[minute + hour * 100] = obj as ClockEventHandler;
				if (events[minute + hour * 100] != null)
				{
					return;
				}
				dictionary = events;
			}
			dictionary.Remove(minute + hour * 100);
		}

		private void Awake()
		{
			float num = currentTime;
			float num2 = beforeTime;
			float num3 = timeSpeed;
			timeScale = 0f;
			progressTime = (num - num2) * num3 * 0f;
			events = new global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaClock.ClockEventHandler>();
		}

		private void CalcProgressTime()
		{
			progressTime = (currentTime - beforeTime) * timeSpeed * timeScale;
		}

		private void OnEnable()
		{
			beforeTime = (currentTime = global::UnityEngine.Time.realtimeSinceStartup);
		}

		private void OnDisable()
		{
			beforeTime = (currentTime = global::UnityEngine.Time.realtimeSinceStartup);
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (!pauseStatus)
			{
				beforeTime = (currentTime = global::UnityEngine.Time.realtimeSinceStartup);
			}
		}

		public void ResetInternalProgress()
		{
			beforeTime = (currentTime = global::UnityEngine.Time.realtimeSinceStartup);
		}

		private void Update()
		{
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			float num = beforeTime;
			float num2 = clockTime;
			float num3 = timeSpeed;
			float num4 = timeScale;
			currentTime = realtimeSinceStartup;
			progressTime = (realtimeSinceStartup - num) * num3 * num4;
			clockTime = (realtimeSinceStartup - num) * num3 * num4 + num2;
			float num5;
			if (!((realtimeSinceStartup - num) * num3 * num4 + num2 > 86340f))
			{
				num5 = (realtimeSinceStartup - num) * num3 * num4 + num2;
			}
			else
			{
				clockTime = (realtimeSinceStartup - num) * num3 * num4 + num2 + -86340f + 0f;
				beforeClockTime = (realtimeSinceStartup - num) * num3 * num4 + num2 + -86340f + 0f + -60f;
				num5 = (realtimeSinceStartup - num) * num3 * num4 + num2 + -86340f + 0f;
			}
			int num6 = beforeHour;
			int num7;
			if (num5 == float.PositiveInfinity)
			{
				num7 = -596523;
			}
			else
			{
				float num8 = num5;
				uint num9 = (uint)((ulong)(((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num10 = num5;
				int num11 = (int)((uint)((int)num9 + ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num12 = num5;
				uint num13 = (uint)((ulong)(((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num14 = num5;
				num7 = num11 + (int)((uint)((int)num13 + ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0)) >> 31);
			}
			hour = num7;
			float num15 = num5;
			int num16;
			if (num5 == float.PositiveInfinity)
			{
				num16 = -596523;
			}
			else
			{
				float num17 = num5;
				uint num18 = (uint)((ulong)(((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num19 = num5;
				int num20 = (int)((uint)((int)num18 + ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num21 = num5;
				uint num22 = (uint)((ulong)(((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num23 = num5;
				num16 = num20 + (int)((uint)((int)num22 + ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0)) >> 31);
			}
			int num24;
			if (num15 - (float)(num16 * 3600) == float.PositiveInfinity)
			{
				num24 = -35791394;
			}
			else
			{
				float num25 = num5;
				int num26;
				if (num5 == float.PositiveInfinity)
				{
					num26 = -596523;
				}
				else
				{
					float num27 = num5;
					uint num28 = (uint)((ulong)(((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num29 = num5;
					int num30 = (int)((uint)((int)num28 + ((num29 == num29) ? ((!(num29 < 2.1474836E+09f)) ? int.MaxValue : ((num29 > -2.1474836E+09f) ? ((int)num29) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num31 = num5;
					uint num32 = (uint)((ulong)(((num31 == num31) ? ((!(num31 < 2.1474836E+09f)) ? int.MaxValue : ((num31 > -2.1474836E+09f) ? ((int)num31) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num33 = num5;
					num26 = num30 + (int)((uint)((int)num32 + ((num33 == num33) ? ((!(num33 < 2.1474836E+09f)) ? int.MaxValue : ((num33 > -2.1474836E+09f) ? ((int)num33) : int.MinValue)) : 0)) >> 31);
				}
				float num34 = num25 - (float)(num26 * 3600);
				uint num35 = (uint)((ulong)(((num34 == num34) ? ((!(num34 < 2.1474836E+09f)) ? int.MaxValue : ((num34 > -2.1474836E+09f) ? ((int)num34) : int.MinValue)) : 0) * -2004318071L) >> 32);
				float num36 = num5;
				int num37;
				if (num5 == float.PositiveInfinity)
				{
					num37 = -596523;
				}
				else
				{
					float num38 = num5;
					uint num39 = (uint)((ulong)(((num38 == num38) ? ((!(num38 < 2.1474836E+09f)) ? int.MaxValue : ((num38 > -2.1474836E+09f) ? ((int)num38) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num40 = num5;
					int num41 = (int)((uint)((int)num39 + ((num40 == num40) ? ((!(num40 < 2.1474836E+09f)) ? int.MaxValue : ((num40 > -2.1474836E+09f) ? ((int)num40) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num42 = num5;
					uint num43 = (uint)((ulong)(((num42 == num42) ? ((!(num42 < 2.1474836E+09f)) ? int.MaxValue : ((num42 > -2.1474836E+09f) ? ((int)num42) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num44 = num5;
					num37 = num41 + (int)((uint)((int)num43 + ((num44 == num44) ? ((!(num44 < 2.1474836E+09f)) ? int.MaxValue : ((num44 > -2.1474836E+09f) ? ((int)num44) : int.MinValue)) : 0)) >> 31);
				}
				float num45 = num36 - (float)(num37 * 3600);
				int num46 = (int)((uint)((int)num35 + ((num45 == num45) ? ((!(num45 < 2.1474836E+09f)) ? int.MaxValue : ((num45 > -2.1474836E+09f) ? ((int)num45) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
				float num47 = num5;
				int num48;
				if (num5 == float.PositiveInfinity)
				{
					num48 = -596523;
				}
				else
				{
					float num49 = num5;
					uint num50 = (uint)((ulong)(((num49 == num49) ? ((!(num49 < 2.1474836E+09f)) ? int.MaxValue : ((num49 > -2.1474836E+09f) ? ((int)num49) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num51 = num5;
					int num52 = (int)((uint)((int)num50 + ((num51 == num51) ? ((!(num51 < 2.1474836E+09f)) ? int.MaxValue : ((num51 > -2.1474836E+09f) ? ((int)num51) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num53 = num5;
					uint num54 = (uint)((ulong)(((num53 == num53) ? ((!(num53 < 2.1474836E+09f)) ? int.MaxValue : ((num53 > -2.1474836E+09f) ? ((int)num53) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num55 = num5;
					num48 = num52 + (int)((uint)((int)num54 + ((num55 == num55) ? ((!(num55 < 2.1474836E+09f)) ? int.MaxValue : ((num55 > -2.1474836E+09f) ? ((int)num55) : int.MinValue)) : 0)) >> 31);
				}
				float num56 = num47 - (float)(num48 * 3600);
				uint num57 = (uint)((ulong)(((num56 == num56) ? ((!(num56 < 2.1474836E+09f)) ? int.MaxValue : ((num56 > -2.1474836E+09f) ? ((int)num56) : int.MinValue)) : 0) * -2004318071L) >> 32);
				float num58 = num5;
				int num59;
				if (num5 == float.PositiveInfinity)
				{
					num59 = -596523;
				}
				else
				{
					float num60 = num5;
					uint num61 = (uint)((ulong)(((num60 == num60) ? ((!(num60 < 2.1474836E+09f)) ? int.MaxValue : ((num60 > -2.1474836E+09f) ? ((int)num60) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num62 = num5;
					int num63 = (int)((uint)((int)num61 + ((num62 == num62) ? ((!(num62 < 2.1474836E+09f)) ? int.MaxValue : ((num62 > -2.1474836E+09f) ? ((int)num62) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num64 = num5;
					uint num65 = (uint)((ulong)(((num64 == num64) ? ((!(num64 < 2.1474836E+09f)) ? int.MaxValue : ((num64 > -2.1474836E+09f) ? ((int)num64) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num66 = num5;
					num59 = num63 + (int)((uint)((int)num65 + ((num66 == num66) ? ((!(num66 < 2.1474836E+09f)) ? int.MaxValue : ((num66 > -2.1474836E+09f) ? ((int)num66) : int.MinValue)) : 0)) >> 31);
				}
				float num67 = num58 - (float)(num59 * 3600);
				num24 = num46 + (int)((uint)((int)num57 + ((num67 == num67) ? ((!(num67 < 2.1474836E+09f)) ? int.MaxValue : ((num67 > -2.1474836E+09f) ? ((int)num67) : int.MinValue)) : 0)) >> 31);
			}
			minute = num24;
			float num68 = num5;
			int num69;
			if (num5 == float.PositiveInfinity)
			{
				num69 = -596523;
			}
			else
			{
				float num70 = num5;
				uint num71 = (uint)((ulong)(((num70 == num70) ? ((!(num70 < 2.1474836E+09f)) ? int.MaxValue : ((num70 > -2.1474836E+09f) ? ((int)num70) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num72 = num5;
				int num73 = (int)((uint)((int)num71 + ((num72 == num72) ? ((!(num72 < 2.1474836E+09f)) ? int.MaxValue : ((num72 > -2.1474836E+09f) ? ((int)num72) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num74 = num5;
				uint num75 = (uint)((ulong)(((num74 == num74) ? ((!(num74 < 2.1474836E+09f)) ? int.MaxValue : ((num74 > -2.1474836E+09f) ? ((int)num74) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num76 = num5;
				num69 = num73 + (int)((uint)((int)num75 + ((num76 == num76) ? ((!(num76 < 2.1474836E+09f)) ? int.MaxValue : ((num76 > -2.1474836E+09f) ? ((int)num76) : int.MinValue)) : 0)) >> 31);
			}
			int num77;
			if (num68 - (float)(num69 * 3600) == float.PositiveInfinity)
			{
				num77 = -35791394;
			}
			else
			{
				float num78 = num5;
				int num79;
				if (num5 == float.PositiveInfinity)
				{
					num79 = -596523;
				}
				else
				{
					float num80 = num5;
					uint num81 = (uint)((ulong)(((num80 == num80) ? ((!(num80 < 2.1474836E+09f)) ? int.MaxValue : ((num80 > -2.1474836E+09f) ? ((int)num80) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num82 = num5;
					int num83 = (int)((uint)((int)num81 + ((num82 == num82) ? ((!(num82 < 2.1474836E+09f)) ? int.MaxValue : ((num82 > -2.1474836E+09f) ? ((int)num82) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num84 = num5;
					uint num85 = (uint)((ulong)(((num84 == num84) ? ((!(num84 < 2.1474836E+09f)) ? int.MaxValue : ((num84 > -2.1474836E+09f) ? ((int)num84) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num86 = num5;
					num79 = num83 + (int)((uint)((int)num85 + ((num86 == num86) ? ((!(num86 < 2.1474836E+09f)) ? int.MaxValue : ((num86 > -2.1474836E+09f) ? ((int)num86) : int.MinValue)) : 0)) >> 31);
				}
				float num87 = num78 - (float)(num79 * 3600);
				uint num88 = (uint)((ulong)(((num87 == num87) ? ((!(num87 < 2.1474836E+09f)) ? int.MaxValue : ((num87 > -2.1474836E+09f) ? ((int)num87) : int.MinValue)) : 0) * -2004318071L) >> 32);
				float num89 = num5;
				int num90;
				if (num5 == float.PositiveInfinity)
				{
					num90 = -596523;
				}
				else
				{
					float num91 = num5;
					uint num92 = (uint)((ulong)(((num91 == num91) ? ((!(num91 < 2.1474836E+09f)) ? int.MaxValue : ((num91 > -2.1474836E+09f) ? ((int)num91) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num93 = num5;
					int num94 = (int)((uint)((int)num92 + ((num93 == num93) ? ((!(num93 < 2.1474836E+09f)) ? int.MaxValue : ((num93 > -2.1474836E+09f) ? ((int)num93) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num95 = num5;
					uint num96 = (uint)((ulong)(((num95 == num95) ? ((!(num95 < 2.1474836E+09f)) ? int.MaxValue : ((num95 > -2.1474836E+09f) ? ((int)num95) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num97 = num5;
					num90 = num94 + (int)((uint)((int)num96 + ((num97 == num97) ? ((!(num97 < 2.1474836E+09f)) ? int.MaxValue : ((num97 > -2.1474836E+09f) ? ((int)num97) : int.MinValue)) : 0)) >> 31);
				}
				float num98 = num89 - (float)(num90 * 3600);
				int num99 = (int)((uint)((int)num88 + ((num98 == num98) ? ((!(num98 < 2.1474836E+09f)) ? int.MaxValue : ((num98 > -2.1474836E+09f) ? ((int)num98) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
				float num100 = num5;
				int num101;
				if (num5 == float.PositiveInfinity)
				{
					num101 = -596523;
				}
				else
				{
					float num102 = num5;
					uint num103 = (uint)((ulong)(((num102 == num102) ? ((!(num102 < 2.1474836E+09f)) ? int.MaxValue : ((num102 > -2.1474836E+09f) ? ((int)num102) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num104 = num5;
					int num105 = (int)((uint)((int)num103 + ((num104 == num104) ? ((!(num104 < 2.1474836E+09f)) ? int.MaxValue : ((num104 > -2.1474836E+09f) ? ((int)num104) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num106 = num5;
					uint num107 = (uint)((ulong)(((num106 == num106) ? ((!(num106 < 2.1474836E+09f)) ? int.MaxValue : ((num106 > -2.1474836E+09f) ? ((int)num106) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num108 = num5;
					num101 = num105 + (int)((uint)((int)num107 + ((num108 == num108) ? ((!(num108 < 2.1474836E+09f)) ? int.MaxValue : ((num108 > -2.1474836E+09f) ? ((int)num108) : int.MinValue)) : 0)) >> 31);
				}
				float num109 = num100 - (float)(num101 * 3600);
				uint num110 = (uint)((ulong)(((num109 == num109) ? ((!(num109 < 2.1474836E+09f)) ? int.MaxValue : ((num109 > -2.1474836E+09f) ? ((int)num109) : int.MinValue)) : 0) * -2004318071L) >> 32);
				float num111 = num5;
				int num112;
				if (num5 == float.PositiveInfinity)
				{
					num112 = -596523;
				}
				else
				{
					float num113 = num5;
					uint num114 = (uint)((ulong)(((num113 == num113) ? ((!(num113 < 2.1474836E+09f)) ? int.MaxValue : ((num113 > -2.1474836E+09f) ? ((int)num113) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num115 = num5;
					int num116 = (int)((uint)((int)num114 + ((num115 == num115) ? ((!(num115 < 2.1474836E+09f)) ? int.MaxValue : ((num115 > -2.1474836E+09f) ? ((int)num115) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num117 = num5;
					uint num118 = (uint)((ulong)(((num117 == num117) ? ((!(num117 < 2.1474836E+09f)) ? int.MaxValue : ((num117 > -2.1474836E+09f) ? ((int)num117) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num119 = num5;
					num112 = num116 + (int)((uint)((int)num118 + ((num119 == num119) ? ((!(num119 < 2.1474836E+09f)) ? int.MaxValue : ((num119 > -2.1474836E+09f) ? ((int)num119) : int.MinValue)) : 0)) >> 31);
				}
				float num120 = num111 - (float)(num112 * 3600);
				num77 = num99 + (int)((uint)((int)num110 + ((num120 == num120) ? ((!(num120 < 2.1474836E+09f)) ? int.MaxValue : ((num120 > -2.1474836E+09f) ? ((int)num120) : int.MinValue)) : 0)) >> 31);
			}
			int num121 = num77;
			int num122;
			if (num5 == float.PositiveInfinity)
			{
				num122 = -596523;
			}
			else
			{
				float num123 = num5;
				uint num124 = (uint)((ulong)(((num123 == num123) ? ((!(num123 < 2.1474836E+09f)) ? int.MaxValue : ((num123 > -2.1474836E+09f) ? ((int)num123) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num125 = num5;
				int num126 = (int)((uint)((int)num124 + ((num125 == num125) ? ((!(num125 < 2.1474836E+09f)) ? int.MaxValue : ((num125 > -2.1474836E+09f) ? ((int)num125) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num127 = num5;
				uint num128 = (uint)((ulong)(((num127 == num127) ? ((!(num127 < 2.1474836E+09f)) ? int.MaxValue : ((num127 > -2.1474836E+09f) ? ((int)num127) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num129 = num5;
				num122 = num126 + (int)((uint)((int)num128 + ((num129 == num129) ? ((!(num129 < 2.1474836E+09f)) ? int.MaxValue : ((num129 > -2.1474836E+09f) ? ((int)num129) : int.MinValue)) : 0)) >> 31);
			}
			currentEventKey = num121 + num122 * 100;
			int num130;
			if (num5 == float.PositiveInfinity)
			{
				num130 = -596523;
			}
			else
			{
				float num131 = num5;
				uint num132 = (uint)((ulong)(((num131 == num131) ? ((!(num131 < 2.1474836E+09f)) ? int.MaxValue : ((num131 > -2.1474836E+09f) ? ((int)num131) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num133 = num5;
				int num134 = (int)((uint)((int)num132 + ((num133 == num133) ? ((!(num133 < 2.1474836E+09f)) ? int.MaxValue : ((num133 > -2.1474836E+09f) ? ((int)num133) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num135 = num5;
				uint num136 = (uint)((ulong)(((num135 == num135) ? ((!(num135 < 2.1474836E+09f)) ? int.MaxValue : ((num135 > -2.1474836E+09f) ? ((int)num135) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num137 = num5;
				num130 = num134 + (int)((uint)((int)num136 + ((num137 == num137) ? ((!(num137 < 2.1474836E+09f)) ? int.MaxValue : ((num137 > -2.1474836E+09f) ? ((int)num137) : int.MinValue)) : 0)) >> 31);
			}
			int num200;
			if (num130 == num6)
			{
				float num138 = num5;
				int num139;
				if (num5 == float.PositiveInfinity)
				{
					num139 = -596523;
				}
				else
				{
					float num140 = num5;
					uint num141 = (uint)((ulong)(((num140 == num140) ? ((!(num140 < 2.1474836E+09f)) ? int.MaxValue : ((num140 > -2.1474836E+09f) ? ((int)num140) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num142 = num5;
					int num143 = (int)((uint)((int)num141 + ((num142 == num142) ? ((!(num142 < 2.1474836E+09f)) ? int.MaxValue : ((num142 > -2.1474836E+09f) ? ((int)num142) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num144 = num5;
					uint num145 = (uint)((ulong)(((num144 == num144) ? ((!(num144 < 2.1474836E+09f)) ? int.MaxValue : ((num144 > -2.1474836E+09f) ? ((int)num144) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num146 = num5;
					num139 = num143 + (int)((uint)((int)num145 + ((num146 == num146) ? ((!(num146 < 2.1474836E+09f)) ? int.MaxValue : ((num146 > -2.1474836E+09f) ? ((int)num146) : int.MinValue)) : 0)) >> 31);
				}
				int num147;
				if (num138 - (float)(num139 * 3600) == float.PositiveInfinity)
				{
					num147 = -35791394;
				}
				else
				{
					float num148 = num5;
					int num149;
					if (num5 == float.PositiveInfinity)
					{
						num149 = -596523;
					}
					else
					{
						float num150 = num5;
						uint num151 = (uint)((ulong)(((num150 == num150) ? ((!(num150 < 2.1474836E+09f)) ? int.MaxValue : ((num150 > -2.1474836E+09f) ? ((int)num150) : int.MinValue)) : 0) * -1851608123L) >> 32);
						float num152 = num5;
						int num153 = (int)((uint)((int)num151 + ((num152 == num152) ? ((!(num152 < 2.1474836E+09f)) ? int.MaxValue : ((num152 > -2.1474836E+09f) ? ((int)num152) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
						float num154 = num5;
						uint num155 = (uint)((ulong)(((num154 == num154) ? ((!(num154 < 2.1474836E+09f)) ? int.MaxValue : ((num154 > -2.1474836E+09f) ? ((int)num154) : int.MinValue)) : 0) * -1851608123L) >> 32);
						float num156 = num5;
						num149 = num153 + (int)((uint)((int)num155 + ((num156 == num156) ? ((!(num156 < 2.1474836E+09f)) ? int.MaxValue : ((num156 > -2.1474836E+09f) ? ((int)num156) : int.MinValue)) : 0)) >> 31);
					}
					float num157 = num148 - (float)(num149 * 3600);
					uint num158 = (uint)((ulong)(((num157 == num157) ? ((!(num157 < 2.1474836E+09f)) ? int.MaxValue : ((num157 > -2.1474836E+09f) ? ((int)num157) : int.MinValue)) : 0) * -2004318071L) >> 32);
					float num159 = num5;
					int num160;
					if (num5 == float.PositiveInfinity)
					{
						num160 = -596523;
					}
					else
					{
						float num161 = num5;
						uint num162 = (uint)((ulong)(((num161 == num161) ? ((!(num161 < 2.1474836E+09f)) ? int.MaxValue : ((num161 > -2.1474836E+09f) ? ((int)num161) : int.MinValue)) : 0) * -1851608123L) >> 32);
						float num163 = num5;
						int num164 = (int)((uint)((int)num162 + ((num163 == num163) ? ((!(num163 < 2.1474836E+09f)) ? int.MaxValue : ((num163 > -2.1474836E+09f) ? ((int)num163) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
						float num165 = num5;
						uint num166 = (uint)((ulong)(((num165 == num165) ? ((!(num165 < 2.1474836E+09f)) ? int.MaxValue : ((num165 > -2.1474836E+09f) ? ((int)num165) : int.MinValue)) : 0) * -1851608123L) >> 32);
						float num167 = num5;
						num160 = num164 + (int)((uint)((int)num166 + ((num167 == num167) ? ((!(num167 < 2.1474836E+09f)) ? int.MaxValue : ((num167 > -2.1474836E+09f) ? ((int)num167) : int.MinValue)) : 0)) >> 31);
					}
					float num168 = num159 - (float)(num160 * 3600);
					int num169 = (int)((uint)((int)num158 + ((num168 == num168) ? ((!(num168 < 2.1474836E+09f)) ? int.MaxValue : ((num168 > -2.1474836E+09f) ? ((int)num168) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
					float num170 = num5;
					int num171;
					if (num5 == float.PositiveInfinity)
					{
						num171 = -596523;
					}
					else
					{
						float num172 = num5;
						uint num173 = (uint)((ulong)(((num172 == num172) ? ((!(num172 < 2.1474836E+09f)) ? int.MaxValue : ((num172 > -2.1474836E+09f) ? ((int)num172) : int.MinValue)) : 0) * -1851608123L) >> 32);
						float num174 = num5;
						int num175 = (int)((uint)((int)num173 + ((num174 == num174) ? ((!(num174 < 2.1474836E+09f)) ? int.MaxValue : ((num174 > -2.1474836E+09f) ? ((int)num174) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
						float num176 = num5;
						uint num177 = (uint)((ulong)(((num176 == num176) ? ((!(num176 < 2.1474836E+09f)) ? int.MaxValue : ((num176 > -2.1474836E+09f) ? ((int)num176) : int.MinValue)) : 0) * -1851608123L) >> 32);
						float num178 = num5;
						num171 = num175 + (int)((uint)((int)num177 + ((num178 == num178) ? ((!(num178 < 2.1474836E+09f)) ? int.MaxValue : ((num178 > -2.1474836E+09f) ? ((int)num178) : int.MinValue)) : 0)) >> 31);
					}
					float num179 = num170 - (float)(num171 * 3600);
					uint num180 = (uint)((ulong)(((num179 == num179) ? ((!(num179 < 2.1474836E+09f)) ? int.MaxValue : ((num179 > -2.1474836E+09f) ? ((int)num179) : int.MinValue)) : 0) * -2004318071L) >> 32);
					float num181 = num5;
					int num182;
					if (num5 == float.PositiveInfinity)
					{
						num182 = -596523;
					}
					else
					{
						float num183 = num5;
						uint num184 = (uint)((ulong)(((num183 == num183) ? ((!(num183 < 2.1474836E+09f)) ? int.MaxValue : ((num183 > -2.1474836E+09f) ? ((int)num183) : int.MinValue)) : 0) * -1851608123L) >> 32);
						float num185 = num5;
						int num186 = (int)((uint)((int)num184 + ((num185 == num185) ? ((!(num185 < 2.1474836E+09f)) ? int.MaxValue : ((num185 > -2.1474836E+09f) ? ((int)num185) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
						float num187 = num5;
						uint num188 = (uint)((ulong)(((num187 == num187) ? ((!(num187 < 2.1474836E+09f)) ? int.MaxValue : ((num187 > -2.1474836E+09f) ? ((int)num187) : int.MinValue)) : 0) * -1851608123L) >> 32);
						float num189 = num5;
						num182 = num186 + (int)((uint)((int)num188 + ((num189 == num189) ? ((!(num189 < 2.1474836E+09f)) ? int.MaxValue : ((num189 > -2.1474836E+09f) ? ((int)num189) : int.MinValue)) : 0)) >> 31);
					}
					float num190 = num181 - (float)(num182 * 3600);
					num147 = num169 + (int)((uint)((int)num180 + ((num190 == num190) ? ((!(num190 < 2.1474836E+09f)) ? int.MaxValue : ((num190 > -2.1474836E+09f) ? ((int)num190) : int.MinValue)) : 0)) >> 31);
				}
				int num191 = num147;
				int num192;
				if (num5 == float.PositiveInfinity)
				{
					num192 = -596523;
				}
				else
				{
					float num193 = num5;
					uint num194 = (uint)((ulong)(((num193 == num193) ? ((!(num193 < 2.1474836E+09f)) ? int.MaxValue : ((num193 > -2.1474836E+09f) ? ((int)num193) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num195 = num5;
					int num196 = (int)((uint)((int)num194 + ((num195 == num195) ? ((!(num195 < 2.1474836E+09f)) ? int.MaxValue : ((num195 > -2.1474836E+09f) ? ((int)num195) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num197 = num5;
					uint num198 = (uint)((ulong)(((num197 == num197) ? ((!(num197 < 2.1474836E+09f)) ? int.MaxValue : ((num197 > -2.1474836E+09f) ? ((int)num197) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num199 = num5;
					num192 = num196 + (int)((uint)((int)num198 + ((num199 == num199) ? ((!(num199 < 2.1474836E+09f)) ? int.MaxValue : ((num199 > -2.1474836E+09f) ? ((int)num199) : int.MinValue)) : 0)) >> 31);
				}
				num200 = num191 + num192 * 100;
			}
			else
			{
				global::System.Action action = hourlyEvent;
				if (action == null)
				{
					float num201 = num5;
					int num202;
					if (num5 == float.PositiveInfinity)
					{
						num202 = -596523;
					}
					else
					{
						float num203 = num5;
						uint num204 = (uint)((ulong)(((num203 == num203) ? ((!(num203 < 2.1474836E+09f)) ? int.MaxValue : ((num203 > -2.1474836E+09f) ? ((int)num203) : int.MinValue)) : 0) * -1851608123L) >> 32);
						float num205 = num5;
						int num206 = (int)((uint)((int)num204 + ((num205 == num205) ? ((!(num205 < 2.1474836E+09f)) ? int.MaxValue : ((num205 > -2.1474836E+09f) ? ((int)num205) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
						float num207 = num5;
						uint num208 = (uint)((ulong)(((num207 == num207) ? ((!(num207 < 2.1474836E+09f)) ? int.MaxValue : ((num207 > -2.1474836E+09f) ? ((int)num207) : int.MinValue)) : 0) * -1851608123L) >> 32);
						float num209 = num5;
						num202 = num206 + (int)((uint)((int)num208 + ((num209 == num209) ? ((!(num209 < 2.1474836E+09f)) ? int.MaxValue : ((num209 > -2.1474836E+09f) ? ((int)num209) : int.MinValue)) : 0)) >> 31);
					}
					int num210;
					if (num201 - (float)(num202 * 3600) == float.PositiveInfinity)
					{
						num210 = -35791394;
					}
					else
					{
						float num211 = num5;
						int num212;
						if (num5 == float.PositiveInfinity)
						{
							num212 = -596523;
						}
						else
						{
							float num213 = num5;
							uint num214 = (uint)((ulong)(((num213 == num213) ? ((!(num213 < 2.1474836E+09f)) ? int.MaxValue : ((num213 > -2.1474836E+09f) ? ((int)num213) : int.MinValue)) : 0) * -1851608123L) >> 32);
							float num215 = num5;
							int num216 = (int)((uint)((int)num214 + ((num215 == num215) ? ((!(num215 < 2.1474836E+09f)) ? int.MaxValue : ((num215 > -2.1474836E+09f) ? ((int)num215) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
							float num217 = num5;
							uint num218 = (uint)((ulong)(((num217 == num217) ? ((!(num217 < 2.1474836E+09f)) ? int.MaxValue : ((num217 > -2.1474836E+09f) ? ((int)num217) : int.MinValue)) : 0) * -1851608123L) >> 32);
							float num219 = num5;
							num212 = num216 + (int)((uint)((int)num218 + ((num219 == num219) ? ((!(num219 < 2.1474836E+09f)) ? int.MaxValue : ((num219 > -2.1474836E+09f) ? ((int)num219) : int.MinValue)) : 0)) >> 31);
						}
						float num220 = num211 - (float)(num212 * 3600);
						uint num221 = (uint)((ulong)(((num220 == num220) ? ((!(num220 < 2.1474836E+09f)) ? int.MaxValue : ((num220 > -2.1474836E+09f) ? ((int)num220) : int.MinValue)) : 0) * -2004318071L) >> 32);
						float num222 = num5;
						int num223;
						if (num5 == float.PositiveInfinity)
						{
							num223 = -596523;
						}
						else
						{
							float num224 = num5;
							uint num225 = (uint)((ulong)(((num224 == num224) ? ((!(num224 < 2.1474836E+09f)) ? int.MaxValue : ((num224 > -2.1474836E+09f) ? ((int)num224) : int.MinValue)) : 0) * -1851608123L) >> 32);
							float num226 = num5;
							int num227 = (int)((uint)((int)num225 + ((num226 == num226) ? ((!(num226 < 2.1474836E+09f)) ? int.MaxValue : ((num226 > -2.1474836E+09f) ? ((int)num226) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
							float num228 = num5;
							uint num229 = (uint)((ulong)(((num228 == num228) ? ((!(num228 < 2.1474836E+09f)) ? int.MaxValue : ((num228 > -2.1474836E+09f) ? ((int)num228) : int.MinValue)) : 0) * -1851608123L) >> 32);
							float num230 = num5;
							num223 = num227 + (int)((uint)((int)num229 + ((num230 == num230) ? ((!(num230 < 2.1474836E+09f)) ? int.MaxValue : ((num230 > -2.1474836E+09f) ? ((int)num230) : int.MinValue)) : 0)) >> 31);
						}
						float num231 = num222 - (float)(num223 * 3600);
						int num232 = (int)((uint)((int)num221 + ((num231 == num231) ? ((!(num231 < 2.1474836E+09f)) ? int.MaxValue : ((num231 > -2.1474836E+09f) ? ((int)num231) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
						float num233 = num5;
						int num234;
						if (num5 == float.PositiveInfinity)
						{
							num234 = -596523;
						}
						else
						{
							float num235 = num5;
							uint num236 = (uint)((ulong)(((num235 == num235) ? ((!(num235 < 2.1474836E+09f)) ? int.MaxValue : ((num235 > -2.1474836E+09f) ? ((int)num235) : int.MinValue)) : 0) * -1851608123L) >> 32);
							float num237 = num5;
							int num238 = (int)((uint)((int)num236 + ((num237 == num237) ? ((!(num237 < 2.1474836E+09f)) ? int.MaxValue : ((num237 > -2.1474836E+09f) ? ((int)num237) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
							float num239 = num5;
							uint num240 = (uint)((ulong)(((num239 == num239) ? ((!(num239 < 2.1474836E+09f)) ? int.MaxValue : ((num239 > -2.1474836E+09f) ? ((int)num239) : int.MinValue)) : 0) * -1851608123L) >> 32);
							float num241 = num5;
							num234 = num238 + (int)((uint)((int)num240 + ((num241 == num241) ? ((!(num241 < 2.1474836E+09f)) ? int.MaxValue : ((num241 > -2.1474836E+09f) ? ((int)num241) : int.MinValue)) : 0)) >> 31);
						}
						float num242 = num233 - (float)(num234 * 3600);
						uint num243 = (uint)((ulong)(((num242 == num242) ? ((!(num242 < 2.1474836E+09f)) ? int.MaxValue : ((num242 > -2.1474836E+09f) ? ((int)num242) : int.MinValue)) : 0) * -2004318071L) >> 32);
						float num244 = num5;
						int num245;
						if (num5 == float.PositiveInfinity)
						{
							num245 = -596523;
						}
						else
						{
							float num246 = num5;
							uint num247 = (uint)((ulong)(((num246 == num246) ? ((!(num246 < 2.1474836E+09f)) ? int.MaxValue : ((num246 > -2.1474836E+09f) ? ((int)num246) : int.MinValue)) : 0) * -1851608123L) >> 32);
							float num248 = num5;
							int num249 = (int)((uint)((int)num247 + ((num248 == num248) ? ((!(num248 < 2.1474836E+09f)) ? int.MaxValue : ((num248 > -2.1474836E+09f) ? ((int)num248) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
							float num250 = num5;
							uint num251 = (uint)((ulong)(((num250 == num250) ? ((!(num250 < 2.1474836E+09f)) ? int.MaxValue : ((num250 > -2.1474836E+09f) ? ((int)num250) : int.MinValue)) : 0) * -1851608123L) >> 32);
							float num252 = num5;
							num245 = num249 + (int)((uint)((int)num251 + ((num252 == num252) ? ((!(num252 < 2.1474836E+09f)) ? int.MaxValue : ((num252 > -2.1474836E+09f) ? ((int)num252) : int.MinValue)) : 0)) >> 31);
						}
						float num253 = num244 - (float)(num245 * 3600);
						num210 = num232 + (int)((uint)((int)num243 + ((num253 == num253) ? ((!(num253 < 2.1474836E+09f)) ? int.MaxValue : ((num253 > -2.1474836E+09f) ? ((int)num253) : int.MinValue)) : 0)) >> 31);
					}
					int num254 = num210;
					int num255;
					if (num5 == float.PositiveInfinity)
					{
						num255 = -596523;
					}
					else
					{
						float num256 = num5;
						uint num257 = (uint)((ulong)(((num256 == num256) ? ((!(num256 < 2.1474836E+09f)) ? int.MaxValue : ((num256 > -2.1474836E+09f) ? ((int)num256) : int.MinValue)) : 0) * -1851608123L) >> 32);
						float num258 = num5;
						int num259 = (int)((uint)((int)num257 + ((num258 == num258) ? ((!(num258 < 2.1474836E+09f)) ? int.MaxValue : ((num258 > -2.1474836E+09f) ? ((int)num258) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
						float num260 = num5;
						uint num261 = (uint)((ulong)(((num260 == num260) ? ((!(num260 < 2.1474836E+09f)) ? int.MaxValue : ((num260 > -2.1474836E+09f) ? ((int)num260) : int.MinValue)) : 0) * -1851608123L) >> 32);
						float num262 = num5;
						num255 = num259 + (int)((uint)((int)num261 + ((num262 == num262) ? ((!(num262 < 2.1474836E+09f)) ? int.MaxValue : ((num262 > -2.1474836E+09f) ? ((int)num262) : int.MinValue)) : 0)) >> 31);
					}
					num200 = num254 + num255 * 100;
				}
				else
				{
					action();
					num200 = currentEventKey;
				}
			}
			float num263;
			if (num200 == beforeEventKey)
			{
				num263 = clockTime;
			}
			else
			{
				num263 = clockTime;
				float num264 = beforeClockTime;
				if (num264 < num263)
				{
					while (true)
					{
						global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaClock.ClockEventHandler> dictionary = events;
						float num265 = num264 + 60f;
						int num266;
						if (num264 + 60f == float.PositiveInfinity)
						{
							num266 = -596523;
						}
						else
						{
							float num267 = num264 + 60f;
							uint num268 = (uint)((ulong)(((num267 == num267) ? ((!(num267 < 2.1474836E+09f)) ? int.MaxValue : ((num267 > -2.1474836E+09f) ? ((int)num267) : int.MinValue)) : 0) * -1851608123L) >> 32);
							float num269 = num264 + 60f;
							int num270 = (int)((uint)((int)num268 + ((num269 == num269) ? ((!(num269 < 2.1474836E+09f)) ? int.MaxValue : ((num269 > -2.1474836E+09f) ? ((int)num269) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
							float num271 = num264 + 60f;
							uint num272 = (uint)((ulong)(((num271 == num271) ? ((!(num271 < 2.1474836E+09f)) ? int.MaxValue : ((num271 > -2.1474836E+09f) ? ((int)num271) : int.MinValue)) : 0) * -1851608123L) >> 32);
							float num273 = num264 + 60f;
							num266 = num270 + (int)((uint)((int)num272 + ((num273 == num273) ? ((!(num273 < 2.1474836E+09f)) ? int.MaxValue : ((num273 > -2.1474836E+09f) ? ((int)num273) : int.MinValue)) : 0)) >> 31);
						}
						int num274;
						if (num265 - (float)(num266 * 3600) == float.PositiveInfinity)
						{
							num274 = -35791394;
						}
						else
						{
							float num275 = num264 + 60f;
							int num276;
							if (num264 + 60f == float.PositiveInfinity)
							{
								num276 = -596523;
							}
							else
							{
								float num277 = num264 + 60f;
								uint num278 = (uint)((ulong)(((num277 == num277) ? ((!(num277 < 2.1474836E+09f)) ? int.MaxValue : ((num277 > -2.1474836E+09f) ? ((int)num277) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num279 = num264 + 60f;
								int num280 = (int)((uint)((int)num278 + ((num279 == num279) ? ((!(num279 < 2.1474836E+09f)) ? int.MaxValue : ((num279 > -2.1474836E+09f) ? ((int)num279) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
								float num281 = num264 + 60f;
								uint num282 = (uint)((ulong)(((num281 == num281) ? ((!(num281 < 2.1474836E+09f)) ? int.MaxValue : ((num281 > -2.1474836E+09f) ? ((int)num281) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num283 = num264 + 60f;
								num276 = num280 + (int)((uint)((int)num282 + ((num283 == num283) ? ((!(num283 < 2.1474836E+09f)) ? int.MaxValue : ((num283 > -2.1474836E+09f) ? ((int)num283) : int.MinValue)) : 0)) >> 31);
							}
							float num284 = num275 - (float)(num276 * 3600);
							uint num285 = (uint)((ulong)(((num284 == num284) ? ((!(num284 < 2.1474836E+09f)) ? int.MaxValue : ((num284 > -2.1474836E+09f) ? ((int)num284) : int.MinValue)) : 0) * -2004318071L) >> 32);
							float num286 = num264 + 60f;
							int num287;
							if (num264 + 60f == float.PositiveInfinity)
							{
								num287 = -596523;
							}
							else
							{
								float num288 = num264 + 60f;
								uint num289 = (uint)((ulong)(((num288 == num288) ? ((!(num288 < 2.1474836E+09f)) ? int.MaxValue : ((num288 > -2.1474836E+09f) ? ((int)num288) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num290 = num264 + 60f;
								int num291 = (int)((uint)((int)num289 + ((num290 == num290) ? ((!(num290 < 2.1474836E+09f)) ? int.MaxValue : ((num290 > -2.1474836E+09f) ? ((int)num290) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
								float num292 = num264 + 60f;
								uint num293 = (uint)((ulong)(((num292 == num292) ? ((!(num292 < 2.1474836E+09f)) ? int.MaxValue : ((num292 > -2.1474836E+09f) ? ((int)num292) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num294 = num264 + 60f;
								num287 = num291 + (int)((uint)((int)num293 + ((num294 == num294) ? ((!(num294 < 2.1474836E+09f)) ? int.MaxValue : ((num294 > -2.1474836E+09f) ? ((int)num294) : int.MinValue)) : 0)) >> 31);
							}
							float num295 = num286 - (float)(num287 * 3600);
							int num296 = (int)((uint)((int)num285 + ((num295 == num295) ? ((!(num295 < 2.1474836E+09f)) ? int.MaxValue : ((num295 > -2.1474836E+09f) ? ((int)num295) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
							float num297 = num264 + 60f;
							int num298;
							if (num264 + 60f == float.PositiveInfinity)
							{
								num298 = -596523;
							}
							else
							{
								float num299 = num264 + 60f;
								uint num300 = (uint)((ulong)(((num299 == num299) ? ((!(num299 < 2.1474836E+09f)) ? int.MaxValue : ((num299 > -2.1474836E+09f) ? ((int)num299) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num301 = num264 + 60f;
								int num302 = (int)((uint)((int)num300 + ((num301 == num301) ? ((!(num301 < 2.1474836E+09f)) ? int.MaxValue : ((num301 > -2.1474836E+09f) ? ((int)num301) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
								float num303 = num264 + 60f;
								uint num304 = (uint)((ulong)(((num303 == num303) ? ((!(num303 < 2.1474836E+09f)) ? int.MaxValue : ((num303 > -2.1474836E+09f) ? ((int)num303) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num305 = num264 + 60f;
								num298 = num302 + (int)((uint)((int)num304 + ((num305 == num305) ? ((!(num305 < 2.1474836E+09f)) ? int.MaxValue : ((num305 > -2.1474836E+09f) ? ((int)num305) : int.MinValue)) : 0)) >> 31);
							}
							float num306 = num297 - (float)(num298 * 3600);
							uint num307 = (uint)((ulong)(((num306 == num306) ? ((!(num306 < 2.1474836E+09f)) ? int.MaxValue : ((num306 > -2.1474836E+09f) ? ((int)num306) : int.MinValue)) : 0) * -2004318071L) >> 32);
							float num308 = num264 + 60f;
							int num309;
							if (num264 + 60f == float.PositiveInfinity)
							{
								num309 = -596523;
							}
							else
							{
								float num310 = num264 + 60f;
								uint num311 = (uint)((ulong)(((num310 == num310) ? ((!(num310 < 2.1474836E+09f)) ? int.MaxValue : ((num310 > -2.1474836E+09f) ? ((int)num310) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num312 = num264 + 60f;
								int num313 = (int)((uint)((int)num311 + ((num312 == num312) ? ((!(num312 < 2.1474836E+09f)) ? int.MaxValue : ((num312 > -2.1474836E+09f) ? ((int)num312) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
								float num314 = num264 + 60f;
								uint num315 = (uint)((ulong)(((num314 == num314) ? ((!(num314 < 2.1474836E+09f)) ? int.MaxValue : ((num314 > -2.1474836E+09f) ? ((int)num314) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num316 = num264 + 60f;
								num309 = num313 + (int)((uint)((int)num315 + ((num316 == num316) ? ((!(num316 < 2.1474836E+09f)) ? int.MaxValue : ((num316 > -2.1474836E+09f) ? ((int)num316) : int.MinValue)) : 0)) >> 31);
							}
							float num317 = num308 - (float)(num309 * 3600);
							num274 = num296 + (int)((uint)((int)num307 + ((num317 == num317) ? ((!(num317 < 2.1474836E+09f)) ? int.MaxValue : ((num317 > -2.1474836E+09f) ? ((int)num317) : int.MinValue)) : 0)) >> 31);
						}
						int num318 = num274;
						int num319;
						if (num264 + 60f == float.PositiveInfinity)
						{
							num319 = -596523;
						}
						else
						{
							float num320 = num264 + 60f;
							uint num321 = (uint)((ulong)(((num320 == num320) ? ((!(num320 < 2.1474836E+09f)) ? int.MaxValue : ((num320 > -2.1474836E+09f) ? ((int)num320) : int.MinValue)) : 0) * -1851608123L) >> 32);
							float num322 = num264 + 60f;
							int num323 = (int)((uint)((int)num321 + ((num322 == num322) ? ((!(num322 < 2.1474836E+09f)) ? int.MaxValue : ((num322 > -2.1474836E+09f) ? ((int)num322) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
							float num324 = num264 + 60f;
							uint num325 = (uint)((ulong)(((num324 == num324) ? ((!(num324 < 2.1474836E+09f)) ? int.MaxValue : ((num324 > -2.1474836E+09f) ? ((int)num324) : int.MinValue)) : 0) * -1851608123L) >> 32);
							float num326 = num264 + 60f;
							num319 = num323 + (int)((uint)((int)num325 + ((num326 == num326) ? ((!(num326 < 2.1474836E+09f)) ? int.MaxValue : ((num326 > -2.1474836E+09f) ? ((int)num326) : int.MinValue)) : 0)) >> 31);
						}
						if (dictionary.ContainsKey(num318 + num319 * 100))
						{
							global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaClock.ClockEventHandler> dictionary2 = events;
							float num327 = num264 + 60f;
							int num328;
							if (num264 + 60f == float.PositiveInfinity)
							{
								num328 = -596523;
							}
							else
							{
								float num329 = num264 + 60f;
								uint num330 = (uint)((ulong)(((num329 == num329) ? ((!(num329 < 2.1474836E+09f)) ? int.MaxValue : ((num329 > -2.1474836E+09f) ? ((int)num329) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num331 = num264 + 60f;
								int num332 = (int)((uint)((int)num330 + ((num331 == num331) ? ((!(num331 < 2.1474836E+09f)) ? int.MaxValue : ((num331 > -2.1474836E+09f) ? ((int)num331) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
								float num333 = num264 + 60f;
								uint num334 = (uint)((ulong)(((num333 == num333) ? ((!(num333 < 2.1474836E+09f)) ? int.MaxValue : ((num333 > -2.1474836E+09f) ? ((int)num333) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num335 = num264 + 60f;
								num328 = num332 + (int)((uint)((int)num334 + ((num335 == num335) ? ((!(num335 < 2.1474836E+09f)) ? int.MaxValue : ((num335 > -2.1474836E+09f) ? ((int)num335) : int.MinValue)) : 0)) >> 31);
							}
							int num336;
							if (num327 - (float)(num328 * 3600) == float.PositiveInfinity)
							{
								num336 = -35791394;
							}
							else
							{
								float num337 = num264 + 60f;
								int num338;
								if (num264 + 60f == float.PositiveInfinity)
								{
									num338 = -596523;
								}
								else
								{
									float num339 = num264 + 60f;
									uint num340 = (uint)((ulong)(((num339 == num339) ? ((!(num339 < 2.1474836E+09f)) ? int.MaxValue : ((num339 > -2.1474836E+09f) ? ((int)num339) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num341 = num264 + 60f;
									int num342 = (int)((uint)((int)num340 + ((num341 == num341) ? ((!(num341 < 2.1474836E+09f)) ? int.MaxValue : ((num341 > -2.1474836E+09f) ? ((int)num341) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
									float num343 = num264 + 60f;
									uint num344 = (uint)((ulong)(((num343 == num343) ? ((!(num343 < 2.1474836E+09f)) ? int.MaxValue : ((num343 > -2.1474836E+09f) ? ((int)num343) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num345 = num264 + 60f;
									num338 = num342 + (int)((uint)((int)num344 + ((num345 == num345) ? ((!(num345 < 2.1474836E+09f)) ? int.MaxValue : ((num345 > -2.1474836E+09f) ? ((int)num345) : int.MinValue)) : 0)) >> 31);
								}
								float num346 = num337 - (float)(num338 * 3600);
								uint num347 = (uint)((ulong)(((num346 == num346) ? ((!(num346 < 2.1474836E+09f)) ? int.MaxValue : ((num346 > -2.1474836E+09f) ? ((int)num346) : int.MinValue)) : 0) * -2004318071L) >> 32);
								float num348 = num264 + 60f;
								int num349;
								if (num264 + 60f == float.PositiveInfinity)
								{
									num349 = -596523;
								}
								else
								{
									float num350 = num264 + 60f;
									uint num351 = (uint)((ulong)(((num350 == num350) ? ((!(num350 < 2.1474836E+09f)) ? int.MaxValue : ((num350 > -2.1474836E+09f) ? ((int)num350) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num352 = num264 + 60f;
									int num353 = (int)((uint)((int)num351 + ((num352 == num352) ? ((!(num352 < 2.1474836E+09f)) ? int.MaxValue : ((num352 > -2.1474836E+09f) ? ((int)num352) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
									float num354 = num264 + 60f;
									uint num355 = (uint)((ulong)(((num354 == num354) ? ((!(num354 < 2.1474836E+09f)) ? int.MaxValue : ((num354 > -2.1474836E+09f) ? ((int)num354) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num356 = num264 + 60f;
									num349 = num353 + (int)((uint)((int)num355 + ((num356 == num356) ? ((!(num356 < 2.1474836E+09f)) ? int.MaxValue : ((num356 > -2.1474836E+09f) ? ((int)num356) : int.MinValue)) : 0)) >> 31);
								}
								float num357 = num348 - (float)(num349 * 3600);
								int num358 = (int)((uint)((int)num347 + ((num357 == num357) ? ((!(num357 < 2.1474836E+09f)) ? int.MaxValue : ((num357 > -2.1474836E+09f) ? ((int)num357) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
								float num359 = num264 + 60f;
								int num360;
								if (num264 + 60f == float.PositiveInfinity)
								{
									num360 = -596523;
								}
								else
								{
									float num361 = num264 + 60f;
									uint num362 = (uint)((ulong)(((num361 == num361) ? ((!(num361 < 2.1474836E+09f)) ? int.MaxValue : ((num361 > -2.1474836E+09f) ? ((int)num361) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num363 = num264 + 60f;
									int num364 = (int)((uint)((int)num362 + ((num363 == num363) ? ((!(num363 < 2.1474836E+09f)) ? int.MaxValue : ((num363 > -2.1474836E+09f) ? ((int)num363) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
									float num365 = num264 + 60f;
									uint num366 = (uint)((ulong)(((num365 == num365) ? ((!(num365 < 2.1474836E+09f)) ? int.MaxValue : ((num365 > -2.1474836E+09f) ? ((int)num365) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num367 = num264 + 60f;
									num360 = num364 + (int)((uint)((int)num366 + ((num367 == num367) ? ((!(num367 < 2.1474836E+09f)) ? int.MaxValue : ((num367 > -2.1474836E+09f) ? ((int)num367) : int.MinValue)) : 0)) >> 31);
								}
								float num368 = num359 - (float)(num360 * 3600);
								uint num369 = (uint)((ulong)(((num368 == num368) ? ((!(num368 < 2.1474836E+09f)) ? int.MaxValue : ((num368 > -2.1474836E+09f) ? ((int)num368) : int.MinValue)) : 0) * -2004318071L) >> 32);
								float num370 = num264 + 60f;
								int num371;
								if (num264 + 60f == float.PositiveInfinity)
								{
									num371 = -596523;
								}
								else
								{
									float num372 = num264 + 60f;
									uint num373 = (uint)((ulong)(((num372 == num372) ? ((!(num372 < 2.1474836E+09f)) ? int.MaxValue : ((num372 > -2.1474836E+09f) ? ((int)num372) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num374 = num264 + 60f;
									int num375 = (int)((uint)((int)num373 + ((num374 == num374) ? ((!(num374 < 2.1474836E+09f)) ? int.MaxValue : ((num374 > -2.1474836E+09f) ? ((int)num374) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
									float num376 = num264 + 60f;
									uint num377 = (uint)((ulong)(((num376 == num376) ? ((!(num376 < 2.1474836E+09f)) ? int.MaxValue : ((num376 > -2.1474836E+09f) ? ((int)num376) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num378 = num264 + 60f;
									num371 = num375 + (int)((uint)((int)num377 + ((num378 == num378) ? ((!(num378 < 2.1474836E+09f)) ? int.MaxValue : ((num378 > -2.1474836E+09f) ? ((int)num378) : int.MinValue)) : 0)) >> 31);
								}
								float num379 = num370 - (float)(num371 * 3600);
								num336 = num358 + (int)((uint)((int)num369 + ((num379 == num379) ? ((!(num379 < 2.1474836E+09f)) ? int.MaxValue : ((num379 > -2.1474836E+09f) ? ((int)num379) : int.MinValue)) : 0)) >> 31);
							}
							int num380 = num336;
							int num381;
							if (num264 + 60f == float.PositiveInfinity)
							{
								num381 = -596523;
							}
							else
							{
								float num382 = num264 + 60f;
								uint num383 = (uint)((ulong)(((num382 == num382) ? ((!(num382 < 2.1474836E+09f)) ? int.MaxValue : ((num382 > -2.1474836E+09f) ? ((int)num382) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num384 = num264 + 60f;
								int num385 = (int)((uint)((int)num383 + ((num384 == num384) ? ((!(num384 < 2.1474836E+09f)) ? int.MaxValue : ((num384 > -2.1474836E+09f) ? ((int)num384) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
								float num386 = num264 + 60f;
								uint num387 = (uint)((ulong)(((num386 == num386) ? ((!(num386 < 2.1474836E+09f)) ? int.MaxValue : ((num386 > -2.1474836E+09f) ? ((int)num386) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num388 = num264 + 60f;
								num381 = num385 + (int)((uint)((int)num387 + ((num388 == num388) ? ((!(num388 < 2.1474836E+09f)) ? int.MaxValue : ((num388 > -2.1474836E+09f) ? ((int)num388) : int.MinValue)) : 0)) >> 31);
							}
							ClockEventHandler clockEventHandler = dictionary2[num380 + num381 * 100];
							int areaClockHour;
							if (num264 + 60f == float.PositiveInfinity)
							{
								areaClockHour = -596523;
							}
							else
							{
								float num389 = num264 + 60f;
								uint num390 = (uint)((ulong)(((num389 == num389) ? ((!(num389 < 2.1474836E+09f)) ? int.MaxValue : ((num389 > -2.1474836E+09f) ? ((int)num389) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num391 = num264 + 60f;
								int num392 = (int)((uint)((int)num390 + ((num391 == num391) ? ((!(num391 < 2.1474836E+09f)) ? int.MaxValue : ((num391 > -2.1474836E+09f) ? ((int)num391) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
								float num393 = num264 + 60f;
								uint num394 = (uint)((ulong)(((num393 == num393) ? ((!(num393 < 2.1474836E+09f)) ? int.MaxValue : ((num393 > -2.1474836E+09f) ? ((int)num393) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num395 = num264 + 60f;
								areaClockHour = num392 + (int)((uint)((int)num394 + ((num395 == num395) ? ((!(num395 < 2.1474836E+09f)) ? int.MaxValue : ((num395 > -2.1474836E+09f) ? ((int)num395) : int.MinValue)) : 0)) >> 31);
							}
							float num396 = num264 + 60f;
							int num397;
							if (num264 + 60f == float.PositiveInfinity)
							{
								num397 = -596523;
							}
							else
							{
								float num398 = num264 + 60f;
								uint num399 = (uint)((ulong)(((num398 == num398) ? ((!(num398 < 2.1474836E+09f)) ? int.MaxValue : ((num398 > -2.1474836E+09f) ? ((int)num398) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num400 = num264 + 60f;
								int num401 = (int)((uint)((int)num399 + ((num400 == num400) ? ((!(num400 < 2.1474836E+09f)) ? int.MaxValue : ((num400 > -2.1474836E+09f) ? ((int)num400) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
								float num402 = num264 + 60f;
								uint num403 = (uint)((ulong)(((num402 == num402) ? ((!(num402 < 2.1474836E+09f)) ? int.MaxValue : ((num402 > -2.1474836E+09f) ? ((int)num402) : int.MinValue)) : 0) * -1851608123L) >> 32);
								float num404 = num264 + 60f;
								num397 = num401 + (int)((uint)((int)num403 + ((num404 == num404) ? ((!(num404 < 2.1474836E+09f)) ? int.MaxValue : ((num404 > -2.1474836E+09f) ? ((int)num404) : int.MinValue)) : 0)) >> 31);
							}
							int areaClockMinute;
							if (num396 - (float)(num397 * 3600) == float.PositiveInfinity)
							{
								areaClockMinute = -35791394;
							}
							else
							{
								float num405 = num264 + 60f;
								int num406;
								if (num264 + 60f == float.PositiveInfinity)
								{
									num406 = -596523;
								}
								else
								{
									float num407 = num264 + 60f;
									uint num408 = (uint)((ulong)(((num407 == num407) ? ((!(num407 < 2.1474836E+09f)) ? int.MaxValue : ((num407 > -2.1474836E+09f) ? ((int)num407) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num409 = num264 + 60f;
									int num410 = (int)((uint)((int)num408 + ((num409 == num409) ? ((!(num409 < 2.1474836E+09f)) ? int.MaxValue : ((num409 > -2.1474836E+09f) ? ((int)num409) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
									float num411 = num264 + 60f;
									uint num412 = (uint)((ulong)(((num411 == num411) ? ((!(num411 < 2.1474836E+09f)) ? int.MaxValue : ((num411 > -2.1474836E+09f) ? ((int)num411) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num413 = num264 + 60f;
									num406 = num410 + (int)((uint)((int)num412 + ((num413 == num413) ? ((!(num413 < 2.1474836E+09f)) ? int.MaxValue : ((num413 > -2.1474836E+09f) ? ((int)num413) : int.MinValue)) : 0)) >> 31);
								}
								float num414 = num405 - (float)(num406 * 3600);
								uint num415 = (uint)((ulong)(((num414 == num414) ? ((!(num414 < 2.1474836E+09f)) ? int.MaxValue : ((num414 > -2.1474836E+09f) ? ((int)num414) : int.MinValue)) : 0) * -2004318071L) >> 32);
								float num416 = num264 + 60f;
								int num417;
								if (num264 + 60f == float.PositiveInfinity)
								{
									num417 = -596523;
								}
								else
								{
									float num418 = num264 + 60f;
									uint num419 = (uint)((ulong)(((num418 == num418) ? ((!(num418 < 2.1474836E+09f)) ? int.MaxValue : ((num418 > -2.1474836E+09f) ? ((int)num418) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num420 = num264 + 60f;
									int num421 = (int)((uint)((int)num419 + ((num420 == num420) ? ((!(num420 < 2.1474836E+09f)) ? int.MaxValue : ((num420 > -2.1474836E+09f) ? ((int)num420) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
									float num422 = num264 + 60f;
									uint num423 = (uint)((ulong)(((num422 == num422) ? ((!(num422 < 2.1474836E+09f)) ? int.MaxValue : ((num422 > -2.1474836E+09f) ? ((int)num422) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num424 = num264 + 60f;
									num417 = num421 + (int)((uint)((int)num423 + ((num424 == num424) ? ((!(num424 < 2.1474836E+09f)) ? int.MaxValue : ((num424 > -2.1474836E+09f) ? ((int)num424) : int.MinValue)) : 0)) >> 31);
								}
								float num425 = num416 - (float)(num417 * 3600);
								int num426 = (int)((uint)((int)num415 + ((num425 == num425) ? ((!(num425 < 2.1474836E+09f)) ? int.MaxValue : ((num425 > -2.1474836E+09f) ? ((int)num425) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
								float num427 = num264 + 60f;
								int num428;
								if (num264 + 60f == float.PositiveInfinity)
								{
									num428 = -596523;
								}
								else
								{
									float num429 = num264 + 60f;
									uint num430 = (uint)((ulong)(((num429 == num429) ? ((!(num429 < 2.1474836E+09f)) ? int.MaxValue : ((num429 > -2.1474836E+09f) ? ((int)num429) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num431 = num264 + 60f;
									int num432 = (int)((uint)((int)num430 + ((num431 == num431) ? ((!(num431 < 2.1474836E+09f)) ? int.MaxValue : ((num431 > -2.1474836E+09f) ? ((int)num431) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
									float num433 = num264 + 60f;
									uint num434 = (uint)((ulong)(((num433 == num433) ? ((!(num433 < 2.1474836E+09f)) ? int.MaxValue : ((num433 > -2.1474836E+09f) ? ((int)num433) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num435 = num264 + 60f;
									num428 = num432 + (int)((uint)((int)num434 + ((num435 == num435) ? ((!(num435 < 2.1474836E+09f)) ? int.MaxValue : ((num435 > -2.1474836E+09f) ? ((int)num435) : int.MinValue)) : 0)) >> 31);
								}
								float num436 = num427 - (float)(num428 * 3600);
								uint num437 = (uint)((ulong)(((num436 == num436) ? ((!(num436 < 2.1474836E+09f)) ? int.MaxValue : ((num436 > -2.1474836E+09f) ? ((int)num436) : int.MinValue)) : 0) * -2004318071L) >> 32);
								float num438 = num264 + 60f;
								int num439;
								if (num264 + 60f == float.PositiveInfinity)
								{
									num439 = -596523;
								}
								else
								{
									float num440 = num264 + 60f;
									uint num441 = (uint)((ulong)(((num440 == num440) ? ((!(num440 < 2.1474836E+09f)) ? int.MaxValue : ((num440 > -2.1474836E+09f) ? ((int)num440) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num442 = num264 + 60f;
									int num443 = (int)((uint)((int)num441 + ((num442 == num442) ? ((!(num442 < 2.1474836E+09f)) ? int.MaxValue : ((num442 > -2.1474836E+09f) ? ((int)num442) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
									float num444 = num264 + 60f;
									uint num445 = (uint)((ulong)(((num444 == num444) ? ((!(num444 < 2.1474836E+09f)) ? int.MaxValue : ((num444 > -2.1474836E+09f) ? ((int)num444) : int.MinValue)) : 0) * -1851608123L) >> 32);
									float num446 = num264 + 60f;
									num439 = num443 + (int)((uint)((int)num445 + ((num446 == num446) ? ((!(num446 < 2.1474836E+09f)) ? int.MaxValue : ((num446 > -2.1474836E+09f) ? ((int)num446) : int.MinValue)) : 0)) >> 31);
								}
								float num447 = num438 - (float)(num439 * 3600);
								areaClockMinute = num426 + (int)((uint)((int)num437 + ((num447 == num447) ? ((!(num447 < 2.1474836E+09f)) ? int.MaxValue : ((num447 > -2.1474836E+09f) ? ((int)num447) : int.MinValue)) : 0)) >> 31);
							}
							clockEventHandler(areaClockHour, areaClockMinute);
						}
						num263 = clockTime;
						if (!(num264 + 60f < num263))
						{
							break;
						}
						num264 += 60f;
					}
					num200 = currentEventKey;
				}
			}
			float num448 = currentTime;
			int num449 = hour;
			int num450 = minute;
			beforeClockTime = num263;
			beforeEventKey = num200;
			beforeTime = num448;
			beforeHour = num449;
			beforeMinute = num450;
		}

		private void UpdatePostProcess()
		{
			float num = currentTime;
			float num2 = clockTime;
			int num3 = hour;
			int num4 = minute;
			int num5 = currentEventKey;
			beforeTime = num;
			beforeClockTime = num2;
			beforeHour = num3;
			beforeMinute = num4;
			beforeEventKey = num5;
		}

		public void SetTime(float time)
		{
			clockTime = time;
			int num;
			if (time == float.PositiveInfinity)
			{
				num = -596523;
			}
			else
			{
				num = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
			}
			hour = num;
			int num2;
			if (time == float.PositiveInfinity)
			{
				num2 = -596523;
			}
			else
			{
				num2 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
			}
			int num3;
			if (time - (float)(num2 * 3600) == float.PositiveInfinity)
			{
				num3 = -35791394;
			}
			else
			{
				int num4;
				if (time == float.PositiveInfinity)
				{
					num4 = -596523;
				}
				else
				{
					num4 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
				}
				float num5 = time - (float)(num4 * 3600);
				uint num6 = (uint)((ulong)(((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num7;
				if (time == float.PositiveInfinity)
				{
					num7 = -596523;
				}
				else
				{
					num7 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
				}
				float num8 = time - (float)(num7 * 3600);
				int num9 = (int)((uint)((int)num6 + ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
				int num10;
				if (time == float.PositiveInfinity)
				{
					num10 = -596523;
				}
				else
				{
					num10 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
				}
				float num11 = time - (float)(num10 * 3600);
				uint num12 = (uint)((ulong)(((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num13;
				if (time == float.PositiveInfinity)
				{
					num13 = -596523;
				}
				else
				{
					num13 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
				}
				float num14 = time - (float)(num13 * 3600);
				num3 = num9 + (int)((uint)((int)num12 + ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0)) >> 31);
			}
			minute = num3;
			int num15;
			if (time == float.PositiveInfinity)
			{
				num15 = -596523;
			}
			else
			{
				num15 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
			}
			int num16;
			if (time - (float)(num15 * 3600) == float.PositiveInfinity)
			{
				num16 = -35791394;
			}
			else
			{
				int num17;
				if (time == float.PositiveInfinity)
				{
					num17 = -596523;
				}
				else
				{
					num17 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
				}
				float num18 = time - (float)(num17 * 3600);
				uint num19 = (uint)((ulong)(((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num20;
				if (time == float.PositiveInfinity)
				{
					num20 = -596523;
				}
				else
				{
					num20 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
				}
				float num21 = time - (float)(num20 * 3600);
				int num22 = (int)((uint)((int)num19 + ((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
				int num23;
				if (time == float.PositiveInfinity)
				{
					num23 = -596523;
				}
				else
				{
					num23 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
				}
				float num24 = time - (float)(num23 * 3600);
				uint num25 = (uint)((ulong)(((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num26;
				if (time == float.PositiveInfinity)
				{
					num26 = -596523;
				}
				else
				{
					num26 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
				}
				float num27 = time - (float)(num26 * 3600);
				num16 = num22 + (int)((uint)((int)num25 + ((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0)) >> 31);
			}
			int num28 = num16;
			int num29;
			if (time == float.PositiveInfinity)
			{
				num29 = -596523;
			}
			else
			{
				num29 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
			}
			currentEventKey = num28 + num29 * 100;
			int num30;
			if (time == float.PositiveInfinity)
			{
				num30 = -596523;
			}
			else
			{
				num30 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
			}
			int num31;
			if (time - (float)(num30 * 3600) == float.PositiveInfinity)
			{
				num31 = -35791394;
			}
			else
			{
				int num32;
				if (time == float.PositiveInfinity)
				{
					num32 = -596523;
				}
				else
				{
					num32 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
				}
				float num33 = time - (float)(num32 * 3600);
				uint num34 = (uint)((ulong)(((num33 == num33) ? ((!(num33 < 2.1474836E+09f)) ? int.MaxValue : ((num33 > -2.1474836E+09f) ? ((int)num33) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num35;
				if (time == float.PositiveInfinity)
				{
					num35 = -596523;
				}
				else
				{
					num35 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
				}
				float num36 = time - (float)(num35 * 3600);
				int num37 = (int)((uint)((int)num34 + ((num36 == num36) ? ((!(num36 < 2.1474836E+09f)) ? int.MaxValue : ((num36 > -2.1474836E+09f) ? ((int)num36) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
				int num38;
				if (time == float.PositiveInfinity)
				{
					num38 = -596523;
				}
				else
				{
					num38 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
				}
				float num39 = time - (float)(num38 * 3600);
				uint num40 = (uint)((ulong)(((num39 == num39) ? ((!(num39 < 2.1474836E+09f)) ? int.MaxValue : ((num39 > -2.1474836E+09f) ? ((int)num39) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num41;
				if (time == float.PositiveInfinity)
				{
					num41 = -596523;
				}
				else
				{
					num41 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
				}
				float num42 = time - (float)(num41 * 3600);
				num31 = num37 + (int)((uint)((int)num40 + ((num42 == num42) ? ((!(num42 < 2.1474836E+09f)) ? int.MaxValue : ((num42 > -2.1474836E+09f) ? ((int)num42) : int.MinValue)) : 0)) >> 31);
			}
			int num43 = num31;
			int num44;
			if (time == float.PositiveInfinity)
			{
				num44 = -596523;
			}
			else
			{
				num44 = ((int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 11 << 11) >> 11) + (int)((uint)((int)((ulong)(((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0) * -1851608123L) >> 32) + ((time == time) ? ((!(time < 2.1474836E+09f)) ? int.MaxValue : ((time > -2.1474836E+09f) ? ((int)time) : int.MinValue)) : 0)) >> 31);
			}
			beforeEventKey = num43 + num44 * 100;
		}

		public void SetTime(int hour, int minute)
		{
			clockTime = hour * 3600 + minute * 60;
			float num = hour * 3600 + minute * 60;
			uint num2 = (uint)((ulong)(((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0) * -1851608123L) >> 32);
			float num3 = hour * 3600 + minute * 60;
			int num4 = (int)((uint)((int)num2 + ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
			float num5 = hour * 3600 + minute * 60;
			uint num6 = (uint)((ulong)(((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0) * -1851608123L) >> 32);
			float num7 = hour * 3600 + minute * 60;
			this.hour = num4 + (int)((uint)((int)num6 + ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0)) >> 31);
			float num8 = hour * 3600 + minute * 60;
			float num9 = hour * 3600 + minute * 60;
			uint num10 = (uint)((ulong)(((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0) * -1851608123L) >> 32);
			float num11 = hour * 3600 + minute * 60;
			int num12 = (int)((uint)((int)num10 + ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
			float num13 = hour * 3600 + minute * 60;
			uint num14 = (uint)((ulong)(((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0) * -1851608123L) >> 32);
			float num15 = hour * 3600 + minute * 60;
			int num16;
			if (num8 - (float)((num12 + (int)((uint)((int)num14 + ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0)) >> 31)) * 3600) == float.PositiveInfinity)
			{
				num16 = -35791394;
			}
			else
			{
				float num17 = hour * 3600 + minute * 60;
				float num18 = hour * 3600 + minute * 60;
				uint num19 = (uint)((ulong)(((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num20 = hour * 3600 + minute * 60;
				int num21 = (int)((uint)((int)num19 + ((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num22 = hour * 3600 + minute * 60;
				uint num23 = (uint)((ulong)(((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num24 = hour * 3600 + minute * 60;
				float num25 = num17 - (float)((num21 + (int)((uint)((int)num23 + ((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0)) >> 31)) * 3600);
				uint num26 = (uint)((ulong)(((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0) * -2004318071L) >> 32);
				float num27 = hour * 3600 + minute * 60;
				float num28 = hour * 3600 + minute * 60;
				uint num29 = (uint)((ulong)(((num28 == num28) ? ((!(num28 < 2.1474836E+09f)) ? int.MaxValue : ((num28 > -2.1474836E+09f) ? ((int)num28) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num30 = hour * 3600 + minute * 60;
				int num31 = (int)((uint)((int)num29 + ((num30 == num30) ? ((!(num30 < 2.1474836E+09f)) ? int.MaxValue : ((num30 > -2.1474836E+09f) ? ((int)num30) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num32 = hour * 3600 + minute * 60;
				uint num33 = (uint)((ulong)(((num32 == num32) ? ((!(num32 < 2.1474836E+09f)) ? int.MaxValue : ((num32 > -2.1474836E+09f) ? ((int)num32) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num34 = hour * 3600 + minute * 60;
				float num35 = num27 - (float)((num31 + (int)((uint)((int)num33 + ((num34 == num34) ? ((!(num34 < 2.1474836E+09f)) ? int.MaxValue : ((num34 > -2.1474836E+09f) ? ((int)num34) : int.MinValue)) : 0)) >> 31)) * 3600);
				int num36 = (int)((uint)((int)num26 + ((num35 == num35) ? ((!(num35 < 2.1474836E+09f)) ? int.MaxValue : ((num35 > -2.1474836E+09f) ? ((int)num35) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
				float num37 = hour * 3600 + minute * 60;
				float num38 = hour * 3600 + minute * 60;
				uint num39 = (uint)((ulong)(((num38 == num38) ? ((!(num38 < 2.1474836E+09f)) ? int.MaxValue : ((num38 > -2.1474836E+09f) ? ((int)num38) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num40 = hour * 3600 + minute * 60;
				int num41 = (int)((uint)((int)num39 + ((num40 == num40) ? ((!(num40 < 2.1474836E+09f)) ? int.MaxValue : ((num40 > -2.1474836E+09f) ? ((int)num40) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num42 = hour * 3600 + minute * 60;
				uint num43 = (uint)((ulong)(((num42 == num42) ? ((!(num42 < 2.1474836E+09f)) ? int.MaxValue : ((num42 > -2.1474836E+09f) ? ((int)num42) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num44 = hour * 3600 + minute * 60;
				float num45 = num37 - (float)((num41 + (int)((uint)((int)num43 + ((num44 == num44) ? ((!(num44 < 2.1474836E+09f)) ? int.MaxValue : ((num44 > -2.1474836E+09f) ? ((int)num44) : int.MinValue)) : 0)) >> 31)) * 3600);
				uint num46 = (uint)((ulong)(((num45 == num45) ? ((!(num45 < 2.1474836E+09f)) ? int.MaxValue : ((num45 > -2.1474836E+09f) ? ((int)num45) : int.MinValue)) : 0) * -2004318071L) >> 32);
				float num47 = hour * 3600 + minute * 60;
				float num48 = hour * 3600 + minute * 60;
				uint num49 = (uint)((ulong)(((num48 == num48) ? ((!(num48 < 2.1474836E+09f)) ? int.MaxValue : ((num48 > -2.1474836E+09f) ? ((int)num48) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num50 = hour * 3600 + minute * 60;
				int num51 = (int)((uint)((int)num49 + ((num50 == num50) ? ((!(num50 < 2.1474836E+09f)) ? int.MaxValue : ((num50 > -2.1474836E+09f) ? ((int)num50) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num52 = hour * 3600 + minute * 60;
				uint num53 = (uint)((ulong)(((num52 == num52) ? ((!(num52 < 2.1474836E+09f)) ? int.MaxValue : ((num52 > -2.1474836E+09f) ? ((int)num52) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num54 = hour * 3600 + minute * 60;
				float num55 = num47 - (float)((num51 + (int)((uint)((int)num53 + ((num54 == num54) ? ((!(num54 < 2.1474836E+09f)) ? int.MaxValue : ((num54 > -2.1474836E+09f) ? ((int)num54) : int.MinValue)) : 0)) >> 31)) * 3600);
				num16 = num36 + (int)((uint)((int)num46 + ((num55 == num55) ? ((!(num55 < 2.1474836E+09f)) ? int.MaxValue : ((num55 > -2.1474836E+09f) ? ((int)num55) : int.MinValue)) : 0)) >> 31);
			}
			this.minute = num16;
			float num56 = hour * 3600 + minute * 60;
			float num57 = hour * 3600 + minute * 60;
			uint num58 = (uint)((ulong)(((num57 == num57) ? ((!(num57 < 2.1474836E+09f)) ? int.MaxValue : ((num57 > -2.1474836E+09f) ? ((int)num57) : int.MinValue)) : 0) * -1851608123L) >> 32);
			float num59 = hour * 3600 + minute * 60;
			int num60 = (int)((uint)((int)num58 + ((num59 == num59) ? ((!(num59 < 2.1474836E+09f)) ? int.MaxValue : ((num59 > -2.1474836E+09f) ? ((int)num59) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
			float num61 = hour * 3600 + minute * 60;
			uint num62 = (uint)((ulong)(((num61 == num61) ? ((!(num61 < 2.1474836E+09f)) ? int.MaxValue : ((num61 > -2.1474836E+09f) ? ((int)num61) : int.MinValue)) : 0) * -1851608123L) >> 32);
			float num63 = hour * 3600 + minute * 60;
			int num64;
			if (num56 - (float)((num60 + (int)((uint)((int)num62 + ((num63 == num63) ? ((!(num63 < 2.1474836E+09f)) ? int.MaxValue : ((num63 > -2.1474836E+09f) ? ((int)num63) : int.MinValue)) : 0)) >> 31)) * 3600) == float.PositiveInfinity)
			{
				num64 = -35791394;
			}
			else
			{
				float num65 = hour * 3600 + minute * 60;
				float num66 = hour * 3600 + minute * 60;
				uint num67 = (uint)((ulong)(((num66 == num66) ? ((!(num66 < 2.1474836E+09f)) ? int.MaxValue : ((num66 > -2.1474836E+09f) ? ((int)num66) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num68 = hour * 3600 + minute * 60;
				int num69 = (int)((uint)((int)num67 + ((num68 == num68) ? ((!(num68 < 2.1474836E+09f)) ? int.MaxValue : ((num68 > -2.1474836E+09f) ? ((int)num68) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num70 = hour * 3600 + minute * 60;
				uint num71 = (uint)((ulong)(((num70 == num70) ? ((!(num70 < 2.1474836E+09f)) ? int.MaxValue : ((num70 > -2.1474836E+09f) ? ((int)num70) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num72 = hour * 3600 + minute * 60;
				float num73 = num65 - (float)((num69 + (int)((uint)((int)num71 + ((num72 == num72) ? ((!(num72 < 2.1474836E+09f)) ? int.MaxValue : ((num72 > -2.1474836E+09f) ? ((int)num72) : int.MinValue)) : 0)) >> 31)) * 3600);
				uint num74 = (uint)((ulong)(((num73 == num73) ? ((!(num73 < 2.1474836E+09f)) ? int.MaxValue : ((num73 > -2.1474836E+09f) ? ((int)num73) : int.MinValue)) : 0) * -2004318071L) >> 32);
				float num75 = hour * 3600 + minute * 60;
				float num76 = hour * 3600 + minute * 60;
				uint num77 = (uint)((ulong)(((num76 == num76) ? ((!(num76 < 2.1474836E+09f)) ? int.MaxValue : ((num76 > -2.1474836E+09f) ? ((int)num76) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num78 = hour * 3600 + minute * 60;
				int num79 = (int)((uint)((int)num77 + ((num78 == num78) ? ((!(num78 < 2.1474836E+09f)) ? int.MaxValue : ((num78 > -2.1474836E+09f) ? ((int)num78) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num80 = hour * 3600 + minute * 60;
				uint num81 = (uint)((ulong)(((num80 == num80) ? ((!(num80 < 2.1474836E+09f)) ? int.MaxValue : ((num80 > -2.1474836E+09f) ? ((int)num80) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num82 = hour * 3600 + minute * 60;
				float num83 = num75 - (float)((num79 + (int)((uint)((int)num81 + ((num82 == num82) ? ((!(num82 < 2.1474836E+09f)) ? int.MaxValue : ((num82 > -2.1474836E+09f) ? ((int)num82) : int.MinValue)) : 0)) >> 31)) * 3600);
				int num84 = (int)((uint)((int)num74 + ((num83 == num83) ? ((!(num83 < 2.1474836E+09f)) ? int.MaxValue : ((num83 > -2.1474836E+09f) ? ((int)num83) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
				float num85 = hour * 3600 + minute * 60;
				float num86 = hour * 3600 + minute * 60;
				uint num87 = (uint)((ulong)(((num86 == num86) ? ((!(num86 < 2.1474836E+09f)) ? int.MaxValue : ((num86 > -2.1474836E+09f) ? ((int)num86) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num88 = hour * 3600 + minute * 60;
				int num89 = (int)((uint)((int)num87 + ((num88 == num88) ? ((!(num88 < 2.1474836E+09f)) ? int.MaxValue : ((num88 > -2.1474836E+09f) ? ((int)num88) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num90 = hour * 3600 + minute * 60;
				uint num91 = (uint)((ulong)(((num90 == num90) ? ((!(num90 < 2.1474836E+09f)) ? int.MaxValue : ((num90 > -2.1474836E+09f) ? ((int)num90) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num92 = hour * 3600 + minute * 60;
				float num93 = num85 - (float)((num89 + (int)((uint)((int)num91 + ((num92 == num92) ? ((!(num92 < 2.1474836E+09f)) ? int.MaxValue : ((num92 > -2.1474836E+09f) ? ((int)num92) : int.MinValue)) : 0)) >> 31)) * 3600);
				uint num94 = (uint)((ulong)(((num93 == num93) ? ((!(num93 < 2.1474836E+09f)) ? int.MaxValue : ((num93 > -2.1474836E+09f) ? ((int)num93) : int.MinValue)) : 0) * -2004318071L) >> 32);
				float num95 = hour * 3600 + minute * 60;
				float num96 = hour * 3600 + minute * 60;
				uint num97 = (uint)((ulong)(((num96 == num96) ? ((!(num96 < 2.1474836E+09f)) ? int.MaxValue : ((num96 > -2.1474836E+09f) ? ((int)num96) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num98 = hour * 3600 + minute * 60;
				int num99 = (int)((uint)((int)num97 + ((num98 == num98) ? ((!(num98 < 2.1474836E+09f)) ? int.MaxValue : ((num98 > -2.1474836E+09f) ? ((int)num98) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num100 = hour * 3600 + minute * 60;
				uint num101 = (uint)((ulong)(((num100 == num100) ? ((!(num100 < 2.1474836E+09f)) ? int.MaxValue : ((num100 > -2.1474836E+09f) ? ((int)num100) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num102 = hour * 3600 + minute * 60;
				float num103 = num95 - (float)((num99 + (int)((uint)((int)num101 + ((num102 == num102) ? ((!(num102 < 2.1474836E+09f)) ? int.MaxValue : ((num102 > -2.1474836E+09f) ? ((int)num102) : int.MinValue)) : 0)) >> 31)) * 3600);
				num64 = num84 + (int)((uint)((int)num94 + ((num103 == num103) ? ((!(num103 < 2.1474836E+09f)) ? int.MaxValue : ((num103 > -2.1474836E+09f) ? ((int)num103) : int.MinValue)) : 0)) >> 31);
			}
			int num104 = num64;
			float num105 = hour * 3600 + minute * 60;
			uint num106 = (uint)((ulong)(((num105 == num105) ? ((!(num105 < 2.1474836E+09f)) ? int.MaxValue : ((num105 > -2.1474836E+09f) ? ((int)num105) : int.MinValue)) : 0) * -1851608123L) >> 32);
			float num107 = hour * 3600 + minute * 60;
			int num108 = (int)((uint)((int)num106 + ((num107 == num107) ? ((!(num107 < 2.1474836E+09f)) ? int.MaxValue : ((num107 > -2.1474836E+09f) ? ((int)num107) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
			float num109 = hour * 3600 + minute * 60;
			uint num110 = (uint)((ulong)(((num109 == num109) ? ((!(num109 < 2.1474836E+09f)) ? int.MaxValue : ((num109 > -2.1474836E+09f) ? ((int)num109) : int.MinValue)) : 0) * -1851608123L) >> 32);
			float num111 = hour * 3600 + minute * 60;
			currentEventKey = num104 + (num108 + (int)((uint)((int)num110 + ((num111 == num111) ? ((!(num111 < 2.1474836E+09f)) ? int.MaxValue : ((num111 > -2.1474836E+09f) ? ((int)num111) : int.MinValue)) : 0)) >> 31)) * 100;
			float num112 = hour * 3600 + minute * 60;
			float num113 = hour * 3600 + minute * 60;
			uint num114 = (uint)((ulong)(((num113 == num113) ? ((!(num113 < 2.1474836E+09f)) ? int.MaxValue : ((num113 > -2.1474836E+09f) ? ((int)num113) : int.MinValue)) : 0) * -1851608123L) >> 32);
			float num115 = hour * 3600 + minute * 60;
			int num116 = (int)((uint)((int)num114 + ((num115 == num115) ? ((!(num115 < 2.1474836E+09f)) ? int.MaxValue : ((num115 > -2.1474836E+09f) ? ((int)num115) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
			float num117 = hour * 3600 + minute * 60;
			uint num118 = (uint)((ulong)(((num117 == num117) ? ((!(num117 < 2.1474836E+09f)) ? int.MaxValue : ((num117 > -2.1474836E+09f) ? ((int)num117) : int.MinValue)) : 0) * -1851608123L) >> 32);
			float num119 = hour * 3600 + minute * 60;
			int num120;
			if (num112 - (float)((num116 + (int)((uint)((int)num118 + ((num119 == num119) ? ((!(num119 < 2.1474836E+09f)) ? int.MaxValue : ((num119 > -2.1474836E+09f) ? ((int)num119) : int.MinValue)) : 0)) >> 31)) * 3600) == float.PositiveInfinity)
			{
				num120 = -35791394;
			}
			else
			{
				float num121 = hour * 3600 + minute * 60;
				float num122 = hour * 3600 + minute * 60;
				uint num123 = (uint)((ulong)(((num122 == num122) ? ((!(num122 < 2.1474836E+09f)) ? int.MaxValue : ((num122 > -2.1474836E+09f) ? ((int)num122) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num124 = hour * 3600 + minute * 60;
				int num125 = (int)((uint)((int)num123 + ((num124 == num124) ? ((!(num124 < 2.1474836E+09f)) ? int.MaxValue : ((num124 > -2.1474836E+09f) ? ((int)num124) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num126 = hour * 3600 + minute * 60;
				uint num127 = (uint)((ulong)(((num126 == num126) ? ((!(num126 < 2.1474836E+09f)) ? int.MaxValue : ((num126 > -2.1474836E+09f) ? ((int)num126) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num128 = hour * 3600 + minute * 60;
				float num129 = num121 - (float)((num125 + (int)((uint)((int)num127 + ((num128 == num128) ? ((!(num128 < 2.1474836E+09f)) ? int.MaxValue : ((num128 > -2.1474836E+09f) ? ((int)num128) : int.MinValue)) : 0)) >> 31)) * 3600);
				uint num130 = (uint)((ulong)(((num129 == num129) ? ((!(num129 < 2.1474836E+09f)) ? int.MaxValue : ((num129 > -2.1474836E+09f) ? ((int)num129) : int.MinValue)) : 0) * -2004318071L) >> 32);
				float num131 = hour * 3600 + minute * 60;
				float num132 = hour * 3600 + minute * 60;
				uint num133 = (uint)((ulong)(((num132 == num132) ? ((!(num132 < 2.1474836E+09f)) ? int.MaxValue : ((num132 > -2.1474836E+09f) ? ((int)num132) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num134 = hour * 3600 + minute * 60;
				int num135 = (int)((uint)((int)num133 + ((num134 == num134) ? ((!(num134 < 2.1474836E+09f)) ? int.MaxValue : ((num134 > -2.1474836E+09f) ? ((int)num134) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num136 = hour * 3600 + minute * 60;
				uint num137 = (uint)((ulong)(((num136 == num136) ? ((!(num136 < 2.1474836E+09f)) ? int.MaxValue : ((num136 > -2.1474836E+09f) ? ((int)num136) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num138 = hour * 3600 + minute * 60;
				float num139 = num131 - (float)((num135 + (int)((uint)((int)num137 + ((num138 == num138) ? ((!(num138 < 2.1474836E+09f)) ? int.MaxValue : ((num138 > -2.1474836E+09f) ? ((int)num138) : int.MinValue)) : 0)) >> 31)) * 3600);
				int num140 = (int)((uint)((int)num130 + ((num139 == num139) ? ((!(num139 < 2.1474836E+09f)) ? int.MaxValue : ((num139 > -2.1474836E+09f) ? ((int)num139) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
				float num141 = hour * 3600 + minute * 60;
				float num142 = hour * 3600 + minute * 60;
				uint num143 = (uint)((ulong)(((num142 == num142) ? ((!(num142 < 2.1474836E+09f)) ? int.MaxValue : ((num142 > -2.1474836E+09f) ? ((int)num142) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num144 = hour * 3600 + minute * 60;
				int num145 = (int)((uint)((int)num143 + ((num144 == num144) ? ((!(num144 < 2.1474836E+09f)) ? int.MaxValue : ((num144 > -2.1474836E+09f) ? ((int)num144) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num146 = hour * 3600 + minute * 60;
				uint num147 = (uint)((ulong)(((num146 == num146) ? ((!(num146 < 2.1474836E+09f)) ? int.MaxValue : ((num146 > -2.1474836E+09f) ? ((int)num146) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num148 = hour * 3600 + minute * 60;
				float num149 = num141 - (float)((num145 + (int)((uint)((int)num147 + ((num148 == num148) ? ((!(num148 < 2.1474836E+09f)) ? int.MaxValue : ((num148 > -2.1474836E+09f) ? ((int)num148) : int.MinValue)) : 0)) >> 31)) * 3600);
				uint num150 = (uint)((ulong)(((num149 == num149) ? ((!(num149 < 2.1474836E+09f)) ? int.MaxValue : ((num149 > -2.1474836E+09f) ? ((int)num149) : int.MinValue)) : 0) * -2004318071L) >> 32);
				float num151 = hour * 3600 + minute * 60;
				float num152 = hour * 3600 + minute * 60;
				uint num153 = (uint)((ulong)(((num152 == num152) ? ((!(num152 < 2.1474836E+09f)) ? int.MaxValue : ((num152 > -2.1474836E+09f) ? ((int)num152) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num154 = hour * 3600 + minute * 60;
				int num155 = (int)((uint)((int)num153 + ((num154 == num154) ? ((!(num154 < 2.1474836E+09f)) ? int.MaxValue : ((num154 > -2.1474836E+09f) ? ((int)num154) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num156 = hour * 3600 + minute * 60;
				uint num157 = (uint)((ulong)(((num156 == num156) ? ((!(num156 < 2.1474836E+09f)) ? int.MaxValue : ((num156 > -2.1474836E+09f) ? ((int)num156) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num158 = hour * 3600 + minute * 60;
				float num159 = num151 - (float)((num155 + (int)((uint)((int)num157 + ((num158 == num158) ? ((!(num158 < 2.1474836E+09f)) ? int.MaxValue : ((num158 > -2.1474836E+09f) ? ((int)num158) : int.MinValue)) : 0)) >> 31)) * 3600);
				num120 = num140 + (int)((uint)((int)num150 + ((num159 == num159) ? ((!(num159 < 2.1474836E+09f)) ? int.MaxValue : ((num159 > -2.1474836E+09f) ? ((int)num159) : int.MinValue)) : 0)) >> 31);
			}
			int num160 = num120;
			float num161 = hour * 3600 + minute * 60;
			uint num162 = (uint)((ulong)(((num161 == num161) ? ((!(num161 < 2.1474836E+09f)) ? int.MaxValue : ((num161 > -2.1474836E+09f) ? ((int)num161) : int.MinValue)) : 0) * -1851608123L) >> 32);
			float num163 = hour * 3600 + minute * 60;
			int num164 = (int)((uint)((int)num162 + ((num163 == num163) ? ((!(num163 < 2.1474836E+09f)) ? int.MaxValue : ((num163 > -2.1474836E+09f) ? ((int)num163) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
			float num165 = hour * 3600 + minute * 60;
			uint num166 = (uint)((ulong)(((num165 == num165) ? ((!(num165 < 2.1474836E+09f)) ? int.MaxValue : ((num165 > -2.1474836E+09f) ? ((int)num165) : int.MinValue)) : 0) * -1851608123L) >> 32);
			float num167 = hour * 3600 + minute * 60;
			beforeEventKey = num160 + (num164 + (int)((uint)((int)num166 + ((num167 == num167) ? ((!(num167 < 2.1474836E+09f)) ? int.MaxValue : ((num167 > -2.1474836E+09f) ? ((int)num167) : int.MinValue)) : 0)) >> 31)) * 100;
		}

		private void UpdateInternalParam()
		{
			float num = clockTime;
			int num2;
			if (num == float.PositiveInfinity)
			{
				num2 = -596523;
			}
			else
			{
				float num3 = num;
				uint num4 = (uint)((ulong)(((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num5 = num;
				int num6 = (int)((uint)((int)num4 + ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num7 = num;
				uint num8 = (uint)((ulong)(((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num9 = num;
				num2 = num6 + (int)((uint)((int)num8 + ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0)) >> 31);
			}
			hour = num2;
			int num10;
			if (num == float.PositiveInfinity)
			{
				num10 = -596523;
			}
			else
			{
				float num11 = num;
				uint num12 = (uint)((ulong)(((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num13 = num;
				int num14 = (int)((uint)((int)num12 + ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num15 = num;
				uint num16 = (uint)((ulong)(((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num17 = num;
				num10 = num14 + (int)((uint)((int)num16 + ((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0)) >> 31);
			}
			int num18;
			if (num - (float)(num10 * 3600) == float.PositiveInfinity)
			{
				num18 = -35791394;
			}
			else
			{
				int num19;
				if (num == float.PositiveInfinity)
				{
					num19 = -596523;
				}
				else
				{
					float num20 = num;
					uint num21 = (uint)((ulong)(((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num22 = num;
					int num23 = (int)((uint)((int)num21 + ((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num24 = num;
					uint num25 = (uint)((ulong)(((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num26 = num;
					num19 = num23 + (int)((uint)((int)num25 + ((num26 == num26) ? ((!(num26 < 2.1474836E+09f)) ? int.MaxValue : ((num26 > -2.1474836E+09f) ? ((int)num26) : int.MinValue)) : 0)) >> 31);
				}
				float num27 = num - (float)(num19 * 3600);
				uint num28 = (uint)((ulong)(((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num29;
				if (num == float.PositiveInfinity)
				{
					num29 = -596523;
				}
				else
				{
					float num30 = num;
					uint num31 = (uint)((ulong)(((num30 == num30) ? ((!(num30 < 2.1474836E+09f)) ? int.MaxValue : ((num30 > -2.1474836E+09f) ? ((int)num30) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num32 = num;
					int num33 = (int)((uint)((int)num31 + ((num32 == num32) ? ((!(num32 < 2.1474836E+09f)) ? int.MaxValue : ((num32 > -2.1474836E+09f) ? ((int)num32) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num34 = num;
					uint num35 = (uint)((ulong)(((num34 == num34) ? ((!(num34 < 2.1474836E+09f)) ? int.MaxValue : ((num34 > -2.1474836E+09f) ? ((int)num34) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num36 = num;
					num29 = num33 + (int)((uint)((int)num35 + ((num36 == num36) ? ((!(num36 < 2.1474836E+09f)) ? int.MaxValue : ((num36 > -2.1474836E+09f) ? ((int)num36) : int.MinValue)) : 0)) >> 31);
				}
				float num37 = num - (float)(num29 * 3600);
				int num38 = (int)((uint)((int)num28 + ((num37 == num37) ? ((!(num37 < 2.1474836E+09f)) ? int.MaxValue : ((num37 > -2.1474836E+09f) ? ((int)num37) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
				int num39;
				if (num == float.PositiveInfinity)
				{
					num39 = -596523;
				}
				else
				{
					float num40 = num;
					uint num41 = (uint)((ulong)(((num40 == num40) ? ((!(num40 < 2.1474836E+09f)) ? int.MaxValue : ((num40 > -2.1474836E+09f) ? ((int)num40) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num42 = num;
					int num43 = (int)((uint)((int)num41 + ((num42 == num42) ? ((!(num42 < 2.1474836E+09f)) ? int.MaxValue : ((num42 > -2.1474836E+09f) ? ((int)num42) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num44 = num;
					uint num45 = (uint)((ulong)(((num44 == num44) ? ((!(num44 < 2.1474836E+09f)) ? int.MaxValue : ((num44 > -2.1474836E+09f) ? ((int)num44) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num46 = num;
					num39 = num43 + (int)((uint)((int)num45 + ((num46 == num46) ? ((!(num46 < 2.1474836E+09f)) ? int.MaxValue : ((num46 > -2.1474836E+09f) ? ((int)num46) : int.MinValue)) : 0)) >> 31);
				}
				float num47 = num - (float)(num39 * 3600);
				uint num48 = (uint)((ulong)(((num47 == num47) ? ((!(num47 < 2.1474836E+09f)) ? int.MaxValue : ((num47 > -2.1474836E+09f) ? ((int)num47) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num49;
				if (num == float.PositiveInfinity)
				{
					num49 = -596523;
				}
				else
				{
					float num50 = num;
					uint num51 = (uint)((ulong)(((num50 == num50) ? ((!(num50 < 2.1474836E+09f)) ? int.MaxValue : ((num50 > -2.1474836E+09f) ? ((int)num50) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num52 = num;
					int num53 = (int)((uint)((int)num51 + ((num52 == num52) ? ((!(num52 < 2.1474836E+09f)) ? int.MaxValue : ((num52 > -2.1474836E+09f) ? ((int)num52) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num54 = num;
					uint num55 = (uint)((ulong)(((num54 == num54) ? ((!(num54 < 2.1474836E+09f)) ? int.MaxValue : ((num54 > -2.1474836E+09f) ? ((int)num54) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num56 = num;
					num49 = num53 + (int)((uint)((int)num55 + ((num56 == num56) ? ((!(num56 < 2.1474836E+09f)) ? int.MaxValue : ((num56 > -2.1474836E+09f) ? ((int)num56) : int.MinValue)) : 0)) >> 31);
				}
				float num57 = num - (float)(num49 * 3600);
				num18 = num38 + (int)((uint)((int)num48 + ((num57 == num57) ? ((!(num57 < 2.1474836E+09f)) ? int.MaxValue : ((num57 > -2.1474836E+09f) ? ((int)num57) : int.MinValue)) : 0)) >> 31);
			}
			minute = num18;
			int num58;
			if (num == float.PositiveInfinity)
			{
				num58 = -596523;
			}
			else
			{
				float num59 = num;
				uint num60 = (uint)((ulong)(((num59 == num59) ? ((!(num59 < 2.1474836E+09f)) ? int.MaxValue : ((num59 > -2.1474836E+09f) ? ((int)num59) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num61 = num;
				int num62 = (int)((uint)((int)num60 + ((num61 == num61) ? ((!(num61 < 2.1474836E+09f)) ? int.MaxValue : ((num61 > -2.1474836E+09f) ? ((int)num61) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num63 = num;
				uint num64 = (uint)((ulong)(((num63 == num63) ? ((!(num63 < 2.1474836E+09f)) ? int.MaxValue : ((num63 > -2.1474836E+09f) ? ((int)num63) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num65 = num;
				num58 = num62 + (int)((uint)((int)num64 + ((num65 == num65) ? ((!(num65 < 2.1474836E+09f)) ? int.MaxValue : ((num65 > -2.1474836E+09f) ? ((int)num65) : int.MinValue)) : 0)) >> 31);
			}
			int num66;
			if (num - (float)(num58 * 3600) == float.PositiveInfinity)
			{
				num66 = -35791394;
			}
			else
			{
				int num67;
				if (num == float.PositiveInfinity)
				{
					num67 = -596523;
				}
				else
				{
					float num68 = num;
					uint num69 = (uint)((ulong)(((num68 == num68) ? ((!(num68 < 2.1474836E+09f)) ? int.MaxValue : ((num68 > -2.1474836E+09f) ? ((int)num68) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num70 = num;
					int num71 = (int)((uint)((int)num69 + ((num70 == num70) ? ((!(num70 < 2.1474836E+09f)) ? int.MaxValue : ((num70 > -2.1474836E+09f) ? ((int)num70) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num72 = num;
					uint num73 = (uint)((ulong)(((num72 == num72) ? ((!(num72 < 2.1474836E+09f)) ? int.MaxValue : ((num72 > -2.1474836E+09f) ? ((int)num72) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num74 = num;
					num67 = num71 + (int)((uint)((int)num73 + ((num74 == num74) ? ((!(num74 < 2.1474836E+09f)) ? int.MaxValue : ((num74 > -2.1474836E+09f) ? ((int)num74) : int.MinValue)) : 0)) >> 31);
				}
				float num75 = num - (float)(num67 * 3600);
				uint num76 = (uint)((ulong)(((num75 == num75) ? ((!(num75 < 2.1474836E+09f)) ? int.MaxValue : ((num75 > -2.1474836E+09f) ? ((int)num75) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num77;
				if (num == float.PositiveInfinity)
				{
					num77 = -596523;
				}
				else
				{
					float num78 = num;
					uint num79 = (uint)((ulong)(((num78 == num78) ? ((!(num78 < 2.1474836E+09f)) ? int.MaxValue : ((num78 > -2.1474836E+09f) ? ((int)num78) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num80 = num;
					int num81 = (int)((uint)((int)num79 + ((num80 == num80) ? ((!(num80 < 2.1474836E+09f)) ? int.MaxValue : ((num80 > -2.1474836E+09f) ? ((int)num80) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num82 = num;
					uint num83 = (uint)((ulong)(((num82 == num82) ? ((!(num82 < 2.1474836E+09f)) ? int.MaxValue : ((num82 > -2.1474836E+09f) ? ((int)num82) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num84 = num;
					num77 = num81 + (int)((uint)((int)num83 + ((num84 == num84) ? ((!(num84 < 2.1474836E+09f)) ? int.MaxValue : ((num84 > -2.1474836E+09f) ? ((int)num84) : int.MinValue)) : 0)) >> 31);
				}
				float num85 = num - (float)(num77 * 3600);
				int num86 = (int)((uint)((int)num76 + ((num85 == num85) ? ((!(num85 < 2.1474836E+09f)) ? int.MaxValue : ((num85 > -2.1474836E+09f) ? ((int)num85) : int.MinValue)) : 0)) >> 5 << 5) >> 5;
				int num87;
				if (num == float.PositiveInfinity)
				{
					num87 = -596523;
				}
				else
				{
					float num88 = num;
					uint num89 = (uint)((ulong)(((num88 == num88) ? ((!(num88 < 2.1474836E+09f)) ? int.MaxValue : ((num88 > -2.1474836E+09f) ? ((int)num88) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num90 = num;
					int num91 = (int)((uint)((int)num89 + ((num90 == num90) ? ((!(num90 < 2.1474836E+09f)) ? int.MaxValue : ((num90 > -2.1474836E+09f) ? ((int)num90) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num92 = num;
					uint num93 = (uint)((ulong)(((num92 == num92) ? ((!(num92 < 2.1474836E+09f)) ? int.MaxValue : ((num92 > -2.1474836E+09f) ? ((int)num92) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num94 = num;
					num87 = num91 + (int)((uint)((int)num93 + ((num94 == num94) ? ((!(num94 < 2.1474836E+09f)) ? int.MaxValue : ((num94 > -2.1474836E+09f) ? ((int)num94) : int.MinValue)) : 0)) >> 31);
				}
				float num95 = num - (float)(num87 * 3600);
				uint num96 = (uint)((ulong)(((num95 == num95) ? ((!(num95 < 2.1474836E+09f)) ? int.MaxValue : ((num95 > -2.1474836E+09f) ? ((int)num95) : int.MinValue)) : 0) * -2004318071L) >> 32);
				int num97;
				if (num == float.PositiveInfinity)
				{
					num97 = -596523;
				}
				else
				{
					float num98 = num;
					uint num99 = (uint)((ulong)(((num98 == num98) ? ((!(num98 < 2.1474836E+09f)) ? int.MaxValue : ((num98 > -2.1474836E+09f) ? ((int)num98) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num100 = num;
					int num101 = (int)((uint)((int)num99 + ((num100 == num100) ? ((!(num100 < 2.1474836E+09f)) ? int.MaxValue : ((num100 > -2.1474836E+09f) ? ((int)num100) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
					float num102 = num;
					uint num103 = (uint)((ulong)(((num102 == num102) ? ((!(num102 < 2.1474836E+09f)) ? int.MaxValue : ((num102 > -2.1474836E+09f) ? ((int)num102) : int.MinValue)) : 0) * -1851608123L) >> 32);
					float num104 = num;
					num97 = num101 + (int)((uint)((int)num103 + ((num104 == num104) ? ((!(num104 < 2.1474836E+09f)) ? int.MaxValue : ((num104 > -2.1474836E+09f) ? ((int)num104) : int.MinValue)) : 0)) >> 31);
				}
				float num105 = num - (float)(num97 * 3600);
				num66 = num86 + (int)((uint)((int)num96 + ((num105 == num105) ? ((!(num105 < 2.1474836E+09f)) ? int.MaxValue : ((num105 > -2.1474836E+09f) ? ((int)num105) : int.MinValue)) : 0)) >> 31);
			}
			int num106 = num66;
			int num107;
			if (num == float.PositiveInfinity)
			{
				num107 = -596523;
			}
			else
			{
				float num108 = num;
				uint num109 = (uint)((ulong)(((num108 == num108) ? ((!(num108 < 2.1474836E+09f)) ? int.MaxValue : ((num108 > -2.1474836E+09f) ? ((int)num108) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num110 = num;
				int num111 = (int)((uint)((int)num109 + ((num110 == num110) ? ((!(num110 < 2.1474836E+09f)) ? int.MaxValue : ((num110 > -2.1474836E+09f) ? ((int)num110) : int.MinValue)) : 0)) >> 11 << 11) >> 11;
				float num112 = num;
				uint num113 = (uint)((ulong)(((num112 == num112) ? ((!(num112 < 2.1474836E+09f)) ? int.MaxValue : ((num112 > -2.1474836E+09f) ? ((int)num112) : int.MinValue)) : 0) * -1851608123L) >> 32);
				float num114 = num;
				num107 = num111 + (int)((uint)((int)num113 + ((num114 == num114) ? ((!(num114 < 2.1474836E+09f)) ? int.MaxValue : ((num114 > -2.1474836E+09f) ? ((int)num114) : int.MinValue)) : 0)) >> 31);
			}
			currentEventKey = num106 + num107 * 100;
		}

		private int GenerateEventKey(int hour, int minute)
		{
			return minute + hour * 100;
		}

		public void StopClock()
		{
			timeScale = 0f;
		}

		public void StartClock(float timeScale)
		{
			this.timeScale = timeScale;
		}
	}
}
