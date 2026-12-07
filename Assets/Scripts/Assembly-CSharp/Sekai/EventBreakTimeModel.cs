using System;
using CP;
using Sekai.ApiData;
using Sekai.Mysekai;

namespace Sekai
{
	public class EventBreakTimeModel
	{
		private const int UNINITIALIZED_POINT = -1;

		private UserEventBreakTime _userBreakTime;

		private global::Sekai.ApiData.MasterEventBreakTime _masterBreakTime;

		private MasterEvent _masterEvent;

		private bool _wasOverBorderLastCheck;

		private int _previousCurrentPoint = -1;

		private long _lastAppliedIncreaseTimestamp;

		public bool Initialize()
		{
			_userBreakTime = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEventBreakTime();
			if (_userBreakTime != null)
			{
				_masterEvent = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(_userBreakTime.eventId);
				MasterEvent masterEvent = _masterEvent;
				if (masterEvent == null)
				{
					return false;
				}
				if (!((int?)masterEvent.eventBreakTimeId).HasValue)
				{
					return false;
				}
				_masterBreakTime = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventBreakTime(_masterEvent.eventBreakTimeId.Value);
				if (_masterBreakTime == null)
				{
					return false;
				}
				_wasOverBorderLastCheck = HasReachedGaugeDisplayBorder();
				return true;
			}
			return false;
		}

		public void Refresh()
		{
			UserEventBreakTime userEventBreakTime = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEventBreakTime();
			if (userEventBreakTime != null && IsNewerData(userEventBreakTime))
			{
				_userBreakTime = userEventBreakTime;
				UserEventBreakTime userBreakTime = _userBreakTime;
				if (((long?)userBreakTime.lastIncreaseAt).HasValue)
				{
					_lastAppliedIncreaseTimestamp = userBreakTime.lastIncreaseAt.Value;
				}
			}
		}

		private bool IsNewerData(UserEventBreakTime newData)
		{
			UserEventBreakTime userBreakTime = _userBreakTime;
			if (userBreakTime != null)
			{
				if (_lastAppliedIncreaseTimestamp == 0L)
				{
					return true;
				}
				if (((long?)newData.lastIncreaseAt).HasValue)
				{
					long value = newData.lastIncreaseAt.Value;
					long lastAppliedIncreaseTimestamp = _lastAppliedIncreaseTimestamp;
					if (value > lastAppliedIncreaseTimestamp)
					{
						
						
						UserEventBreakTime userBreakTime2 = _userBreakTime;
						return newData.lastDecreaseAt > userBreakTime2.lastDecreaseAt;
					}
					if (value == lastAppliedIncreaseTimestamp)
					{
						UserEventBreakTime userBreakTime3 = _userBreakTime;
						return newData.currentPoint >= (userBreakTime3?.currentPoint ?? 0);
					}
					return false;
				}
				return newData.currentPoint >= userBreakTime.currentPoint;
			}
			return true;
		}

		public UserEventBreakTime GetUserBreakTime()
		{
			return _userBreakTime;
		}

		public global::Sekai.ApiData.MasterEventBreakTime GetMasterBreakTime()
		{
			return _masterBreakTime;
		}

		public int GetServerCurrentPoint()
		{
			return _userBreakTime?.currentPoint ?? 0;
		}

		private int GetTotalCurrentPoint()
		{
			if (_userBreakTime == null)
			{
				return 0;
			}
			
			
		 return default; }

		private int CalculateDisplayCurrentPoint()
		{
			if (_userBreakTime != null)
			{
				if (_masterBreakTime == null)
				{
					return 0;
				}
				int num = EventBreakTimeUtility.CalculateDisplayPointFromValues(currentTimeMillis: TimeUtility.GetCurrentTimestamp(), userBreakTime: _userBreakTime, masterBreakTime: _masterBreakTime);
				
			}
			return 0;
		}

