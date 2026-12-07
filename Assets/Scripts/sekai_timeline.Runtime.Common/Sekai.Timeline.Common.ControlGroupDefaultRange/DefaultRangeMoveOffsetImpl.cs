using System;
using UnityEngine;

namespace Sekai.Timeline.Common.ControlGroupDefaultRange
{
	public static class DefaultRangeMoveOffsetImpl
	{
		public static int CalcOffset(IDefaultRangeMoveOffset rangeMoveOffset, int groupCount, float loopedTime)
		{
			if (rangeMoveOffset != null)
			{
				return rangeMoveOffset.RangeOffsetType switch
				{
					DefaultRangeMoveOffsetType.BeginToEnd => CalcBeginToEnd(rangeMoveOffset, groupCount, loopedTime), 
					DefaultRangeMoveOffsetType.Loop => CalcLoop(rangeMoveOffset, groupCount, loopedTime), 
					_ => 0, 
				};
			}
			return 0;
		}

		private static int CalcBeginToEnd(IDefaultRangeMoveOffset rangeMoveOffset, int groupCount, float loopedTime)
		{
			float num = rangeMoveOffset.OffsetTimeSpan?.CalcDuration() ?? 0f;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			if (!(global::System.Math.Abs(num) <= epsilon))
			{
				int beginOffsetIndex = rangeMoveOffset.BeginOffsetIndex;
				int endOffsetIndex = rangeMoveOffset.EndOffsetIndex;
				if (num > 0f)
				{
					int num2 = beginOffsetIndex;
					int num3;
					if ((float)global::System.Math.Floor(loopedTime / num) == float.PositiveInfinity)
					{
						num3 = int.MinValue;
					}
					else
					{
						float num4 = (float)global::System.Math.Floor(loopedTime / num);
						num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
					}
					int result;
					if (num2 + num3 < endOffsetIndex)
					{
						int num5 = beginOffsetIndex;
						int num6;
						if ((float)global::System.Math.Floor(loopedTime / num) == float.PositiveInfinity)
						{
							num6 = int.MinValue;
						}
						else
						{
							float num7 = (float)global::System.Math.Floor(loopedTime / num);
							num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
						}
						result = num5 + num6;
					}
					else
					{
						result = endOffsetIndex;
					}
					return result;
				}
				int num8 = endOffsetIndex;
				int num9;
				if ((float)global::System.Math.Ceiling(loopedTime / num) == float.PositiveInfinity)
				{
					num9 = int.MinValue;
				}
				else
				{
					float num10 = (float)global::System.Math.Ceiling(loopedTime / num);
					num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
				}
				int result2;
				if (beginOffsetIndex > num8 + num9)
				{
					result2 = beginOffsetIndex;
				}
				else
				{
					int num11 = endOffsetIndex;
					int num12;
					if ((float)global::System.Math.Ceiling(loopedTime / num) == float.PositiveInfinity)
					{
						num12 = int.MinValue;
					}
					else
					{
						float num13 = (float)global::System.Math.Ceiling(loopedTime / num);
						num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
					}
					result2 = num11 + num12;
				}
				return result2;
			}
			return 0;
		}

		private static int CalcLoop(IDefaultRangeMoveOffset rangeMoveOffset, int groupCount, float loopedTime)
		{
			float num = rangeMoveOffset.OffsetTimeSpan?.CalcDuration() ?? ((float)groupCount * 0f);
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			if (!(global::System.Math.Abs(num) <= epsilon))
			{
				int num4;
				float num5;
				if (num > 0f)
				{
					float num2 = (float)global::System.Math.Floor((float)groupCount * loopedTime / num);
					float num3 = (float)global::System.Math.Floor((float)groupCount * loopedTime / num);
					num4 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
					num5 = num2;
				}
				else
				{
					float num6 = (float)global::System.Math.Ceiling((float)groupCount * loopedTime / num);
					float num7 = (float)global::System.Math.Ceiling((float)groupCount * loopedTime / num);
					num4 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
					num5 = num6;
				}
				return (num5 != float.PositiveInfinity) ? num4 : int.MinValue;
			}
			return 0;
		}
	}
}
