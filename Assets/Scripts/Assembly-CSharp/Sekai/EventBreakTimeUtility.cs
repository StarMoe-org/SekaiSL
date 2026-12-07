using System;
using CP;
using Sekai.ApiData;
using Sekai.Mysekai;

namespace Sekai
{
	public static class EventBreakTimeUtility
	{
		public class EventBreakTimeData
		{
			public UserEventBreakTime UserBreakTime { get; set; }

			public global::Sekai.ApiData.MasterEventBreakTime MasterBreakTime { get; set; }
		}

		public static EventBreakTimeData GetEventBreakTimeData()
		{
			EventBreakTimeData eventBreakTimeData;
			if (IsSetEventBreakTimeMaster())
			{
				UserEventBreakTime userEventBreakTime = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEventBreakTime();
				if (userEventBreakTime == null)
				{
					eventBreakTimeData = null;
				}
				else
				{
					MasterEvent masterEvent = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(userEventBreakTime.eventId);
					if (masterEvent == null)
					{
						eventBreakTimeData = null;
					}
					else if (!((int?)masterEvent.eventBreakTimeId).HasValue)
					{
						eventBreakTimeData = null;
					}
					else
					{
						global::Sekai.ApiData.MasterEventBreakTime masterEventBreakTime = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventBreakTime(masterEvent.eventBreakTimeId.Value);
						if (masterEventBreakTime == null)
						{
							eventBreakTimeData = null;
						}
						else
						{
							eventBreakTimeData = new EventBreakTimeData();
							eventBreakTimeData.UserBreakTime = userEventBreakTime;
							eventBreakTimeData.MasterBreakTime = masterEventBreakTime;
						}
					}
				}
			}
			else
			{
				eventBreakTimeData = null;
			}
			return eventBreakTimeData;
		}

		public static bool IsEventBreakPointOverMaxValue()
		{
			EventBreakTimeData eventBreakTimeData = GetEventBreakTimeData();
			if (eventBreakTimeData == null)
			{
				return false;
			}
			global::Sekai.ApiData.MasterEventBreakTime masterBreakTime = eventBreakTimeData.MasterBreakTime;
			UserEventBreakTime userBreakTime = eventBreakTimeData.UserBreakTime;
			int maxPoint = masterBreakTime.maxPoint;
			return userBreakTime.currentPoint >= maxPoint;
		}

		public static bool IsEventBreakPointOverMaxValueWithTimeDecrease()
		{
			EventBreakTimeData eventBreakTimeData = GetEventBreakTimeData();
			if (eventBreakTimeData == null)
			{
				return false;
			}
			int maxPoint = eventBreakTimeData.MasterBreakTime.maxPoint;
			return CalculateDisplayPointFromValues(currentTimeMillis: TimeUtility.GetCurrentTimestamp(), userBreakTime: eventBreakTimeData.UserBreakTime, masterBreakTime: eventBreakTimeData.MasterBreakTime) >= maxPoint;
		}

		public static bool IsBreakTimeOverMaxWithLocal()
		{
			EventBreakTimeData eventBreakTimeData = GetEventBreakTimeData();
			if (eventBreakTimeData == null)
			{
				return false;
			}
			int maxPoint = eventBreakTimeData.MasterBreakTime.maxPoint;
			
			
		 return default; }

