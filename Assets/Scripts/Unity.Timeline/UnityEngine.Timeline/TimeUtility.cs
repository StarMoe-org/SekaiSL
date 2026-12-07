using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using ReSekai.Decompiler;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	internal static class TimeUtility
	{
		public static readonly double kTimeEpsilon = 1E-14;

		public static readonly double kFrameRateEpsilon = 1E-06;

		public static readonly double k_MaxTimelineDurationInSeconds = 9000000.0;

		public static readonly double kFrameRateRounding = 0.01;

		private static void ValidateFrameRate(double frameRate)
		{
			if (!(kTimeEpsilon >= frameRate))
			{
				return;
			}
			throw new global::System.ArgumentException("frame rate cannot be 0 or negative");
		}

		public static int ToFrames(double time, double frameRate)
		{
			ValidateFrameRate(frameRate);
			double num = global::System.Math.Min(global::System.Math.Max(time, -k_MaxTimelineDurationInSeconds), k_MaxTimelineDurationInSeconds);
			double epsilon = GetEpsilon(num, frameRate);
			int result;
			if (((!(num < 0.0)) ? global::System.Math.Floor(num * frameRate + epsilon) : global::System.Math.Ceiling(num * frameRate - epsilon)) == double.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				double num2 = ((!(num < 0.0)) ? global::System.Math.Floor(num * frameRate + epsilon) : global::System.Math.Ceiling(num * frameRate - epsilon));
				result = ((num2 == num2) ? ((!(num2 < 2147483648.0)) ? int.MaxValue : ((num2 > -2147483648.0) ? ((int)num2) : int.MinValue)) : 0);
			}
			return result;
		}

		public static double ToExactFrames(double time, double frameRate)
		{
			ValidateFrameRate(frameRate);
			return time * frameRate;
		}

		public static double FromFrames(int frames, double frameRate)
		{
			ValidateFrameRate(frameRate);
			return (double)frames / frameRate;
		}

		public static double FromFrames(double frames, double frameRate)
		{
			ValidateFrameRate(frameRate);
			return frames / frameRate;
		}

		public static bool OnFrameBoundary(double time, double frameRate)
		{
			return OnFrameBoundary(time, frameRate, GetEpsilon(time, frameRate));
		}

		public static double GetEpsilon(double time, double frameRate)
		{
			return global::System.Math.Max(global::System.Math.Abs(time), 1.0) * frameRate * kTimeEpsilon;
		}

		public static int PreviousFrame(double time, double frameRate)
		{
			return global::System.Math.Max(0, ToFrames(time, frameRate) + -1);
		}

		public static int NextFrame(double time, double frameRate)
		{
			return ToFrames(time, frameRate) + 1;
		}

		public static double PreviousFrameTime(double time, double frameRate)
		{
			return FromFrames(PreviousFrame(time, frameRate), frameRate);
		}

		public static double NextFrameTime(double time, double frameRate)
		{
			return FromFrames(NextFrame(time, frameRate), frameRate);
		}

		public static bool OnFrameBoundary(double time, double frameRate, double epsilon)
		{
			ValidateFrameRate(frameRate);
			double num = ToExactFrames(time, frameRate);
			double num4;
			if (!(num >= 0.0))
			{
				if (((num != global::System.Math.Truncate(num)) ? (num - global::System.Math.Truncate(num)) : ((num == 0.0) ? num : ((!(num < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num2 = -1.0;
					double num3 = global::System.Math.Truncate(num);
					num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num) + num2) : global::System.Math.Truncate(num));
				}
				else
				{
					num4 = global::System.Math.Ceiling(num + -0.5);
				}
			}
			else if (((num != global::System.Math.Truncate(num)) ? (num - global::System.Math.Truncate(num)) : ((num == 0.0) ? num : ((!(num < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num2 = 1.0;
				double num5 = global::System.Math.Truncate(num);
				num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num) + num2) : global::System.Math.Truncate(num));
			}
			else
			{
				num4 = global::System.Math.Floor(num + 0.5);
			}
			return global::System.Math.Abs(num - num4) < epsilon;
		}

		public static double RoundToFrame(double time, double frameRate)
		{
			ValidateFrameRate(frameRate);
			double num;
			if (global::System.Math.Floor(time * frameRate) == double.PositiveInfinity)
			{
				num = -2147483648.0;
			}
			else
			{
				double num2 = global::System.Math.Floor(time * frameRate);
				num = ((num2 == num2) ? ((!(num2 < 2147483648.0)) ? int.MaxValue : ((num2 > -2147483648.0) ? ((int)num2) : int.MinValue)) : 0);
			}
			double num3 = global::System.Math.Abs(time - num / frameRate);
			double num4;
			if (global::System.Math.Ceiling(time * frameRate) == double.PositiveInfinity)
			{
				num4 = -2147483648.0;
			}
			else
			{
				double num5 = global::System.Math.Ceiling(time * frameRate);
				num4 = ((num5 == num5) ? ((!(num5 < 2147483648.0)) ? int.MaxValue : ((num5 > -2147483648.0) ? ((int)num5) : int.MinValue)) : 0);
			}
			double result;
			if (num3 < global::System.Math.Abs(time - num4 / frameRate))
			{
				double num6;
				if (global::System.Math.Floor(time * frameRate) == double.PositiveInfinity)
				{
					num6 = -2147483648.0;
				}
				else
				{
					double num7 = global::System.Math.Floor(time * frameRate);
					num6 = ((num7 == num7) ? ((!(num7 < 2147483648.0)) ? int.MaxValue : ((num7 > -2147483648.0) ? ((int)num7) : int.MinValue)) : 0);
				}
				result = num6 / frameRate;
			}
			else
			{
				double num8;
				if (global::System.Math.Ceiling(time * frameRate) == double.PositiveInfinity)
				{
					num8 = -2147483648.0;
				}
				else
				{
					double num9 = global::System.Math.Ceiling(time * frameRate);
					num8 = ((num9 == num9) ? ((!(num9 < 2147483648.0)) ? int.MaxValue : ((num9 > -2147483648.0) ? ((int)num9) : int.MinValue)) : 0);
				}
				result = num8 / frameRate;
			}
			return result;
		}

		public static string TimeAsFrames(double timeValue, double frameRate, string format = "F2")
		{
			if (OnFrameBoundary(timeValue, frameRate))
			{
				return ToFrames(timeValue, frameRate).ToString();
			}
			return ToExactFrames(timeValue, frameRate).ToString(format);
		}

		public static string TimeAsTimeCode(double timeValue, double frameRate, string format = "F2")
		{
			ValidateFrameRate(frameRate);
			string text = ((!(timeValue < 0.0)) ? string.Empty : "-");
			int num;
			if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
			{
				num = int.MinValue;
			}
			else
			{
				double num2 = global::System.Math.Abs(timeValue);
				num = ((num2 == num2) ? ((!(num2 < 2147483648.0)) ? int.MaxValue : ((num2 > -2147483648.0) ? ((int)num2) : int.MinValue)) : 0);
			}
			string text2;
			if (num < 3600)
			{
				int num3;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num3 = int.MinValue;
				}
				else
				{
					double num4 = global::System.Math.Abs(timeValue);
					num3 = ((num4 == num4) ? ((!(num4 < 2147483648.0)) ? int.MaxValue : ((num4 > -2147483648.0) ? ((int)num4) : int.MinValue)) : 0);
				}
				ushort num5 = (ushort)(num3 & 0xFFFF);
				int num6;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num6 = int.MinValue;
				}
				else
				{
					double num7 = global::System.Math.Abs(timeValue);
					num6 = ((num7 == num7) ? ((!(num7 < 2147483648.0)) ? int.MaxValue : ((num7 > -2147483648.0) ? ((int)num7) : int.MinValue)) : 0);
				}
				uint num8 = (uint)((ulong)(num6 * -1851608123L) >> 32);
				int num9;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num9 = int.MinValue;
				}
				else
				{
					double num10 = global::System.Math.Abs(timeValue);
					num9 = ((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0);
				}
				ushort num11 = (ushort)(((uint)((int)num8 + num9) >> 11) & 0xFFFF);
				int num12;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num12 = int.MinValue;
				}
				else
				{
					double num13 = global::System.Math.Abs(timeValue);
					num12 = ((num13 == num13) ? ((!(num13 < 2147483648.0)) ? int.MaxValue : ((num13 > -2147483648.0) ? ((int)num13) : int.MinValue)) : 0);
				}
				uint num14 = (uint)((ulong)(num12 * -1851608123L) >> 32);
				int num15;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num15 = int.MinValue;
				}
				else
				{
					double num16 = global::System.Math.Abs(timeValue);
					num15 = ((num16 == num16) ? ((!(num16 < 2147483648.0)) ? int.MaxValue : ((num16 > -2147483648.0) ? ((int)num16) : int.MinValue)) : 0);
				}
				if ((short)(ushort)(num5 - (ushort)((ushort)(num11 + (ushort)((uint)((int)num14 + num15) >> 31)) * (ushort)3600)) < 60)
				{
					int num17;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num17 = int.MinValue;
					}
					else
					{
						double num18 = global::System.Math.Abs(timeValue);
						num17 = ((num18 == num18) ? ((!(num18 < 2147483648.0)) ? int.MaxValue : ((num18 > -2147483648.0) ? ((int)num18) : int.MinValue)) : 0);
					}
					int num19 = num17;
					int num20;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num20 = int.MinValue;
					}
					else
					{
						double num21 = global::System.Math.Abs(timeValue);
						num20 = ((num21 == num21) ? ((!(num21 < 2147483648.0)) ? int.MaxValue : ((num21 > -2147483648.0) ? ((int)num21) : int.MinValue)) : 0);
					}
					uint num22 = (uint)((ulong)(num20 * -2004318071L) >> 32);
					int num23;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num23 = int.MinValue;
					}
					else
					{
						double num24 = global::System.Math.Abs(timeValue);
						num23 = ((num24 == num24) ? ((!(num24 < 2147483648.0)) ? int.MaxValue : ((num24 > -2147483648.0) ? ((int)num24) : int.MinValue)) : 0);
					}
					int num25 = (int)((uint)((int)num22 + num23) >> 5 << 5) >> 5;
					int num26;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num26 = int.MinValue;
					}
					else
					{
						double num27 = global::System.Math.Abs(timeValue);
						num26 = ((num27 == num27) ? ((!(num27 < 2147483648.0)) ? int.MaxValue : ((num27 > -2147483648.0) ? ((int)num27) : int.MinValue)) : 0);
					}
					uint num28 = (uint)((ulong)(num26 * -2004318071L) >> 32);
					int num29;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num29 = int.MinValue;
					}
					else
					{
						double num30 = global::System.Math.Abs(timeValue);
						num29 = ((num30 == num30) ? ((!(num30 < 2147483648.0)) ? int.MaxValue : ((num30 > -2147483648.0) ? ((int)num30) : int.MinValue)) : 0);
					}
					text2 = (num19 - (num25 + (int)((uint)((int)num28 + num29) >> 31)) * 60).ToString();
				}
				else
				{
					int num31;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num31 = int.MinValue;
					}
					else
					{
						double num32 = global::System.Math.Abs(timeValue);
						num31 = ((num32 == num32) ? ((!(num32 < 2147483648.0)) ? int.MaxValue : ((num32 > -2147483648.0) ? ((int)num32) : int.MinValue)) : 0);
					}
					ushort num33 = (ushort)(num31 & 0xFFFF);
					int num34;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num34 = int.MinValue;
					}
					else
					{
						double num35 = global::System.Math.Abs(timeValue);
						num34 = ((num35 == num35) ? ((!(num35 < 2147483648.0)) ? int.MaxValue : ((num35 > -2147483648.0) ? ((int)num35) : int.MinValue)) : 0);
					}
					uint num36 = (uint)((ulong)(num34 * -1851608123L) >> 32);
					int num37;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num37 = int.MinValue;
					}
					else
					{
						double num38 = global::System.Math.Abs(timeValue);
						num37 = ((num38 == num38) ? ((!(num38 < 2147483648.0)) ? int.MaxValue : ((num38 > -2147483648.0) ? ((int)num38) : int.MinValue)) : 0);
					}
					ushort num39 = (ushort)(((uint)((int)num36 + num37) >> 11) & 0xFFFF);
					int num40;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num40 = int.MinValue;
					}
					else
					{
						double num41 = global::System.Math.Abs(timeValue);
						num40 = ((num41 == num41) ? ((!(num41 < 2147483648.0)) ? int.MaxValue : ((num41 > -2147483648.0) ? ((int)num41) : int.MinValue)) : 0);
					}
					uint num42 = (uint)((ulong)(num40 * -1851608123L) >> 32);
					int num43;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num43 = int.MinValue;
					}
					else
					{
						double num44 = global::System.Math.Abs(timeValue);
						num43 = ((num44 == num44) ? ((!(num44 < 2147483648.0)) ? int.MaxValue : ((num44 > -2147483648.0) ? ((int)num44) : int.MinValue)) : 0);
					}
					uint num45 = (uint)((ulong)((short)(ushort)(num33 - (ushort)((ushort)(num39 + (ushort)((uint)((int)num42 + num43) >> 31)) * (ushort)3600)) * -2004318071L) >> 32);
					int num46;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num46 = int.MinValue;
					}
					else
					{
						double num47 = global::System.Math.Abs(timeValue);
						num46 = ((num47 == num47) ? ((!(num47 < 2147483648.0)) ? int.MaxValue : ((num47 > -2147483648.0) ? ((int)num47) : int.MinValue)) : 0);
					}
					ushort num48 = (ushort)(num46 & 0xFFFF);
					int num49;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num49 = int.MinValue;
					}
					else
					{
						double num50 = global::System.Math.Abs(timeValue);
						num49 = ((num50 == num50) ? ((!(num50 < 2147483648.0)) ? int.MaxValue : ((num50 > -2147483648.0) ? ((int)num50) : int.MinValue)) : 0);
					}
					uint num51 = (uint)((ulong)(num49 * -1851608123L) >> 32);
					int num52;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num52 = int.MinValue;
					}
					else
					{
						double num53 = global::System.Math.Abs(timeValue);
						num52 = ((num53 == num53) ? ((!(num53 < 2147483648.0)) ? int.MaxValue : ((num53 > -2147483648.0) ? ((int)num53) : int.MinValue)) : 0);
					}
					ushort num54 = (ushort)(((uint)((int)num51 + num52) >> 11) & 0xFFFF);
					int num55;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num55 = int.MinValue;
					}
					else
					{
						double num56 = global::System.Math.Abs(timeValue);
						num55 = ((num56 == num56) ? ((!(num56 < 2147483648.0)) ? int.MaxValue : ((num56 > -2147483648.0) ? ((int)num56) : int.MinValue)) : 0);
					}
					uint num57 = (uint)((ulong)(num55 * -1851608123L) >> 32);
					int num58;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num58 = int.MinValue;
					}
					else
					{
						double num59 = global::System.Math.Abs(timeValue);
						num58 = ((num59 == num59) ? ((!(num59 < 2147483648.0)) ? int.MaxValue : ((num59 > -2147483648.0) ? ((int)num59) : int.MinValue)) : 0);
					}
					ushort num60 = (ushort)(((uint)((int)num45 + (int)(short)(ushort)(num48 - (ushort)((ushort)(num54 + (ushort)((uint)((int)num57 + num58) >> 31)) * (ushort)3600))) >> 5) & 0xFFFF);
					int num61;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num61 = int.MinValue;
					}
					else
					{
						double num62 = global::System.Math.Abs(timeValue);
						num61 = ((num62 == num62) ? ((!(num62 < 2147483648.0)) ? int.MaxValue : ((num62 > -2147483648.0) ? ((int)num62) : int.MinValue)) : 0);
					}
					ushort num63 = (ushort)(num61 & 0xFFFF);
					int num64;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num64 = int.MinValue;
					}
					else
					{
						double num65 = global::System.Math.Abs(timeValue);
						num64 = ((num65 == num65) ? ((!(num65 < 2147483648.0)) ? int.MaxValue : ((num65 > -2147483648.0) ? ((int)num65) : int.MinValue)) : 0);
					}
					uint num66 = (uint)((ulong)(num64 * -1851608123L) >> 32);
					int num67;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num67 = int.MinValue;
					}
					else
					{
						double num68 = global::System.Math.Abs(timeValue);
						num67 = ((num68 == num68) ? ((!(num68 < 2147483648.0)) ? int.MaxValue : ((num68 > -2147483648.0) ? ((int)num68) : int.MinValue)) : 0);
					}
					ushort num69 = (ushort)(((uint)((int)num66 + num67) >> 11) & 0xFFFF);
					int num70;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num70 = int.MinValue;
					}
					else
					{
						double num71 = global::System.Math.Abs(timeValue);
						num70 = ((num71 == num71) ? ((!(num71 < 2147483648.0)) ? int.MaxValue : ((num71 > -2147483648.0) ? ((int)num71) : int.MinValue)) : 0);
					}
					uint num72 = (uint)((ulong)(num70 * -1851608123L) >> 32);
					int num73;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num73 = int.MinValue;
					}
					else
					{
						double num74 = global::System.Math.Abs(timeValue);
						num73 = ((num74 == num74) ? ((!(num74 < 2147483648.0)) ? int.MaxValue : ((num74 > -2147483648.0) ? ((int)num74) : int.MinValue)) : 0);
					}
					uint num75 = (uint)((ulong)((short)(ushort)(num63 - (ushort)((ushort)(num69 + (ushort)((uint)((int)num72 + num73) >> 31)) * (ushort)3600)) * -2004318071L) >> 32);
					int num76;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num76 = int.MinValue;
					}
					else
					{
						double num77 = global::System.Math.Abs(timeValue);
						num76 = ((num77 == num77) ? ((!(num77 < 2147483648.0)) ? int.MaxValue : ((num77 > -2147483648.0) ? ((int)num77) : int.MinValue)) : 0);
					}
					ushort num78 = (ushort)(num76 & 0xFFFF);
					int num79;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num79 = int.MinValue;
					}
					else
					{
						double num80 = global::System.Math.Abs(timeValue);
						num79 = ((num80 == num80) ? ((!(num80 < 2147483648.0)) ? int.MaxValue : ((num80 > -2147483648.0) ? ((int)num80) : int.MinValue)) : 0);
					}
					uint num81 = (uint)((ulong)(num79 * -1851608123L) >> 32);
					int num82;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num82 = int.MinValue;
					}
					else
					{
						double num83 = global::System.Math.Abs(timeValue);
						num82 = ((num83 == num83) ? ((!(num83 < 2147483648.0)) ? int.MaxValue : ((num83 > -2147483648.0) ? ((int)num83) : int.MinValue)) : 0);
					}
					ushort num84 = (ushort)(((uint)((int)num81 + num82) >> 11) & 0xFFFF);
					int num85;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num85 = int.MinValue;
					}
					else
					{
						double num86 = global::System.Math.Abs(timeValue);
						num85 = ((num86 == num86) ? ((!(num86 < 2147483648.0)) ? int.MaxValue : ((num86 > -2147483648.0) ? ((int)num86) : int.MinValue)) : 0);
					}
					uint num87 = (uint)((ulong)(num85 * -1851608123L) >> 32);
					int num88;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num88 = int.MinValue;
					}
					else
					{
						double num89 = global::System.Math.Abs(timeValue);
						num88 = ((num89 == num89) ? ((!(num89 < 2147483648.0)) ? int.MaxValue : ((num89 > -2147483648.0) ? ((int)num89) : int.MinValue)) : 0);
					}
					string text3 = ((int)(short)(ushort)(num60 + (ushort)((uint)((int)num75 + (int)(short)(ushort)(num78 - (ushort)((ushort)(num84 + (ushort)((uint)((int)num87 + num88) >> 31)) * (ushort)3600))) >> 31))).ToString();
					int num90;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num90 = int.MinValue;
					}
					else
					{
						double num91 = global::System.Math.Abs(timeValue);
						num90 = ((num91 == num91) ? ((!(num91 < 2147483648.0)) ? int.MaxValue : ((num91 > -2147483648.0) ? ((int)num91) : int.MinValue)) : 0);
					}
					int num92 = num90;
					int num93;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num93 = int.MinValue;
					}
					else
					{
						double num94 = global::System.Math.Abs(timeValue);
						num93 = ((num94 == num94) ? ((!(num94 < 2147483648.0)) ? int.MaxValue : ((num94 > -2147483648.0) ? ((int)num94) : int.MinValue)) : 0);
					}
					uint num95 = (uint)((ulong)(num93 * -2004318071L) >> 32);
					int num96;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num96 = int.MinValue;
					}
					else
					{
						double num97 = global::System.Math.Abs(timeValue);
						num96 = ((num97 == num97) ? ((!(num97 < 2147483648.0)) ? int.MaxValue : ((num97 > -2147483648.0) ? ((int)num97) : int.MinValue)) : 0);
					}
					int num98 = (int)((uint)((int)num95 + num96) >> 5 << 5) >> 5;
					int num99;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num99 = int.MinValue;
					}
					else
					{
						double num100 = global::System.Math.Abs(timeValue);
						num99 = ((num100 == num100) ? ((!(num100 < 2147483648.0)) ? int.MaxValue : ((num100 > -2147483648.0) ? ((int)num100) : int.MinValue)) : 0);
					}
					uint num101 = (uint)((ulong)(num99 * -2004318071L) >> 32);
					int num102;
					if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
					{
						num102 = int.MinValue;
					}
					else
					{
						double num103 = global::System.Math.Abs(timeValue);
						num102 = ((num103 == num103) ? ((!(num103 < 2147483648.0)) ? int.MaxValue : ((num103 > -2147483648.0) ? ((int)num103) : int.MinValue)) : 0);
					}
					text2 = text3 + ":" + (num92 - (num98 + (int)((uint)((int)num101 + num102) >> 31)) * 60).ToString("D2");
				}
			}
			else
			{
				string[] array = new string[5];
				int num104;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num104 = int.MinValue;
				}
				else
				{
					double num105 = global::System.Math.Abs(timeValue);
					num104 = ((num105 == num105) ? ((!(num105 < 2147483648.0)) ? int.MaxValue : ((num105 > -2147483648.0) ? ((int)num105) : int.MinValue)) : 0);
				}
				uint num106 = (uint)((ulong)(num104 * -1851608123L) >> 32);
				int num107;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num107 = int.MinValue;
				}
				else
				{
					double num108 = global::System.Math.Abs(timeValue);
					num107 = ((num108 == num108) ? ((!(num108 < 2147483648.0)) ? int.MaxValue : ((num108 > -2147483648.0) ? ((int)num108) : int.MinValue)) : 0);
				}
				int num109 = (int)((uint)((int)num106 + num107) >> 11 << 11) >> 11;
				int num110;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num110 = int.MinValue;
				}
				else
				{
					double num111 = global::System.Math.Abs(timeValue);
					num110 = ((num111 == num111) ? ((!(num111 < 2147483648.0)) ? int.MaxValue : ((num111 > -2147483648.0) ? ((int)num111) : int.MinValue)) : 0);
				}
				uint num112 = (uint)((ulong)(num110 * -1851608123L) >> 32);
				int num113;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num113 = int.MinValue;
				}
				else
				{
					double num114 = global::System.Math.Abs(timeValue);
					num113 = ((num114 == num114) ? ((!(num114 < 2147483648.0)) ? int.MaxValue : ((num114 > -2147483648.0) ? ((int)num114) : int.MinValue)) : 0);
				}
				array[0] = (num109 + (int)((uint)((int)num112 + num113) >> 31)).ToString();
				array[1] = ":";
				int num115;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num115 = int.MinValue;
				}
				else
				{
					double num116 = global::System.Math.Abs(timeValue);
					num115 = ((num116 == num116) ? ((!(num116 < 2147483648.0)) ? int.MaxValue : ((num116 > -2147483648.0) ? ((int)num116) : int.MinValue)) : 0);
				}
				ushort num117 = (ushort)(num115 & 0xFFFF);
				int num118;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num118 = int.MinValue;
				}
				else
				{
					double num119 = global::System.Math.Abs(timeValue);
					num118 = ((num119 == num119) ? ((!(num119 < 2147483648.0)) ? int.MaxValue : ((num119 > -2147483648.0) ? ((int)num119) : int.MinValue)) : 0);
				}
				uint num120 = (uint)((ulong)(num118 * -1851608123L) >> 32);
				int num121;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num121 = int.MinValue;
				}
				else
				{
					double num122 = global::System.Math.Abs(timeValue);
					num121 = ((num122 == num122) ? ((!(num122 < 2147483648.0)) ? int.MaxValue : ((num122 > -2147483648.0) ? ((int)num122) : int.MinValue)) : 0);
				}
				ushort num123 = (ushort)(((uint)((int)num120 + num121) >> 11) & 0xFFFF);
				int num124;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num124 = int.MinValue;
				}
				else
				{
					double num125 = global::System.Math.Abs(timeValue);
					num124 = ((num125 == num125) ? ((!(num125 < 2147483648.0)) ? int.MaxValue : ((num125 > -2147483648.0) ? ((int)num125) : int.MinValue)) : 0);
				}
				uint num126 = (uint)((ulong)(num124 * -1851608123L) >> 32);
				int num127;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num127 = int.MinValue;
				}
				else
				{
					double num128 = global::System.Math.Abs(timeValue);
					num127 = ((num128 == num128) ? ((!(num128 < 2147483648.0)) ? int.MaxValue : ((num128 > -2147483648.0) ? ((int)num128) : int.MinValue)) : 0);
				}
				uint num129 = (uint)((ulong)((short)(ushort)(num117 - (ushort)((ushort)(num123 + (ushort)((uint)((int)num126 + num127) >> 31)) * (ushort)3600)) * -2004318071L) >> 32);
				int num130;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num130 = int.MinValue;
				}
				else
				{
					double num131 = global::System.Math.Abs(timeValue);
					num130 = ((num131 == num131) ? ((!(num131 < 2147483648.0)) ? int.MaxValue : ((num131 > -2147483648.0) ? ((int)num131) : int.MinValue)) : 0);
				}
				ushort num132 = (ushort)(num130 & 0xFFFF);
				int num133;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num133 = int.MinValue;
				}
				else
				{
					double num134 = global::System.Math.Abs(timeValue);
					num133 = ((num134 == num134) ? ((!(num134 < 2147483648.0)) ? int.MaxValue : ((num134 > -2147483648.0) ? ((int)num134) : int.MinValue)) : 0);
				}
				uint num135 = (uint)((ulong)(num133 * -1851608123L) >> 32);
				int num136;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num136 = int.MinValue;
				}
				else
				{
					double num137 = global::System.Math.Abs(timeValue);
					num136 = ((num137 == num137) ? ((!(num137 < 2147483648.0)) ? int.MaxValue : ((num137 > -2147483648.0) ? ((int)num137) : int.MinValue)) : 0);
				}
				ushort num138 = (ushort)(((uint)((int)num135 + num136) >> 11) & 0xFFFF);
				int num139;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num139 = int.MinValue;
				}
				else
				{
					double num140 = global::System.Math.Abs(timeValue);
					num139 = ((num140 == num140) ? ((!(num140 < 2147483648.0)) ? int.MaxValue : ((num140 > -2147483648.0) ? ((int)num140) : int.MinValue)) : 0);
				}
				uint num141 = (uint)((ulong)(num139 * -1851608123L) >> 32);
				int num142;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num142 = int.MinValue;
				}
				else
				{
					double num143 = global::System.Math.Abs(timeValue);
					num142 = ((num143 == num143) ? ((!(num143 < 2147483648.0)) ? int.MaxValue : ((num143 > -2147483648.0) ? ((int)num143) : int.MinValue)) : 0);
				}
				ushort num144 = (ushort)(((uint)((int)num129 + (int)(short)(ushort)(num132 - (ushort)((ushort)(num138 + (ushort)((uint)((int)num141 + num142) >> 31)) * (ushort)3600))) >> 5) & 0xFFFF);
				int num145;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num145 = int.MinValue;
				}
				else
				{
					double num146 = global::System.Math.Abs(timeValue);
					num145 = ((num146 == num146) ? ((!(num146 < 2147483648.0)) ? int.MaxValue : ((num146 > -2147483648.0) ? ((int)num146) : int.MinValue)) : 0);
				}
				ushort num147 = (ushort)(num145 & 0xFFFF);
				int num148;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num148 = int.MinValue;
				}
				else
				{
					double num149 = global::System.Math.Abs(timeValue);
					num148 = ((num149 == num149) ? ((!(num149 < 2147483648.0)) ? int.MaxValue : ((num149 > -2147483648.0) ? ((int)num149) : int.MinValue)) : 0);
				}
				uint num150 = (uint)((ulong)(num148 * -1851608123L) >> 32);
				int num151;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num151 = int.MinValue;
				}
				else
				{
					double num152 = global::System.Math.Abs(timeValue);
					num151 = ((num152 == num152) ? ((!(num152 < 2147483648.0)) ? int.MaxValue : ((num152 > -2147483648.0) ? ((int)num152) : int.MinValue)) : 0);
				}
				ushort num153 = (ushort)(((uint)((int)num150 + num151) >> 11) & 0xFFFF);
				int num154;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num154 = int.MinValue;
				}
				else
				{
					double num155 = global::System.Math.Abs(timeValue);
					num154 = ((num155 == num155) ? ((!(num155 < 2147483648.0)) ? int.MaxValue : ((num155 > -2147483648.0) ? ((int)num155) : int.MinValue)) : 0);
				}
				uint num156 = (uint)((ulong)(num154 * -1851608123L) >> 32);
				int num157;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num157 = int.MinValue;
				}
				else
				{
					double num158 = global::System.Math.Abs(timeValue);
					num157 = ((num158 == num158) ? ((!(num158 < 2147483648.0)) ? int.MaxValue : ((num158 > -2147483648.0) ? ((int)num158) : int.MinValue)) : 0);
				}
				uint num159 = (uint)((ulong)((short)(ushort)(num147 - (ushort)((ushort)(num153 + (ushort)((uint)((int)num156 + num157) >> 31)) * (ushort)3600)) * -2004318071L) >> 32);
				int num160;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num160 = int.MinValue;
				}
				else
				{
					double num161 = global::System.Math.Abs(timeValue);
					num160 = ((num161 == num161) ? ((!(num161 < 2147483648.0)) ? int.MaxValue : ((num161 > -2147483648.0) ? ((int)num161) : int.MinValue)) : 0);
				}
				ushort num162 = (ushort)(num160 & 0xFFFF);
				int num163;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num163 = int.MinValue;
				}
				else
				{
					double num164 = global::System.Math.Abs(timeValue);
					num163 = ((num164 == num164) ? ((!(num164 < 2147483648.0)) ? int.MaxValue : ((num164 > -2147483648.0) ? ((int)num164) : int.MinValue)) : 0);
				}
				uint num165 = (uint)((ulong)(num163 * -1851608123L) >> 32);
				int num166;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num166 = int.MinValue;
				}
				else
				{
					double num167 = global::System.Math.Abs(timeValue);
					num166 = ((num167 == num167) ? ((!(num167 < 2147483648.0)) ? int.MaxValue : ((num167 > -2147483648.0) ? ((int)num167) : int.MinValue)) : 0);
				}
				ushort num168 = (ushort)(((uint)((int)num165 + num166) >> 11) & 0xFFFF);
				int num169;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num169 = int.MinValue;
				}
				else
				{
					double num170 = global::System.Math.Abs(timeValue);
					num169 = ((num170 == num170) ? ((!(num170 < 2147483648.0)) ? int.MaxValue : ((num170 > -2147483648.0) ? ((int)num170) : int.MinValue)) : 0);
				}
				uint num171 = (uint)((ulong)(num169 * -1851608123L) >> 32);
				int num172;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num172 = int.MinValue;
				}
				else
				{
					double num173 = global::System.Math.Abs(timeValue);
					num172 = ((num173 == num173) ? ((!(num173 < 2147483648.0)) ? int.MaxValue : ((num173 > -2147483648.0) ? ((int)num173) : int.MinValue)) : 0);
				}
				array[2] = ((int)(short)(ushort)(num144 + (ushort)((uint)((int)num159 + (int)(short)(ushort)(num162 - (ushort)((ushort)(num168 + (ushort)((uint)((int)num171 + num172) >> 31)) * (ushort)3600))) >> 31))).ToString("D2");
				array[3] = ":";
				int num174;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num174 = int.MinValue;
				}
				else
				{
					double num175 = global::System.Math.Abs(timeValue);
					num174 = ((num175 == num175) ? ((!(num175 < 2147483648.0)) ? int.MaxValue : ((num175 > -2147483648.0) ? ((int)num175) : int.MinValue)) : 0);
				}
				int num176 = num174;
				int num177;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num177 = int.MinValue;
				}
				else
				{
					double num178 = global::System.Math.Abs(timeValue);
					num177 = ((num178 == num178) ? ((!(num178 < 2147483648.0)) ? int.MaxValue : ((num178 > -2147483648.0) ? ((int)num178) : int.MinValue)) : 0);
				}
				uint num179 = (uint)((ulong)(num177 * -2004318071L) >> 32);
				int num180;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num180 = int.MinValue;
				}
				else
				{
					double num181 = global::System.Math.Abs(timeValue);
					num180 = ((num181 == num181) ? ((!(num181 < 2147483648.0)) ? int.MaxValue : ((num181 > -2147483648.0) ? ((int)num181) : int.MinValue)) : 0);
				}
				int num182 = (int)((uint)((int)num179 + num180) >> 5 << 5) >> 5;
				int num183;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num183 = int.MinValue;
				}
				else
				{
					double num184 = global::System.Math.Abs(timeValue);
					num183 = ((num184 == num184) ? ((!(num184 < 2147483648.0)) ? int.MaxValue : ((num184 > -2147483648.0) ? ((int)num184) : int.MinValue)) : 0);
				}
				uint num185 = (uint)((ulong)(num183 * -2004318071L) >> 32);
				int num186;
				if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
				{
					num186 = int.MinValue;
				}
				else
				{
					double num187 = global::System.Math.Abs(timeValue);
					num186 = ((num187 == num187) ? ((!(num187 < 2147483648.0)) ? int.MaxValue : ((num187 > -2147483648.0) ? ((int)num187) : int.MinValue)) : 0);
				}
				array[4] = (num176 - (num182 + (int)((uint)((int)num185 + num186) >> 31)) * 60).ToString("D2");
				text2 = string.Concat(array);
			}
			double num188 = global::ReSekai.Decompiler.NativeImports.log10(frameRate);
			int num189 = ToFrames(timeValue, frameRate);
			int num190;
			if (global::System.Math.Abs(timeValue) == double.PositiveInfinity)
			{
				num190 = int.MinValue;
			}
			else
			{
				double num191 = global::System.Math.Abs(timeValue);
				num190 = ((num191 == num191) ? ((!(num191 < 2147483648.0)) ? int.MaxValue : ((num191 > -2147483648.0) ? ((int)num191) : int.MinValue)) : 0);
			}
			string text4 = (num189 - ToFrames(num190, frameRate)).ToString();
			int totalWidth;
			if (global::System.Math.Floor(num188 + 1.0) == double.PositiveInfinity)
			{
				totalWidth = int.MinValue;
			}
			else
			{
				double num192 = global::System.Math.Floor(num188 + 1.0);
				totalWidth = ((num192 == num192) ? ((!(num192 < 2147483648.0)) ? int.MaxValue : ((num192 > -2147483648.0) ? ((int)num192) : int.MinValue)) : 0);
			}
			string text5 = text4.PadLeft(totalWidth, '0');
			if (!OnFrameBoundary(timeValue, frameRate))
			{
				string text6 = ToExactFrames(timeValue, frameRate).ToString(format);
				int num193 = text6.IndexOf('.');
				if ((uint)num193 >> 31 << 31 != 0)
				{
					return text + text2 + ":" + text5;
				}
				text5 = text5 + " [" + text6.Substring(num193) + "]";
			}
			return text + text2 + ":" + text5;
		}

		public static double ParseTimeCode(string timeCode, double frameRate, double defaultValue)
		{
			string[] array = RemoveChar(timeCode, (char c) => char.IsWhiteSpace(c)).Split(':');
			int num = array.Length;
			if (num == 0)
			{
				return defaultValue;
			}
			if (num > 4)
			{
				return defaultValue;
			}
			double num2;
			double num4;
			int num5;
			int num9;
			int num7;
			try
			{
				if (num == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				string text = array[num + -1];
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.Text.RegularExpressions.Regex).TypeHandle);
				if (global::System.Text.RegularExpressions.Regex.Match(text, "^\\d+\\.\\d+$").Success)
				{
					num2 = double.Parse(text);
					int num3 = array.Length;
					if (num3 >= 4)
					{
						return defaultValue;
					}
					if (num3 < 2)
					{
						num4 = 0.0;
						num5 = 0;
						goto IL_055c;
					}
					num5 = int.Parse(array[num3 + -2]);
					int num6 = array.Length;
					if (num6 < 3)
					{
						num4 = 0.0;
						goto IL_055c;
					}
					num7 = int.Parse(array[num6 + -3]);
					goto IL_048d;
				}
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.Text.RegularExpressions.Regex).TypeHandle);
				if (global::System.Text.RegularExpressions.Regex.Match(text, "^\\d+\\[\\.\\d+\\]$").Success)
				{
					num4 = double.Parse(RemoveChar(text, (char c) => (c == '[') | (c == ']')));
				}
				else
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.Text.RegularExpressions.Regex).TypeHandle);
					if (!global::System.Text.RegularExpressions.Regex.Match(text, "^\\d*$").Success)
					{
						return defaultValue;
					}
					num4 = int.Parse(text);
				}
				int num8 = array.Length;
				if (num8 >= 2)
				{
					num9 = int.Parse(array[num8 + -2]);
					int num10 = array.Length;
					if (num10 < 3)
					{
						num2 = num9;
						num5 = 0;
						goto IL_055c;
					}
					num5 = int.Parse(array[num10 + -3]);
					int num11 = array.Length;
					if (num11 < 4)
					{
						num2 = num9;
						goto IL_055c;
					}
					num7 = int.Parse(array[num11 + -4]);
					goto IL_0510;
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.FormatException)
				{
					return defaultValue;
				}
				throw ex;
			}
			return num4 / frameRate + 0.0 + 0.0 + 0.0;
			IL_055c:
			return num4 / frameRate + num2 + (double)(num5 * 60) + 0.0;
			IL_048d:
			return 0.0 / frameRate + num2 + (double)(num5 * 60) + (double)(num7 * 3600);
			IL_0510:
			return num4 / frameRate + (double)num9 + (double)(num5 * 60) + (double)(num7 * 3600);
		}

		public static double ParseTimeSeconds(string timeCode, double frameRate, double defaultValue)
		{
			string[] array = RemoveChar(timeCode, (char c) => char.IsWhiteSpace(c)).Split(':');
			int num = array.Length;
			if (num == 0)
			{
				return defaultValue;
			}
			if (num > 4)
			{
				return defaultValue;
			}
			double result2;
			int num4;
			int num6;
			double num7;
			try
			{
				if (num == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				string text = array[num + -1];
				if (!double.TryParse(text, global::System.Globalization.NumberStyles.Integer, global::System.Globalization.CultureInfo.InvariantCulture, out var _))
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.Text.RegularExpressions.Regex).TypeHandle);
					if (!global::System.Text.RegularExpressions.Regex.Match(text, "^\\d+\\.\\d+$").Success)
					{
						return defaultValue;
					}
					double num2 = double.Parse(text);
				}
				if (!double.TryParse(text, global::System.Globalization.NumberStyles.Float, global::System.Globalization.CultureInfo.InvariantCulture, out result2))
				{
					return defaultValue;
				}
				int num3 = array.Length;
				if (num3 > 3)
				{
					return defaultValue;
				}
				if (num3 >= 2)
				{
					num4 = int.Parse(array[num3 + -2]);
					int num5 = array.Length;
					if (num5 < 3)
					{
						goto IL_030d;
					}
					num6 = int.Parse(array[num5 + -3]);
					num7 = num4 * 60;
					goto IL_032f;
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.FormatException)
				{
					return defaultValue;
				}
				throw ex;
			}
			num7 = 0.0;
			num6 = 0;
			IL_032f:
			return result2 + num7 + (double)(num6 * 3600);
			IL_030d:
			num7 = num4 * 60;
			num6 = 0;
			return result2 + num7 + (double)(num6 * 3600);
		}

		public static double GetAnimationClipLength(global::UnityEngine.AnimationClip clip)
		{
			if (clip == null)
			{
				return 0.0;
			}
			if (clip.empty)
			{
				return 0.0;
			}
			float length = clip.length;
			if (clip.frameRate > 0f)
			{
				float length2 = clip.length;
				float frameRate = clip.frameRate;
				float num3;
				if (!(length2 * frameRate >= 0f))
				{
					if ((((double)(length2 * frameRate) != global::System.Math.Truncate(length2 * frameRate)) ? ((double)(length2 * frameRate) - global::System.Math.Truncate(length2 * frameRate)) : (((double)(length2 * frameRate) == 0.0) ? ((double)(length2 * frameRate)) : ((!((double)(length2 * frameRate) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						float num = -1f;
						double num2 = global::System.Math.Truncate(length2 * frameRate);
						num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(length2 * frameRate) + num) : ((float)global::System.Math.Truncate(length2 * frameRate)));
					}
					else
					{
						num3 = (float)global::System.Math.Ceiling(length2 * frameRate + -0.5f);
					}
				}
				else if ((((double)(length2 * frameRate) != global::System.Math.Truncate(length2 * frameRate)) ? ((double)(length2 * frameRate) - global::System.Math.Truncate(length2 * frameRate)) : (((double)(length2 * frameRate) == 0.0) ? ((double)(length2 * frameRate)) : ((!((double)(length2 * frameRate) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					float num = 1f;
					double num4 = global::System.Math.Truncate(length2 * frameRate);
					num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(length2 * frameRate) + num) : ((float)global::System.Math.Truncate(length2 * frameRate)));
				}
				else
				{
					num3 = (float)global::System.Math.Floor(length2 * frameRate + 0.5f);
				}
				return (double)num3 / (double)clip.frameRate;
			}
			return length;
		}

		private static string RemoveChar(string str, global::System.Func<char, bool> charToRemoveFunc)
		{
			int length = str.Length;
			char[] array = str.ToCharArray();
			int num2;
			if (length >= 1)
			{
				long num = 0L;
				num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (charToRemoveFunc == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (!charToRemoveFunc(array[(nint)num]))
					{
						int num4 = array.Length;
						if ((uint)num >= (uint)num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num2 >= (uint)num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[(nint)num3] = array[(nint)num];
						num3 = (uint)(num2 + 1);
						num2++;
					}
					if ((uint)length == num + 1L)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				num2 = 0;
			}
			return new string(array, 0, num2);
		}

		public static global::UnityEngine.Playables.FrameRate GetClosestFrameRate(double frameRate)
		{
			ValidateFrameRate(frameRate);
			global::UnityEngine.Playables.FrameRate frameRate2 = global::UnityEngine.Playables.FrameRate.DoubleToFrameRate(frameRate);
			double rate = frameRate2.rate;
			double num = kFrameRateRounding;
			return (!(global::System.Math.Abs(frameRate - rate) < num)) ? default(global::UnityEngine.Playables.FrameRate) : frameRate2;
		}

		public static global::UnityEngine.Playables.FrameRate ToFrameRate(StandardFrameRates enumValue)
		{
			if ((uint)enumValue <= 7u)
			{
				return enumValue switch
				{
					StandardFrameRates.Fps59_94 => global::UnityEngine.Playables.FrameRate.k_59_94Fps, 
					StandardFrameRates.Fps60 => global::UnityEngine.Playables.FrameRate.k_60Fps, 
					StandardFrameRates.Fps50 => global::UnityEngine.Playables.FrameRate.k_50Fps, 
					StandardFrameRates.Fps29_97 => global::UnityEngine.Playables.FrameRate.k_29_97Fps, 
					StandardFrameRates.Fps30 => global::UnityEngine.Playables.FrameRate.k_30Fps, 
					StandardFrameRates.Fps25 => global::UnityEngine.Playables.FrameRate.k_25Fps, 
					StandardFrameRates.Fps23_97 => global::UnityEngine.Playables.FrameRate.k_23_976Fps, 
					_ => global::UnityEngine.Playables.FrameRate.k_24Fps, 
				};
			}
			return default;
		}

		internal static bool ToStandardFrameRate(global::UnityEngine.Playables.FrameRate rate, out StandardFrameRates standard)
		{
			int num;
			bool result;
			if (rate == global::UnityEngine.Playables.FrameRate.k_23_976Fps)
			{
				num = 1;
				result = true;
			}
			else if (rate == global::UnityEngine.Playables.FrameRate.k_24Fps)
			{
				num = 0;
				result = true;
			}
			else if (rate == global::UnityEngine.Playables.FrameRate.k_25Fps)
			{
				num = 2;
				result = true;
			}
			else if (rate == global::UnityEngine.Playables.FrameRate.k_30Fps)
			{
				num = 3;
				result = true;
			}
			else if (rate == global::UnityEngine.Playables.FrameRate.k_29_97Fps)
			{
				num = 4;
				result = true;
			}
			else if (rate == global::UnityEngine.Playables.FrameRate.k_50Fps)
			{
				num = 5;
				result = true;
			}
			else if (rate == global::UnityEngine.Playables.FrameRate.k_59_94Fps)
			{
				num = 7;
				result = true;
			}
			else if (rate == global::UnityEngine.Playables.FrameRate.k_60Fps)
			{
				num = 6;
				result = true;
			}
			else
			{
				num = global::System.Enum.GetValues(typeof(StandardFrameRates)).Length;
				result = false;
			}
			standard = (StandardFrameRates)num;
			return result;
		}
	}
}