		private float CalculateBreakPointRatio()
		{
			global::Sekai.ApiData.MasterEventBreakTime masterBreakTime = _masterBreakTime;
			if (masterBreakTime == null)
			{
				return 0f;
			}
			int maxPoint = masterBreakTime.maxPoint;
			int totalCurrentPoint = GetTotalCurrentPoint();
			if (maxPoint < 1)
			{
				return 0f;
			}
			return (float)((totalCurrentPoint >= 0) ? ((totalCurrentPoint <= maxPoint) ? totalCurrentPoint : maxPoint) : 0) / (float)maxPoint;
		}

		private float CalculateBreakPointPercentage()
		{
			global::Sekai.ApiData.MasterEventBreakTime masterBreakTime = _masterBreakTime;
			if (masterBreakTime == null)
			{
				return 0f;
			}
			int maxPoint = masterBreakTime.maxPoint;
			int totalCurrentPoint = GetTotalCurrentPoint();
			if (maxPoint < 1)
			{
				return 0f;
			}
			return (float)totalCurrentPoint / (float)maxPoint * 100f;
		}

		private float CalculateTimeUntilNextRecovery()
		{
			if (_userBreakTime != null)
			{
				if (_masterBreakTime != null)
				{
					return EventBreakTimeUtility.CalcTimeUntilNextDecrease(currentTimeMillis: TimeUtility.GetCurrentTimestamp(), user: _userBreakTime, master: _masterBreakTime);
				}
				return 0f;
			}
			return 0f;
		}