		public static long? GetLatestUpdateTime(UserEventBreakTime userBreakTime)
		{
			long? result;
			if (userBreakTime != null)
			{
				bool flag;
				if (!((long?)userBreakTime.lastIncreaseAt).HasValue)
				{
					result = null;
					flag = false;
				}
				else if (userBreakTime.lastIncreaseAt.Value < userBreakTime.lastDecreaseAt)
				{
					result = null;
					flag = false;
				}
				else
				{
					long value = userBreakTime.lastIncreaseAt.Value;
					result = null;
					result = value;
					flag = result.HasValue;
				}
				if (((long?)userBreakTime.playTimeUsedUpdatedAt).HasValue && userBreakTime.playTimeUsedUpdatedAt.Value >= userBreakTime.lastDecreaseAt)
				{
					if (flag)
					{
						if (userBreakTime.playTimeUsedUpdatedAt.Value > result.Value)
						{
							result = userBreakTime.playTimeUsedUpdatedAt.Value;
						}
					}
					else
					{
						result = userBreakTime.playTimeUsedUpdatedAt.Value;
					}
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		public static long CalculateRestTimeMillis(UserEventBreakTime userBreakTime, global::Sekai.ApiData.MasterEventBreakTime masterBreakTime, long currentTimeMillis)
		{
			if (userBreakTime != null)
			{
				long lastDecreaseAt = userBreakTime.lastDecreaseAt;
				long playTimeUsedMillis = userBreakTime.playTimeUsedMillis;
				if (masterBreakTime == null)
				{
					return currentTimeMillis - lastDecreaseAt - playTimeUsedMillis;
				}
				if (masterBreakTime.requiredIntervalMinutes < 1)
				{
					return currentTimeMillis - lastDecreaseAt - playTimeUsedMillis;
				}
				long? latestUpdateTime = GetLatestUpdateTime(userBreakTime);
				if (!latestUpdateTime.HasValue)
				{
					return currentTimeMillis - lastDecreaseAt - playTimeUsedMillis;
				}
				if (latestUpdateTime.Value < userBreakTime.lastDecreaseAt)
				{
					return currentTimeMillis - lastDecreaseAt - playTimeUsedMillis;
				}
				long value = latestUpdateTime.Value;
				return currentTimeMillis - lastDecreaseAt - playTimeUsedMillis - ((currentTimeMillis - value >= masterBreakTime.requiredIntervalMinutes * 60000L) ? 0L : (currentTimeMillis - value));
			}
			return 0L;
		}

		public static int CalculateDisplayPointFromValues(UserEventBreakTime userBreakTime, global::Sekai.ApiData.MasterEventBreakTime masterBreakTime, long currentTimeMillis)
		{
			if (userBreakTime == null)
			{
				return 0;
			}
			if (masterBreakTime == null)
			{
				return 0;
			}
			long num = CalculateRestTimeMillis(userBreakTime, masterBreakTime, currentTimeMillis);
			if (num > 0L)
			{
				int decreaseMinutes = masterBreakTime.decreaseMinutes;
				int currentPoint = userBreakTime.currentPoint;
				int decreasePoint = masterBreakTime.decreasePoint;
				int num2 = currentPoint;
				int num3 = decreasePoint;
				int num4;
				if ((float)global::System.Math.Floor((float)num / 60000f / (float)decreaseMinutes) == float.PositiveInfinity)
				{
					num4 = int.MinValue;
				}
				else
				{
					float num5 = (float)global::System.Math.Floor((float)num / 60000f / (float)decreaseMinutes);
					num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
				int num6 = num2 - num3 * num4;
				int num7 = currentPoint;
				int num8 = decreasePoint;
				int num9;
				if ((float)global::System.Math.Floor((float)num / 60000f / (float)decreaseMinutes) == float.PositiveInfinity)
				{
					num9 = int.MinValue;
				}
				else
				{
					float num10 = (float)global::System.Math.Floor((float)num / 60000f / (float)decreaseMinutes);
					num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
				}
				return num6 & ~((int)((uint)(num7 - num8 * num9) >> 31 << 31) >> 31);
			}
			return userBreakTime.currentPoint;
		}

		public static float CalcTimeUntilNextDecrease(UserEventBreakTime user, global::Sekai.ApiData.MasterEventBreakTime master, long currentTimeMillis)
		{
			long referenceTimeMillis = GetReferenceTimeMillis(user, master, currentTimeMillis);
			long lastDecreaseAt = user.lastDecreaseAt;
			long playTimeUsedMillis = user.playTimeUsedMillis;
			int decreaseMinutes = master.decreaseMinutes;
			float num = (float)playTimeUsedMillis / 60000f - (float)(referenceTimeMillis - lastDecreaseAt) / 60000f + (float)decreaseMinutes;
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3)))));
		}

		public static long GetReferenceTimeMillis(UserEventBreakTime userBreakTime, global::Sekai.ApiData.MasterEventBreakTime masterBreakTime, long currentTimeMillis)
		{
			if (userBreakTime == null)
			{
				return currentTimeMillis;
			}
			if (masterBreakTime == null)
			{
				return currentTimeMillis;
			}
			long? latestUpdateTime = GetLatestUpdateTime(userBreakTime);
			if (!latestUpdateTime.HasValue)
			{
				return currentTimeMillis;
			}
			if (latestUpdateTime.Value < userBreakTime.lastDecreaseAt)
			{
				return currentTimeMillis;
			}
			long value = latestUpdateTime.Value;
			int requiredIntervalMinutes = masterBreakTime.requiredIntervalMinutes;
			if (!((float)(currentTimeMillis - value) / 60000f < (float)requiredIntervalMinutes))
			{
				return currentTimeMillis;
			}
			return latestUpdateTime.Value;
		}

		public static bool IsSetEventBreakTimeMaster()
		{
			MasterEvent masterEventInSession = EventUtility.GetMasterEventInSession();
			if (masterEventInSession == null)
			{
				return false;
			}
			if (((int?)masterEventInSession.eventBreakTimeId).HasValue)
			{
				long currentTimestamp = TimeUtility.GetCurrentTimestamp();
				if (masterEventInSession.startAt > currentTimestamp)
				{
					return false;
				}
				return currentTimestamp < masterEventInSession.aggregateAt;
			}
			return false;
		}

		public static int CalculateUpdatedLocalIncrease(int increaseAmount, int currentLocalBreakTimePointIncrease)
		{
			EventBreakTimeData eventBreakTimeData = GetEventBreakTimeData();
			if (eventBreakTimeData != null)
			{
				UserEventBreakTime userBreakTime = eventBreakTimeData.UserBreakTime;
				global::Sekai.ApiData.MasterEventBreakTime masterBreakTime = eventBreakTimeData.MasterBreakTime;
				return ((userBreakTime.currentPoint + currentLocalBreakTimePointIncrease < masterBreakTime.maxPoint) ? increaseAmount : 0) + currentLocalBreakTimePointIncrease;
			}
			return currentLocalBreakTimePointIncrease;
		}

		public static bool CheckCrossedBorder(int pointBefore, int pointAfter)
		{
			EventBreakTimeData eventBreakTimeData = GetEventBreakTimeData();
			if (eventBreakTimeData == null)
			{
				return false;
			}
			int notificationBorderPoint = eventBreakTimeData.MasterBreakTime.notificationBorderPoint;
			return notificationBorderPoint > pointBefore && notificationBorderPoint <= pointAfter;
		}
	}
}
