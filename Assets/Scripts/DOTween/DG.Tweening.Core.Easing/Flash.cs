using System;
using ReSekai.Decompiler;

namespace DG.Tweening.Core.Easing
{
	public static class Flash
	{
		public static float Ease(float time, float duration, float overshootOrAmplitude, float period)
		{
			float num8 = default;
			int stepIndex;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				stepIndex = int.MinValue;
			}
			else
			{
				float num = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				stepIndex = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			float num2 = duration / overshootOrAmplitude;
			int num3;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				num3 = int.MinValue;
			}
			else
			{
				float num4 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			float stepDuration = time - num2 * (float)(num3 + -1) - duration / overshootOrAmplitude;
			float dir;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num5 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0) & 1) != 0)
				{
					dir = 1f;
					goto IL_023d;
				}
			}
			dir = -1f;
			IL_023d:
			float num7;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num6 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0) & 1) != 0)
				{
					num7 = 1f;
					goto IL_0309;
				}
			}
			num7 = -1f;
			goto IL_0309;
			IL_0551:
			return WeightedEase(overshootOrAmplitude, period, stepIndex, stepDuration, dir, num7 * num8 / (duration / overshootOrAmplitude));
			IL_0309:
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num9 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0) & 1) != 0)
				{
					float num10 = duration / overshootOrAmplitude;
					int num11;
					if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
					{
						num11 = int.MinValue;
					}
					else
					{
						float num12 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
						num11 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
					}
					num8 = time - num10 * (float)(num11 + -1);
					goto IL_0551;
				}
			}
			float num13 = duration / overshootOrAmplitude;
			int num14;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				num14 = int.MinValue;
			}
			else
			{
				float num15 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				num14 = ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0);
			}
			num8 = time - num13 * (float)(num14 + -1) - duration / overshootOrAmplitude;
			goto IL_0551;
		}

		public static float EaseIn(float time, float duration, float overshootOrAmplitude, float period)
		{
			float num8 = default;
			float num7 = default;
			int stepIndex;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				stepIndex = int.MinValue;
			}
			else
			{
				float num = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				stepIndex = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			float num2 = duration / overshootOrAmplitude;
			int num3;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				num3 = int.MinValue;
			}
			else
			{
				float num4 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			float stepDuration = time - num2 * (float)(num3 + -1) - duration / overshootOrAmplitude;
			float dir;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num5 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0) & 1) != 0)
				{
					dir = 1f;
					goto IL_023d;
				}
			}
			dir = -1f;
			goto IL_023d;
			IL_0551:
			float num6 = num7 * num8 / (duration / overshootOrAmplitude);
			float num10;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num9 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0) & 1) != 0)
				{
					num10 = 1f;
					goto IL_062b;
				}
			}
			num10 = -1f;
			goto IL_062b;
			IL_023d:
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num11 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0) & 1) != 0)
				{
					num7 = 1f;
					goto IL_0309;
				}
			}
			num7 = -1f;
			goto IL_0309;
			IL_062b:
			float num16;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num12 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0) & 1) != 0)
				{
					float num13 = duration / overshootOrAmplitude;
					int num14;
					if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
					{
						num14 = int.MinValue;
					}
					else
					{
						float num15 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
						num14 = ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0);
					}
					num16 = time - num13 * (float)(num14 + -1);
					goto IL_0873;
				}
			}
			float num17 = duration / overshootOrAmplitude;
			int num18;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				num18 = int.MinValue;
			}
			else
			{
				float num19 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				num18 = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0);
			}
			num16 = time - num17 * (float)(num18 + -1) - duration / overshootOrAmplitude;
			goto IL_0873;
			IL_0309:
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num20 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0) & 1) != 0)
				{
					float num21 = duration / overshootOrAmplitude;
					int num22;
					if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
					{
						num22 = int.MinValue;
					}
					else
					{
						float num23 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
						num22 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
					}
					num8 = time - num21 * (float)(num22 + -1);
					goto IL_0551;
				}
			}
			float num24 = duration / overshootOrAmplitude;
			int num25;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				num25 = int.MinValue;
			}
			else
			{
				float num26 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				num25 = ((num26 == num26) ? ((!(num26 < 2.1474836E+09f)) ? int.MaxValue : ((num26 > -2.1474836E+09f) ? ((int)num26) : int.MinValue)) : 0);
			}
			num8 = time - num24 * (float)(num25 + -1) - duration / overshootOrAmplitude;
			goto IL_0551;
			IL_0873:
			return WeightedEase(overshootOrAmplitude, period, stepIndex, stepDuration, dir, num6 * (num10 * num16 / (duration / overshootOrAmplitude)));
		}

		public static float EaseOut(float time, float duration, float overshootOrAmplitude, float period)
		{
			float num6 = default;
			int stepIndex;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				stepIndex = int.MinValue;
			}
			else
			{
				float num = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				stepIndex = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			float dir;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num2 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0) & 1) != 0)
				{
					dir = 1f;
					goto IL_0179;
				}
			}
			dir = -1f;
			IL_0179:
			float num4;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num3 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) & 1) != 0)
				{
					num4 = 1f;
					goto IL_0245;
				}
			}
			num4 = -1f;
			goto IL_0245;
			IL_048d:
			float num5 = num4 * num6 / (duration / overshootOrAmplitude) + -2f;
			float num8;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num7 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0) & 1) != 0)
				{
					num8 = 1f;
					goto IL_056e;
				}
			}
			num8 = -1f;
			IL_056e:
			float num13;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num9 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0) & 1) != 0)
				{
					float num10 = duration / overshootOrAmplitude;
					int num11;
					if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
					{
						num11 = int.MinValue;
					}
					else
					{
						float num12 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
						num11 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
					}
					num13 = time - num10 * (float)(num11 + -1);
					goto IL_07b6;
				}
			}
			float num14 = duration / overshootOrAmplitude;
			int num15;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				num15 = int.MinValue;
			}
			else
			{
				float num16 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
			}
			num13 = time - num14 * (float)(num15 + -1) - duration / overshootOrAmplitude;
			IL_07b6:
			return WeightedEase(overshootOrAmplitude, period, stepIndex, 0f, dir, num5 * -(num8 * num13 / (duration / overshootOrAmplitude)));
			IL_0245:
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num17 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0) & 1) != 0)
				{
					float num18 = duration / overshootOrAmplitude;
					int num19;
					if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
					{
						num19 = int.MinValue;
					}
					else
					{
						float num20 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
						num19 = ((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0);
					}
					num6 = time - num18 * (float)(num19 + -1);
					goto IL_048d;
				}
			}
			float num21 = duration / overshootOrAmplitude;
			int num22;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				num22 = int.MinValue;
			}
			else
			{
				float num23 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				num22 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
			}
			num6 = time - num21 * (float)(num22 + -1) - duration / overshootOrAmplitude;
			goto IL_048d;
		}

		public static float EaseInOut(float time, float duration, float overshootOrAmplitude, float period)
		{
			float num62 = default;
			float num30 = default;
			float num18 = default;
			float num15 = default;
			float num14 = default;
			float num12 = default;
			float num10 = default;
			float num9 = default;
			float num8 = default;
			float num3 = default;
			float num2;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0) & 1) != 0)
				{
					num2 = 1f;
					goto IL_00cc;
				}
			}
			num2 = -1f;
			goto IL_00cc;
			IL_0314:
			float num5;
			if (num2 * num3 / (duration / overshootOrAmplitude * 0.5f) < 1f)
			{
				if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
				{
					float num4 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
					if ((((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0) & 1) != 0)
					{
						num5 = 1f;
						goto IL_0410;
					}
				}
				num5 = -1f;
				goto IL_0410;
			}
			float num7;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num6 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0) & 1) != 0)
				{
					num7 = 1f;
					goto IL_0da2;
				}
			}
			num7 = -1f;
			goto IL_0da2;
			IL_0caa:
			float res = num8 * (num9 * num10 / (duration / overshootOrAmplitude * 0.5f) * 0.5f);
			float num11 = num12;
			goto IL_1692;
			IL_1321:
			float num13 = num14 * num15 / (duration / overshootOrAmplitude * 0.5f) + -1f;
			float num17;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num16 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0) & 1) != 0)
				{
					num17 = 1f;
					goto IL_1409;
				}
			}
			num17 = -1f;
			goto IL_1409;
			IL_0658:
			num12 = num5 * num18 / (duration / overshootOrAmplitude * 0.5f);
			float num20;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num19 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0) & 1) != 0)
				{
					num20 = 1f;
					goto IL_0739;
				}
			}
			num20 = -1f;
			goto IL_0739;
			IL_1409:
			float num25;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num21 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0) & 1) != 0)
				{
					float num22 = duration / overshootOrAmplitude;
					int num23;
					if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
					{
						num23 = int.MinValue;
					}
					else
					{
						float num24 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
						num23 = ((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0);
					}
					num25 = time - num22 * (float)(num23 + -1);
					goto IL_1651;
				}
			}
			float num26 = duration / overshootOrAmplitude;
			int num27;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				num27 = int.MinValue;
			}
			else
			{
				float num28 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				num27 = ((num28 == num28) ? ((!(num28 < 2.1474836E+09f)) ? int.MaxValue : ((num28 > -2.1474836E+09f) ? ((int)num28) : int.MinValue)) : 0);
			}
			num25 = time - num26 * (float)(num27 + -1) - duration / overshootOrAmplitude;
			goto IL_1651;
			IL_0fea:
			float num29 = num7 * num30 / (duration / overshootOrAmplitude * 0.5f) + -1f + -2f;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num31 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num31 == num31) ? ((!(num31 < 2.1474836E+09f)) ? int.MaxValue : ((num31 > -2.1474836E+09f) ? ((int)num31) : int.MinValue)) : 0) & 1) != 0)
				{
					num14 = 1f;
					goto IL_10d9;
				}
			}
			num14 = -1f;
			goto IL_10d9;
			IL_0410:
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num32 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num32 == num32) ? ((!(num32 < 2.1474836E+09f)) ? int.MaxValue : ((num32 > -2.1474836E+09f) ? ((int)num32) : int.MinValue)) : 0) & 1) != 0)
				{
					float num33 = duration / overshootOrAmplitude;
					int num34;
					if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
					{
						num34 = int.MinValue;
					}
					else
					{
						float num35 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
						num34 = ((num35 == num35) ? ((!(num35 < 2.1474836E+09f)) ? int.MaxValue : ((num35 > -2.1474836E+09f) ? ((int)num35) : int.MinValue)) : 0);
					}
					num18 = time - num33 * (float)(num34 + -1);
					goto IL_0658;
				}
			}
			float num36 = duration / overshootOrAmplitude;
			int num37;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				num37 = int.MinValue;
			}
			else
			{
				float num38 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				num37 = ((num38 == num38) ? ((!(num38 < 2.1474836E+09f)) ? int.MaxValue : ((num38 > -2.1474836E+09f) ? ((int)num38) : int.MinValue)) : 0);
			}
			num18 = time - num36 * (float)(num37 + -1) - duration / overshootOrAmplitude;
			goto IL_0658;
			IL_1692:
			int stepIndex;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				stepIndex = int.MinValue;
			}
			else
			{
				float num39 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				stepIndex = ((num39 == num39) ? ((!(num39 < 2.1474836E+09f)) ? int.MaxValue : ((num39 > -2.1474836E+09f) ? ((int)num39) : int.MinValue)) : 0);
			}
			float stepDuration = num11;
			float dir;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num40 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num40 == num40) ? ((!(num40 < 2.1474836E+09f)) ? int.MaxValue : ((num40 > -2.1474836E+09f) ? ((int)num40) : int.MinValue)) : 0) & 1) != 0)
				{
					dir = 1f;
					return WeightedEase(overshootOrAmplitude, period, stepIndex, stepDuration, dir, res);
				}
			}
			dir = -1f;
			return WeightedEase(overshootOrAmplitude, period, stepIndex, stepDuration, dir, res);
			IL_0a62:
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num41 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num41 == num41) ? ((!(num41 < 2.1474836E+09f)) ? int.MaxValue : ((num41 > -2.1474836E+09f) ? ((int)num41) : int.MinValue)) : 0) & 1) != 0)
				{
					float num42 = duration / overshootOrAmplitude;
					int num43;
					if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
					{
						num43 = int.MinValue;
					}
					else
					{
						float num44 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
						num43 = ((num44 == num44) ? ((!(num44 < 2.1474836E+09f)) ? int.MaxValue : ((num44 > -2.1474836E+09f) ? ((int)num44) : int.MinValue)) : 0);
					}
					num10 = time - num42 * (float)(num43 + -1);
					goto IL_0caa;
				}
			}
			float num45 = duration / overshootOrAmplitude;
			int num46;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				num46 = int.MinValue;
			}
			else
			{
				float num47 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				num46 = ((num47 == num47) ? ((!(num47 < 2.1474836E+09f)) ? int.MaxValue : ((num47 > -2.1474836E+09f) ? ((int)num47) : int.MinValue)) : 0);
			}
			num10 = time - num45 * (float)(num46 + -1) - duration / overshootOrAmplitude;
			goto IL_0caa;
			IL_00cc:
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num48 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num48 == num48) ? ((!(num48 < 2.1474836E+09f)) ? int.MaxValue : ((num48 > -2.1474836E+09f) ? ((int)num48) : int.MinValue)) : 0) & 1) != 0)
				{
					float num49 = duration / overshootOrAmplitude;
					int num50;
					if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
					{
						num50 = int.MinValue;
					}
					else
					{
						float num51 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
						num50 = ((num51 == num51) ? ((!(num51 < 2.1474836E+09f)) ? int.MaxValue : ((num51 > -2.1474836E+09f) ? ((int)num51) : int.MinValue)) : 0);
					}
					num3 = time - num49 * (float)(num50 + -1);
					goto IL_0314;
				}
			}
			float num52 = duration / overshootOrAmplitude;
			int num53;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				num53 = int.MinValue;
			}
			else
			{
				float num54 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				num53 = ((num54 == num54) ? ((!(num54 < 2.1474836E+09f)) ? int.MaxValue : ((num54 > -2.1474836E+09f) ? ((int)num54) : int.MinValue)) : 0);
			}
			num3 = time - num52 * (float)(num53 + -1) - duration / overshootOrAmplitude;
			goto IL_0314;
			IL_10d9:
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num55 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num55 == num55) ? ((!(num55 < 2.1474836E+09f)) ? int.MaxValue : ((num55 > -2.1474836E+09f) ? ((int)num55) : int.MinValue)) : 0) & 1) != 0)
				{
					float num56 = duration / overshootOrAmplitude;
					int num57;
					if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
					{
						num57 = int.MinValue;
					}
					else
					{
						float num58 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
						num57 = ((num58 == num58) ? ((!(num58 < 2.1474836E+09f)) ? int.MaxValue : ((num58 > -2.1474836E+09f) ? ((int)num58) : int.MinValue)) : 0);
					}
					num15 = time - num56 * (float)(num57 + -1);
					goto IL_1321;
				}
			}
			float num59 = duration / overshootOrAmplitude;
			int num60;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				num60 = int.MinValue;
			}
			else
			{
				float num61 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				num60 = ((num61 == num61) ? ((!(num61 < 2.1474836E+09f)) ? int.MaxValue : ((num61 > -2.1474836E+09f) ? ((int)num61) : int.MinValue)) : 0);
			}
			num15 = time - num59 * (float)(num60 + -1) - duration / overshootOrAmplitude;
			goto IL_1321;
			IL_0981:
			num8 = num20 * num62 / (duration / overshootOrAmplitude * 0.5f);
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num63 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num63 == num63) ? ((!(num63 < 2.1474836E+09f)) ? int.MaxValue : ((num63 > -2.1474836E+09f) ? ((int)num63) : int.MinValue)) : 0) & 1) != 0)
				{
					num9 = 1f;
					goto IL_0a62;
				}
			}
			num9 = -1f;
			goto IL_0a62;
			IL_0da2:
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num64 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num64 == num64) ? ((!(num64 < 2.1474836E+09f)) ? int.MaxValue : ((num64 > -2.1474836E+09f) ? ((int)num64) : int.MinValue)) : 0) & 1) != 0)
				{
					float num65 = duration / overshootOrAmplitude;
					int num66;
					if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
					{
						num66 = int.MinValue;
					}
					else
					{
						float num67 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
						num66 = ((num67 == num67) ? ((!(num67 < 2.1474836E+09f)) ? int.MaxValue : ((num67 > -2.1474836E+09f) ? ((int)num67) : int.MinValue)) : 0);
					}
					num30 = time - num65 * (float)(num66 + -1);
					goto IL_0fea;
				}
			}
			float num68 = duration / overshootOrAmplitude;
			int num69;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				num69 = int.MinValue;
			}
			else
			{
				float num70 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				num69 = ((num70 == num70) ? ((!(num70 < 2.1474836E+09f)) ? int.MaxValue : ((num70 > -2.1474836E+09f) ? ((int)num70) : int.MinValue)) : 0);
			}
			num30 = time - num68 * (float)(num69 + -1) - duration / overshootOrAmplitude;
			goto IL_0fea;
			IL_1651:
			res = (num13 * (num17 * num25 / (duration / overshootOrAmplitude * 0.5f) + -1f + -2f) + -1f) * -0.5f;
			num11 = num29;
			goto IL_1692;
			IL_0739:
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) != float.PositiveInfinity)
			{
				float num71 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				if ((((num71 == num71) ? ((!(num71 < 2.1474836E+09f)) ? int.MaxValue : ((num71 > -2.1474836E+09f) ? ((int)num71) : int.MinValue)) : 0) & 1) != 0)
				{
					float num72 = duration / overshootOrAmplitude;
					int num73;
					if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
					{
						num73 = int.MinValue;
					}
					else
					{
						float num74 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
						num73 = ((num74 == num74) ? ((!(num74 < 2.1474836E+09f)) ? int.MaxValue : ((num74 > -2.1474836E+09f) ? ((int)num74) : int.MinValue)) : 0);
					}
					num62 = time - num72 * (float)(num73 + -1);
					goto IL_0981;
				}
			}
			float num75 = duration / overshootOrAmplitude;
			int num76;
			if ((float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude) == float.PositiveInfinity)
			{
				num76 = int.MinValue;
			}
			else
			{
				float num77 = (float)global::System.Math.Ceiling(time / duration * overshootOrAmplitude);
				num76 = ((num77 == num77) ? ((!(num77 < 2.1474836E+09f)) ? int.MaxValue : ((num77 > -2.1474836E+09f) ? ((int)num77) : int.MinValue)) : 0);
			}
			num62 = time - num75 * (float)(num76 + -1) - duration / overshootOrAmplitude;
			goto IL_0981;
		}

		private static float WeightedEase(float overshootOrAmplitude, float period, int stepIndex, float stepDuration, float dir, float res)
		{
			int num;
			if (dir > 0f)
			{
				if (overshootOrAmplitude != float.PositiveInfinity)
				{
					if ((((overshootOrAmplitude == overshootOrAmplitude) ? ((!(overshootOrAmplitude < 2.1474836E+09f)) ? int.MaxValue : ((overshootOrAmplitude > -2.1474836E+09f) ? ((int)overshootOrAmplitude) : int.MinValue)) : 0) & 1) != 0)
					{
						goto IL_00d7;
					}
				}
				num = stepIndex + 1;
				goto IL_01a4;
			}
			IL_00d7:
			if (!(dir < 0f))
			{
				num = stepIndex;
			}
			else
			{
				num = ((((((overshootOrAmplitude == overshootOrAmplitude) ? ((!(overshootOrAmplitude < 2.1474836E+09f)) ? int.MaxValue : ((overshootOrAmplitude > -2.1474836E+09f) ? ((int)overshootOrAmplitude) : int.MinValue)) : 0) & 1) != 0 && overshootOrAmplitude != float.PositiveInfinity) ? 1 : 0) & 1) + stepIndex;
			}
			IL_01a4:
			float num5;
			float num6;
			float num7;
			if (period > 0f)
			{
				double num2 = global::System.Math.Truncate(overshootOrAmplitude);
				float num3 = ((!(global::ReSekai.Decompiler.NativeImports.fmodf((float)num2, 2f) > 0f)) ? (overshootOrAmplitude - (float)num2) : (1f - (overshootOrAmplitude - (float)num2))) * (float)num / overshootOrAmplitude;
				float num4 = (overshootOrAmplitude - (float)num) * res / overshootOrAmplitude;
				num5 = period;
				num6 = num4;
				num7 = num3;
			}
			else if (period < 0f)
			{
				float num8 = (float)num * res / overshootOrAmplitude;
				num5 = -period;
				num6 = num8;
				num7 = 0f;
			}
			else
			{
				num7 = 0f;
				num6 = 0f;
				num5 = period;
			}
			float num9 = num7 + (num6 - res) * num5 + res;
			float num10 = 1f;
			float num11 = num9;
			uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
			uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
			return (num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11)))));
		}
	}
}