		private float CalculateTimeUntilFullRecovery()
		{
			if (_masterBreakTime == null)
			{
				return 0f;
			}
			int totalCurrentPoint = GetTotalCurrentPoint();
			global::Sekai.ApiData.MasterEventBreakTime masterBreakTime = _masterBreakTime;
			if (masterBreakTime == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (totalCurrentPoint < 1)
			{
				return 0f;
			}
			int decreasePoint = masterBreakTime.decreasePoint;
			if (decreasePoint < 1)
			{
				return 0f;
			}
			float num = CalculateTimeUntilNextRecovery();
			int decreaseMinutes = _masterBreakTime.decreaseMinutes;
			int num2 = decreaseMinutes;
			int num3;
			if ((float)global::System.Math.Ceiling((float)totalCurrentPoint / (float)decreasePoint) == float.PositiveInfinity)
			{
				num3 = int.MaxValue;
			}
			else
			{
				float num4 = (float)global::System.Math.Ceiling((float)totalCurrentPoint / (float)decreasePoint);
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0) + -1;
			}
			float num5 = num + (float)(num2 * num3);
			float num6 = 0f;
			float num7 = num5;
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			return (num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 & num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 > num6)) ? num6 : num7)))));
		}

		private long CalculateRestTimeMillis(long currentTimeMillis)
		{
			return EventBreakTimeUtility.CalculateRestTimeMillis(_userBreakTime, _masterBreakTime, currentTimeMillis);
		}

		private int CalculateDecreaseCount()
		{
			if (_userBreakTime != null)
			{
				if (_masterBreakTime == null)
				{
					return 0;
				}
				long num = EventBreakTimeUtility.CalculateRestTimeMillis(currentTimeMillis: TimeUtility.GetCurrentTimestamp(), userBreakTime: _userBreakTime, masterBreakTime: _masterBreakTime);
				if (num < 1L)
				{
					return 0;
				}
				int decreaseMinutes = _masterBreakTime.decreaseMinutes;
				int result;
				if ((float)global::System.Math.Floor((float)num / 60000f / (float)decreaseMinutes) == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num2 = (float)global::System.Math.Floor((float)num / 60000f / (float)decreaseMinutes);
					result = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				return result;
			}
			return 0;
		}

		private void UpdateBreakTimeData(int decreaseCount)
		{
			if (_userBreakTime != null && decreaseCount >= 1 && _masterBreakTime != null)
			{
				long currentTimestamp = TimeUtility.GetCurrentTimestamp();
				UserEventBreakTime userBreakTime = _userBreakTime;
				global::Sekai.ApiData.MasterEventBreakTime masterBreakTime = _masterBreakTime;
				int decreasePoint = masterBreakTime.decreasePoint;
				int currentPoint = userBreakTime.currentPoint;
				long lastDecreaseAt = userBreakTime.lastDecreaseAt;
				long playTimeUsedMillis = userBreakTime.playTimeUsedMillis;
				userBreakTime.currentPoint = (currentPoint - decreasePoint * decreaseCount) & ~((int)((uint)(currentPoint - decreasePoint * decreaseCount) >> 31 << 31) >> 31);
				int decreaseMinutes = masterBreakTime.decreaseMinutes;
				userBreakTime.lastDecreaseAt = playTimeUsedMillis + lastDecreaseAt + decreaseMinutes * 60000 * (uint)decreaseCount;
				userBreakTime.playTimeUsedMillis = global::System.Math.Max(0L, currentTimestamp - lastDecreaseAt - playTimeUsedMillis - decreaseMinutes * 60000 * decreaseCount);
			}
		}

		public bool HasReachedNotificationBorder()
		{
			if (_masterBreakTime != null)
			{
				return CalculateDisplayCurrentPoint() >= _masterBreakTime.notificationBorderPoint;
			}
			return false;
		}

		public bool HasReachedGaugeDisplayBorder()
		{
			if (_masterBreakTime != null)
			{
				return CalculateDisplayCurrentPoint() >= _masterBreakTime.gaugeDisplayBorderPoint;
			}
			return false;
		}

		public bool UpdateGaugeDisplayBorderState()
		{
			bool flag = HasReachedGaugeDisplayBorder();
			bool wasOverBorderLastCheck = _wasOverBorderLastCheck;
			_wasOverBorderLastCheck = flag;
			return wasOverBorderLastCheck != flag;
		}

		public bool IsCurrentlyOverGaugeDisplayBorder()
		{
			return _wasOverBorderLastCheck;
		}

		private bool IsOverMaxValue()
		{
			UserEventBreakTime userBreakTime = _userBreakTime;
			if (userBreakTime != null)
			{
				global::Sekai.ApiData.MasterEventBreakTime masterBreakTime = _masterBreakTime;
				if (masterBreakTime == null)
				{
					return false;
				}
				int maxPoint = masterBreakTime.maxPoint;
				return userBreakTime.currentPoint >= maxPoint;
			}
			return false;
		}

		public EventBreakTimeViewData CreateViewData()
		{
			float breakPointRatio = CalculateBreakPointRatio();
			float breakPointPercentage = CalculateBreakPointPercentage();
			float timeUntilFullRecoveryMinutes = CalculateTimeUntilFullRecovery();
			int displayCurrentPoint = CalculateDisplayCurrentPoint();
			UserEventBreakTime userBreakTime = _userBreakTime;
			bool isOverMaxValue;
			if (userBreakTime != null)
			{
				global::Sekai.ApiData.MasterEventBreakTime masterBreakTime = _masterBreakTime;
				if (masterBreakTime == null)
				{
					isOverMaxValue = false;
				}
				else
				{
					int maxPoint = masterBreakTime.maxPoint;
					isOverMaxValue = userBreakTime.currentPoint >= maxPoint;
				}
			}
			else
			{
				isOverMaxValue = false;
			}
			return new EventBreakTimeViewData(breakPointRatio, breakPointPercentage, timeUntilFullRecoveryMinutes, displayCurrentPoint, isOverMaxValue);
		}

		public bool ProcessDecrease()
		{
			int num = CalculateDecreaseCount();
			if (num >= 1)
			{
				UpdateBreakTimeData(num);
			}
			return num > 0;
		}

		public bool DetectPointChange()
		{
			if (_previousCurrentPoint == -1)
			{
				_previousCurrentPoint = GetTotalCurrentPoint();
			}
			int totalCurrentPoint = GetTotalCurrentPoint();
			int previousCurrentPoint = _previousCurrentPoint;
			if (totalCurrentPoint != previousCurrentPoint)
			{
				_previousCurrentPoint = totalCurrentPoint;
			}
			return totalCurrentPoint != previousCurrentPoint;
		}
	}
}
