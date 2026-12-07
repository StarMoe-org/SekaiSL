using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Sekai.Live
{
	public static class ScreenConfig
	{
		public enum ResolutionQuality
		{
			High,
			Middle,
			Low,
			Default
		}

		public struct ScreenSize
		{
			public int width;

			public int height;
		}

		public static readonly int MinHeight;

		public static readonly int MaxHeight;

		public static readonly int MinHeightForIngame3DMV;

		public static readonly int MaxHeightForIngame3DMV;

		private static readonly float TargetLowDpi;

		private static readonly float TargetHighDpi;

		private static readonly float TargetLowRenderingScaleForIngame3DMV;

		private static readonly float TargetHighRenderingScaleForIngame3DMV;

		private static readonly float VirtualLiveDefaultTargetDpi;

		private static readonly float StreamingLiveHighDpi;

		private static readonly float StreamingLiveDefaultDpi;

		private static readonly float StreamingLiveLowDpi;

		public static readonly float Aspect;

		public static readonly ScreenSize DefaultSize;

		public static readonly ScreenSize LowDPISize;

		public static readonly ScreenSize HighDPISize;

		public static readonly ScreenSize LowDPISizeForIngame3DMV;

		public static readonly ScreenSize HighDPISizeForIngame3DMV;

		public static readonly ScreenSize VirtualLiveDefaultDPISize;

		public static readonly ScreenSize StreamingLiveHighDPISize;

		public static readonly ScreenSize StreamingLiveDefaultDPISize;

		public static readonly ScreenSize StreamingLiveLowDPISize;

		public static ResolutionQuality CurrentResolutionQuality { get; private set; }

		static ScreenConfig()
		{
			MinHeight = 640;
			MaxHeight = 1080;
			MinHeightForIngame3DMV = 560;
			MaxHeightForIngame3DMV = 1080;
			TargetLowDpi = 350f;
			TargetHighDpi = 500f;
			TargetLowRenderingScaleForIngame3DMV = 0.6f;
			TargetHighRenderingScaleForIngame3DMV = 0.8f;
			VirtualLiveDefaultTargetDpi = 350f;
			StreamingLiveHighDpi = 500f;
			StreamingLiveDefaultDpi = 320f;
			StreamingLiveLowDpi = 250f;
			CurrentResolutionQuality = ResolutionQuality.Default;
			int width = global::UnityEngine.Screen.width;
			int height = global::UnityEngine.Screen.height;
			DefaultSize = new ScreenSize
			{
				width = width,
				height = height
			};
			int width2 = DefaultSize.width;
			int height2 = DefaultSize.height;
			float targetLowDpi = TargetLowDpi;
			Aspect = (float)width2 / (float)height2;
			float dpi = global::UnityEngine.Screen.dpi;
			int minHeight = MinHeight;
			int maxHeight = MaxHeight;
			int width3 = DefaultSize.width;
			int height3 = DefaultSize.height;
			ScreenSize lowDPISize = default;
			float num = targetLowDpi / dpi;
			float num2 = (float)minHeight / (float)height3;
			float num3 = 1f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			float num18;
			if (!(num < ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 < num3)) ? num3 : num4))))))))
			{
				float num7 = targetLowDpi / dpi;
				float num8 = (float)maxHeight / (float)height3;
				float num9 = 1f;
				float num10 = num8;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				if (num7 > ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 < num9)) ? num9 : num10)))))))
				{
					float num13 = (float)maxHeight / (float)height3;
					float num14 = 1f;
					float num15 = num13;
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
					uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					num18 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num17)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num16)) : ((!(num15 < num14)) ? num14 : num15))))));
				}
				else
				{
					num18 = targetLowDpi / dpi;
				}
			}
			else
			{
				float num19 = (float)minHeight / (float)height3;
				float num20 = 1f;
				float num21 = num19;
				uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
				num18 = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num23)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num22)) : ((!(num21 < num20)) ? num20 : num21))))));
			}
			long num24;
			if (num18 * (float)height3 == float.PositiveInfinity)
			{
				num24 = long.MinValue;
			}
			else
			{
				float num25 = targetLowDpi / dpi;
				float num26 = (float)minHeight / (float)height3;
				float num27 = 1f;
				float num28 = num26;
				uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
				uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
				float num42;
				if (!(num25 < ((num28 == num27) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | num30)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num30)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num29)) : ((!(num28 < num27)) ? num27 : num28))))))))
				{
					float num31 = targetLowDpi / dpi;
					float num32 = (float)maxHeight / (float)height3;
					float num33 = 1f;
					float num34 = num32;
					uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
					uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
					if (num31 > ((num34 == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | num36)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num36)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num35)) : ((!(num34 < num33)) ? num33 : num34)))))))
					{
						float num37 = (float)maxHeight / (float)height3;
						float num38 = 1f;
						float num39 = num37;
						uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
						uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
						num42 = ((num39 == num38) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | num41)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num41)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num40)) : ((!(num39 < num38)) ? num38 : num39))))));
					}
					else
					{
						num42 = targetLowDpi / dpi;
					}
				}
				else
				{
					float num43 = (float)minHeight / (float)height3;
					float num44 = 1f;
					float num45 = num43;
					uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
					uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num44);
					num42 = ((num45 == num44) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | num47)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num47)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num46)) : ((!(num45 < num44)) ? num44 : num45))))));
				}
				float num48 = num42 * (float)height3;
				num24 = (long)((ulong)(uint)((num48 == num48) ? ((!(num48 < 2.1474836E+09f)) ? int.MaxValue : ((num48 > -2.1474836E+09f) ? ((int)num48) : int.MinValue)) : 0) << 32);
			}
			uint num49 = (uint)(num24 & 0xFFFFFFFFL);
			float num50 = targetLowDpi / dpi;
			float num51 = (float)minHeight / (float)height3;
			float num52 = 1f;
			float num53 = num51;
			uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num53);
			uint num55 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
			float num67;
			if (!(num50 < ((num53 == num52) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | num55)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? (((num55 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num55)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num54)) : ((!(num53 < num52)) ? num52 : num53))))))))
			{
				float num56 = targetLowDpi / dpi;
				float num57 = (float)maxHeight / (float)height3;
				float num58 = 1f;
				float num59 = num57;
				uint num60 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
				uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num58);
				if (num56 > ((num59 == num58) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | num61)) : (((num60 & 0x7FFFFFFF) > 2139095040 && (num60 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040) ? (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num61)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? (((num60 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num60)) : ((!(num59 < num58)) ? num58 : num59)))))))
				{
					float num62 = (float)maxHeight / (float)height3;
					float num63 = 1f;
					float num64 = num62;
					uint num65 = (uint)global::System.BitConverter.SingleToInt32Bits(num64);
					uint num66 = (uint)global::System.BitConverter.SingleToInt32Bits(num63);
					num67 = ((num64 == num63) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | num66)) : (((num65 & 0x7FFFFFFF) > 2139095040 && (num65 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040 && (num66 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num65 & 0x7FFFFFFF) > 2139095040) ? (((num66 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num66)) : (((num66 & 0x7FFFFFFF) > 2139095040) ? (((num65 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num65)) : ((!(num64 < num63)) ? num63 : num64))))));
				}
				else
				{
					num67 = targetLowDpi / dpi;
				}
			}
			else
			{
				float num68 = (float)minHeight / (float)height3;
				float num69 = 1f;
				float num70 = num68;
				uint num71 = (uint)global::System.BitConverter.SingleToInt32Bits(num70);
				uint num72 = (uint)global::System.BitConverter.SingleToInt32Bits(num69);
				num67 = ((num70 == num69) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | num72)) : (((num71 & 0x7FFFFFFF) > 2139095040 && (num71 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040 && (num72 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040) ? (((num72 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num72)) : (((num72 & 0x7FFFFFFF) > 2139095040) ? (((num71 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num71)) : ((!(num70 < num69)) ? num69 : num70))))));
			}
			long num73;
			if (num67 * (float)width3 == float.PositiveInfinity)
			{
				num73 = 2147483648L;
			}
			else
			{
				float num74 = targetLowDpi / dpi;
				float num75 = (float)minHeight / (float)height3;
				float num76 = 1f;
				float num77 = num75;
				uint num78 = (uint)global::System.BitConverter.SingleToInt32Bits(num77);
				uint num79 = (uint)global::System.BitConverter.SingleToInt32Bits(num76);
				float num91;
				if (!(num74 < ((num77 == num76) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | num79)) : (((num78 & 0x7FFFFFFF) > 2139095040 && (num78 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : (((num79 & 0x7FFFFFFF) > 2139095040 && (num79 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040) ? (((num79 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num79)) : (((num79 & 0x7FFFFFFF) > 2139095040) ? (((num78 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num78)) : ((!(num77 < num76)) ? num76 : num77))))))))
				{
					float num80 = targetLowDpi / dpi;
					float num81 = (float)maxHeight / (float)height3;
					float num82 = 1f;
					float num83 = num81;
					uint num84 = (uint)global::System.BitConverter.SingleToInt32Bits(num83);
					uint num85 = (uint)global::System.BitConverter.SingleToInt32Bits(num82);
					if (num80 > ((num83 == num82) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | num85)) : (((num84 & 0x7FFFFFFF) > 2139095040 && (num84 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num85 & 0x7FFFFFFF) > 2139095040 && (num85 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040) ? (((num85 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num85)) : (((num85 & 0x7FFFFFFF) > 2139095040) ? (((num84 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num84)) : ((!(num83 < num82)) ? num82 : num83)))))))
					{
						float num86 = (float)maxHeight / (float)height3;
						float num87 = 1f;
						float num88 = num86;
						uint num89 = (uint)global::System.BitConverter.SingleToInt32Bits(num88);
						uint num90 = (uint)global::System.BitConverter.SingleToInt32Bits(num87);
						num91 = ((num88 == num87) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | num90)) : (((num89 & 0x7FFFFFFF) > 2139095040 && (num89 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : (((num90 & 0x7FFFFFFF) > 2139095040 && (num90 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : (((num89 & 0x7FFFFFFF) > 2139095040) ? (((num90 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num90)) : (((num90 & 0x7FFFFFFF) > 2139095040) ? (((num89 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num89)) : ((!(num88 < num87)) ? num87 : num88))))));
					}
					else
					{
						num91 = targetLowDpi / dpi;
					}
				}
				else
				{
					float num92 = (float)minHeight / (float)height3;
					float num93 = 1f;
					float num94 = num92;
					uint num95 = (uint)global::System.BitConverter.SingleToInt32Bits(num94);
					uint num96 = (uint)global::System.BitConverter.SingleToInt32Bits(num93);
					num91 = ((num94 == num93) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | num96)) : (((num95 & 0x7FFFFFFF) > 2139095040 && (num95 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : (((num96 & 0x7FFFFFFF) > 2139095040 && (num96 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num95 & 0x7FFFFFFF) > 2139095040) ? (((num96 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num96)) : (((num96 & 0x7FFFFFFF) > 2139095040) ? (((num95 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num95)) : ((!(num94 < num93)) ? num93 : num94))))));
				}
				float num97 = num91 * (float)width3;
				num73 = (uint)((num97 == num97) ? ((!(num97 < 2.1474836E+09f)) ? int.MaxValue : ((num97 > -2.1474836E+09f) ? ((int)num97) : int.MinValue)) : 0);
			}
			lowDPISize.width = (int)num49 | (int)(num73 & 0xFFFFFFFFL);
			float num98 = targetLowDpi / dpi;
			float num99 = (float)minHeight / (float)height3;
			float num100 = 1f;
			float num101 = num99;
			uint num102 = (uint)global::System.BitConverter.SingleToInt32Bits(num101);
			uint num103 = (uint)global::System.BitConverter.SingleToInt32Bits(num100);
			float num115;
			if (!(num98 < ((num101 == num100) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | num103)) : (((num102 & 0x7FFFFFFF) > 2139095040 && (num102 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : (((num103 & 0x7FFFFFFF) > 2139095040 && (num103 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : (((num102 & 0x7FFFFFFF) > 2139095040) ? (((num103 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num103)) : (((num103 & 0x7FFFFFFF) > 2139095040) ? (((num102 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num102)) : ((!(num101 < num100)) ? num100 : num101))))))))
			{
				float num104 = targetLowDpi / dpi;
				float num105 = (float)maxHeight / (float)height3;
				float num106 = 1f;
				float num107 = num105;
				uint num108 = (uint)global::System.BitConverter.SingleToInt32Bits(num107);
				uint num109 = (uint)global::System.BitConverter.SingleToInt32Bits(num106);
				if (num104 > ((num107 == num106) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | num109)) : (((num108 & 0x7FFFFFFF) > 2139095040 && (num108 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : (((num109 & 0x7FFFFFFF) > 2139095040 && (num109 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : (((num108 & 0x7FFFFFFF) > 2139095040) ? (((num109 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num109)) : (((num109 & 0x7FFFFFFF) > 2139095040) ? (((num108 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num108)) : ((!(num107 < num106)) ? num106 : num107)))))))
				{
					float num110 = (float)maxHeight / (float)height3;
					float num111 = 1f;
					float num112 = num110;
					uint num113 = (uint)global::System.BitConverter.SingleToInt32Bits(num112);
					uint num114 = (uint)global::System.BitConverter.SingleToInt32Bits(num111);
					num115 = ((num112 == num111) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | num114)) : (((num113 & 0x7FFFFFFF) > 2139095040 && (num113 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040 && (num114 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : (((num113 & 0x7FFFFFFF) > 2139095040) ? (((num114 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num114)) : (((num114 & 0x7FFFFFFF) > 2139095040) ? (((num113 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num113)) : ((!(num112 < num111)) ? num111 : num112))))));
				}
				else
				{
					num115 = targetLowDpi / dpi;
				}
			}
			else
			{
				float num116 = (float)minHeight / (float)height3;
				float num117 = 1f;
				float num118 = num116;
				uint num119 = (uint)global::System.BitConverter.SingleToInt32Bits(num118);
				uint num120 = (uint)global::System.BitConverter.SingleToInt32Bits(num117);
				num115 = ((num118 == num117) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | num120)) : (((num119 & 0x7FFFFFFF) > 2139095040 && (num119 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : (((num120 & 0x7FFFFFFF) > 2139095040 && (num120 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num120 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040) ? (((num120 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num120)) : (((num120 & 0x7FFFFFFF) > 2139095040) ? (((num119 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num120 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num119)) : ((!(num118 < num117)) ? num117 : num118))))));
			}
			long num121;
			if (num115 * (float)height3 == float.PositiveInfinity)
			{
				num121 = long.MinValue;
			}
			else
			{
				float num122 = targetLowDpi / dpi;
				float num123 = (float)minHeight / (float)height3;
				float num124 = 1f;
				float num125 = num123;
				uint num126 = (uint)global::System.BitConverter.SingleToInt32Bits(num125);
				uint num127 = (uint)global::System.BitConverter.SingleToInt32Bits(num124);
				float num139;
				if (!(num122 < ((num125 == num124) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | num127)) : (((num126 & 0x7FFFFFFF) > 2139095040 && (num126 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num127 & 0x7FFFFFFF) > 2139095040 && (num127 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040) ? (((num127 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num127)) : (((num127 & 0x7FFFFFFF) > 2139095040) ? (((num126 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num126)) : ((!(num125 < num124)) ? num124 : num125))))))))
				{
					float num128 = targetLowDpi / dpi;
					float num129 = (float)maxHeight / (float)height3;
					float num130 = 1f;
					float num131 = num129;
					uint num132 = (uint)global::System.BitConverter.SingleToInt32Bits(num131);
					uint num133 = (uint)global::System.BitConverter.SingleToInt32Bits(num130);
					if (num128 > ((num131 == num130) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | num133)) : (((num132 & 0x7FFFFFFF) > 2139095040 && (num132 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : (((num133 & 0x7FFFFFFF) > 2139095040 && (num133 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : (((num132 & 0x7FFFFFFF) > 2139095040) ? (((num133 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num133)) : (((num133 & 0x7FFFFFFF) > 2139095040) ? (((num132 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num132)) : ((!(num131 < num130)) ? num130 : num131)))))))
					{
						float num134 = (float)maxHeight / (float)height3;
						float num135 = 1f;
						float num136 = num134;
						uint num137 = (uint)global::System.BitConverter.SingleToInt32Bits(num136);
						uint num138 = (uint)global::System.BitConverter.SingleToInt32Bits(num135);
						num139 = ((num136 == num135) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | num138)) : (((num137 & 0x7FFFFFFF) > 2139095040 && (num137 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : (((num138 & 0x7FFFFFFF) > 2139095040 && (num138 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num138 | 0x400000)) : (((num137 & 0x7FFFFFFF) > 2139095040) ? (((num138 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num138)) : (((num138 & 0x7FFFFFFF) > 2139095040) ? (((num137 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num138 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num137)) : ((!(num136 < num135)) ? num135 : num136))))));
					}
					else
					{
						num139 = targetLowDpi / dpi;
					}
				}
				else
				{
					float num140 = (float)minHeight / (float)height3;
					float num141 = 1f;
					float num142 = num140;
					uint num143 = (uint)global::System.BitConverter.SingleToInt32Bits(num142);
					uint num144 = (uint)global::System.BitConverter.SingleToInt32Bits(num141);
					num139 = ((num142 == num141) ? global::System.BitConverter.Int32BitsToSingle((int)(num143 | num144)) : (((num143 & 0x7FFFFFFF) > 2139095040 && (num143 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num143 | 0x400000)) : (((num144 & 0x7FFFFFFF) > 2139095040 && (num144 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | 0x400000)) : (((num143 & 0x7FFFFFFF) > 2139095040) ? (((num144 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num143 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num144)) : (((num144 & 0x7FFFFFFF) > 2139095040) ? (((num143 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num143)) : ((!(num142 < num141)) ? num141 : num142))))));
				}
				float num145 = num139 * (float)height3;
				num121 = (long)((ulong)(uint)((num145 == num145) ? ((!(num145 < 2.1474836E+09f)) ? int.MaxValue : ((num145 > -2.1474836E+09f) ? ((int)num145) : int.MinValue)) : 0) << 32);
			}
			uint num146 = (uint)((ulong)num121 >> 32);
			float num147 = targetLowDpi / dpi;
			float num148 = (float)minHeight / (float)height3;
			float num149 = 1f;
			float num150 = num148;
			uint num151 = (uint)global::System.BitConverter.SingleToInt32Bits(num150);
			uint num152 = (uint)global::System.BitConverter.SingleToInt32Bits(num149);
			float num164;
			if (!(num147 < ((num150 == num149) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | num152)) : (((num151 & 0x7FFFFFFF) > 2139095040 && (num151 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : (((num152 & 0x7FFFFFFF) > 2139095040 && (num152 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : (((num151 & 0x7FFFFFFF) > 2139095040) ? (((num152 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num152)) : (((num152 & 0x7FFFFFFF) > 2139095040) ? (((num151 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num151)) : ((!(num150 < num149)) ? num149 : num150))))))))
			{
				float num153 = targetLowDpi / dpi;
				float num154 = (float)maxHeight / (float)height3;
				float num155 = 1f;
				float num156 = num154;
				uint num157 = (uint)global::System.BitConverter.SingleToInt32Bits(num156);
				uint num158 = (uint)global::System.BitConverter.SingleToInt32Bits(num155);
				if (num153 > ((num156 == num155) ? global::System.BitConverter.Int32BitsToSingle((int)(num157 | num158)) : (((num157 & 0x7FFFFFFF) > 2139095040 && (num157 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num157 | 0x400000)) : (((num158 & 0x7FFFFFFF) > 2139095040 && (num158 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num158 | 0x400000)) : (((num157 & 0x7FFFFFFF) > 2139095040) ? (((num158 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num157 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num158)) : (((num158 & 0x7FFFFFFF) > 2139095040) ? (((num157 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num158 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num157)) : ((!(num156 < num155)) ? num155 : num156)))))))
				{
					float num159 = (float)maxHeight / (float)height3;
					float num160 = 1f;
					float num161 = num159;
					uint num162 = (uint)global::System.BitConverter.SingleToInt32Bits(num161);
					uint num163 = (uint)global::System.BitConverter.SingleToInt32Bits(num160);
					num164 = ((num161 == num160) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | num163)) : (((num162 & 0x7FFFFFFF) > 2139095040 && (num162 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | 0x400000)) : (((num163 & 0x7FFFFFFF) > 2139095040 && (num163 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num163 | 0x400000)) : (((num162 & 0x7FFFFFFF) > 2139095040) ? (((num163 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num163)) : (((num163 & 0x7FFFFFFF) > 2139095040) ? (((num162 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num163 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num162)) : ((!(num161 < num160)) ? num160 : num161))))));
				}
				else
				{
					num164 = targetLowDpi / dpi;
				}
			}
			else
			{
				float num165 = (float)minHeight / (float)height3;
				float num166 = 1f;
				float num167 = num165;
				uint num168 = (uint)global::System.BitConverter.SingleToInt32Bits(num167);
				uint num169 = (uint)global::System.BitConverter.SingleToInt32Bits(num166);
				num164 = ((num167 == num166) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | num169)) : (((num168 & 0x7FFFFFFF) > 2139095040 && (num168 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | 0x400000)) : (((num169 & 0x7FFFFFFF) > 2139095040 && (num169 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num169 | 0x400000)) : (((num168 & 0x7FFFFFFF) > 2139095040) ? (((num169 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num169)) : (((num169 & 0x7FFFFFFF) > 2139095040) ? (((num168 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num169 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num168)) : ((!(num167 < num166)) ? num166 : num167))))));
			}
			long num170;
			if (num164 * (float)width3 == float.PositiveInfinity)
			{
				num170 = 2147483648L;
			}
			else
			{
				float num171 = targetLowDpi / dpi;
				float num172 = (float)minHeight / (float)height3;
				float num173 = 1f;
				float num174 = num172;
				uint num175 = (uint)global::System.BitConverter.SingleToInt32Bits(num174);
				uint num176 = (uint)global::System.BitConverter.SingleToInt32Bits(num173);
				float num188;
				if (!(num171 < ((num174 == num173) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | num176)) : (((num175 & 0x7FFFFFFF) > 2139095040 && (num175 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | 0x400000)) : (((num176 & 0x7FFFFFFF) > 2139095040 && (num176 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num176 | 0x400000)) : (((num175 & 0x7FFFFFFF) > 2139095040) ? (((num176 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num176)) : (((num176 & 0x7FFFFFFF) > 2139095040) ? (((num175 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num176 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num175)) : ((!(num174 < num173)) ? num173 : num174))))))))
				{
					float num177 = targetLowDpi / dpi;
					float num178 = (float)maxHeight / (float)height3;
					float num179 = 1f;
					float num180 = num178;
					uint num181 = (uint)global::System.BitConverter.SingleToInt32Bits(num180);
					uint num182 = (uint)global::System.BitConverter.SingleToInt32Bits(num179);
					if (num177 > ((num180 == num179) ? global::System.BitConverter.Int32BitsToSingle((int)(num181 | num182)) : (((num181 & 0x7FFFFFFF) > 2139095040 && (num181 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num181 | 0x400000)) : (((num182 & 0x7FFFFFFF) > 2139095040 && (num182 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num182 | 0x400000)) : (((num181 & 0x7FFFFFFF) > 2139095040) ? (((num182 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num181 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num182)) : (((num182 & 0x7FFFFFFF) > 2139095040) ? (((num181 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num182 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num181)) : ((!(num180 < num179)) ? num179 : num180)))))))
					{
						float num183 = (float)maxHeight / (float)height3;
						float num184 = 1f;
						float num185 = num183;
						uint num186 = (uint)global::System.BitConverter.SingleToInt32Bits(num185);
						uint num187 = (uint)global::System.BitConverter.SingleToInt32Bits(num184);
						num188 = ((num185 == num184) ? global::System.BitConverter.Int32BitsToSingle((int)(num186 | num187)) : (((num186 & 0x7FFFFFFF) > 2139095040 && (num186 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num186 | 0x400000)) : (((num187 & 0x7FFFFFFF) > 2139095040 && (num187 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num187 | 0x400000)) : (((num186 & 0x7FFFFFFF) > 2139095040) ? (((num187 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num186 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num187)) : (((num187 & 0x7FFFFFFF) > 2139095040) ? (((num186 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num187 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num186)) : ((!(num185 < num184)) ? num184 : num185))))));
					}
					else
					{
						num188 = targetLowDpi / dpi;
					}
				}
				else
				{
					float num189 = (float)minHeight / (float)height3;
					float num190 = 1f;
					float num191 = num189;
					uint num192 = (uint)global::System.BitConverter.SingleToInt32Bits(num191);
					uint num193 = (uint)global::System.BitConverter.SingleToInt32Bits(num190);
					num188 = ((num191 == num190) ? global::System.BitConverter.Int32BitsToSingle((int)(num192 | num193)) : (((num192 & 0x7FFFFFFF) > 2139095040 && (num192 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num192 | 0x400000)) : (((num193 & 0x7FFFFFFF) > 2139095040 && (num193 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num193 | 0x400000)) : (((num192 & 0x7FFFFFFF) > 2139095040) ? (((num193 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num192 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num193)) : (((num193 & 0x7FFFFFFF) > 2139095040) ? (((num192 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num193 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num192)) : ((!(num191 < num190)) ? num190 : num191))))));
				}
				float num194 = num188 * (float)width3;
				num170 = (uint)((num194 == num194) ? ((!(num194 < 2.1474836E+09f)) ? int.MaxValue : ((num194 > -2.1474836E+09f) ? ((int)num194) : int.MinValue)) : 0);
			}
			lowDPISize.height = (int)num146 | (int)((ulong)num170 >> 32);
			LowDPISize = lowDPISize;
			float targetHighDpi = TargetHighDpi;
			float dpi2 = global::UnityEngine.Screen.dpi;
			int minHeight2 = MinHeight;
			int width4 = DefaultSize.width;
			int height4 = DefaultSize.height;
			ScreenSize highDPISize = default;
			float num195 = targetHighDpi / dpi2;
			float num196 = (float)minHeight2 / (float)height4;
			float num197 = 1f;
			float num198 = num196;
			uint num199 = (uint)global::System.BitConverter.SingleToInt32Bits(num198);
			uint num200 = (uint)global::System.BitConverter.SingleToInt32Bits(num197);
			float num206;
			if (!(num195 < ((num198 == num197) ? global::System.BitConverter.Int32BitsToSingle((int)(num199 | num200)) : (((num199 & 0x7FFFFFFF) > 2139095040 && (num199 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num199 | 0x400000)) : (((num200 & 0x7FFFFFFF) > 2139095040 && (num200 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num200 | 0x400000)) : (((num199 & 0x7FFFFFFF) > 2139095040) ? (((num200 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num199 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num200)) : (((num200 & 0x7FFFFFFF) > 2139095040) ? (((num199 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num200 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num199)) : ((!(num198 < num197)) ? num197 : num198))))))))
			{
				float num201 = targetHighDpi / dpi2;
				float num202 = 1f;
				float num203 = num201;
				uint num204 = (uint)global::System.BitConverter.SingleToInt32Bits(num203);
				uint num205 = (uint)global::System.BitConverter.SingleToInt32Bits(num202);
				num206 = ((num203 == num202) ? global::System.BitConverter.Int32BitsToSingle((int)(num204 | num205)) : (((num204 & 0x7FFFFFFF) > 2139095040 && (num204 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num204 | 0x400000)) : (((num205 & 0x7FFFFFFF) > 2139095040 && (num205 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num205 | 0x400000)) : (((num204 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num204 | 0x400000)) : (((num205 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num205 | 0x400000)) : ((!(num203 < num202)) ? num202 : num203))))));
			}
			else
			{
				float num207 = (float)minHeight2 / (float)height4;
				float num208 = 1f;
				float num209 = num207;
				uint num210 = (uint)global::System.BitConverter.SingleToInt32Bits(num209);
				uint num211 = (uint)global::System.BitConverter.SingleToInt32Bits(num208);
				num206 = ((num209 == num208) ? global::System.BitConverter.Int32BitsToSingle((int)(num210 | num211)) : (((num210 & 0x7FFFFFFF) > 2139095040 && (num210 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num210 | 0x400000)) : (((num211 & 0x7FFFFFFF) > 2139095040 && (num211 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num211 | 0x400000)) : (((num210 & 0x7FFFFFFF) > 2139095040) ? (((num211 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num210 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num211)) : (((num211 & 0x7FFFFFFF) > 2139095040) ? (((num210 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num211 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num210)) : ((!(num209 < num208)) ? num208 : num209))))));
			}
			long num212;
			if (num206 * (float)height4 == float.PositiveInfinity)
			{
				num212 = long.MinValue;
			}
			else
			{
				float num213 = targetHighDpi / dpi2;
				float num214 = (float)minHeight2 / (float)height4;
				float num215 = 1f;
				float num216 = num214;
				uint num217 = (uint)global::System.BitConverter.SingleToInt32Bits(num216);
				uint num218 = (uint)global::System.BitConverter.SingleToInt32Bits(num215);
				float num224;
				if (!(num213 < ((num216 == num215) ? global::System.BitConverter.Int32BitsToSingle((int)(num217 | num218)) : (((num217 & 0x7FFFFFFF) > 2139095040 && (num217 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num217 | 0x400000)) : (((num218 & 0x7FFFFFFF) > 2139095040 && (num218 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num218 | 0x400000)) : (((num217 & 0x7FFFFFFF) > 2139095040) ? (((num218 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num217 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num218)) : (((num218 & 0x7FFFFFFF) > 2139095040) ? (((num217 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num218 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num217)) : ((!(num216 < num215)) ? num215 : num216))))))))
				{
					float num219 = targetHighDpi / dpi2;
					float num220 = 1f;
					float num221 = num219;
					uint num222 = (uint)global::System.BitConverter.SingleToInt32Bits(num221);
					uint num223 = (uint)global::System.BitConverter.SingleToInt32Bits(num220);
					num224 = ((num221 == num220) ? global::System.BitConverter.Int32BitsToSingle((int)(num222 | num223)) : (((num222 & 0x7FFFFFFF) > 2139095040 && (num222 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num222 | 0x400000)) : (((num223 & 0x7FFFFFFF) > 2139095040 && (num223 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num223 | 0x400000)) : (((num222 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num222 | 0x400000)) : (((num223 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num223 | 0x400000)) : ((!(num221 < num220)) ? num220 : num221))))));
				}
				else
				{
					float num225 = (float)minHeight2 / (float)height4;
					float num226 = 1f;
					float num227 = num225;
					uint num228 = (uint)global::System.BitConverter.SingleToInt32Bits(num227);
					uint num229 = (uint)global::System.BitConverter.SingleToInt32Bits(num226);
					num224 = ((num227 == num226) ? global::System.BitConverter.Int32BitsToSingle((int)(num228 | num229)) : (((num228 & 0x7FFFFFFF) > 2139095040 && (num228 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num228 | 0x400000)) : (((num229 & 0x7FFFFFFF) > 2139095040 && (num229 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num229 | 0x400000)) : (((num228 & 0x7FFFFFFF) > 2139095040) ? (((num229 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num228 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num229)) : (((num229 & 0x7FFFFFFF) > 2139095040) ? (((num228 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num229 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num228)) : ((!(num227 < num226)) ? num226 : num227))))));
				}
				float num230 = num224 * (float)height4;
				num212 = (long)((ulong)(uint)((num230 == num230) ? ((!(num230 < 2.1474836E+09f)) ? int.MaxValue : ((num230 > -2.1474836E+09f) ? ((int)num230) : int.MinValue)) : 0) << 32);
			}
			uint num231 = (uint)(num212 & 0xFFFFFFFFL);
			float num232 = targetHighDpi / dpi2;
			float num233 = (float)minHeight2 / (float)height4;
			float num234 = 1f;
			float num235 = num233;
			uint num236 = (uint)global::System.BitConverter.SingleToInt32Bits(num235);
			uint num237 = (uint)global::System.BitConverter.SingleToInt32Bits(num234);
			float num243;
			if (!(num232 < ((num235 == num234) ? global::System.BitConverter.Int32BitsToSingle((int)(num236 | num237)) : (((num236 & 0x7FFFFFFF) > 2139095040 && (num236 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num236 | 0x400000)) : (((num237 & 0x7FFFFFFF) > 2139095040 && (num237 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num237 | 0x400000)) : (((num236 & 0x7FFFFFFF) > 2139095040) ? (((num237 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num236 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num237)) : (((num237 & 0x7FFFFFFF) > 2139095040) ? (((num236 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num237 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num236)) : ((!(num235 < num234)) ? num234 : num235))))))))
			{
				float num238 = targetHighDpi / dpi2;
				float num239 = 1f;
				float num240 = num238;
				uint num241 = (uint)global::System.BitConverter.SingleToInt32Bits(num240);
				uint num242 = (uint)global::System.BitConverter.SingleToInt32Bits(num239);
				num243 = ((num240 == num239) ? global::System.BitConverter.Int32BitsToSingle((int)(num241 | num242)) : (((num241 & 0x7FFFFFFF) > 2139095040 && (num241 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num241 | 0x400000)) : (((num242 & 0x7FFFFFFF) > 2139095040 && (num242 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num242 | 0x400000)) : (((num241 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num241 | 0x400000)) : (((num242 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num242 | 0x400000)) : ((!(num240 < num239)) ? num239 : num240))))));
			}
			else
			{
				float num244 = (float)minHeight2 / (float)height4;
				float num245 = 1f;
				float num246 = num244;
				uint num247 = (uint)global::System.BitConverter.SingleToInt32Bits(num246);
				uint num248 = (uint)global::System.BitConverter.SingleToInt32Bits(num245);
				num243 = ((num246 == num245) ? global::System.BitConverter.Int32BitsToSingle((int)(num247 | num248)) : (((num247 & 0x7FFFFFFF) > 2139095040 && (num247 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num247 | 0x400000)) : (((num248 & 0x7FFFFFFF) > 2139095040 && (num248 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num248 | 0x400000)) : (((num247 & 0x7FFFFFFF) > 2139095040) ? (((num248 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num247 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num248)) : (((num248 & 0x7FFFFFFF) > 2139095040) ? (((num247 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num248 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num247)) : ((!(num246 < num245)) ? num245 : num246))))));
			}
			long num249;
			if (num243 * (float)width4 == float.PositiveInfinity)
			{
				num249 = 2147483648L;
			}
			else
			{
				float num250 = targetHighDpi / dpi2;
				float num251 = (float)minHeight2 / (float)height4;
				float num252 = 1f;
				float num253 = num251;
				uint num254 = (uint)global::System.BitConverter.SingleToInt32Bits(num253);
				uint num255 = (uint)global::System.BitConverter.SingleToInt32Bits(num252);
				float num261;
				if (!(num250 < ((num253 == num252) ? global::System.BitConverter.Int32BitsToSingle((int)(num254 | num255)) : (((num254 & 0x7FFFFFFF) > 2139095040 && (num254 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num254 | 0x400000)) : (((num255 & 0x7FFFFFFF) > 2139095040 && (num255 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num255 | 0x400000)) : (((num254 & 0x7FFFFFFF) > 2139095040) ? (((num255 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num254 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num255)) : (((num255 & 0x7FFFFFFF) > 2139095040) ? (((num254 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num255 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num254)) : ((!(num253 < num252)) ? num252 : num253))))))))
				{
					float num256 = targetHighDpi / dpi2;
					float num257 = 1f;
					float num258 = num256;
					uint num259 = (uint)global::System.BitConverter.SingleToInt32Bits(num258);
					uint num260 = (uint)global::System.BitConverter.SingleToInt32Bits(num257);
					num261 = ((num258 == num257) ? global::System.BitConverter.Int32BitsToSingle((int)(num259 | num260)) : (((num259 & 0x7FFFFFFF) > 2139095040 && (num259 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num259 | 0x400000)) : (((num260 & 0x7FFFFFFF) > 2139095040 && (num260 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num260 | 0x400000)) : (((num259 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num259 | 0x400000)) : (((num260 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num260 | 0x400000)) : ((!(num258 < num257)) ? num257 : num258))))));
				}
				else
				{
					float num262 = (float)minHeight2 / (float)height4;
					float num263 = 1f;
					float num264 = num262;
					uint num265 = (uint)global::System.BitConverter.SingleToInt32Bits(num264);
					uint num266 = (uint)global::System.BitConverter.SingleToInt32Bits(num263);
					num261 = ((num264 == num263) ? global::System.BitConverter.Int32BitsToSingle((int)(num265 | num266)) : (((num265 & 0x7FFFFFFF) > 2139095040 && (num265 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num265 | 0x400000)) : (((num266 & 0x7FFFFFFF) > 2139095040 && (num266 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num266 | 0x400000)) : (((num265 & 0x7FFFFFFF) > 2139095040) ? (((num266 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num265 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num266)) : (((num266 & 0x7FFFFFFF) > 2139095040) ? (((num265 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num266 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num265)) : ((!(num264 < num263)) ? num263 : num264))))));
				}
				float num267 = num261 * (float)width4;
				num249 = (uint)((num267 == num267) ? ((!(num267 < 2.1474836E+09f)) ? int.MaxValue : ((num267 > -2.1474836E+09f) ? ((int)num267) : int.MinValue)) : 0);
			}
			highDPISize.width = (int)num231 | (int)(num249 & 0xFFFFFFFFL);
			float num268 = targetHighDpi / dpi2;
			float num269 = (float)minHeight2 / (float)height4;
			float num270 = 1f;
			float num271 = num269;
			uint num272 = (uint)global::System.BitConverter.SingleToInt32Bits(num271);
			uint num273 = (uint)global::System.BitConverter.SingleToInt32Bits(num270);
			float num279;
			if (!(num268 < ((num271 == num270) ? global::System.BitConverter.Int32BitsToSingle((int)(num272 | num273)) : (((num272 & 0x7FFFFFFF) > 2139095040 && (num272 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num272 | 0x400000)) : (((num273 & 0x7FFFFFFF) > 2139095040 && (num273 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num273 | 0x400000)) : (((num272 & 0x7FFFFFFF) > 2139095040) ? (((num273 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num272 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num273)) : (((num273 & 0x7FFFFFFF) > 2139095040) ? (((num272 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num273 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num272)) : ((!(num271 < num270)) ? num270 : num271))))))))
			{
				float num274 = targetHighDpi / dpi2;
				float num275 = 1f;
				float num276 = num274;
				uint num277 = (uint)global::System.BitConverter.SingleToInt32Bits(num276);
				uint num278 = (uint)global::System.BitConverter.SingleToInt32Bits(num275);
				num279 = ((num276 == num275) ? global::System.BitConverter.Int32BitsToSingle((int)(num277 | num278)) : (((num277 & 0x7FFFFFFF) > 2139095040 && (num277 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num277 | 0x400000)) : (((num278 & 0x7FFFFFFF) > 2139095040 && (num278 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num278 | 0x400000)) : (((num277 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num277 | 0x400000)) : (((num278 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num278 | 0x400000)) : ((!(num276 < num275)) ? num275 : num276))))));
			}
			else
			{
				float num280 = (float)minHeight2 / (float)height4;
				float num281 = 1f;
				float num282 = num280;
				uint num283 = (uint)global::System.BitConverter.SingleToInt32Bits(num282);
				uint num284 = (uint)global::System.BitConverter.SingleToInt32Bits(num281);
				num279 = ((num282 == num281) ? global::System.BitConverter.Int32BitsToSingle((int)(num283 | num284)) : (((num283 & 0x7FFFFFFF) > 2139095040 && (num283 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num283 | 0x400000)) : (((num284 & 0x7FFFFFFF) > 2139095040 && (num284 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num284 | 0x400000)) : (((num283 & 0x7FFFFFFF) > 2139095040) ? (((num284 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num283 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num284)) : (((num284 & 0x7FFFFFFF) > 2139095040) ? (((num283 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num284 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num283)) : ((!(num282 < num281)) ? num281 : num282))))));
			}
			long num285;
			if (num279 * (float)height4 == float.PositiveInfinity)
			{
				num285 = long.MinValue;
			}
			else
			{
				float num286 = targetHighDpi / dpi2;
				float num287 = (float)minHeight2 / (float)height4;
				float num288 = 1f;
				float num289 = num287;
				uint num290 = (uint)global::System.BitConverter.SingleToInt32Bits(num289);
				uint num291 = (uint)global::System.BitConverter.SingleToInt32Bits(num288);
				float num297;
				if (!(num286 < ((num289 == num288) ? global::System.BitConverter.Int32BitsToSingle((int)(num290 | num291)) : (((num290 & 0x7FFFFFFF) > 2139095040 && (num290 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num290 | 0x400000)) : (((num291 & 0x7FFFFFFF) > 2139095040 && (num291 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num291 | 0x400000)) : (((num290 & 0x7FFFFFFF) > 2139095040) ? (((num291 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num290 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num291)) : (((num291 & 0x7FFFFFFF) > 2139095040) ? (((num290 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num291 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num290)) : ((!(num289 < num288)) ? num288 : num289))))))))
				{
					float num292 = targetHighDpi / dpi2;
					float num293 = 1f;
					float num294 = num292;
					uint num295 = (uint)global::System.BitConverter.SingleToInt32Bits(num294);
					uint num296 = (uint)global::System.BitConverter.SingleToInt32Bits(num293);
					num297 = ((num294 == num293) ? global::System.BitConverter.Int32BitsToSingle((int)(num295 | num296)) : (((num295 & 0x7FFFFFFF) > 2139095040 && (num295 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num295 | 0x400000)) : (((num296 & 0x7FFFFFFF) > 2139095040 && (num296 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num296 | 0x400000)) : (((num295 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num295 | 0x400000)) : (((num296 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num296 | 0x400000)) : ((!(num294 < num293)) ? num293 : num294))))));
				}
				else
				{
					float num298 = (float)minHeight2 / (float)height4;
					float num299 = 1f;
					float num300 = num298;
					uint num301 = (uint)global::System.BitConverter.SingleToInt32Bits(num300);
					uint num302 = (uint)global::System.BitConverter.SingleToInt32Bits(num299);
					num297 = ((num300 == num299) ? global::System.BitConverter.Int32BitsToSingle((int)(num301 | num302)) : (((num301 & 0x7FFFFFFF) > 2139095040 && (num301 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num301 | 0x400000)) : (((num302 & 0x7FFFFFFF) > 2139095040 && (num302 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num302 | 0x400000)) : (((num301 & 0x7FFFFFFF) > 2139095040) ? (((num302 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num301 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num302)) : (((num302 & 0x7FFFFFFF) > 2139095040) ? (((num301 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num302 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num301)) : ((!(num300 < num299)) ? num299 : num300))))));
				}
				float num303 = num297 * (float)height4;
				num285 = (long)((ulong)(uint)((num303 == num303) ? ((!(num303 < 2.1474836E+09f)) ? int.MaxValue : ((num303 > -2.1474836E+09f) ? ((int)num303) : int.MinValue)) : 0) << 32);
			}
			uint num304 = (uint)((ulong)num285 >> 32);
			float num305 = targetHighDpi / dpi2;
			float num306 = (float)minHeight2 / (float)height4;
			float num307 = 1f;
			float num308 = num306;
			uint num309 = (uint)global::System.BitConverter.SingleToInt32Bits(num308);
			uint num310 = (uint)global::System.BitConverter.SingleToInt32Bits(num307);
			float num316;
			if (!(num305 < ((num308 == num307) ? global::System.BitConverter.Int32BitsToSingle((int)(num309 | num310)) : (((num309 & 0x7FFFFFFF) > 2139095040 && (num309 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num309 | 0x400000)) : (((num310 & 0x7FFFFFFF) > 2139095040 && (num310 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num310 | 0x400000)) : (((num309 & 0x7FFFFFFF) > 2139095040) ? (((num310 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num309 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num310)) : (((num310 & 0x7FFFFFFF) > 2139095040) ? (((num309 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num310 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num309)) : ((!(num308 < num307)) ? num307 : num308))))))))
			{
				float num311 = targetHighDpi / dpi2;
				float num312 = 1f;
				float num313 = num311;
				uint num314 = (uint)global::System.BitConverter.SingleToInt32Bits(num313);
				uint num315 = (uint)global::System.BitConverter.SingleToInt32Bits(num312);
				num316 = ((num313 == num312) ? global::System.BitConverter.Int32BitsToSingle((int)(num314 | num315)) : (((num314 & 0x7FFFFFFF) > 2139095040 && (num314 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num314 | 0x400000)) : (((num315 & 0x7FFFFFFF) > 2139095040 && (num315 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num315 | 0x400000)) : (((num314 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num314 | 0x400000)) : (((num315 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num315 | 0x400000)) : ((!(num313 < num312)) ? num312 : num313))))));
			}
			else
			{
				float num317 = (float)minHeight2 / (float)height4;
				float num318 = 1f;
				float num319 = num317;
				uint num320 = (uint)global::System.BitConverter.SingleToInt32Bits(num319);
				uint num321 = (uint)global::System.BitConverter.SingleToInt32Bits(num318);
				num316 = ((num319 == num318) ? global::System.BitConverter.Int32BitsToSingle((int)(num320 | num321)) : (((num320 & 0x7FFFFFFF) > 2139095040 && (num320 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num320 | 0x400000)) : (((num321 & 0x7FFFFFFF) > 2139095040 && (num321 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num321 | 0x400000)) : (((num320 & 0x7FFFFFFF) > 2139095040) ? (((num321 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num320 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num321)) : (((num321 & 0x7FFFFFFF) > 2139095040) ? (((num320 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num321 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num320)) : ((!(num319 < num318)) ? num318 : num319))))));
			}
			long num322;
			if (num316 * (float)width4 == float.PositiveInfinity)
			{
				num322 = 2147483648L;
			}
			else
			{
				float num323 = targetHighDpi / dpi2;
				float num324 = (float)minHeight2 / (float)height4;
				float num325 = 1f;
				float num326 = num324;
				uint num327 = (uint)global::System.BitConverter.SingleToInt32Bits(num326);
				uint num328 = (uint)global::System.BitConverter.SingleToInt32Bits(num325);
				float num334;
				if (!(num323 < ((num326 == num325) ? global::System.BitConverter.Int32BitsToSingle((int)(num327 | num328)) : (((num327 & 0x7FFFFFFF) > 2139095040 && (num327 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num327 | 0x400000)) : (((num328 & 0x7FFFFFFF) > 2139095040 && (num328 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num328 | 0x400000)) : (((num327 & 0x7FFFFFFF) > 2139095040) ? (((num328 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num327 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num328)) : (((num328 & 0x7FFFFFFF) > 2139095040) ? (((num327 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num328 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num327)) : ((!(num326 < num325)) ? num325 : num326))))))))
				{
					float num329 = targetHighDpi / dpi2;
					float num330 = 1f;
					float num331 = num329;
					uint num332 = (uint)global::System.BitConverter.SingleToInt32Bits(num331);
					uint num333 = (uint)global::System.BitConverter.SingleToInt32Bits(num330);
					num334 = ((num331 == num330) ? global::System.BitConverter.Int32BitsToSingle((int)(num332 | num333)) : (((num332 & 0x7FFFFFFF) > 2139095040 && (num332 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num332 | 0x400000)) : (((num333 & 0x7FFFFFFF) > 2139095040 && (num333 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num333 | 0x400000)) : (((num332 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num332 | 0x400000)) : (((num333 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num333 | 0x400000)) : ((!(num331 < num330)) ? num330 : num331))))));
				}
				else
				{
					float num335 = (float)minHeight2 / (float)height4;
					float num336 = 1f;
					float num337 = num335;
					uint num338 = (uint)global::System.BitConverter.SingleToInt32Bits(num337);
					uint num339 = (uint)global::System.BitConverter.SingleToInt32Bits(num336);
					num334 = ((num337 == num336) ? global::System.BitConverter.Int32BitsToSingle((int)(num338 | num339)) : (((num338 & 0x7FFFFFFF) > 2139095040 && (num338 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num338 | 0x400000)) : (((num339 & 0x7FFFFFFF) > 2139095040 && (num339 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num339 | 0x400000)) : (((num338 & 0x7FFFFFFF) > 2139095040) ? (((num339 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num338 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num339)) : (((num339 & 0x7FFFFFFF) > 2139095040) ? (((num338 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num339 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num338)) : ((!(num337 < num336)) ? num336 : num337))))));
				}
				float num340 = num334 * (float)width4;
				num322 = (uint)((num340 == num340) ? ((!(num340 < 2.1474836E+09f)) ? int.MaxValue : ((num340 > -2.1474836E+09f) ? ((int)num340) : int.MinValue)) : 0);
			}
			highDPISize.height = (int)num304 | (int)((ulong)num322 >> 32);
			HighDPISize = highDPISize;
			int minHeightForIngame3DMV = MinHeightForIngame3DMV;
			int maxHeightForIngame3DMV = MaxHeightForIngame3DMV;
			int width5 = DefaultSize.width;
			int height5 = DefaultSize.height;
			float targetLowRenderingScaleForIngame3DMV = TargetLowRenderingScaleForIngame3DMV;
			ScreenSize lowDPISizeForIngame3DMV = default;
			float num341 = (float)minHeightForIngame3DMV / (float)height5;
			float num342 = 1f;
			float num343 = num341;
			uint num344 = (uint)global::System.BitConverter.SingleToInt32Bits(num343);
			uint num345 = (uint)global::System.BitConverter.SingleToInt32Bits(num342);
			float num356;
			if (!(targetLowRenderingScaleForIngame3DMV < ((num343 == num342) ? global::System.BitConverter.Int32BitsToSingle((int)(num344 | num345)) : (((num344 & 0x7FFFFFFF) > 2139095040 && (num344 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num344 | 0x400000)) : (((num345 & 0x7FFFFFFF) > 2139095040 && (num345 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num345 | 0x400000)) : (((num344 & 0x7FFFFFFF) > 2139095040) ? (((num345 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num344 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num345)) : (((num345 & 0x7FFFFFFF) > 2139095040) ? (((num344 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num345 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num344)) : ((!(num343 < num342)) ? num342 : num343))))))))
			{
				float num346 = (float)maxHeightForIngame3DMV / (float)height5;
				float num347 = 1f;
				float num348 = num346;
				uint num349 = (uint)global::System.BitConverter.SingleToInt32Bits(num348);
				uint num350 = (uint)global::System.BitConverter.SingleToInt32Bits(num347);
				if (targetLowRenderingScaleForIngame3DMV > ((num348 == num347) ? global::System.BitConverter.Int32BitsToSingle((int)(num349 | num350)) : (((num349 & 0x7FFFFFFF) > 2139095040 && (num349 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num349 | 0x400000)) : (((num350 & 0x7FFFFFFF) > 2139095040 && (num350 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num350 | 0x400000)) : (((num349 & 0x7FFFFFFF) > 2139095040) ? (((num350 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num349 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num350)) : (((num350 & 0x7FFFFFFF) > 2139095040) ? (((num349 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num350 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num349)) : ((!(num348 < num347)) ? num347 : num348)))))))
				{
					float num351 = (float)maxHeightForIngame3DMV / (float)height5;
					float num352 = 1f;
					float num353 = num351;
					uint num354 = (uint)global::System.BitConverter.SingleToInt32Bits(num353);
					uint num355 = (uint)global::System.BitConverter.SingleToInt32Bits(num352);
					num356 = ((num353 == num352) ? global::System.BitConverter.Int32BitsToSingle((int)(num354 | num355)) : (((num354 & 0x7FFFFFFF) > 2139095040 && (num354 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num354 | 0x400000)) : (((num355 & 0x7FFFFFFF) > 2139095040 && (num355 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num355 | 0x400000)) : (((num354 & 0x7FFFFFFF) > 2139095040) ? (((num355 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num354 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num355)) : (((num355 & 0x7FFFFFFF) > 2139095040) ? (((num354 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num355 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num354)) : ((!(num353 < num352)) ? num352 : num353))))));
				}
				else
				{
					num356 = targetLowRenderingScaleForIngame3DMV;
				}
			}
			else
			{
				float num357 = (float)minHeightForIngame3DMV / (float)height5;
				float num358 = 1f;
				float num359 = num357;
				uint num360 = (uint)global::System.BitConverter.SingleToInt32Bits(num359);
				uint num361 = (uint)global::System.BitConverter.SingleToInt32Bits(num358);
				num356 = ((num359 == num358) ? global::System.BitConverter.Int32BitsToSingle((int)(num360 | num361)) : (((num360 & 0x7FFFFFFF) > 2139095040 && (num360 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num360 | 0x400000)) : (((num361 & 0x7FFFFFFF) > 2139095040 && (num361 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num361 | 0x400000)) : (((num360 & 0x7FFFFFFF) > 2139095040) ? (((num361 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num360 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num361)) : (((num361 & 0x7FFFFFFF) > 2139095040) ? (((num360 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num361 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num360)) : ((!(num359 < num358)) ? num358 : num359))))));
			}
			long num362;
			if (num356 * (float)height5 == float.PositiveInfinity)
			{
				num362 = long.MinValue;
			}
			else
			{
				float num363 = (float)minHeightForIngame3DMV / (float)height5;
				float num364 = 1f;
				float num365 = num363;
				uint num366 = (uint)global::System.BitConverter.SingleToInt32Bits(num365);
				uint num367 = (uint)global::System.BitConverter.SingleToInt32Bits(num364);
				float num378;
				if (!(targetLowRenderingScaleForIngame3DMV < ((num365 == num364) ? global::System.BitConverter.Int32BitsToSingle((int)(num366 | num367)) : (((num366 & 0x7FFFFFFF) > 2139095040 && (num366 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num366 | 0x400000)) : (((num367 & 0x7FFFFFFF) > 2139095040 && (num367 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num367 | 0x400000)) : (((num366 & 0x7FFFFFFF) > 2139095040) ? (((num367 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num366 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num367)) : (((num367 & 0x7FFFFFFF) > 2139095040) ? (((num366 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num367 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num366)) : ((!(num365 < num364)) ? num364 : num365))))))))
				{
					float num368 = (float)maxHeightForIngame3DMV / (float)height5;
					float num369 = 1f;
					float num370 = num368;
					uint num371 = (uint)global::System.BitConverter.SingleToInt32Bits(num370);
					uint num372 = (uint)global::System.BitConverter.SingleToInt32Bits(num369);
					if (targetLowRenderingScaleForIngame3DMV > ((num370 == num369) ? global::System.BitConverter.Int32BitsToSingle((int)(num371 | num372)) : (((num371 & 0x7FFFFFFF) > 2139095040 && (num371 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num371 | 0x400000)) : (((num372 & 0x7FFFFFFF) > 2139095040 && (num372 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num372 | 0x400000)) : (((num371 & 0x7FFFFFFF) > 2139095040) ? (((num372 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num371 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num372)) : (((num372 & 0x7FFFFFFF) > 2139095040) ? (((num371 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num372 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num371)) : ((!(num370 < num369)) ? num369 : num370)))))))
					{
						float num373 = (float)maxHeightForIngame3DMV / (float)height5;
						float num374 = 1f;
						float num375 = num373;
						uint num376 = (uint)global::System.BitConverter.SingleToInt32Bits(num375);
						uint num377 = (uint)global::System.BitConverter.SingleToInt32Bits(num374);
						num378 = ((num375 == num374) ? global::System.BitConverter.Int32BitsToSingle((int)(num376 | num377)) : (((num376 & 0x7FFFFFFF) > 2139095040 && (num376 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num376 | 0x400000)) : (((num377 & 0x7FFFFFFF) > 2139095040 && (num377 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num377 | 0x400000)) : (((num376 & 0x7FFFFFFF) > 2139095040) ? (((num377 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num376 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num377)) : (((num377 & 0x7FFFFFFF) > 2139095040) ? (((num376 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num377 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num376)) : ((!(num375 < num374)) ? num374 : num375))))));
					}
					else
					{
						num378 = targetLowRenderingScaleForIngame3DMV;
					}
				}
				else
				{
					float num379 = (float)minHeightForIngame3DMV / (float)height5;
					float num380 = 1f;
					float num381 = num379;
					uint num382 = (uint)global::System.BitConverter.SingleToInt32Bits(num381);
					uint num383 = (uint)global::System.BitConverter.SingleToInt32Bits(num380);
					num378 = ((num381 == num380) ? global::System.BitConverter.Int32BitsToSingle((int)(num382 | num383)) : (((num382 & 0x7FFFFFFF) > 2139095040 && (num382 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num382 | 0x400000)) : (((num383 & 0x7FFFFFFF) > 2139095040 && (num383 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num383 | 0x400000)) : (((num382 & 0x7FFFFFFF) > 2139095040) ? (((num383 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num382 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num383)) : (((num383 & 0x7FFFFFFF) > 2139095040) ? (((num382 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num383 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num382)) : ((!(num381 < num380)) ? num380 : num381))))));
				}
				float num384 = num378 * (float)height5;
				num362 = (long)((ulong)(uint)((num384 == num384) ? ((!(num384 < 2.1474836E+09f)) ? int.MaxValue : ((num384 > -2.1474836E+09f) ? ((int)num384) : int.MinValue)) : 0) << 32);
			}
			uint num385 = (uint)(num362 & 0xFFFFFFFFL);
			float num386 = (float)minHeightForIngame3DMV / (float)height5;
			float num387 = 1f;
			float num388 = num386;
			uint num389 = (uint)global::System.BitConverter.SingleToInt32Bits(num388);
			uint num390 = (uint)global::System.BitConverter.SingleToInt32Bits(num387);
			float num401;
			if (!(targetLowRenderingScaleForIngame3DMV < ((num388 == num387) ? global::System.BitConverter.Int32BitsToSingle((int)(num389 | num390)) : (((num389 & 0x7FFFFFFF) > 2139095040 && (num389 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num389 | 0x400000)) : (((num390 & 0x7FFFFFFF) > 2139095040 && (num390 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num390 | 0x400000)) : (((num389 & 0x7FFFFFFF) > 2139095040) ? (((num390 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num389 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num390)) : (((num390 & 0x7FFFFFFF) > 2139095040) ? (((num389 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num390 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num389)) : ((!(num388 < num387)) ? num387 : num388))))))))
			{
				float num391 = (float)maxHeightForIngame3DMV / (float)height5;
				float num392 = 1f;
				float num393 = num391;
				uint num394 = (uint)global::System.BitConverter.SingleToInt32Bits(num393);
				uint num395 = (uint)global::System.BitConverter.SingleToInt32Bits(num392);
				if (targetLowRenderingScaleForIngame3DMV > ((num393 == num392) ? global::System.BitConverter.Int32BitsToSingle((int)(num394 | num395)) : (((num394 & 0x7FFFFFFF) > 2139095040 && (num394 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num394 | 0x400000)) : (((num395 & 0x7FFFFFFF) > 2139095040 && (num395 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num395 | 0x400000)) : (((num394 & 0x7FFFFFFF) > 2139095040) ? (((num395 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num394 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num395)) : (((num395 & 0x7FFFFFFF) > 2139095040) ? (((num394 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num395 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num394)) : ((!(num393 < num392)) ? num392 : num393)))))))
				{
					float num396 = (float)maxHeightForIngame3DMV / (float)height5;
					float num397 = 1f;
					float num398 = num396;
					uint num399 = (uint)global::System.BitConverter.SingleToInt32Bits(num398);
					uint num400 = (uint)global::System.BitConverter.SingleToInt32Bits(num397);
					num401 = ((num398 == num397) ? global::System.BitConverter.Int32BitsToSingle((int)(num399 | num400)) : (((num399 & 0x7FFFFFFF) > 2139095040 && (num399 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num399 | 0x400000)) : (((num400 & 0x7FFFFFFF) > 2139095040 && (num400 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num400 | 0x400000)) : (((num399 & 0x7FFFFFFF) > 2139095040) ? (((num400 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num399 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num400)) : (((num400 & 0x7FFFFFFF) > 2139095040) ? (((num399 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num400 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num399)) : ((!(num398 < num397)) ? num397 : num398))))));
				}
				else
				{
					num401 = targetLowRenderingScaleForIngame3DMV;
				}
			}
			else
			{
				float num402 = (float)minHeightForIngame3DMV / (float)height5;
				float num403 = 1f;
				float num404 = num402;
				uint num405 = (uint)global::System.BitConverter.SingleToInt32Bits(num404);
				uint num406 = (uint)global::System.BitConverter.SingleToInt32Bits(num403);
				num401 = ((num404 == num403) ? global::System.BitConverter.Int32BitsToSingle((int)(num405 | num406)) : (((num405 & 0x7FFFFFFF) > 2139095040 && (num405 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num405 | 0x400000)) : (((num406 & 0x7FFFFFFF) > 2139095040 && (num406 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num406 | 0x400000)) : (((num405 & 0x7FFFFFFF) > 2139095040) ? (((num406 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num405 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num406)) : (((num406 & 0x7FFFFFFF) > 2139095040) ? (((num405 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num406 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num405)) : ((!(num404 < num403)) ? num403 : num404))))));
			}
			long num407;
			if (num401 * (float)width5 == float.PositiveInfinity)
			{
				num407 = 2147483648L;
			}
			else
			{
				float num408 = (float)minHeightForIngame3DMV / (float)height5;
				float num409 = 1f;
				float num410 = num408;
				uint num411 = (uint)global::System.BitConverter.SingleToInt32Bits(num410);
				uint num412 = (uint)global::System.BitConverter.SingleToInt32Bits(num409);
				float num423;
				if (!(targetLowRenderingScaleForIngame3DMV < ((num410 == num409) ? global::System.BitConverter.Int32BitsToSingle((int)(num411 | num412)) : (((num411 & 0x7FFFFFFF) > 2139095040 && (num411 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num411 | 0x400000)) : (((num412 & 0x7FFFFFFF) > 2139095040 && (num412 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num412 | 0x400000)) : (((num411 & 0x7FFFFFFF) > 2139095040) ? (((num412 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num411 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num412)) : (((num412 & 0x7FFFFFFF) > 2139095040) ? (((num411 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num412 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num411)) : ((!(num410 < num409)) ? num409 : num410))))))))
				{
					float num413 = (float)maxHeightForIngame3DMV / (float)height5;
					float num414 = 1f;
					float num415 = num413;
					uint num416 = (uint)global::System.BitConverter.SingleToInt32Bits(num415);
					uint num417 = (uint)global::System.BitConverter.SingleToInt32Bits(num414);
					if (targetLowRenderingScaleForIngame3DMV > ((num415 == num414) ? global::System.BitConverter.Int32BitsToSingle((int)(num416 | num417)) : (((num416 & 0x7FFFFFFF) > 2139095040 && (num416 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num416 | 0x400000)) : (((num417 & 0x7FFFFFFF) > 2139095040 && (num417 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num417 | 0x400000)) : (((num416 & 0x7FFFFFFF) > 2139095040) ? (((num417 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num416 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num417)) : (((num417 & 0x7FFFFFFF) > 2139095040) ? (((num416 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num417 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num416)) : ((!(num415 < num414)) ? num414 : num415)))))))
					{
						float num418 = (float)maxHeightForIngame3DMV / (float)height5;
						float num419 = 1f;
						float num420 = num418;
						uint num421 = (uint)global::System.BitConverter.SingleToInt32Bits(num420);
						uint num422 = (uint)global::System.BitConverter.SingleToInt32Bits(num419);
						num423 = ((num420 == num419) ? global::System.BitConverter.Int32BitsToSingle((int)(num421 | num422)) : (((num421 & 0x7FFFFFFF) > 2139095040 && (num421 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num421 | 0x400000)) : (((num422 & 0x7FFFFFFF) > 2139095040 && (num422 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num422 | 0x400000)) : (((num421 & 0x7FFFFFFF) > 2139095040) ? (((num422 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num421 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num422)) : (((num422 & 0x7FFFFFFF) > 2139095040) ? (((num421 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num422 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num421)) : ((!(num420 < num419)) ? num419 : num420))))));
					}
					else
					{
						num423 = targetLowRenderingScaleForIngame3DMV;
					}
				}
				else
				{
					float num424 = (float)minHeightForIngame3DMV / (float)height5;
					float num425 = 1f;
					float num426 = num424;
					uint num427 = (uint)global::System.BitConverter.SingleToInt32Bits(num426);
					uint num428 = (uint)global::System.BitConverter.SingleToInt32Bits(num425);
					num423 = ((num426 == num425) ? global::System.BitConverter.Int32BitsToSingle((int)(num427 | num428)) : (((num427 & 0x7FFFFFFF) > 2139095040 && (num427 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num427 | 0x400000)) : (((num428 & 0x7FFFFFFF) > 2139095040 && (num428 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num428 | 0x400000)) : (((num427 & 0x7FFFFFFF) > 2139095040) ? (((num428 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num427 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num428)) : (((num428 & 0x7FFFFFFF) > 2139095040) ? (((num427 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num428 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num427)) : ((!(num426 < num425)) ? num425 : num426))))));
				}
				float num429 = num423 * (float)width5;
				num407 = (uint)((num429 == num429) ? ((!(num429 < 2.1474836E+09f)) ? int.MaxValue : ((num429 > -2.1474836E+09f) ? ((int)num429) : int.MinValue)) : 0);
			}
			lowDPISizeForIngame3DMV.width = (int)num385 | (int)(num407 & 0xFFFFFFFFL);
			float num430 = (float)minHeightForIngame3DMV / (float)height5;
			float num431 = 1f;
			float num432 = num430;
			uint num433 = (uint)global::System.BitConverter.SingleToInt32Bits(num432);
			uint num434 = (uint)global::System.BitConverter.SingleToInt32Bits(num431);
			float num445;
			if (!(targetLowRenderingScaleForIngame3DMV < ((num432 == num431) ? global::System.BitConverter.Int32BitsToSingle((int)(num433 | num434)) : (((num433 & 0x7FFFFFFF) > 2139095040 && (num433 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num433 | 0x400000)) : (((num434 & 0x7FFFFFFF) > 2139095040 && (num434 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num434 | 0x400000)) : (((num433 & 0x7FFFFFFF) > 2139095040) ? (((num434 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num433 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num434)) : (((num434 & 0x7FFFFFFF) > 2139095040) ? (((num433 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num434 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num433)) : ((!(num432 < num431)) ? num431 : num432))))))))
			{
				float num435 = (float)maxHeightForIngame3DMV / (float)height5;
				float num436 = 1f;
				float num437 = num435;
				uint num438 = (uint)global::System.BitConverter.SingleToInt32Bits(num437);
				uint num439 = (uint)global::System.BitConverter.SingleToInt32Bits(num436);
				if (targetLowRenderingScaleForIngame3DMV > ((num437 == num436) ? global::System.BitConverter.Int32BitsToSingle((int)(num438 | num439)) : (((num438 & 0x7FFFFFFF) > 2139095040 && (num438 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num438 | 0x400000)) : (((num439 & 0x7FFFFFFF) > 2139095040 && (num439 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num439 | 0x400000)) : (((num438 & 0x7FFFFFFF) > 2139095040) ? (((num439 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num438 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num439)) : (((num439 & 0x7FFFFFFF) > 2139095040) ? (((num438 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num439 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num438)) : ((!(num437 < num436)) ? num436 : num437)))))))
				{
					float num440 = (float)maxHeightForIngame3DMV / (float)height5;
					float num441 = 1f;
					float num442 = num440;
					uint num443 = (uint)global::System.BitConverter.SingleToInt32Bits(num442);
					uint num444 = (uint)global::System.BitConverter.SingleToInt32Bits(num441);
					num445 = ((num442 == num441) ? global::System.BitConverter.Int32BitsToSingle((int)(num443 | num444)) : (((num443 & 0x7FFFFFFF) > 2139095040 && (num443 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num443 | 0x400000)) : (((num444 & 0x7FFFFFFF) > 2139095040 && (num444 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num444 | 0x400000)) : (((num443 & 0x7FFFFFFF) > 2139095040) ? (((num444 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num443 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num444)) : (((num444 & 0x7FFFFFFF) > 2139095040) ? (((num443 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num444 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num443)) : ((!(num442 < num441)) ? num441 : num442))))));
				}
				else
				{
					num445 = targetLowRenderingScaleForIngame3DMV;
				}
			}
			else
			{
				float num446 = (float)minHeightForIngame3DMV / (float)height5;
				float num447 = 1f;
				float num448 = num446;
				uint num449 = (uint)global::System.BitConverter.SingleToInt32Bits(num448);
				uint num450 = (uint)global::System.BitConverter.SingleToInt32Bits(num447);
				num445 = ((num448 == num447) ? global::System.BitConverter.Int32BitsToSingle((int)(num449 | num450)) : (((num449 & 0x7FFFFFFF) > 2139095040 && (num449 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num449 | 0x400000)) : (((num450 & 0x7FFFFFFF) > 2139095040 && (num450 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num450 | 0x400000)) : (((num449 & 0x7FFFFFFF) > 2139095040) ? (((num450 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num449 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num450)) : (((num450 & 0x7FFFFFFF) > 2139095040) ? (((num449 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num450 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num449)) : ((!(num448 < num447)) ? num447 : num448))))));
			}
			long num451;
			if (num445 * (float)height5 == float.PositiveInfinity)
			{
				num451 = long.MinValue;
			}
			else
			{
				float num452 = (float)minHeightForIngame3DMV / (float)height5;
				float num453 = 1f;
				float num454 = num452;
				uint num455 = (uint)global::System.BitConverter.SingleToInt32Bits(num454);
				uint num456 = (uint)global::System.BitConverter.SingleToInt32Bits(num453);
				float num467;
				if (!(targetLowRenderingScaleForIngame3DMV < ((num454 == num453) ? global::System.BitConverter.Int32BitsToSingle((int)(num455 | num456)) : (((num455 & 0x7FFFFFFF) > 2139095040 && (num455 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num455 | 0x400000)) : (((num456 & 0x7FFFFFFF) > 2139095040 && (num456 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num456 | 0x400000)) : (((num455 & 0x7FFFFFFF) > 2139095040) ? (((num456 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num455 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num456)) : (((num456 & 0x7FFFFFFF) > 2139095040) ? (((num455 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num456 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num455)) : ((!(num454 < num453)) ? num453 : num454))))))))
				{
					float num457 = (float)maxHeightForIngame3DMV / (float)height5;
					float num458 = 1f;
					float num459 = num457;
					uint num460 = (uint)global::System.BitConverter.SingleToInt32Bits(num459);
					uint num461 = (uint)global::System.BitConverter.SingleToInt32Bits(num458);
					if (targetLowRenderingScaleForIngame3DMV > ((num459 == num458) ? global::System.BitConverter.Int32BitsToSingle((int)(num460 | num461)) : (((num460 & 0x7FFFFFFF) > 2139095040 && (num460 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num460 | 0x400000)) : (((num461 & 0x7FFFFFFF) > 2139095040 && (num461 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num461 | 0x400000)) : (((num460 & 0x7FFFFFFF) > 2139095040) ? (((num461 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num460 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num461)) : (((num461 & 0x7FFFFFFF) > 2139095040) ? (((num460 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num461 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num460)) : ((!(num459 < num458)) ? num458 : num459)))))))
					{
						float num462 = (float)maxHeightForIngame3DMV / (float)height5;
						float num463 = 1f;
						float num464 = num462;
						uint num465 = (uint)global::System.BitConverter.SingleToInt32Bits(num464);
						uint num466 = (uint)global::System.BitConverter.SingleToInt32Bits(num463);
						num467 = ((num464 == num463) ? global::System.BitConverter.Int32BitsToSingle((int)(num465 | num466)) : (((num465 & 0x7FFFFFFF) > 2139095040 && (num465 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num465 | 0x400000)) : (((num466 & 0x7FFFFFFF) > 2139095040 && (num466 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num466 | 0x400000)) : (((num465 & 0x7FFFFFFF) > 2139095040) ? (((num466 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num465 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num466)) : (((num466 & 0x7FFFFFFF) > 2139095040) ? (((num465 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num466 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num465)) : ((!(num464 < num463)) ? num463 : num464))))));
					}
					else
					{
						num467 = targetLowRenderingScaleForIngame3DMV;
					}
				}
				else
				{
					float num468 = (float)minHeightForIngame3DMV / (float)height5;
					float num469 = 1f;
					float num470 = num468;
					uint num471 = (uint)global::System.BitConverter.SingleToInt32Bits(num470);
					uint num472 = (uint)global::System.BitConverter.SingleToInt32Bits(num469);
					num467 = ((num470 == num469) ? global::System.BitConverter.Int32BitsToSingle((int)(num471 | num472)) : (((num471 & 0x7FFFFFFF) > 2139095040 && (num471 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num471 | 0x400000)) : (((num472 & 0x7FFFFFFF) > 2139095040 && (num472 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num472 | 0x400000)) : (((num471 & 0x7FFFFFFF) > 2139095040) ? (((num472 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num471 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num472)) : (((num472 & 0x7FFFFFFF) > 2139095040) ? (((num471 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num472 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num471)) : ((!(num470 < num469)) ? num469 : num470))))));
				}
				float num473 = num467 * (float)height5;
				num451 = (long)((ulong)(uint)((num473 == num473) ? ((!(num473 < 2.1474836E+09f)) ? int.MaxValue : ((num473 > -2.1474836E+09f) ? ((int)num473) : int.MinValue)) : 0) << 32);
			}
			uint num474 = (uint)((ulong)num451 >> 32);
			float num475 = (float)minHeightForIngame3DMV / (float)height5;
			float num476 = 1f;
			float num477 = num475;
			uint num478 = (uint)global::System.BitConverter.SingleToInt32Bits(num477);
			uint num479 = (uint)global::System.BitConverter.SingleToInt32Bits(num476);
			float num490;
			if (!(targetLowRenderingScaleForIngame3DMV < ((num477 == num476) ? global::System.BitConverter.Int32BitsToSingle((int)(num478 | num479)) : (((num478 & 0x7FFFFFFF) > 2139095040 && (num478 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num478 | 0x400000)) : (((num479 & 0x7FFFFFFF) > 2139095040 && (num479 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num479 | 0x400000)) : (((num478 & 0x7FFFFFFF) > 2139095040) ? (((num479 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num478 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num479)) : (((num479 & 0x7FFFFFFF) > 2139095040) ? (((num478 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num479 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num478)) : ((!(num477 < num476)) ? num476 : num477))))))))
			{
				float num480 = (float)maxHeightForIngame3DMV / (float)height5;
				float num481 = 1f;
				float num482 = num480;
				uint num483 = (uint)global::System.BitConverter.SingleToInt32Bits(num482);
				uint num484 = (uint)global::System.BitConverter.SingleToInt32Bits(num481);
				if (targetLowRenderingScaleForIngame3DMV > ((num482 == num481) ? global::System.BitConverter.Int32BitsToSingle((int)(num483 | num484)) : (((num483 & 0x7FFFFFFF) > 2139095040 && (num483 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num483 | 0x400000)) : (((num484 & 0x7FFFFFFF) > 2139095040 && (num484 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num484 | 0x400000)) : (((num483 & 0x7FFFFFFF) > 2139095040) ? (((num484 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num483 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num484)) : (((num484 & 0x7FFFFFFF) > 2139095040) ? (((num483 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num484 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num483)) : ((!(num482 < num481)) ? num481 : num482)))))))
				{
					float num485 = (float)maxHeightForIngame3DMV / (float)height5;
					float num486 = 1f;
					float num487 = num485;
					uint num488 = (uint)global::System.BitConverter.SingleToInt32Bits(num487);
					uint num489 = (uint)global::System.BitConverter.SingleToInt32Bits(num486);
					num490 = ((num487 == num486) ? global::System.BitConverter.Int32BitsToSingle((int)(num488 | num489)) : (((num488 & 0x7FFFFFFF) > 2139095040 && (num488 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num488 | 0x400000)) : (((num489 & 0x7FFFFFFF) > 2139095040 && (num489 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num489 | 0x400000)) : (((num488 & 0x7FFFFFFF) > 2139095040) ? (((num489 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num488 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num489)) : (((num489 & 0x7FFFFFFF) > 2139095040) ? (((num488 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num489 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num488)) : ((!(num487 < num486)) ? num486 : num487))))));
				}
				else
				{
					num490 = targetLowRenderingScaleForIngame3DMV;
				}
			}
			else
			{
				float num491 = (float)minHeightForIngame3DMV / (float)height5;
				float num492 = 1f;
				float num493 = num491;
				uint num494 = (uint)global::System.BitConverter.SingleToInt32Bits(num493);
				uint num495 = (uint)global::System.BitConverter.SingleToInt32Bits(num492);
				num490 = ((num493 == num492) ? global::System.BitConverter.Int32BitsToSingle((int)(num494 | num495)) : (((num494 & 0x7FFFFFFF) > 2139095040 && (num494 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num494 | 0x400000)) : (((num495 & 0x7FFFFFFF) > 2139095040 && (num495 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num495 | 0x400000)) : (((num494 & 0x7FFFFFFF) > 2139095040) ? (((num495 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num494 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num495)) : (((num495 & 0x7FFFFFFF) > 2139095040) ? (((num494 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num495 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num494)) : ((!(num493 < num492)) ? num492 : num493))))));
			}
			long num496;
			if (num490 * (float)width5 == float.PositiveInfinity)
			{
				num496 = 2147483648L;
			}
			else
			{
				float num497 = (float)minHeightForIngame3DMV / (float)height5;
				float num498 = 1f;
				float num499 = num497;
				uint num500 = (uint)global::System.BitConverter.SingleToInt32Bits(num499);
				uint num501 = (uint)global::System.BitConverter.SingleToInt32Bits(num498);
				float num512;
				if (!(targetLowRenderingScaleForIngame3DMV < ((num499 == num498) ? global::System.BitConverter.Int32BitsToSingle((int)(num500 | num501)) : (((num500 & 0x7FFFFFFF) > 2139095040 && (num500 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num500 | 0x400000)) : (((num501 & 0x7FFFFFFF) > 2139095040 && (num501 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num501 | 0x400000)) : (((num500 & 0x7FFFFFFF) > 2139095040) ? (((num501 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num500 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num501)) : (((num501 & 0x7FFFFFFF) > 2139095040) ? (((num500 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num501 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num500)) : ((!(num499 < num498)) ? num498 : num499))))))))
				{
					float num502 = (float)maxHeightForIngame3DMV / (float)height5;
					float num503 = 1f;
					float num504 = num502;
					uint num505 = (uint)global::System.BitConverter.SingleToInt32Bits(num504);
					uint num506 = (uint)global::System.BitConverter.SingleToInt32Bits(num503);
					if (targetLowRenderingScaleForIngame3DMV > ((num504 == num503) ? global::System.BitConverter.Int32BitsToSingle((int)(num505 | num506)) : (((num505 & 0x7FFFFFFF) > 2139095040 && (num505 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num505 | 0x400000)) : (((num506 & 0x7FFFFFFF) > 2139095040 && (num506 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num506 | 0x400000)) : (((num505 & 0x7FFFFFFF) > 2139095040) ? (((num506 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num505 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num506)) : (((num506 & 0x7FFFFFFF) > 2139095040) ? (((num505 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num506 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num505)) : ((!(num504 < num503)) ? num503 : num504)))))))
					{
						float num507 = (float)maxHeightForIngame3DMV / (float)height5;
						float num508 = 1f;
						float num509 = num507;
						uint num510 = (uint)global::System.BitConverter.SingleToInt32Bits(num509);
						uint num511 = (uint)global::System.BitConverter.SingleToInt32Bits(num508);
						num512 = ((num509 == num508) ? global::System.BitConverter.Int32BitsToSingle((int)(num510 | num511)) : (((num510 & 0x7FFFFFFF) > 2139095040 && (num510 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num510 | 0x400000)) : (((num511 & 0x7FFFFFFF) > 2139095040 && (num511 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num511 | 0x400000)) : (((num510 & 0x7FFFFFFF) > 2139095040) ? (((num511 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num510 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num511)) : (((num511 & 0x7FFFFFFF) > 2139095040) ? (((num510 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num511 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num510)) : ((!(num509 < num508)) ? num508 : num509))))));
					}
					else
					{
						num512 = targetLowRenderingScaleForIngame3DMV;
					}
				}
				else
				{
					float num513 = (float)minHeightForIngame3DMV / (float)height5;
					float num514 = 1f;
					float num515 = num513;
					uint num516 = (uint)global::System.BitConverter.SingleToInt32Bits(num515);
					uint num517 = (uint)global::System.BitConverter.SingleToInt32Bits(num514);
					num512 = ((num515 == num514) ? global::System.BitConverter.Int32BitsToSingle((int)(num516 | num517)) : (((num516 & 0x7FFFFFFF) > 2139095040 && (num516 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num516 | 0x400000)) : (((num517 & 0x7FFFFFFF) > 2139095040 && (num517 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num517 | 0x400000)) : (((num516 & 0x7FFFFFFF) > 2139095040) ? (((num517 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num516 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num517)) : (((num517 & 0x7FFFFFFF) > 2139095040) ? (((num516 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num517 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num516)) : ((!(num515 < num514)) ? num514 : num515))))));
				}
				float num518 = num512 * (float)width5;
				num496 = (uint)((num518 == num518) ? ((!(num518 < 2.1474836E+09f)) ? int.MaxValue : ((num518 > -2.1474836E+09f) ? ((int)num518) : int.MinValue)) : 0);
			}
			lowDPISizeForIngame3DMV.height = (int)num474 | (int)((ulong)num496 >> 32);
			LowDPISizeForIngame3DMV = lowDPISizeForIngame3DMV;
			int minHeightForIngame3DMV2 = MinHeightForIngame3DMV;
			int width6 = DefaultSize.width;
			int height6 = DefaultSize.height;
			float targetHighRenderingScaleForIngame3DMV = TargetHighRenderingScaleForIngame3DMV;
			ScreenSize highDPISizeForIngame3DMV = default;
			float num519 = (float)minHeightForIngame3DMV2 / (float)height6;
			float num520 = 1f;
			float num521 = num519;
			uint num522 = (uint)global::System.BitConverter.SingleToInt32Bits(num521);
			uint num523 = (uint)global::System.BitConverter.SingleToInt32Bits(num520);
			float num528;
			if (!(targetHighRenderingScaleForIngame3DMV < ((num521 == num520) ? global::System.BitConverter.Int32BitsToSingle((int)(num522 | num523)) : (((num522 & 0x7FFFFFFF) > 2139095040 && (num522 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num522 | 0x400000)) : (((num523 & 0x7FFFFFFF) > 2139095040 && (num523 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num523 | 0x400000)) : (((num522 & 0x7FFFFFFF) > 2139095040) ? (((num523 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num522 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num523)) : (((num523 & 0x7FFFFFFF) > 2139095040) ? (((num522 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num523 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num522)) : ((!(num521 < num520)) ? num520 : num521))))))))
			{
				float num524 = 1f;
				float num525 = targetHighRenderingScaleForIngame3DMV;
				uint num526 = (uint)global::System.BitConverter.SingleToInt32Bits(num525);
				uint num527 = (uint)global::System.BitConverter.SingleToInt32Bits(num524);
				num528 = ((num525 == num524) ? global::System.BitConverter.Int32BitsToSingle((int)(num526 | num527)) : (((num526 & 0x7FFFFFFF) > 2139095040 && (num526 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num526 | 0x400000)) : (((num527 & 0x7FFFFFFF) > 2139095040 && (num527 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num527 | 0x400000)) : (((num526 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num526 | 0x400000)) : (((num527 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num527 | 0x400000)) : ((!(num525 < num524)) ? num524 : num525))))));
			}
			else
			{
				float num529 = (float)minHeightForIngame3DMV2 / (float)height6;
				float num530 = 1f;
				float num531 = num529;
				uint num532 = (uint)global::System.BitConverter.SingleToInt32Bits(num531);
				uint num533 = (uint)global::System.BitConverter.SingleToInt32Bits(num530);
				num528 = ((num531 == num530) ? global::System.BitConverter.Int32BitsToSingle((int)(num532 | num533)) : (((num532 & 0x7FFFFFFF) > 2139095040 && (num532 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num532 | 0x400000)) : (((num533 & 0x7FFFFFFF) > 2139095040 && (num533 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num533 | 0x400000)) : (((num532 & 0x7FFFFFFF) > 2139095040) ? (((num533 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num532 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num533)) : (((num533 & 0x7FFFFFFF) > 2139095040) ? (((num532 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num533 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num532)) : ((!(num531 < num530)) ? num530 : num531))))));
			}
			long num534;
			if (num528 * (float)height6 == float.PositiveInfinity)
			{
				num534 = long.MinValue;
			}
			else
			{
				float num535 = (float)minHeightForIngame3DMV2 / (float)height6;
				float num536 = 1f;
				float num537 = num535;
				uint num538 = (uint)global::System.BitConverter.SingleToInt32Bits(num537);
				uint num539 = (uint)global::System.BitConverter.SingleToInt32Bits(num536);
				float num544;
				if (!(targetHighRenderingScaleForIngame3DMV < ((num537 == num536) ? global::System.BitConverter.Int32BitsToSingle((int)(num538 | num539)) : (((num538 & 0x7FFFFFFF) > 2139095040 && (num538 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num538 | 0x400000)) : (((num539 & 0x7FFFFFFF) > 2139095040 && (num539 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num539 | 0x400000)) : (((num538 & 0x7FFFFFFF) > 2139095040) ? (((num539 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num538 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num539)) : (((num539 & 0x7FFFFFFF) > 2139095040) ? (((num538 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num539 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num538)) : ((!(num537 < num536)) ? num536 : num537))))))))
				{
					float num540 = 1f;
					float num541 = targetHighRenderingScaleForIngame3DMV;
					uint num542 = (uint)global::System.BitConverter.SingleToInt32Bits(num541);
					uint num543 = (uint)global::System.BitConverter.SingleToInt32Bits(num540);
					num544 = ((num541 == num540) ? global::System.BitConverter.Int32BitsToSingle((int)(num542 | num543)) : (((num542 & 0x7FFFFFFF) > 2139095040 && (num542 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num542 | 0x400000)) : (((num543 & 0x7FFFFFFF) > 2139095040 && (num543 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num543 | 0x400000)) : (((num542 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num542 | 0x400000)) : (((num543 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num543 | 0x400000)) : ((!(num541 < num540)) ? num540 : num541))))));
				}
				else
				{
					float num545 = (float)minHeightForIngame3DMV2 / (float)height6;
					float num546 = 1f;
					float num547 = num545;
					uint num548 = (uint)global::System.BitConverter.SingleToInt32Bits(num547);
					uint num549 = (uint)global::System.BitConverter.SingleToInt32Bits(num546);
					num544 = ((num547 == num546) ? global::System.BitConverter.Int32BitsToSingle((int)(num548 | num549)) : (((num548 & 0x7FFFFFFF) > 2139095040 && (num548 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num548 | 0x400000)) : (((num549 & 0x7FFFFFFF) > 2139095040 && (num549 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num549 | 0x400000)) : (((num548 & 0x7FFFFFFF) > 2139095040) ? (((num549 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num548 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num549)) : (((num549 & 0x7FFFFFFF) > 2139095040) ? (((num548 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num549 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num548)) : ((!(num547 < num546)) ? num546 : num547))))));
				}
				float num550 = num544 * (float)height6;
				num534 = (long)((ulong)(uint)((num550 == num550) ? ((!(num550 < 2.1474836E+09f)) ? int.MaxValue : ((num550 > -2.1474836E+09f) ? ((int)num550) : int.MinValue)) : 0) << 32);
			}
			uint num551 = (uint)(num534 & 0xFFFFFFFFL);
			float num552 = (float)minHeightForIngame3DMV2 / (float)height6;
			float num553 = 1f;
			float num554 = num552;
			uint num555 = (uint)global::System.BitConverter.SingleToInt32Bits(num554);
			uint num556 = (uint)global::System.BitConverter.SingleToInt32Bits(num553);
			float num561;
			if (!(targetHighRenderingScaleForIngame3DMV < ((num554 == num553) ? global::System.BitConverter.Int32BitsToSingle((int)(num555 | num556)) : (((num555 & 0x7FFFFFFF) > 2139095040 && (num555 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num555 | 0x400000)) : (((num556 & 0x7FFFFFFF) > 2139095040 && (num556 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num556 | 0x400000)) : (((num555 & 0x7FFFFFFF) > 2139095040) ? (((num556 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num555 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num556)) : (((num556 & 0x7FFFFFFF) > 2139095040) ? (((num555 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num556 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num555)) : ((!(num554 < num553)) ? num553 : num554))))))))
			{
				float num557 = 1f;
				float num558 = targetHighRenderingScaleForIngame3DMV;
				uint num559 = (uint)global::System.BitConverter.SingleToInt32Bits(num558);
				uint num560 = (uint)global::System.BitConverter.SingleToInt32Bits(num557);
				num561 = ((num558 == num557) ? global::System.BitConverter.Int32BitsToSingle((int)(num559 | num560)) : (((num559 & 0x7FFFFFFF) > 2139095040 && (num559 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num559 | 0x400000)) : (((num560 & 0x7FFFFFFF) > 2139095040 && (num560 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num560 | 0x400000)) : (((num559 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num559 | 0x400000)) : (((num560 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num560 | 0x400000)) : ((!(num558 < num557)) ? num557 : num558))))));
			}
			else
			{
				float num562 = (float)minHeightForIngame3DMV2 / (float)height6;
				float num563 = 1f;
				float num564 = num562;
				uint num565 = (uint)global::System.BitConverter.SingleToInt32Bits(num564);
				uint num566 = (uint)global::System.BitConverter.SingleToInt32Bits(num563);
				num561 = ((num564 == num563) ? global::System.BitConverter.Int32BitsToSingle((int)(num565 | num566)) : (((num565 & 0x7FFFFFFF) > 2139095040 && (num565 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num565 | 0x400000)) : (((num566 & 0x7FFFFFFF) > 2139095040 && (num566 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num566 | 0x400000)) : (((num565 & 0x7FFFFFFF) > 2139095040) ? (((num566 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num565 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num566)) : (((num566 & 0x7FFFFFFF) > 2139095040) ? (((num565 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num566 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num565)) : ((!(num564 < num563)) ? num563 : num564))))));
			}
			long num567;
			if (num561 * (float)width6 == float.PositiveInfinity)
			{
				num567 = 2147483648L;
			}
			else
			{
				float num568 = (float)minHeightForIngame3DMV2 / (float)height6;
				float num569 = 1f;
				float num570 = num568;
				uint num571 = (uint)global::System.BitConverter.SingleToInt32Bits(num570);
				uint num572 = (uint)global::System.BitConverter.SingleToInt32Bits(num569);
				float num577;
				if (!(targetHighRenderingScaleForIngame3DMV < ((num570 == num569) ? global::System.BitConverter.Int32BitsToSingle((int)(num571 | num572)) : (((num571 & 0x7FFFFFFF) > 2139095040 && (num571 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num571 | 0x400000)) : (((num572 & 0x7FFFFFFF) > 2139095040 && (num572 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num572 | 0x400000)) : (((num571 & 0x7FFFFFFF) > 2139095040) ? (((num572 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num571 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num572)) : (((num572 & 0x7FFFFFFF) > 2139095040) ? (((num571 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num572 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num571)) : ((!(num570 < num569)) ? num569 : num570))))))))
				{
					float num573 = 1f;
					float num574 = targetHighRenderingScaleForIngame3DMV;
					uint num575 = (uint)global::System.BitConverter.SingleToInt32Bits(num574);
					uint num576 = (uint)global::System.BitConverter.SingleToInt32Bits(num573);
					num577 = ((num574 == num573) ? global::System.BitConverter.Int32BitsToSingle((int)(num575 | num576)) : (((num575 & 0x7FFFFFFF) > 2139095040 && (num575 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num575 | 0x400000)) : (((num576 & 0x7FFFFFFF) > 2139095040 && (num576 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num576 | 0x400000)) : (((num575 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num575 | 0x400000)) : (((num576 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num576 | 0x400000)) : ((!(num574 < num573)) ? num573 : num574))))));
				}
				else
				{
					float num578 = (float)minHeightForIngame3DMV2 / (float)height6;
					float num579 = 1f;
					float num580 = num578;
					uint num581 = (uint)global::System.BitConverter.SingleToInt32Bits(num580);
					uint num582 = (uint)global::System.BitConverter.SingleToInt32Bits(num579);
					num577 = ((num580 == num579) ? global::System.BitConverter.Int32BitsToSingle((int)(num581 | num582)) : (((num581 & 0x7FFFFFFF) > 2139095040 && (num581 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num581 | 0x400000)) : (((num582 & 0x7FFFFFFF) > 2139095040 && (num582 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num582 | 0x400000)) : (((num581 & 0x7FFFFFFF) > 2139095040) ? (((num582 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num581 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num582)) : (((num582 & 0x7FFFFFFF) > 2139095040) ? (((num581 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num582 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num581)) : ((!(num580 < num579)) ? num579 : num580))))));
				}
				float num583 = num577 * (float)width6;
				num567 = (uint)((num583 == num583) ? ((!(num583 < 2.1474836E+09f)) ? int.MaxValue : ((num583 > -2.1474836E+09f) ? ((int)num583) : int.MinValue)) : 0);
			}
			highDPISizeForIngame3DMV.width = (int)num551 | (int)(num567 & 0xFFFFFFFFL);
			float num584 = (float)minHeightForIngame3DMV2 / (float)height6;
			float num585 = 1f;
			float num586 = num584;
			uint num587 = (uint)global::System.BitConverter.SingleToInt32Bits(num586);
			uint num588 = (uint)global::System.BitConverter.SingleToInt32Bits(num585);
			float num593;
			if (!(targetHighRenderingScaleForIngame3DMV < ((num586 == num585) ? global::System.BitConverter.Int32BitsToSingle((int)(num587 | num588)) : (((num587 & 0x7FFFFFFF) > 2139095040 && (num587 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num587 | 0x400000)) : (((num588 & 0x7FFFFFFF) > 2139095040 && (num588 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num588 | 0x400000)) : (((num587 & 0x7FFFFFFF) > 2139095040) ? (((num588 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num587 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num588)) : (((num588 & 0x7FFFFFFF) > 2139095040) ? (((num587 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num588 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num587)) : ((!(num586 < num585)) ? num585 : num586))))))))
			{
				float num589 = 1f;
				float num590 = targetHighRenderingScaleForIngame3DMV;
				uint num591 = (uint)global::System.BitConverter.SingleToInt32Bits(num590);
				uint num592 = (uint)global::System.BitConverter.SingleToInt32Bits(num589);
				num593 = ((num590 == num589) ? global::System.BitConverter.Int32BitsToSingle((int)(num591 | num592)) : (((num591 & 0x7FFFFFFF) > 2139095040 && (num591 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num591 | 0x400000)) : (((num592 & 0x7FFFFFFF) > 2139095040 && (num592 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num592 | 0x400000)) : (((num591 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num591 | 0x400000)) : (((num592 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num592 | 0x400000)) : ((!(num590 < num589)) ? num589 : num590))))));
			}
			else
			{
				float num594 = (float)minHeightForIngame3DMV2 / (float)height6;
				float num595 = 1f;
				float num596 = num594;
				uint num597 = (uint)global::System.BitConverter.SingleToInt32Bits(num596);
				uint num598 = (uint)global::System.BitConverter.SingleToInt32Bits(num595);
				num593 = ((num596 == num595) ? global::System.BitConverter.Int32BitsToSingle((int)(num597 | num598)) : (((num597 & 0x7FFFFFFF) > 2139095040 && (num597 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num597 | 0x400000)) : (((num598 & 0x7FFFFFFF) > 2139095040 && (num598 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num598 | 0x400000)) : (((num597 & 0x7FFFFFFF) > 2139095040) ? (((num598 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num597 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num598)) : (((num598 & 0x7FFFFFFF) > 2139095040) ? (((num597 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num598 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num597)) : ((!(num596 < num595)) ? num595 : num596))))));
			}
			long num599;
			if (num593 * (float)height6 == float.PositiveInfinity)
			{
				num599 = long.MinValue;
			}
			else
			{
				float num600 = (float)minHeightForIngame3DMV2 / (float)height6;
				float num601 = 1f;
				float num602 = num600;
				uint num603 = (uint)global::System.BitConverter.SingleToInt32Bits(num602);
				uint num604 = (uint)global::System.BitConverter.SingleToInt32Bits(num601);
				float num609;
				if (!(targetHighRenderingScaleForIngame3DMV < ((num602 == num601) ? global::System.BitConverter.Int32BitsToSingle((int)(num603 | num604)) : (((num603 & 0x7FFFFFFF) > 2139095040 && (num603 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num603 | 0x400000)) : (((num604 & 0x7FFFFFFF) > 2139095040 && (num604 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num604 | 0x400000)) : (((num603 & 0x7FFFFFFF) > 2139095040) ? (((num604 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num603 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num604)) : (((num604 & 0x7FFFFFFF) > 2139095040) ? (((num603 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num604 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num603)) : ((!(num602 < num601)) ? num601 : num602))))))))
				{
					float num605 = 1f;
					float num606 = targetHighRenderingScaleForIngame3DMV;
					uint num607 = (uint)global::System.BitConverter.SingleToInt32Bits(num606);
					uint num608 = (uint)global::System.BitConverter.SingleToInt32Bits(num605);
					num609 = ((num606 == num605) ? global::System.BitConverter.Int32BitsToSingle((int)(num607 | num608)) : (((num607 & 0x7FFFFFFF) > 2139095040 && (num607 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num607 | 0x400000)) : (((num608 & 0x7FFFFFFF) > 2139095040 && (num608 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num608 | 0x400000)) : (((num607 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num607 | 0x400000)) : (((num608 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num608 | 0x400000)) : ((!(num606 < num605)) ? num605 : num606))))));
				}
				else
				{
					float num610 = (float)minHeightForIngame3DMV2 / (float)height6;
					float num611 = 1f;
					float num612 = num610;
					uint num613 = (uint)global::System.BitConverter.SingleToInt32Bits(num612);
					uint num614 = (uint)global::System.BitConverter.SingleToInt32Bits(num611);
					num609 = ((num612 == num611) ? global::System.BitConverter.Int32BitsToSingle((int)(num613 | num614)) : (((num613 & 0x7FFFFFFF) > 2139095040 && (num613 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num613 | 0x400000)) : (((num614 & 0x7FFFFFFF) > 2139095040 && (num614 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num614 | 0x400000)) : (((num613 & 0x7FFFFFFF) > 2139095040) ? (((num614 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num613 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num614)) : (((num614 & 0x7FFFFFFF) > 2139095040) ? (((num613 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num614 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num613)) : ((!(num612 < num611)) ? num611 : num612))))));
				}
				float num615 = num609 * (float)height6;
				num599 = (long)((ulong)(uint)((num615 == num615) ? ((!(num615 < 2.1474836E+09f)) ? int.MaxValue : ((num615 > -2.1474836E+09f) ? ((int)num615) : int.MinValue)) : 0) << 32);
			}
			uint num616 = (uint)((ulong)num599 >> 32);
			float num617 = (float)minHeightForIngame3DMV2 / (float)height6;
			float num618 = 1f;
			float num619 = num617;
			uint num620 = (uint)global::System.BitConverter.SingleToInt32Bits(num619);
			uint num621 = (uint)global::System.BitConverter.SingleToInt32Bits(num618);
			float num626;
			if (!(targetHighRenderingScaleForIngame3DMV < ((num619 == num618) ? global::System.BitConverter.Int32BitsToSingle((int)(num620 | num621)) : (((num620 & 0x7FFFFFFF) > 2139095040 && (num620 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num620 | 0x400000)) : (((num621 & 0x7FFFFFFF) > 2139095040 && (num621 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num621 | 0x400000)) : (((num620 & 0x7FFFFFFF) > 2139095040) ? (((num621 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num620 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num621)) : (((num621 & 0x7FFFFFFF) > 2139095040) ? (((num620 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num621 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num620)) : ((!(num619 < num618)) ? num618 : num619))))))))
			{
				float num622 = 1f;
				float num623 = targetHighRenderingScaleForIngame3DMV;
				uint num624 = (uint)global::System.BitConverter.SingleToInt32Bits(num623);
				uint num625 = (uint)global::System.BitConverter.SingleToInt32Bits(num622);
				num626 = ((num623 == num622) ? global::System.BitConverter.Int32BitsToSingle((int)(num624 | num625)) : (((num624 & 0x7FFFFFFF) > 2139095040 && (num624 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num624 | 0x400000)) : (((num625 & 0x7FFFFFFF) > 2139095040 && (num625 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num625 | 0x400000)) : (((num624 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num624 | 0x400000)) : (((num625 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num625 | 0x400000)) : ((!(num623 < num622)) ? num622 : num623))))));
			}
			else
			{
				float num627 = (float)minHeightForIngame3DMV2 / (float)height6;
				float num628 = 1f;
				float num629 = num627;
				uint num630 = (uint)global::System.BitConverter.SingleToInt32Bits(num629);
				uint num631 = (uint)global::System.BitConverter.SingleToInt32Bits(num628);
				num626 = ((num629 == num628) ? global::System.BitConverter.Int32BitsToSingle((int)(num630 | num631)) : (((num630 & 0x7FFFFFFF) > 2139095040 && (num630 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num630 | 0x400000)) : (((num631 & 0x7FFFFFFF) > 2139095040 && (num631 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num631 | 0x400000)) : (((num630 & 0x7FFFFFFF) > 2139095040) ? (((num631 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num630 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num631)) : (((num631 & 0x7FFFFFFF) > 2139095040) ? (((num630 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num631 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num630)) : ((!(num629 < num628)) ? num628 : num629))))));
			}
			long num632;
			if (num626 * (float)width6 == float.PositiveInfinity)
			{
				num632 = 2147483648L;
			}
			else
			{
				float num633 = (float)minHeightForIngame3DMV2 / (float)height6;
				float num634 = 1f;
				float num635 = num633;
				uint num636 = (uint)global::System.BitConverter.SingleToInt32Bits(num635);
				uint num637 = (uint)global::System.BitConverter.SingleToInt32Bits(num634);
				float num642;
				if (!(targetHighRenderingScaleForIngame3DMV < ((num635 == num634) ? global::System.BitConverter.Int32BitsToSingle((int)(num636 | num637)) : (((num636 & 0x7FFFFFFF) > 2139095040 && (num636 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num636 | 0x400000)) : (((num637 & 0x7FFFFFFF) > 2139095040 && (num637 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num637 | 0x400000)) : (((num636 & 0x7FFFFFFF) > 2139095040) ? (((num637 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num636 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num637)) : (((num637 & 0x7FFFFFFF) > 2139095040) ? (((num636 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num637 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num636)) : ((!(num635 < num634)) ? num634 : num635))))))))
				{
					float num638 = 1f;
					float num639 = targetHighRenderingScaleForIngame3DMV;
					uint num640 = (uint)global::System.BitConverter.SingleToInt32Bits(num639);
					uint num641 = (uint)global::System.BitConverter.SingleToInt32Bits(num638);
					num642 = ((num639 == num638) ? global::System.BitConverter.Int32BitsToSingle((int)(num640 | num641)) : (((num640 & 0x7FFFFFFF) > 2139095040 && (num640 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num640 | 0x400000)) : (((num641 & 0x7FFFFFFF) > 2139095040 && (num641 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num641 | 0x400000)) : (((num640 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num640 | 0x400000)) : (((num641 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num641 | 0x400000)) : ((!(num639 < num638)) ? num638 : num639))))));
				}
				else
				{
					float num643 = (float)minHeightForIngame3DMV2 / (float)height6;
					float num644 = 1f;
					float num645 = num643;
					uint num646 = (uint)global::System.BitConverter.SingleToInt32Bits(num645);
					uint num647 = (uint)global::System.BitConverter.SingleToInt32Bits(num644);
					num642 = ((num645 == num644) ? global::System.BitConverter.Int32BitsToSingle((int)(num646 | num647)) : (((num646 & 0x7FFFFFFF) > 2139095040 && (num646 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num646 | 0x400000)) : (((num647 & 0x7FFFFFFF) > 2139095040 && (num647 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num647 | 0x400000)) : (((num646 & 0x7FFFFFFF) > 2139095040) ? (((num647 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num646 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num647)) : (((num647 & 0x7FFFFFFF) > 2139095040) ? (((num646 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num647 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num646)) : ((!(num645 < num644)) ? num644 : num645))))));
				}
				float num648 = num642 * (float)width6;
				num632 = (uint)((num648 == num648) ? ((!(num648 < 2.1474836E+09f)) ? int.MaxValue : ((num648 > -2.1474836E+09f) ? ((int)num648) : int.MinValue)) : 0);
			}
			highDPISizeForIngame3DMV.height = (int)num616 | (int)((ulong)num632 >> 32);
			HighDPISizeForIngame3DMV = highDPISizeForIngame3DMV;
			float virtualLiveDefaultTargetDpi = VirtualLiveDefaultTargetDpi;
			float dpi3 = global::UnityEngine.Screen.dpi;
			int minHeight3 = MinHeight;
			int maxHeight2 = MaxHeight;
			int width7 = DefaultSize.width;
			int height7 = DefaultSize.height;
			ScreenSize virtualLiveDefaultDPISize = default;
			float num649 = virtualLiveDefaultTargetDpi / dpi3;
			float num650 = (float)minHeight3 / (float)height7;
			float num651 = 1f;
			float num652 = num650;
			uint num653 = (uint)global::System.BitConverter.SingleToInt32Bits(num652);
			uint num654 = (uint)global::System.BitConverter.SingleToInt32Bits(num651);
			float num666;
			if (!(num649 < ((num652 == num651) ? global::System.BitConverter.Int32BitsToSingle((int)(num653 | num654)) : (((num653 & 0x7FFFFFFF) > 2139095040 && (num653 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num653 | 0x400000)) : (((num654 & 0x7FFFFFFF) > 2139095040 && (num654 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num654 | 0x400000)) : (((num653 & 0x7FFFFFFF) > 2139095040) ? (((num654 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num653 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num654)) : (((num654 & 0x7FFFFFFF) > 2139095040) ? (((num653 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num654 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num653)) : ((!(num652 < num651)) ? num651 : num652))))))))
			{
				float num655 = virtualLiveDefaultTargetDpi / dpi3;
				float num656 = (float)maxHeight2 / (float)height7;
				float num657 = 1f;
				float num658 = num656;
				uint num659 = (uint)global::System.BitConverter.SingleToInt32Bits(num658);
				uint num660 = (uint)global::System.BitConverter.SingleToInt32Bits(num657);
				if (num655 > ((num658 == num657) ? global::System.BitConverter.Int32BitsToSingle((int)(num659 | num660)) : (((num659 & 0x7FFFFFFF) > 2139095040 && (num659 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num659 | 0x400000)) : (((num660 & 0x7FFFFFFF) > 2139095040 && (num660 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num660 | 0x400000)) : (((num659 & 0x7FFFFFFF) > 2139095040) ? (((num660 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num659 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num660)) : (((num660 & 0x7FFFFFFF) > 2139095040) ? (((num659 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num660 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num659)) : ((!(num658 < num657)) ? num657 : num658)))))))
				{
					float num661 = (float)maxHeight2 / (float)height7;
					float num662 = 1f;
					float num663 = num661;
					uint num664 = (uint)global::System.BitConverter.SingleToInt32Bits(num663);
					uint num665 = (uint)global::System.BitConverter.SingleToInt32Bits(num662);
					num666 = ((num663 == num662) ? global::System.BitConverter.Int32BitsToSingle((int)(num664 | num665)) : (((num664 & 0x7FFFFFFF) > 2139095040 && (num664 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num664 | 0x400000)) : (((num665 & 0x7FFFFFFF) > 2139095040 && (num665 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num665 | 0x400000)) : (((num664 & 0x7FFFFFFF) > 2139095040) ? (((num665 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num664 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num665)) : (((num665 & 0x7FFFFFFF) > 2139095040) ? (((num664 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num665 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num664)) : ((!(num663 < num662)) ? num662 : num663))))));
				}
				else
				{
					num666 = virtualLiveDefaultTargetDpi / dpi3;
				}
			}
			else
			{
				float num667 = (float)minHeight3 / (float)height7;
				float num668 = 1f;
				float num669 = num667;
				uint num670 = (uint)global::System.BitConverter.SingleToInt32Bits(num669);
				uint num671 = (uint)global::System.BitConverter.SingleToInt32Bits(num668);
				num666 = ((num669 == num668) ? global::System.BitConverter.Int32BitsToSingle((int)(num670 | num671)) : (((num670 & 0x7FFFFFFF) > 2139095040 && (num670 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num670 | 0x400000)) : (((num671 & 0x7FFFFFFF) > 2139095040 && (num671 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num671 | 0x400000)) : (((num670 & 0x7FFFFFFF) > 2139095040) ? (((num671 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num670 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num671)) : (((num671 & 0x7FFFFFFF) > 2139095040) ? (((num670 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num671 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num670)) : ((!(num669 < num668)) ? num668 : num669))))));
			}
			long num672;
			if (num666 * (float)height7 == float.PositiveInfinity)
			{
				num672 = long.MinValue;
			}
			else
			{
				float num673 = virtualLiveDefaultTargetDpi / dpi3;
				float num674 = (float)minHeight3 / (float)height7;
				float num675 = 1f;
				float num676 = num674;
				uint num677 = (uint)global::System.BitConverter.SingleToInt32Bits(num676);
				uint num678 = (uint)global::System.BitConverter.SingleToInt32Bits(num675);
				float num690;
				if (!(num673 < ((num676 == num675) ? global::System.BitConverter.Int32BitsToSingle((int)(num677 | num678)) : (((num677 & 0x7FFFFFFF) > 2139095040 && (num677 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num677 | 0x400000)) : (((num678 & 0x7FFFFFFF) > 2139095040 && (num678 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num678 | 0x400000)) : (((num677 & 0x7FFFFFFF) > 2139095040) ? (((num678 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num677 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num678)) : (((num678 & 0x7FFFFFFF) > 2139095040) ? (((num677 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num678 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num677)) : ((!(num676 < num675)) ? num675 : num676))))))))
				{
					float num679 = virtualLiveDefaultTargetDpi / dpi3;
					float num680 = (float)maxHeight2 / (float)height7;
					float num681 = 1f;
					float num682 = num680;
					uint num683 = (uint)global::System.BitConverter.SingleToInt32Bits(num682);
					uint num684 = (uint)global::System.BitConverter.SingleToInt32Bits(num681);
					if (num679 > ((num682 == num681) ? global::System.BitConverter.Int32BitsToSingle((int)(num683 | num684)) : (((num683 & 0x7FFFFFFF) > 2139095040 && (num683 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num683 | 0x400000)) : (((num684 & 0x7FFFFFFF) > 2139095040 && (num684 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num684 | 0x400000)) : (((num683 & 0x7FFFFFFF) > 2139095040) ? (((num684 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num683 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num684)) : (((num684 & 0x7FFFFFFF) > 2139095040) ? (((num683 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num684 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num683)) : ((!(num682 < num681)) ? num681 : num682)))))))
					{
						float num685 = (float)maxHeight2 / (float)height7;
						float num686 = 1f;
						float num687 = num685;
						uint num688 = (uint)global::System.BitConverter.SingleToInt32Bits(num687);
						uint num689 = (uint)global::System.BitConverter.SingleToInt32Bits(num686);
						num690 = ((num687 == num686) ? global::System.BitConverter.Int32BitsToSingle((int)(num688 | num689)) : (((num688 & 0x7FFFFFFF) > 2139095040 && (num688 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num688 | 0x400000)) : (((num689 & 0x7FFFFFFF) > 2139095040 && (num689 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num689 | 0x400000)) : (((num688 & 0x7FFFFFFF) > 2139095040) ? (((num689 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num688 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num689)) : (((num689 & 0x7FFFFFFF) > 2139095040) ? (((num688 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num689 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num688)) : ((!(num687 < num686)) ? num686 : num687))))));
					}
					else
					{
						num690 = virtualLiveDefaultTargetDpi / dpi3;
					}
				}
				else
				{
					float num691 = (float)minHeight3 / (float)height7;
					float num692 = 1f;
					float num693 = num691;
					uint num694 = (uint)global::System.BitConverter.SingleToInt32Bits(num693);
					uint num695 = (uint)global::System.BitConverter.SingleToInt32Bits(num692);
					num690 = ((num693 == num692) ? global::System.BitConverter.Int32BitsToSingle((int)(num694 | num695)) : (((num694 & 0x7FFFFFFF) > 2139095040 && (num694 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num694 | 0x400000)) : (((num695 & 0x7FFFFFFF) > 2139095040 && (num695 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num695 | 0x400000)) : (((num694 & 0x7FFFFFFF) > 2139095040) ? (((num695 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num694 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num695)) : (((num695 & 0x7FFFFFFF) > 2139095040) ? (((num694 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num695 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num694)) : ((!(num693 < num692)) ? num692 : num693))))));
				}
				float num696 = num690 * (float)height7;
				num672 = (long)((ulong)(uint)((num696 == num696) ? ((!(num696 < 2.1474836E+09f)) ? int.MaxValue : ((num696 > -2.1474836E+09f) ? ((int)num696) : int.MinValue)) : 0) << 32);
			}
			uint num697 = (uint)(num672 & 0xFFFFFFFFL);
			float num698 = virtualLiveDefaultTargetDpi / dpi3;
			float num699 = (float)minHeight3 / (float)height7;
			float num700 = 1f;
			float num701 = num699;
			uint num702 = (uint)global::System.BitConverter.SingleToInt32Bits(num701);
			uint num703 = (uint)global::System.BitConverter.SingleToInt32Bits(num700);
			float num715;
			if (!(num698 < ((num701 == num700) ? global::System.BitConverter.Int32BitsToSingle((int)(num702 | num703)) : (((num702 & 0x7FFFFFFF) > 2139095040 && (num702 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num702 | 0x400000)) : (((num703 & 0x7FFFFFFF) > 2139095040 && (num703 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num703 | 0x400000)) : (((num702 & 0x7FFFFFFF) > 2139095040) ? (((num703 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num702 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num703)) : (((num703 & 0x7FFFFFFF) > 2139095040) ? (((num702 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num703 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num702)) : ((!(num701 < num700)) ? num700 : num701))))))))
			{
				float num704 = virtualLiveDefaultTargetDpi / dpi3;
				float num705 = (float)maxHeight2 / (float)height7;
				float num706 = 1f;
				float num707 = num705;
				uint num708 = (uint)global::System.BitConverter.SingleToInt32Bits(num707);
				uint num709 = (uint)global::System.BitConverter.SingleToInt32Bits(num706);
				if (num704 > ((num707 == num706) ? global::System.BitConverter.Int32BitsToSingle((int)(num708 | num709)) : (((num708 & 0x7FFFFFFF) > 2139095040 && (num708 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num708 | 0x400000)) : (((num709 & 0x7FFFFFFF) > 2139095040 && (num709 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num709 | 0x400000)) : (((num708 & 0x7FFFFFFF) > 2139095040) ? (((num709 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num708 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num709)) : (((num709 & 0x7FFFFFFF) > 2139095040) ? (((num708 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num709 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num708)) : ((!(num707 < num706)) ? num706 : num707)))))))
				{
					float num710 = (float)maxHeight2 / (float)height7;
					float num711 = 1f;
					float num712 = num710;
					uint num713 = (uint)global::System.BitConverter.SingleToInt32Bits(num712);
					uint num714 = (uint)global::System.BitConverter.SingleToInt32Bits(num711);
					num715 = ((num712 == num711) ? global::System.BitConverter.Int32BitsToSingle((int)(num713 | num714)) : (((num713 & 0x7FFFFFFF) > 2139095040 && (num713 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num713 | 0x400000)) : (((num714 & 0x7FFFFFFF) > 2139095040 && (num714 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num714 | 0x400000)) : (((num713 & 0x7FFFFFFF) > 2139095040) ? (((num714 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num713 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num714)) : (((num714 & 0x7FFFFFFF) > 2139095040) ? (((num713 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num714 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num713)) : ((!(num712 < num711)) ? num711 : num712))))));
				}
				else
				{
					num715 = virtualLiveDefaultTargetDpi / dpi3;
				}
			}
			else
			{
				float num716 = (float)minHeight3 / (float)height7;
				float num717 = 1f;
				float num718 = num716;
				uint num719 = (uint)global::System.BitConverter.SingleToInt32Bits(num718);
				uint num720 = (uint)global::System.BitConverter.SingleToInt32Bits(num717);
				num715 = ((num718 == num717) ? global::System.BitConverter.Int32BitsToSingle((int)(num719 | num720)) : (((num719 & 0x7FFFFFFF) > 2139095040 && (num719 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num719 | 0x400000)) : (((num720 & 0x7FFFFFFF) > 2139095040 && (num720 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num720 | 0x400000)) : (((num719 & 0x7FFFFFFF) > 2139095040) ? (((num720 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num719 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num720)) : (((num720 & 0x7FFFFFFF) > 2139095040) ? (((num719 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num720 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num719)) : ((!(num718 < num717)) ? num717 : num718))))));
			}
			long num721;
			if (num715 * (float)width7 == float.PositiveInfinity)
			{
				num721 = 2147483648L;
			}
			else
			{
				float num722 = virtualLiveDefaultTargetDpi / dpi3;
				float num723 = (float)minHeight3 / (float)height7;
				float num724 = 1f;
				float num725 = num723;
				uint num726 = (uint)global::System.BitConverter.SingleToInt32Bits(num725);
				uint num727 = (uint)global::System.BitConverter.SingleToInt32Bits(num724);
				float num739;
				if (!(num722 < ((num725 == num724) ? global::System.BitConverter.Int32BitsToSingle((int)(num726 | num727)) : (((num726 & 0x7FFFFFFF) > 2139095040 && (num726 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num726 | 0x400000)) : (((num727 & 0x7FFFFFFF) > 2139095040 && (num727 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num727 | 0x400000)) : (((num726 & 0x7FFFFFFF) > 2139095040) ? (((num727 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num726 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num727)) : (((num727 & 0x7FFFFFFF) > 2139095040) ? (((num726 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num727 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num726)) : ((!(num725 < num724)) ? num724 : num725))))))))
				{
					float num728 = virtualLiveDefaultTargetDpi / dpi3;
					float num729 = (float)maxHeight2 / (float)height7;
					float num730 = 1f;
					float num731 = num729;
					uint num732 = (uint)global::System.BitConverter.SingleToInt32Bits(num731);
					uint num733 = (uint)global::System.BitConverter.SingleToInt32Bits(num730);
					if (num728 > ((num731 == num730) ? global::System.BitConverter.Int32BitsToSingle((int)(num732 | num733)) : (((num732 & 0x7FFFFFFF) > 2139095040 && (num732 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num732 | 0x400000)) : (((num733 & 0x7FFFFFFF) > 2139095040 && (num733 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num733 | 0x400000)) : (((num732 & 0x7FFFFFFF) > 2139095040) ? (((num733 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num732 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num733)) : (((num733 & 0x7FFFFFFF) > 2139095040) ? (((num732 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num733 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num732)) : ((!(num731 < num730)) ? num730 : num731)))))))
					{
						float num734 = (float)maxHeight2 / (float)height7;
						float num735 = 1f;
						float num736 = num734;
						uint num737 = (uint)global::System.BitConverter.SingleToInt32Bits(num736);
						uint num738 = (uint)global::System.BitConverter.SingleToInt32Bits(num735);
						num739 = ((num736 == num735) ? global::System.BitConverter.Int32BitsToSingle((int)(num737 | num738)) : (((num737 & 0x7FFFFFFF) > 2139095040 && (num737 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num737 | 0x400000)) : (((num738 & 0x7FFFFFFF) > 2139095040 && (num738 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num738 | 0x400000)) : (((num737 & 0x7FFFFFFF) > 2139095040) ? (((num738 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num737 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num738)) : (((num738 & 0x7FFFFFFF) > 2139095040) ? (((num737 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num738 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num737)) : ((!(num736 < num735)) ? num735 : num736))))));
					}
					else
					{
						num739 = virtualLiveDefaultTargetDpi / dpi3;
					}
				}
				else
				{
					float num740 = (float)minHeight3 / (float)height7;
					float num741 = 1f;
					float num742 = num740;
					uint num743 = (uint)global::System.BitConverter.SingleToInt32Bits(num742);
					uint num744 = (uint)global::System.BitConverter.SingleToInt32Bits(num741);
					num739 = ((num742 == num741) ? global::System.BitConverter.Int32BitsToSingle((int)(num743 | num744)) : (((num743 & 0x7FFFFFFF) > 2139095040 && (num743 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num743 | 0x400000)) : (((num744 & 0x7FFFFFFF) > 2139095040 && (num744 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num744 | 0x400000)) : (((num743 & 0x7FFFFFFF) > 2139095040) ? (((num744 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num743 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num744)) : (((num744 & 0x7FFFFFFF) > 2139095040) ? (((num743 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num744 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num743)) : ((!(num742 < num741)) ? num741 : num742))))));
				}
				float num745 = num739 * (float)width7;
				num721 = (uint)((num745 == num745) ? ((!(num745 < 2.1474836E+09f)) ? int.MaxValue : ((num745 > -2.1474836E+09f) ? ((int)num745) : int.MinValue)) : 0);
			}
			virtualLiveDefaultDPISize.width = (int)num697 | (int)(num721 & 0xFFFFFFFFL);
			float num746 = virtualLiveDefaultTargetDpi / dpi3;
			float num747 = (float)minHeight3 / (float)height7;
			float num748 = 1f;
			float num749 = num747;
			uint num750 = (uint)global::System.BitConverter.SingleToInt32Bits(num749);
			uint num751 = (uint)global::System.BitConverter.SingleToInt32Bits(num748);
			float num763;
			if (!(num746 < ((num749 == num748) ? global::System.BitConverter.Int32BitsToSingle((int)(num750 | num751)) : (((num750 & 0x7FFFFFFF) > 2139095040 && (num750 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num750 | 0x400000)) : (((num751 & 0x7FFFFFFF) > 2139095040 && (num751 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num751 | 0x400000)) : (((num750 & 0x7FFFFFFF) > 2139095040) ? (((num751 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num750 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num751)) : (((num751 & 0x7FFFFFFF) > 2139095040) ? (((num750 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num751 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num750)) : ((!(num749 < num748)) ? num748 : num749))))))))
			{
				float num752 = virtualLiveDefaultTargetDpi / dpi3;
				float num753 = (float)maxHeight2 / (float)height7;
				float num754 = 1f;
				float num755 = num753;
				uint num756 = (uint)global::System.BitConverter.SingleToInt32Bits(num755);
				uint num757 = (uint)global::System.BitConverter.SingleToInt32Bits(num754);
				if (num752 > ((num755 == num754) ? global::System.BitConverter.Int32BitsToSingle((int)(num756 | num757)) : (((num756 & 0x7FFFFFFF) > 2139095040 && (num756 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num756 | 0x400000)) : (((num757 & 0x7FFFFFFF) > 2139095040 && (num757 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num757 | 0x400000)) : (((num756 & 0x7FFFFFFF) > 2139095040) ? (((num757 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num756 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num757)) : (((num757 & 0x7FFFFFFF) > 2139095040) ? (((num756 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num757 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num756)) : ((!(num755 < num754)) ? num754 : num755)))))))
				{
					float num758 = (float)maxHeight2 / (float)height7;
					float num759 = 1f;
					float num760 = num758;
					uint num761 = (uint)global::System.BitConverter.SingleToInt32Bits(num760);
					uint num762 = (uint)global::System.BitConverter.SingleToInt32Bits(num759);
					num763 = ((num760 == num759) ? global::System.BitConverter.Int32BitsToSingle((int)(num761 | num762)) : (((num761 & 0x7FFFFFFF) > 2139095040 && (num761 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num761 | 0x400000)) : (((num762 & 0x7FFFFFFF) > 2139095040 && (num762 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num762 | 0x400000)) : (((num761 & 0x7FFFFFFF) > 2139095040) ? (((num762 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num761 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num762)) : (((num762 & 0x7FFFFFFF) > 2139095040) ? (((num761 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num762 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num761)) : ((!(num760 < num759)) ? num759 : num760))))));
				}
				else
				{
					num763 = virtualLiveDefaultTargetDpi / dpi3;
				}
			}
			else
			{
				float num764 = (float)minHeight3 / (float)height7;
				float num765 = 1f;
				float num766 = num764;
				uint num767 = (uint)global::System.BitConverter.SingleToInt32Bits(num766);
				uint num768 = (uint)global::System.BitConverter.SingleToInt32Bits(num765);
				num763 = ((num766 == num765) ? global::System.BitConverter.Int32BitsToSingle((int)(num767 | num768)) : (((num767 & 0x7FFFFFFF) > 2139095040 && (num767 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num767 | 0x400000)) : (((num768 & 0x7FFFFFFF) > 2139095040 && (num768 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num768 | 0x400000)) : (((num767 & 0x7FFFFFFF) > 2139095040) ? (((num768 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num767 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num768)) : (((num768 & 0x7FFFFFFF) > 2139095040) ? (((num767 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num768 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num767)) : ((!(num766 < num765)) ? num765 : num766))))));
			}
			long num769;
			if (num763 * (float)height7 == float.PositiveInfinity)
			{
				num769 = long.MinValue;
			}
			else
			{
				float num770 = virtualLiveDefaultTargetDpi / dpi3;
				float num771 = (float)minHeight3 / (float)height7;
				float num772 = 1f;
				float num773 = num771;
				uint num774 = (uint)global::System.BitConverter.SingleToInt32Bits(num773);
				uint num775 = (uint)global::System.BitConverter.SingleToInt32Bits(num772);
				float num787;
				if (!(num770 < ((num773 == num772) ? global::System.BitConverter.Int32BitsToSingle((int)(num774 | num775)) : (((num774 & 0x7FFFFFFF) > 2139095040 && (num774 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num774 | 0x400000)) : (((num775 & 0x7FFFFFFF) > 2139095040 && (num775 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num775 | 0x400000)) : (((num774 & 0x7FFFFFFF) > 2139095040) ? (((num775 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num774 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num775)) : (((num775 & 0x7FFFFFFF) > 2139095040) ? (((num774 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num775 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num774)) : ((!(num773 < num772)) ? num772 : num773))))))))
				{
					float num776 = virtualLiveDefaultTargetDpi / dpi3;
					float num777 = (float)maxHeight2 / (float)height7;
					float num778 = 1f;
					float num779 = num777;
					uint num780 = (uint)global::System.BitConverter.SingleToInt32Bits(num779);
					uint num781 = (uint)global::System.BitConverter.SingleToInt32Bits(num778);
					if (num776 > ((num779 == num778) ? global::System.BitConverter.Int32BitsToSingle((int)(num780 | num781)) : (((num780 & 0x7FFFFFFF) > 2139095040 && (num780 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num780 | 0x400000)) : (((num781 & 0x7FFFFFFF) > 2139095040 && (num781 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num781 | 0x400000)) : (((num780 & 0x7FFFFFFF) > 2139095040) ? (((num781 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num780 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num781)) : (((num781 & 0x7FFFFFFF) > 2139095040) ? (((num780 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num781 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num780)) : ((!(num779 < num778)) ? num778 : num779)))))))
					{
						float num782 = (float)maxHeight2 / (float)height7;
						float num783 = 1f;
						float num784 = num782;
						uint num785 = (uint)global::System.BitConverter.SingleToInt32Bits(num784);
						uint num786 = (uint)global::System.BitConverter.SingleToInt32Bits(num783);
						num787 = ((num784 == num783) ? global::System.BitConverter.Int32BitsToSingle((int)(num785 | num786)) : (((num785 & 0x7FFFFFFF) > 2139095040 && (num785 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num785 | 0x400000)) : (((num786 & 0x7FFFFFFF) > 2139095040 && (num786 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num786 | 0x400000)) : (((num785 & 0x7FFFFFFF) > 2139095040) ? (((num786 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num785 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num786)) : (((num786 & 0x7FFFFFFF) > 2139095040) ? (((num785 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num786 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num785)) : ((!(num784 < num783)) ? num783 : num784))))));
					}
					else
					{
						num787 = virtualLiveDefaultTargetDpi / dpi3;
					}
				}
				else
				{
					float num788 = (float)minHeight3 / (float)height7;
					float num789 = 1f;
					float num790 = num788;
					uint num791 = (uint)global::System.BitConverter.SingleToInt32Bits(num790);
					uint num792 = (uint)global::System.BitConverter.SingleToInt32Bits(num789);
					num787 = ((num790 == num789) ? global::System.BitConverter.Int32BitsToSingle((int)(num791 | num792)) : (((num791 & 0x7FFFFFFF) > 2139095040 && (num791 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num791 | 0x400000)) : (((num792 & 0x7FFFFFFF) > 2139095040 && (num792 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num792 | 0x400000)) : (((num791 & 0x7FFFFFFF) > 2139095040) ? (((num792 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num791 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num792)) : (((num792 & 0x7FFFFFFF) > 2139095040) ? (((num791 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num792 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num791)) : ((!(num790 < num789)) ? num789 : num790))))));
				}
				float num793 = num787 * (float)height7;
				num769 = (long)((ulong)(uint)((num793 == num793) ? ((!(num793 < 2.1474836E+09f)) ? int.MaxValue : ((num793 > -2.1474836E+09f) ? ((int)num793) : int.MinValue)) : 0) << 32);
			}
			uint num794 = (uint)((ulong)num769 >> 32);
			float num795 = virtualLiveDefaultTargetDpi / dpi3;
			float num796 = (float)minHeight3 / (float)height7;
			float num797 = 1f;
			float num798 = num796;
			uint num799 = (uint)global::System.BitConverter.SingleToInt32Bits(num798);
			uint num800 = (uint)global::System.BitConverter.SingleToInt32Bits(num797);
			float num812;
			if (!(num795 < ((num798 == num797) ? global::System.BitConverter.Int32BitsToSingle((int)(num799 | num800)) : (((num799 & 0x7FFFFFFF) > 2139095040 && (num799 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num799 | 0x400000)) : (((num800 & 0x7FFFFFFF) > 2139095040 && (num800 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num800 | 0x400000)) : (((num799 & 0x7FFFFFFF) > 2139095040) ? (((num800 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num799 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num800)) : (((num800 & 0x7FFFFFFF) > 2139095040) ? (((num799 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num800 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num799)) : ((!(num798 < num797)) ? num797 : num798))))))))
			{
				float num801 = virtualLiveDefaultTargetDpi / dpi3;
				float num802 = (float)maxHeight2 / (float)height7;
				float num803 = 1f;
				float num804 = num802;
				uint num805 = (uint)global::System.BitConverter.SingleToInt32Bits(num804);
				uint num806 = (uint)global::System.BitConverter.SingleToInt32Bits(num803);
				if (num801 > ((num804 == num803) ? global::System.BitConverter.Int32BitsToSingle((int)(num805 | num806)) : (((num805 & 0x7FFFFFFF) > 2139095040 && (num805 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num805 | 0x400000)) : (((num806 & 0x7FFFFFFF) > 2139095040 && (num806 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num806 | 0x400000)) : (((num805 & 0x7FFFFFFF) > 2139095040) ? (((num806 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num805 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num806)) : (((num806 & 0x7FFFFFFF) > 2139095040) ? (((num805 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num806 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num805)) : ((!(num804 < num803)) ? num803 : num804)))))))
				{
					float num807 = (float)maxHeight2 / (float)height7;
					float num808 = 1f;
					float num809 = num807;
					uint num810 = (uint)global::System.BitConverter.SingleToInt32Bits(num809);
					uint num811 = (uint)global::System.BitConverter.SingleToInt32Bits(num808);
					num812 = ((num809 == num808) ? global::System.BitConverter.Int32BitsToSingle((int)(num810 | num811)) : (((num810 & 0x7FFFFFFF) > 2139095040 && (num810 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num810 | 0x400000)) : (((num811 & 0x7FFFFFFF) > 2139095040 && (num811 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num811 | 0x400000)) : (((num810 & 0x7FFFFFFF) > 2139095040) ? (((num811 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num810 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num811)) : (((num811 & 0x7FFFFFFF) > 2139095040) ? (((num810 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num811 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num810)) : ((!(num809 < num808)) ? num808 : num809))))));
				}
				else
				{
					num812 = virtualLiveDefaultTargetDpi / dpi3;
				}
			}
			else
			{
				float num813 = (float)minHeight3 / (float)height7;
				float num814 = 1f;
				float num815 = num813;
				uint num816 = (uint)global::System.BitConverter.SingleToInt32Bits(num815);
				uint num817 = (uint)global::System.BitConverter.SingleToInt32Bits(num814);
				num812 = ((num815 == num814) ? global::System.BitConverter.Int32BitsToSingle((int)(num816 | num817)) : (((num816 & 0x7FFFFFFF) > 2139095040 && (num816 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num816 | 0x400000)) : (((num817 & 0x7FFFFFFF) > 2139095040 && (num817 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num817 | 0x400000)) : (((num816 & 0x7FFFFFFF) > 2139095040) ? (((num817 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num816 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num817)) : (((num817 & 0x7FFFFFFF) > 2139095040) ? (((num816 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num817 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num816)) : ((!(num815 < num814)) ? num814 : num815))))));
			}
			long num818;
			if (num812 * (float)width7 == float.PositiveInfinity)
			{
				num818 = 2147483648L;
			}
			else
			{
				float num819 = virtualLiveDefaultTargetDpi / dpi3;
				float num820 = (float)minHeight3 / (float)height7;
				float num821 = 1f;
				float num822 = num820;
				uint num823 = (uint)global::System.BitConverter.SingleToInt32Bits(num822);
				uint num824 = (uint)global::System.BitConverter.SingleToInt32Bits(num821);
				float num836;
				if (!(num819 < ((num822 == num821) ? global::System.BitConverter.Int32BitsToSingle((int)(num823 | num824)) : (((num823 & 0x7FFFFFFF) > 2139095040 && (num823 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num823 | 0x400000)) : (((num824 & 0x7FFFFFFF) > 2139095040 && (num824 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num824 | 0x400000)) : (((num823 & 0x7FFFFFFF) > 2139095040) ? (((num824 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num823 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num824)) : (((num824 & 0x7FFFFFFF) > 2139095040) ? (((num823 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num824 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num823)) : ((!(num822 < num821)) ? num821 : num822))))))))
				{
					float num825 = virtualLiveDefaultTargetDpi / dpi3;
					float num826 = (float)maxHeight2 / (float)height7;
					float num827 = 1f;
					float num828 = num826;
					uint num829 = (uint)global::System.BitConverter.SingleToInt32Bits(num828);
					uint num830 = (uint)global::System.BitConverter.SingleToInt32Bits(num827);
					if (num825 > ((num828 == num827) ? global::System.BitConverter.Int32BitsToSingle((int)(num829 | num830)) : (((num829 & 0x7FFFFFFF) > 2139095040 && (num829 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num829 | 0x400000)) : (((num830 & 0x7FFFFFFF) > 2139095040 && (num830 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num830 | 0x400000)) : (((num829 & 0x7FFFFFFF) > 2139095040) ? (((num830 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num829 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num830)) : (((num830 & 0x7FFFFFFF) > 2139095040) ? (((num829 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num830 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num829)) : ((!(num828 < num827)) ? num827 : num828)))))))
					{
						float num831 = (float)maxHeight2 / (float)height7;
						float num832 = 1f;
						float num833 = num831;
						uint num834 = (uint)global::System.BitConverter.SingleToInt32Bits(num833);
						uint num835 = (uint)global::System.BitConverter.SingleToInt32Bits(num832);
						num836 = ((num833 == num832) ? global::System.BitConverter.Int32BitsToSingle((int)(num834 | num835)) : (((num834 & 0x7FFFFFFF) > 2139095040 && (num834 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num834 | 0x400000)) : (((num835 & 0x7FFFFFFF) > 2139095040 && (num835 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num835 | 0x400000)) : (((num834 & 0x7FFFFFFF) > 2139095040) ? (((num835 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num834 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num835)) : (((num835 & 0x7FFFFFFF) > 2139095040) ? (((num834 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num835 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num834)) : ((!(num833 < num832)) ? num832 : num833))))));
					}
					else
					{
						num836 = virtualLiveDefaultTargetDpi / dpi3;
					}
				}
				else
				{
					float num837 = (float)minHeight3 / (float)height7;
					float num838 = 1f;
					float num839 = num837;
					uint num840 = (uint)global::System.BitConverter.SingleToInt32Bits(num839);
					uint num841 = (uint)global::System.BitConverter.SingleToInt32Bits(num838);
					num836 = ((num839 == num838) ? global::System.BitConverter.Int32BitsToSingle((int)(num840 | num841)) : (((num840 & 0x7FFFFFFF) > 2139095040 && (num840 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num840 | 0x400000)) : (((num841 & 0x7FFFFFFF) > 2139095040 && (num841 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num841 | 0x400000)) : (((num840 & 0x7FFFFFFF) > 2139095040) ? (((num841 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num840 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num841)) : (((num841 & 0x7FFFFFFF) > 2139095040) ? (((num840 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num841 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num840)) : ((!(num839 < num838)) ? num838 : num839))))));
				}
				float num842 = num836 * (float)width7;
				num818 = (uint)((num842 == num842) ? ((!(num842 < 2.1474836E+09f)) ? int.MaxValue : ((num842 > -2.1474836E+09f) ? ((int)num842) : int.MinValue)) : 0);
			}
			virtualLiveDefaultDPISize.height = (int)num794 | (int)((ulong)num818 >> 32);
			VirtualLiveDefaultDPISize = virtualLiveDefaultDPISize;
			float streamingLiveLowDpi = StreamingLiveLowDpi;
			float dpi4 = global::UnityEngine.Screen.dpi;
			int minHeight4 = MinHeight;
			int maxHeight3 = MaxHeight;
			int width8 = DefaultSize.width;
			int height8 = DefaultSize.height;
			ScreenSize streamingLiveLowDPISize = default;
			float num843 = streamingLiveLowDpi / dpi4;
			float num844 = (float)minHeight4 / (float)height8;
			float num845 = 1f;
			float num846 = num844;
			uint num847 = (uint)global::System.BitConverter.SingleToInt32Bits(num846);
			uint num848 = (uint)global::System.BitConverter.SingleToInt32Bits(num845);
			float num860;
			if (!(num843 < ((num846 == num845) ? global::System.BitConverter.Int32BitsToSingle((int)(num847 | num848)) : (((num847 & 0x7FFFFFFF) > 2139095040 && (num847 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num847 | 0x400000)) : (((num848 & 0x7FFFFFFF) > 2139095040 && (num848 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num848 | 0x400000)) : (((num847 & 0x7FFFFFFF) > 2139095040) ? (((num848 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num847 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num848)) : (((num848 & 0x7FFFFFFF) > 2139095040) ? (((num847 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num848 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num847)) : ((!(num846 < num845)) ? num845 : num846))))))))
			{
				float num849 = streamingLiveLowDpi / dpi4;
				float num850 = (float)maxHeight3 / (float)height8;
				float num851 = 1f;
				float num852 = num850;
				uint num853 = (uint)global::System.BitConverter.SingleToInt32Bits(num852);
				uint num854 = (uint)global::System.BitConverter.SingleToInt32Bits(num851);
				if (num849 > ((num852 == num851) ? global::System.BitConverter.Int32BitsToSingle((int)(num853 | num854)) : (((num853 & 0x7FFFFFFF) > 2139095040 && (num853 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num853 | 0x400000)) : (((num854 & 0x7FFFFFFF) > 2139095040 && (num854 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num854 | 0x400000)) : (((num853 & 0x7FFFFFFF) > 2139095040) ? (((num854 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num853 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num854)) : (((num854 & 0x7FFFFFFF) > 2139095040) ? (((num853 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num854 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num853)) : ((!(num852 < num851)) ? num851 : num852)))))))
				{
					float num855 = (float)maxHeight3 / (float)height8;
					float num856 = 1f;
					float num857 = num855;
					uint num858 = (uint)global::System.BitConverter.SingleToInt32Bits(num857);
					uint num859 = (uint)global::System.BitConverter.SingleToInt32Bits(num856);
					num860 = ((num857 == num856) ? global::System.BitConverter.Int32BitsToSingle((int)(num858 | num859)) : (((num858 & 0x7FFFFFFF) > 2139095040 && (num858 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num858 | 0x400000)) : (((num859 & 0x7FFFFFFF) > 2139095040 && (num859 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num859 | 0x400000)) : (((num858 & 0x7FFFFFFF) > 2139095040) ? (((num859 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num858 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num859)) : (((num859 & 0x7FFFFFFF) > 2139095040) ? (((num858 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num859 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num858)) : ((!(num857 < num856)) ? num856 : num857))))));
				}
				else
				{
					num860 = streamingLiveLowDpi / dpi4;
				}
			}
			else
			{
				float num861 = (float)minHeight4 / (float)height8;
				float num862 = 1f;
				float num863 = num861;
				uint num864 = (uint)global::System.BitConverter.SingleToInt32Bits(num863);
				uint num865 = (uint)global::System.BitConverter.SingleToInt32Bits(num862);
				num860 = ((num863 == num862) ? global::System.BitConverter.Int32BitsToSingle((int)(num864 | num865)) : (((num864 & 0x7FFFFFFF) > 2139095040 && (num864 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num864 | 0x400000)) : (((num865 & 0x7FFFFFFF) > 2139095040 && (num865 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num865 | 0x400000)) : (((num864 & 0x7FFFFFFF) > 2139095040) ? (((num865 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num864 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num865)) : (((num865 & 0x7FFFFFFF) > 2139095040) ? (((num864 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num865 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num864)) : ((!(num863 < num862)) ? num862 : num863))))));
			}
			long num866;
			if (num860 * (float)height8 == float.PositiveInfinity)
			{
				num866 = long.MinValue;
			}
			else
			{
				float num867 = streamingLiveLowDpi / dpi4;
				float num868 = (float)minHeight4 / (float)height8;
				float num869 = 1f;
				float num870 = num868;
				uint num871 = (uint)global::System.BitConverter.SingleToInt32Bits(num870);
				uint num872 = (uint)global::System.BitConverter.SingleToInt32Bits(num869);
				float num884;
				if (!(num867 < ((num870 == num869) ? global::System.BitConverter.Int32BitsToSingle((int)(num871 | num872)) : (((num871 & 0x7FFFFFFF) > 2139095040 && (num871 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num871 | 0x400000)) : (((num872 & 0x7FFFFFFF) > 2139095040 && (num872 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num872 | 0x400000)) : (((num871 & 0x7FFFFFFF) > 2139095040) ? (((num872 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num871 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num872)) : (((num872 & 0x7FFFFFFF) > 2139095040) ? (((num871 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num872 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num871)) : ((!(num870 < num869)) ? num869 : num870))))))))
				{
					float num873 = streamingLiveLowDpi / dpi4;
					float num874 = (float)maxHeight3 / (float)height8;
					float num875 = 1f;
					float num876 = num874;
					uint num877 = (uint)global::System.BitConverter.SingleToInt32Bits(num876);
					uint num878 = (uint)global::System.BitConverter.SingleToInt32Bits(num875);
					if (num873 > ((num876 == num875) ? global::System.BitConverter.Int32BitsToSingle((int)(num877 | num878)) : (((num877 & 0x7FFFFFFF) > 2139095040 && (num877 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num877 | 0x400000)) : (((num878 & 0x7FFFFFFF) > 2139095040 && (num878 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num878 | 0x400000)) : (((num877 & 0x7FFFFFFF) > 2139095040) ? (((num878 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num877 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num878)) : (((num878 & 0x7FFFFFFF) > 2139095040) ? (((num877 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num878 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num877)) : ((!(num876 < num875)) ? num875 : num876)))))))
					{
						float num879 = (float)maxHeight3 / (float)height8;
						float num880 = 1f;
						float num881 = num879;
						uint num882 = (uint)global::System.BitConverter.SingleToInt32Bits(num881);
						uint num883 = (uint)global::System.BitConverter.SingleToInt32Bits(num880);
						num884 = ((num881 == num880) ? global::System.BitConverter.Int32BitsToSingle((int)(num882 | num883)) : (((num882 & 0x7FFFFFFF) > 2139095040 && (num882 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num882 | 0x400000)) : (((num883 & 0x7FFFFFFF) > 2139095040 && (num883 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num883 | 0x400000)) : (((num882 & 0x7FFFFFFF) > 2139095040) ? (((num883 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num882 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num883)) : (((num883 & 0x7FFFFFFF) > 2139095040) ? (((num882 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num883 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num882)) : ((!(num881 < num880)) ? num880 : num881))))));
					}
					else
					{
						num884 = streamingLiveLowDpi / dpi4;
					}
				}
				else
				{
					float num885 = (float)minHeight4 / (float)height8;
					float num886 = 1f;
					float num887 = num885;
					uint num888 = (uint)global::System.BitConverter.SingleToInt32Bits(num887);
					uint num889 = (uint)global::System.BitConverter.SingleToInt32Bits(num886);
					num884 = ((num887 == num886) ? global::System.BitConverter.Int32BitsToSingle((int)(num888 | num889)) : (((num888 & 0x7FFFFFFF) > 2139095040 && (num888 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num888 | 0x400000)) : (((num889 & 0x7FFFFFFF) > 2139095040 && (num889 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num889 | 0x400000)) : (((num888 & 0x7FFFFFFF) > 2139095040) ? (((num889 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num888 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num889)) : (((num889 & 0x7FFFFFFF) > 2139095040) ? (((num888 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num889 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num888)) : ((!(num887 < num886)) ? num886 : num887))))));
				}
				float num890 = num884 * (float)height8;
				num866 = (long)((ulong)(uint)((num890 == num890) ? ((!(num890 < 2.1474836E+09f)) ? int.MaxValue : ((num890 > -2.1474836E+09f) ? ((int)num890) : int.MinValue)) : 0) << 32);
			}
			uint num891 = (uint)(num866 & 0xFFFFFFFFL);
			float num892 = streamingLiveLowDpi / dpi4;
			float num893 = (float)minHeight4 / (float)height8;
			float num894 = 1f;
			float num895 = num893;
			uint num896 = (uint)global::System.BitConverter.SingleToInt32Bits(num895);
			uint num897 = (uint)global::System.BitConverter.SingleToInt32Bits(num894);
			float num909;
			if (!(num892 < ((num895 == num894) ? global::System.BitConverter.Int32BitsToSingle((int)(num896 | num897)) : (((num896 & 0x7FFFFFFF) > 2139095040 && (num896 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num896 | 0x400000)) : (((num897 & 0x7FFFFFFF) > 2139095040 && (num897 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num897 | 0x400000)) : (((num896 & 0x7FFFFFFF) > 2139095040) ? (((num897 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num896 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num897)) : (((num897 & 0x7FFFFFFF) > 2139095040) ? (((num896 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num897 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num896)) : ((!(num895 < num894)) ? num894 : num895))))))))
			{
				float num898 = streamingLiveLowDpi / dpi4;
				float num899 = (float)maxHeight3 / (float)height8;
				float num900 = 1f;
				float num901 = num899;
				uint num902 = (uint)global::System.BitConverter.SingleToInt32Bits(num901);
				uint num903 = (uint)global::System.BitConverter.SingleToInt32Bits(num900);
				if (num898 > ((num901 == num900) ? global::System.BitConverter.Int32BitsToSingle((int)(num902 | num903)) : (((num902 & 0x7FFFFFFF) > 2139095040 && (num902 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num902 | 0x400000)) : (((num903 & 0x7FFFFFFF) > 2139095040 && (num903 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num903 | 0x400000)) : (((num902 & 0x7FFFFFFF) > 2139095040) ? (((num903 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num902 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num903)) : (((num903 & 0x7FFFFFFF) > 2139095040) ? (((num902 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num903 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num902)) : ((!(num901 < num900)) ? num900 : num901)))))))
				{
					float num904 = (float)maxHeight3 / (float)height8;
					float num905 = 1f;
					float num906 = num904;
					uint num907 = (uint)global::System.BitConverter.SingleToInt32Bits(num906);
					uint num908 = (uint)global::System.BitConverter.SingleToInt32Bits(num905);
					num909 = ((num906 == num905) ? global::System.BitConverter.Int32BitsToSingle((int)(num907 | num908)) : (((num907 & 0x7FFFFFFF) > 2139095040 && (num907 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num907 | 0x400000)) : (((num908 & 0x7FFFFFFF) > 2139095040 && (num908 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num908 | 0x400000)) : (((num907 & 0x7FFFFFFF) > 2139095040) ? (((num908 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num907 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num908)) : (((num908 & 0x7FFFFFFF) > 2139095040) ? (((num907 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num908 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num907)) : ((!(num906 < num905)) ? num905 : num906))))));
				}
				else
				{
					num909 = streamingLiveLowDpi / dpi4;
				}
			}
			else
			{
				float num910 = (float)minHeight4 / (float)height8;
				float num911 = 1f;
				float num912 = num910;
				uint num913 = (uint)global::System.BitConverter.SingleToInt32Bits(num912);
				uint num914 = (uint)global::System.BitConverter.SingleToInt32Bits(num911);
				num909 = ((num912 == num911) ? global::System.BitConverter.Int32BitsToSingle((int)(num913 | num914)) : (((num913 & 0x7FFFFFFF) > 2139095040 && (num913 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num913 | 0x400000)) : (((num914 & 0x7FFFFFFF) > 2139095040 && (num914 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num914 | 0x400000)) : (((num913 & 0x7FFFFFFF) > 2139095040) ? (((num914 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num913 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num914)) : (((num914 & 0x7FFFFFFF) > 2139095040) ? (((num913 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num914 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num913)) : ((!(num912 < num911)) ? num911 : num912))))));
			}
			long num915;
			if (num909 * (float)width8 == float.PositiveInfinity)
			{
				num915 = 2147483648L;
			}
			else
			{
				float num916 = streamingLiveLowDpi / dpi4;
				float num917 = (float)minHeight4 / (float)height8;
				float num918 = 1f;
				float num919 = num917;
				uint num920 = (uint)global::System.BitConverter.SingleToInt32Bits(num919);
				uint num921 = (uint)global::System.BitConverter.SingleToInt32Bits(num918);
				float num933;
				if (!(num916 < ((num919 == num918) ? global::System.BitConverter.Int32BitsToSingle((int)(num920 | num921)) : (((num920 & 0x7FFFFFFF) > 2139095040 && (num920 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num920 | 0x400000)) : (((num921 & 0x7FFFFFFF) > 2139095040 && (num921 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num921 | 0x400000)) : (((num920 & 0x7FFFFFFF) > 2139095040) ? (((num921 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num920 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num921)) : (((num921 & 0x7FFFFFFF) > 2139095040) ? (((num920 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num921 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num920)) : ((!(num919 < num918)) ? num918 : num919))))))))
				{
					float num922 = streamingLiveLowDpi / dpi4;
					float num923 = (float)maxHeight3 / (float)height8;
					float num924 = 1f;
					float num925 = num923;
					uint num926 = (uint)global::System.BitConverter.SingleToInt32Bits(num925);
					uint num927 = (uint)global::System.BitConverter.SingleToInt32Bits(num924);
					if (num922 > ((num925 == num924) ? global::System.BitConverter.Int32BitsToSingle((int)(num926 | num927)) : (((num926 & 0x7FFFFFFF) > 2139095040 && (num926 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num926 | 0x400000)) : (((num927 & 0x7FFFFFFF) > 2139095040 && (num927 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num927 | 0x400000)) : (((num926 & 0x7FFFFFFF) > 2139095040) ? (((num927 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num926 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num927)) : (((num927 & 0x7FFFFFFF) > 2139095040) ? (((num926 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num927 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num926)) : ((!(num925 < num924)) ? num924 : num925)))))))
					{
						float num928 = (float)maxHeight3 / (float)height8;
						float num929 = 1f;
						float num930 = num928;
						uint num931 = (uint)global::System.BitConverter.SingleToInt32Bits(num930);
						uint num932 = (uint)global::System.BitConverter.SingleToInt32Bits(num929);
						num933 = ((num930 == num929) ? global::System.BitConverter.Int32BitsToSingle((int)(num931 | num932)) : (((num931 & 0x7FFFFFFF) > 2139095040 && (num931 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num931 | 0x400000)) : (((num932 & 0x7FFFFFFF) > 2139095040 && (num932 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num932 | 0x400000)) : (((num931 & 0x7FFFFFFF) > 2139095040) ? (((num932 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num931 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num932)) : (((num932 & 0x7FFFFFFF) > 2139095040) ? (((num931 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num932 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num931)) : ((!(num930 < num929)) ? num929 : num930))))));
					}
					else
					{
						num933 = streamingLiveLowDpi / dpi4;
					}
				}
				else
				{
					float num934 = (float)minHeight4 / (float)height8;
					float num935 = 1f;
					float num936 = num934;
					uint num937 = (uint)global::System.BitConverter.SingleToInt32Bits(num936);
					uint num938 = (uint)global::System.BitConverter.SingleToInt32Bits(num935);
					num933 = ((num936 == num935) ? global::System.BitConverter.Int32BitsToSingle((int)(num937 | num938)) : (((num937 & 0x7FFFFFFF) > 2139095040 && (num937 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num937 | 0x400000)) : (((num938 & 0x7FFFFFFF) > 2139095040 && (num938 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num938 | 0x400000)) : (((num937 & 0x7FFFFFFF) > 2139095040) ? (((num938 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num937 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num938)) : (((num938 & 0x7FFFFFFF) > 2139095040) ? (((num937 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num938 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num937)) : ((!(num936 < num935)) ? num935 : num936))))));
				}
				float num939 = num933 * (float)width8;
				num915 = (uint)((num939 == num939) ? ((!(num939 < 2.1474836E+09f)) ? int.MaxValue : ((num939 > -2.1474836E+09f) ? ((int)num939) : int.MinValue)) : 0);
			}
			streamingLiveLowDPISize.width = (int)num891 | (int)(num915 & 0xFFFFFFFFL);
			float num940 = streamingLiveLowDpi / dpi4;
			float num941 = (float)minHeight4 / (float)height8;
			float num942 = 1f;
			float num943 = num941;
			uint num944 = (uint)global::System.BitConverter.SingleToInt32Bits(num943);
			uint num945 = (uint)global::System.BitConverter.SingleToInt32Bits(num942);
			float num957;
			if (!(num940 < ((num943 == num942) ? global::System.BitConverter.Int32BitsToSingle((int)(num944 | num945)) : (((num944 & 0x7FFFFFFF) > 2139095040 && (num944 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num944 | 0x400000)) : (((num945 & 0x7FFFFFFF) > 2139095040 && (num945 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num945 | 0x400000)) : (((num944 & 0x7FFFFFFF) > 2139095040) ? (((num945 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num944 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num945)) : (((num945 & 0x7FFFFFFF) > 2139095040) ? (((num944 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num945 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num944)) : ((!(num943 < num942)) ? num942 : num943))))))))
			{
				float num946 = streamingLiveLowDpi / dpi4;
				float num947 = (float)maxHeight3 / (float)height8;
				float num948 = 1f;
				float num949 = num947;
				uint num950 = (uint)global::System.BitConverter.SingleToInt32Bits(num949);
				uint num951 = (uint)global::System.BitConverter.SingleToInt32Bits(num948);
				if (num946 > ((num949 == num948) ? global::System.BitConverter.Int32BitsToSingle((int)(num950 | num951)) : (((num950 & 0x7FFFFFFF) > 2139095040 && (num950 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num950 | 0x400000)) : (((num951 & 0x7FFFFFFF) > 2139095040 && (num951 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num951 | 0x400000)) : (((num950 & 0x7FFFFFFF) > 2139095040) ? (((num951 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num950 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num951)) : (((num951 & 0x7FFFFFFF) > 2139095040) ? (((num950 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num951 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num950)) : ((!(num949 < num948)) ? num948 : num949)))))))
				{
					float num952 = (float)maxHeight3 / (float)height8;
					float num953 = 1f;
					float num954 = num952;
					uint num955 = (uint)global::System.BitConverter.SingleToInt32Bits(num954);
					uint num956 = (uint)global::System.BitConverter.SingleToInt32Bits(num953);
					num957 = ((num954 == num953) ? global::System.BitConverter.Int32BitsToSingle((int)(num955 | num956)) : (((num955 & 0x7FFFFFFF) > 2139095040 && (num955 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num955 | 0x400000)) : (((num956 & 0x7FFFFFFF) > 2139095040 && (num956 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num956 | 0x400000)) : (((num955 & 0x7FFFFFFF) > 2139095040) ? (((num956 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num955 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num956)) : (((num956 & 0x7FFFFFFF) > 2139095040) ? (((num955 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num956 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num955)) : ((!(num954 < num953)) ? num953 : num954))))));
				}
				else
				{
					num957 = streamingLiveLowDpi / dpi4;
				}
			}
			else
			{
				float num958 = (float)minHeight4 / (float)height8;
				float num959 = 1f;
				float num960 = num958;
				uint num961 = (uint)global::System.BitConverter.SingleToInt32Bits(num960);
				uint num962 = (uint)global::System.BitConverter.SingleToInt32Bits(num959);
				num957 = ((num960 == num959) ? global::System.BitConverter.Int32BitsToSingle((int)(num961 | num962)) : (((num961 & 0x7FFFFFFF) > 2139095040 && (num961 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num961 | 0x400000)) : (((num962 & 0x7FFFFFFF) > 2139095040 && (num962 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num962 | 0x400000)) : (((num961 & 0x7FFFFFFF) > 2139095040) ? (((num962 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num961 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num962)) : (((num962 & 0x7FFFFFFF) > 2139095040) ? (((num961 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num962 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num961)) : ((!(num960 < num959)) ? num959 : num960))))));
			}
			long num963;
			if (num957 * (float)height8 == float.PositiveInfinity)
			{
				num963 = long.MinValue;
			}
			else
			{
				float num964 = streamingLiveLowDpi / dpi4;
				float num965 = (float)minHeight4 / (float)height8;
				float num966 = 1f;
				float num967 = num965;
				uint num968 = (uint)global::System.BitConverter.SingleToInt32Bits(num967);
				uint num969 = (uint)global::System.BitConverter.SingleToInt32Bits(num966);
				float num981;
				if (!(num964 < ((num967 == num966) ? global::System.BitConverter.Int32BitsToSingle((int)(num968 | num969)) : (((num968 & 0x7FFFFFFF) > 2139095040 && (num968 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num968 | 0x400000)) : (((num969 & 0x7FFFFFFF) > 2139095040 && (num969 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num969 | 0x400000)) : (((num968 & 0x7FFFFFFF) > 2139095040) ? (((num969 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num968 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num969)) : (((num969 & 0x7FFFFFFF) > 2139095040) ? (((num968 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num969 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num968)) : ((!(num967 < num966)) ? num966 : num967))))))))
				{
					float num970 = streamingLiveLowDpi / dpi4;
					float num971 = (float)maxHeight3 / (float)height8;
					float num972 = 1f;
					float num973 = num971;
					uint num974 = (uint)global::System.BitConverter.SingleToInt32Bits(num973);
					uint num975 = (uint)global::System.BitConverter.SingleToInt32Bits(num972);
					if (num970 > ((num973 == num972) ? global::System.BitConverter.Int32BitsToSingle((int)(num974 | num975)) : (((num974 & 0x7FFFFFFF) > 2139095040 && (num974 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num974 | 0x400000)) : (((num975 & 0x7FFFFFFF) > 2139095040 && (num975 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num975 | 0x400000)) : (((num974 & 0x7FFFFFFF) > 2139095040) ? (((num975 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num974 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num975)) : (((num975 & 0x7FFFFFFF) > 2139095040) ? (((num974 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num975 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num974)) : ((!(num973 < num972)) ? num972 : num973)))))))
					{
						float num976 = (float)maxHeight3 / (float)height8;
						float num977 = 1f;
						float num978 = num976;
						uint num979 = (uint)global::System.BitConverter.SingleToInt32Bits(num978);
						uint num980 = (uint)global::System.BitConverter.SingleToInt32Bits(num977);
						num981 = ((num978 == num977) ? global::System.BitConverter.Int32BitsToSingle((int)(num979 | num980)) : (((num979 & 0x7FFFFFFF) > 2139095040 && (num979 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num979 | 0x400000)) : (((num980 & 0x7FFFFFFF) > 2139095040 && (num980 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num980 | 0x400000)) : (((num979 & 0x7FFFFFFF) > 2139095040) ? (((num980 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num979 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num980)) : (((num980 & 0x7FFFFFFF) > 2139095040) ? (((num979 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num980 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num979)) : ((!(num978 < num977)) ? num977 : num978))))));
					}
					else
					{
						num981 = streamingLiveLowDpi / dpi4;
					}
				}
				else
				{
					float num982 = (float)minHeight4 / (float)height8;
					float num983 = 1f;
					float num984 = num982;
					uint num985 = (uint)global::System.BitConverter.SingleToInt32Bits(num984);
					uint num986 = (uint)global::System.BitConverter.SingleToInt32Bits(num983);
					num981 = ((num984 == num983) ? global::System.BitConverter.Int32BitsToSingle((int)(num985 | num986)) : (((num985 & 0x7FFFFFFF) > 2139095040 && (num985 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num985 | 0x400000)) : (((num986 & 0x7FFFFFFF) > 2139095040 && (num986 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num986 | 0x400000)) : (((num985 & 0x7FFFFFFF) > 2139095040) ? (((num986 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num985 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num986)) : (((num986 & 0x7FFFFFFF) > 2139095040) ? (((num985 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num986 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num985)) : ((!(num984 < num983)) ? num983 : num984))))));
				}
				float num987 = num981 * (float)height8;
				num963 = (long)((ulong)(uint)((num987 == num987) ? ((!(num987 < 2.1474836E+09f)) ? int.MaxValue : ((num987 > -2.1474836E+09f) ? ((int)num987) : int.MinValue)) : 0) << 32);
			}
			uint num988 = (uint)((ulong)num963 >> 32);
			float num989 = streamingLiveLowDpi / dpi4;
			float num990 = (float)minHeight4 / (float)height8;
			float num991 = 1f;
			float num992 = num990;
			uint num993 = (uint)global::System.BitConverter.SingleToInt32Bits(num992);
			uint num994 = (uint)global::System.BitConverter.SingleToInt32Bits(num991);
			float num1006;
			if (!(num989 < ((num992 == num991) ? global::System.BitConverter.Int32BitsToSingle((int)(num993 | num994)) : (((num993 & 0x7FFFFFFF) > 2139095040 && (num993 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num993 | 0x400000)) : (((num994 & 0x7FFFFFFF) > 2139095040 && (num994 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num994 | 0x400000)) : (((num993 & 0x7FFFFFFF) > 2139095040) ? (((num994 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num993 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num994)) : (((num994 & 0x7FFFFFFF) > 2139095040) ? (((num993 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num994 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num993)) : ((!(num992 < num991)) ? num991 : num992))))))))
			{
				float num995 = streamingLiveLowDpi / dpi4;
				float num996 = (float)maxHeight3 / (float)height8;
				float num997 = 1f;
				float num998 = num996;
				uint num999 = (uint)global::System.BitConverter.SingleToInt32Bits(num998);
				uint num1000 = (uint)global::System.BitConverter.SingleToInt32Bits(num997);
				if (num995 > ((num998 == num997) ? global::System.BitConverter.Int32BitsToSingle((int)(num999 | num1000)) : (((num999 & 0x7FFFFFFF) > 2139095040 && (num999 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num999 | 0x400000)) : (((num1000 & 0x7FFFFFFF) > 2139095040 && (num1000 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1000 | 0x400000)) : (((num999 & 0x7FFFFFFF) > 2139095040) ? (((num1000 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num999 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1000)) : (((num1000 & 0x7FFFFFFF) > 2139095040) ? (((num999 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1000 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num999)) : ((!(num998 < num997)) ? num997 : num998)))))))
				{
					float num1001 = (float)maxHeight3 / (float)height8;
					float num1002 = 1f;
					float num1003 = num1001;
					uint num1004 = (uint)global::System.BitConverter.SingleToInt32Bits(num1003);
					uint num1005 = (uint)global::System.BitConverter.SingleToInt32Bits(num1002);
					num1006 = ((num1003 == num1002) ? global::System.BitConverter.Int32BitsToSingle((int)(num1004 | num1005)) : (((num1004 & 0x7FFFFFFF) > 2139095040 && (num1004 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1004 | 0x400000)) : (((num1005 & 0x7FFFFFFF) > 2139095040 && (num1005 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1005 | 0x400000)) : (((num1004 & 0x7FFFFFFF) > 2139095040) ? (((num1005 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1004 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1005)) : (((num1005 & 0x7FFFFFFF) > 2139095040) ? (((num1004 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1005 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1004)) : ((!(num1003 < num1002)) ? num1002 : num1003))))));
				}
				else
				{
					num1006 = streamingLiveLowDpi / dpi4;
				}
			}
			else
			{
				float num1007 = (float)minHeight4 / (float)height8;
				float num1008 = 1f;
				float num1009 = num1007;
				uint num1010 = (uint)global::System.BitConverter.SingleToInt32Bits(num1009);
				uint num1011 = (uint)global::System.BitConverter.SingleToInt32Bits(num1008);
				num1006 = ((num1009 == num1008) ? global::System.BitConverter.Int32BitsToSingle((int)(num1010 | num1011)) : (((num1010 & 0x7FFFFFFF) > 2139095040 && (num1010 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1010 | 0x400000)) : (((num1011 & 0x7FFFFFFF) > 2139095040 && (num1011 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1011 | 0x400000)) : (((num1010 & 0x7FFFFFFF) > 2139095040) ? (((num1011 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1010 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1011)) : (((num1011 & 0x7FFFFFFF) > 2139095040) ? (((num1010 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1011 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1010)) : ((!(num1009 < num1008)) ? num1008 : num1009))))));
			}
			long num1012;
			if (num1006 * (float)width8 == float.PositiveInfinity)
			{
				num1012 = 2147483648L;
			}
			else
			{
				float num1013 = streamingLiveLowDpi / dpi4;
				float num1014 = (float)minHeight4 / (float)height8;
				float num1015 = 1f;
				float num1016 = num1014;
				uint num1017 = (uint)global::System.BitConverter.SingleToInt32Bits(num1016);
				uint num1018 = (uint)global::System.BitConverter.SingleToInt32Bits(num1015);
				float num1030;
				if (!(num1013 < ((num1016 == num1015) ? global::System.BitConverter.Int32BitsToSingle((int)(num1017 | num1018)) : (((num1017 & 0x7FFFFFFF) > 2139095040 && (num1017 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1017 | 0x400000)) : (((num1018 & 0x7FFFFFFF) > 2139095040 && (num1018 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1018 | 0x400000)) : (((num1017 & 0x7FFFFFFF) > 2139095040) ? (((num1018 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1017 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1018)) : (((num1018 & 0x7FFFFFFF) > 2139095040) ? (((num1017 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1018 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1017)) : ((!(num1016 < num1015)) ? num1015 : num1016))))))))
				{
					float num1019 = streamingLiveLowDpi / dpi4;
					float num1020 = (float)maxHeight3 / (float)height8;
					float num1021 = 1f;
					float num1022 = num1020;
					uint num1023 = (uint)global::System.BitConverter.SingleToInt32Bits(num1022);
					uint num1024 = (uint)global::System.BitConverter.SingleToInt32Bits(num1021);
					if (num1019 > ((num1022 == num1021) ? global::System.BitConverter.Int32BitsToSingle((int)(num1023 | num1024)) : (((num1023 & 0x7FFFFFFF) > 2139095040 && (num1023 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1023 | 0x400000)) : (((num1024 & 0x7FFFFFFF) > 2139095040 && (num1024 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1024 | 0x400000)) : (((num1023 & 0x7FFFFFFF) > 2139095040) ? (((num1024 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1023 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1024)) : (((num1024 & 0x7FFFFFFF) > 2139095040) ? (((num1023 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1024 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1023)) : ((!(num1022 < num1021)) ? num1021 : num1022)))))))
					{
						float num1025 = (float)maxHeight3 / (float)height8;
						float num1026 = 1f;
						float num1027 = num1025;
						uint num1028 = (uint)global::System.BitConverter.SingleToInt32Bits(num1027);
						uint num1029 = (uint)global::System.BitConverter.SingleToInt32Bits(num1026);
						num1030 = ((num1027 == num1026) ? global::System.BitConverter.Int32BitsToSingle((int)(num1028 | num1029)) : (((num1028 & 0x7FFFFFFF) > 2139095040 && (num1028 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1028 | 0x400000)) : (((num1029 & 0x7FFFFFFF) > 2139095040 && (num1029 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1029 | 0x400000)) : (((num1028 & 0x7FFFFFFF) > 2139095040) ? (((num1029 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1028 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1029)) : (((num1029 & 0x7FFFFFFF) > 2139095040) ? (((num1028 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1029 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1028)) : ((!(num1027 < num1026)) ? num1026 : num1027))))));
					}
					else
					{
						num1030 = streamingLiveLowDpi / dpi4;
					}
				}
				else
				{
					float num1031 = (float)minHeight4 / (float)height8;
					float num1032 = 1f;
					float num1033 = num1031;
					uint num1034 = (uint)global::System.BitConverter.SingleToInt32Bits(num1033);
					uint num1035 = (uint)global::System.BitConverter.SingleToInt32Bits(num1032);
					num1030 = ((num1033 == num1032) ? global::System.BitConverter.Int32BitsToSingle((int)(num1034 | num1035)) : (((num1034 & 0x7FFFFFFF) > 2139095040 && (num1034 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1034 | 0x400000)) : (((num1035 & 0x7FFFFFFF) > 2139095040 && (num1035 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1035 | 0x400000)) : (((num1034 & 0x7FFFFFFF) > 2139095040) ? (((num1035 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1034 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1035)) : (((num1035 & 0x7FFFFFFF) > 2139095040) ? (((num1034 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1035 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1034)) : ((!(num1033 < num1032)) ? num1032 : num1033))))));
				}
				float num1036 = num1030 * (float)width8;
				num1012 = (uint)((num1036 == num1036) ? ((!(num1036 < 2.1474836E+09f)) ? int.MaxValue : ((num1036 > -2.1474836E+09f) ? ((int)num1036) : int.MinValue)) : 0);
			}
			streamingLiveLowDPISize.height = (int)num988 | (int)((ulong)num1012 >> 32);
			StreamingLiveLowDPISize = streamingLiveLowDPISize;
			float streamingLiveDefaultDpi = StreamingLiveDefaultDpi;
			float dpi5 = global::UnityEngine.Screen.dpi;
			int minHeight5 = MinHeight;
			int maxHeight4 = MaxHeight;
			int width9 = DefaultSize.width;
			int height9 = DefaultSize.height;
			ScreenSize streamingLiveDefaultDPISize = default;
			float num1037 = streamingLiveDefaultDpi / dpi5;
			float num1038 = (float)minHeight5 / (float)height9;
			float num1039 = 1f;
			float num1040 = num1038;
			uint num1041 = (uint)global::System.BitConverter.SingleToInt32Bits(num1040);
			uint num1042 = (uint)global::System.BitConverter.SingleToInt32Bits(num1039);
			float num1054;
			if (!(num1037 < ((num1040 == num1039) ? global::System.BitConverter.Int32BitsToSingle((int)(num1041 | num1042)) : (((num1041 & 0x7FFFFFFF) > 2139095040 && (num1041 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1041 | 0x400000)) : (((num1042 & 0x7FFFFFFF) > 2139095040 && (num1042 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1042 | 0x400000)) : (((num1041 & 0x7FFFFFFF) > 2139095040) ? (((num1042 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1041 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1042)) : (((num1042 & 0x7FFFFFFF) > 2139095040) ? (((num1041 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1042 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1041)) : ((!(num1040 < num1039)) ? num1039 : num1040))))))))
			{
				float num1043 = streamingLiveDefaultDpi / dpi5;
				float num1044 = (float)maxHeight4 / (float)height9;
				float num1045 = 1f;
				float num1046 = num1044;
				uint num1047 = (uint)global::System.BitConverter.SingleToInt32Bits(num1046);
				uint num1048 = (uint)global::System.BitConverter.SingleToInt32Bits(num1045);
				if (num1043 > ((num1046 == num1045) ? global::System.BitConverter.Int32BitsToSingle((int)(num1047 | num1048)) : (((num1047 & 0x7FFFFFFF) > 2139095040 && (num1047 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1047 | 0x400000)) : (((num1048 & 0x7FFFFFFF) > 2139095040 && (num1048 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1048 | 0x400000)) : (((num1047 & 0x7FFFFFFF) > 2139095040) ? (((num1048 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1047 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1048)) : (((num1048 & 0x7FFFFFFF) > 2139095040) ? (((num1047 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1048 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1047)) : ((!(num1046 < num1045)) ? num1045 : num1046)))))))
				{
					float num1049 = (float)maxHeight4 / (float)height9;
					float num1050 = 1f;
					float num1051 = num1049;
					uint num1052 = (uint)global::System.BitConverter.SingleToInt32Bits(num1051);
					uint num1053 = (uint)global::System.BitConverter.SingleToInt32Bits(num1050);
					num1054 = ((num1051 == num1050) ? global::System.BitConverter.Int32BitsToSingle((int)(num1052 | num1053)) : (((num1052 & 0x7FFFFFFF) > 2139095040 && (num1052 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1052 | 0x400000)) : (((num1053 & 0x7FFFFFFF) > 2139095040 && (num1053 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1053 | 0x400000)) : (((num1052 & 0x7FFFFFFF) > 2139095040) ? (((num1053 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1052 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1053)) : (((num1053 & 0x7FFFFFFF) > 2139095040) ? (((num1052 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1053 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1052)) : ((!(num1051 < num1050)) ? num1050 : num1051))))));
				}
				else
				{
					num1054 = streamingLiveDefaultDpi / dpi5;
				}
			}
			else
			{
				float num1055 = (float)minHeight5 / (float)height9;
				float num1056 = 1f;
				float num1057 = num1055;
				uint num1058 = (uint)global::System.BitConverter.SingleToInt32Bits(num1057);
				uint num1059 = (uint)global::System.BitConverter.SingleToInt32Bits(num1056);
				num1054 = ((num1057 == num1056) ? global::System.BitConverter.Int32BitsToSingle((int)(num1058 | num1059)) : (((num1058 & 0x7FFFFFFF) > 2139095040 && (num1058 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1058 | 0x400000)) : (((num1059 & 0x7FFFFFFF) > 2139095040 && (num1059 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1059 | 0x400000)) : (((num1058 & 0x7FFFFFFF) > 2139095040) ? (((num1059 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1058 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1059)) : (((num1059 & 0x7FFFFFFF) > 2139095040) ? (((num1058 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1059 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1058)) : ((!(num1057 < num1056)) ? num1056 : num1057))))));
			}
			long num1060;
			if (num1054 * (float)height9 == float.PositiveInfinity)
			{
				num1060 = long.MinValue;
			}
			else
			{
				float num1061 = streamingLiveDefaultDpi / dpi5;
				float num1062 = (float)minHeight5 / (float)height9;
				float num1063 = 1f;
				float num1064 = num1062;
				uint num1065 = (uint)global::System.BitConverter.SingleToInt32Bits(num1064);
				uint num1066 = (uint)global::System.BitConverter.SingleToInt32Bits(num1063);
				float num1078;
				if (!(num1061 < ((num1064 == num1063) ? global::System.BitConverter.Int32BitsToSingle((int)(num1065 | num1066)) : (((num1065 & 0x7FFFFFFF) > 2139095040 && (num1065 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1065 | 0x400000)) : (((num1066 & 0x7FFFFFFF) > 2139095040 && (num1066 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1066 | 0x400000)) : (((num1065 & 0x7FFFFFFF) > 2139095040) ? (((num1066 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1065 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1066)) : (((num1066 & 0x7FFFFFFF) > 2139095040) ? (((num1065 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1066 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1065)) : ((!(num1064 < num1063)) ? num1063 : num1064))))))))
				{
					float num1067 = streamingLiveDefaultDpi / dpi5;
					float num1068 = (float)maxHeight4 / (float)height9;
					float num1069 = 1f;
					float num1070 = num1068;
					uint num1071 = (uint)global::System.BitConverter.SingleToInt32Bits(num1070);
					uint num1072 = (uint)global::System.BitConverter.SingleToInt32Bits(num1069);
					if (num1067 > ((num1070 == num1069) ? global::System.BitConverter.Int32BitsToSingle((int)(num1071 | num1072)) : (((num1071 & 0x7FFFFFFF) > 2139095040 && (num1071 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1071 | 0x400000)) : (((num1072 & 0x7FFFFFFF) > 2139095040 && (num1072 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1072 | 0x400000)) : (((num1071 & 0x7FFFFFFF) > 2139095040) ? (((num1072 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1071 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1072)) : (((num1072 & 0x7FFFFFFF) > 2139095040) ? (((num1071 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1072 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1071)) : ((!(num1070 < num1069)) ? num1069 : num1070)))))))
					{
						float num1073 = (float)maxHeight4 / (float)height9;
						float num1074 = 1f;
						float num1075 = num1073;
						uint num1076 = (uint)global::System.BitConverter.SingleToInt32Bits(num1075);
						uint num1077 = (uint)global::System.BitConverter.SingleToInt32Bits(num1074);
						num1078 = ((num1075 == num1074) ? global::System.BitConverter.Int32BitsToSingle((int)(num1076 | num1077)) : (((num1076 & 0x7FFFFFFF) > 2139095040 && (num1076 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1076 | 0x400000)) : (((num1077 & 0x7FFFFFFF) > 2139095040 && (num1077 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1077 | 0x400000)) : (((num1076 & 0x7FFFFFFF) > 2139095040) ? (((num1077 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1076 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1077)) : (((num1077 & 0x7FFFFFFF) > 2139095040) ? (((num1076 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1077 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1076)) : ((!(num1075 < num1074)) ? num1074 : num1075))))));
					}
					else
					{
						num1078 = streamingLiveDefaultDpi / dpi5;
					}
				}
				else
				{
					float num1079 = (float)minHeight5 / (float)height9;
					float num1080 = 1f;
					float num1081 = num1079;
					uint num1082 = (uint)global::System.BitConverter.SingleToInt32Bits(num1081);
					uint num1083 = (uint)global::System.BitConverter.SingleToInt32Bits(num1080);
					num1078 = ((num1081 == num1080) ? global::System.BitConverter.Int32BitsToSingle((int)(num1082 | num1083)) : (((num1082 & 0x7FFFFFFF) > 2139095040 && (num1082 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1082 | 0x400000)) : (((num1083 & 0x7FFFFFFF) > 2139095040 && (num1083 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1083 | 0x400000)) : (((num1082 & 0x7FFFFFFF) > 2139095040) ? (((num1083 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1082 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1083)) : (((num1083 & 0x7FFFFFFF) > 2139095040) ? (((num1082 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1083 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1082)) : ((!(num1081 < num1080)) ? num1080 : num1081))))));
				}
				float num1084 = num1078 * (float)height9;
				num1060 = (long)((ulong)(uint)((num1084 == num1084) ? ((!(num1084 < 2.1474836E+09f)) ? int.MaxValue : ((num1084 > -2.1474836E+09f) ? ((int)num1084) : int.MinValue)) : 0) << 32);
			}
			uint num1085 = (uint)(num1060 & 0xFFFFFFFFL);
			float num1086 = streamingLiveDefaultDpi / dpi5;
			float num1087 = (float)minHeight5 / (float)height9;
			float num1088 = 1f;
			float num1089 = num1087;
			uint num1090 = (uint)global::System.BitConverter.SingleToInt32Bits(num1089);
			uint num1091 = (uint)global::System.BitConverter.SingleToInt32Bits(num1088);
			float num1103;
			if (!(num1086 < ((num1089 == num1088) ? global::System.BitConverter.Int32BitsToSingle((int)(num1090 | num1091)) : (((num1090 & 0x7FFFFFFF) > 2139095040 && (num1090 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1090 | 0x400000)) : (((num1091 & 0x7FFFFFFF) > 2139095040 && (num1091 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1091 | 0x400000)) : (((num1090 & 0x7FFFFFFF) > 2139095040) ? (((num1091 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1090 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1091)) : (((num1091 & 0x7FFFFFFF) > 2139095040) ? (((num1090 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1091 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1090)) : ((!(num1089 < num1088)) ? num1088 : num1089))))))))
			{
				float num1092 = streamingLiveDefaultDpi / dpi5;
				float num1093 = (float)maxHeight4 / (float)height9;
				float num1094 = 1f;
				float num1095 = num1093;
				uint num1096 = (uint)global::System.BitConverter.SingleToInt32Bits(num1095);
				uint num1097 = (uint)global::System.BitConverter.SingleToInt32Bits(num1094);
				if (num1092 > ((num1095 == num1094) ? global::System.BitConverter.Int32BitsToSingle((int)(num1096 | num1097)) : (((num1096 & 0x7FFFFFFF) > 2139095040 && (num1096 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1096 | 0x400000)) : (((num1097 & 0x7FFFFFFF) > 2139095040 && (num1097 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1097 | 0x400000)) : (((num1096 & 0x7FFFFFFF) > 2139095040) ? (((num1097 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1096 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1097)) : (((num1097 & 0x7FFFFFFF) > 2139095040) ? (((num1096 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1097 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1096)) : ((!(num1095 < num1094)) ? num1094 : num1095)))))))
				{
					float num1098 = (float)maxHeight4 / (float)height9;
					float num1099 = 1f;
					float num1100 = num1098;
					uint num1101 = (uint)global::System.BitConverter.SingleToInt32Bits(num1100);
					uint num1102 = (uint)global::System.BitConverter.SingleToInt32Bits(num1099);
					num1103 = ((num1100 == num1099) ? global::System.BitConverter.Int32BitsToSingle((int)(num1101 | num1102)) : (((num1101 & 0x7FFFFFFF) > 2139095040 && (num1101 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1101 | 0x400000)) : (((num1102 & 0x7FFFFFFF) > 2139095040 && (num1102 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1102 | 0x400000)) : (((num1101 & 0x7FFFFFFF) > 2139095040) ? (((num1102 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1101 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1102)) : (((num1102 & 0x7FFFFFFF) > 2139095040) ? (((num1101 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1102 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1101)) : ((!(num1100 < num1099)) ? num1099 : num1100))))));
				}
				else
				{
					num1103 = streamingLiveDefaultDpi / dpi5;
				}
			}
			else
			{
				float num1104 = (float)minHeight5 / (float)height9;
				float num1105 = 1f;
				float num1106 = num1104;
				uint num1107 = (uint)global::System.BitConverter.SingleToInt32Bits(num1106);
				uint num1108 = (uint)global::System.BitConverter.SingleToInt32Bits(num1105);
				num1103 = ((num1106 == num1105) ? global::System.BitConverter.Int32BitsToSingle((int)(num1107 | num1108)) : (((num1107 & 0x7FFFFFFF) > 2139095040 && (num1107 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1107 | 0x400000)) : (((num1108 & 0x7FFFFFFF) > 2139095040 && (num1108 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1108 | 0x400000)) : (((num1107 & 0x7FFFFFFF) > 2139095040) ? (((num1108 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1107 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1108)) : (((num1108 & 0x7FFFFFFF) > 2139095040) ? (((num1107 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1108 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1107)) : ((!(num1106 < num1105)) ? num1105 : num1106))))));
			}
			long num1109;
			if (num1103 * (float)width9 == float.PositiveInfinity)
			{
				num1109 = 2147483648L;
			}
			else
			{
				float num1110 = streamingLiveDefaultDpi / dpi5;
				float num1111 = (float)minHeight5 / (float)height9;
				float num1112 = 1f;
				float num1113 = num1111;
				uint num1114 = (uint)global::System.BitConverter.SingleToInt32Bits(num1113);
				uint num1115 = (uint)global::System.BitConverter.SingleToInt32Bits(num1112);
				float num1127;
				if (!(num1110 < ((num1113 == num1112) ? global::System.BitConverter.Int32BitsToSingle((int)(num1114 | num1115)) : (((num1114 & 0x7FFFFFFF) > 2139095040 && (num1114 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1114 | 0x400000)) : (((num1115 & 0x7FFFFFFF) > 2139095040 && (num1115 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1115 | 0x400000)) : (((num1114 & 0x7FFFFFFF) > 2139095040) ? (((num1115 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1114 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1115)) : (((num1115 & 0x7FFFFFFF) > 2139095040) ? (((num1114 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1115 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1114)) : ((!(num1113 < num1112)) ? num1112 : num1113))))))))
				{
					float num1116 = streamingLiveDefaultDpi / dpi5;
					float num1117 = (float)maxHeight4 / (float)height9;
					float num1118 = 1f;
					float num1119 = num1117;
					uint num1120 = (uint)global::System.BitConverter.SingleToInt32Bits(num1119);
					uint num1121 = (uint)global::System.BitConverter.SingleToInt32Bits(num1118);
					if (num1116 > ((num1119 == num1118) ? global::System.BitConverter.Int32BitsToSingle((int)(num1120 | num1121)) : (((num1120 & 0x7FFFFFFF) > 2139095040 && (num1120 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1120 | 0x400000)) : (((num1121 & 0x7FFFFFFF) > 2139095040 && (num1121 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1121 | 0x400000)) : (((num1120 & 0x7FFFFFFF) > 2139095040) ? (((num1121 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1120 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1121)) : (((num1121 & 0x7FFFFFFF) > 2139095040) ? (((num1120 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1121 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1120)) : ((!(num1119 < num1118)) ? num1118 : num1119)))))))
					{
						float num1122 = (float)maxHeight4 / (float)height9;
						float num1123 = 1f;
						float num1124 = num1122;
						uint num1125 = (uint)global::System.BitConverter.SingleToInt32Bits(num1124);
						uint num1126 = (uint)global::System.BitConverter.SingleToInt32Bits(num1123);
						num1127 = ((num1124 == num1123) ? global::System.BitConverter.Int32BitsToSingle((int)(num1125 | num1126)) : (((num1125 & 0x7FFFFFFF) > 2139095040 && (num1125 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1125 | 0x400000)) : (((num1126 & 0x7FFFFFFF) > 2139095040 && (num1126 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1126 | 0x400000)) : (((num1125 & 0x7FFFFFFF) > 2139095040) ? (((num1126 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1125 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1126)) : (((num1126 & 0x7FFFFFFF) > 2139095040) ? (((num1125 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1126 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1125)) : ((!(num1124 < num1123)) ? num1123 : num1124))))));
					}
					else
					{
						num1127 = streamingLiveDefaultDpi / dpi5;
					}
				}
				else
				{
					float num1128 = (float)minHeight5 / (float)height9;
					float num1129 = 1f;
					float num1130 = num1128;
					uint num1131 = (uint)global::System.BitConverter.SingleToInt32Bits(num1130);
					uint num1132 = (uint)global::System.BitConverter.SingleToInt32Bits(num1129);
					num1127 = ((num1130 == num1129) ? global::System.BitConverter.Int32BitsToSingle((int)(num1131 | num1132)) : (((num1131 & 0x7FFFFFFF) > 2139095040 && (num1131 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1131 | 0x400000)) : (((num1132 & 0x7FFFFFFF) > 2139095040 && (num1132 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1132 | 0x400000)) : (((num1131 & 0x7FFFFFFF) > 2139095040) ? (((num1132 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1131 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1132)) : (((num1132 & 0x7FFFFFFF) > 2139095040) ? (((num1131 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1132 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1131)) : ((!(num1130 < num1129)) ? num1129 : num1130))))));
				}
				float num1133 = num1127 * (float)width9;
				num1109 = (uint)((num1133 == num1133) ? ((!(num1133 < 2.1474836E+09f)) ? int.MaxValue : ((num1133 > -2.1474836E+09f) ? ((int)num1133) : int.MinValue)) : 0);
			}
			streamingLiveDefaultDPISize.width = (int)num1085 | (int)(num1109 & 0xFFFFFFFFL);
			float num1134 = streamingLiveDefaultDpi / dpi5;
			float num1135 = (float)minHeight5 / (float)height9;
			float num1136 = 1f;
			float num1137 = num1135;
			uint num1138 = (uint)global::System.BitConverter.SingleToInt32Bits(num1137);
			uint num1139 = (uint)global::System.BitConverter.SingleToInt32Bits(num1136);
			float num1151;
			if (!(num1134 < ((num1137 == num1136) ? global::System.BitConverter.Int32BitsToSingle((int)(num1138 | num1139)) : (((num1138 & 0x7FFFFFFF) > 2139095040 && (num1138 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1138 | 0x400000)) : (((num1139 & 0x7FFFFFFF) > 2139095040 && (num1139 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1139 | 0x400000)) : (((num1138 & 0x7FFFFFFF) > 2139095040) ? (((num1139 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1138 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1139)) : (((num1139 & 0x7FFFFFFF) > 2139095040) ? (((num1138 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1139 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1138)) : ((!(num1137 < num1136)) ? num1136 : num1137))))))))
			{
				float num1140 = streamingLiveDefaultDpi / dpi5;
				float num1141 = (float)maxHeight4 / (float)height9;
				float num1142 = 1f;
				float num1143 = num1141;
				uint num1144 = (uint)global::System.BitConverter.SingleToInt32Bits(num1143);
				uint num1145 = (uint)global::System.BitConverter.SingleToInt32Bits(num1142);
				if (num1140 > ((num1143 == num1142) ? global::System.BitConverter.Int32BitsToSingle((int)(num1144 | num1145)) : (((num1144 & 0x7FFFFFFF) > 2139095040 && (num1144 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1144 | 0x400000)) : (((num1145 & 0x7FFFFFFF) > 2139095040 && (num1145 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1145 | 0x400000)) : (((num1144 & 0x7FFFFFFF) > 2139095040) ? (((num1145 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1144 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1145)) : (((num1145 & 0x7FFFFFFF) > 2139095040) ? (((num1144 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1145 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1144)) : ((!(num1143 < num1142)) ? num1142 : num1143)))))))
				{
					float num1146 = (float)maxHeight4 / (float)height9;
					float num1147 = 1f;
					float num1148 = num1146;
					uint num1149 = (uint)global::System.BitConverter.SingleToInt32Bits(num1148);
					uint num1150 = (uint)global::System.BitConverter.SingleToInt32Bits(num1147);
					num1151 = ((num1148 == num1147) ? global::System.BitConverter.Int32BitsToSingle((int)(num1149 | num1150)) : (((num1149 & 0x7FFFFFFF) > 2139095040 && (num1149 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1149 | 0x400000)) : (((num1150 & 0x7FFFFFFF) > 2139095040 && (num1150 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1150 | 0x400000)) : (((num1149 & 0x7FFFFFFF) > 2139095040) ? (((num1150 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1149 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1150)) : (((num1150 & 0x7FFFFFFF) > 2139095040) ? (((num1149 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1150 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1149)) : ((!(num1148 < num1147)) ? num1147 : num1148))))));
				}
				else
				{
					num1151 = streamingLiveDefaultDpi / dpi5;
				}
			}
			else
			{
				float num1152 = (float)minHeight5 / (float)height9;
				float num1153 = 1f;
				float num1154 = num1152;
				uint num1155 = (uint)global::System.BitConverter.SingleToInt32Bits(num1154);
				uint num1156 = (uint)global::System.BitConverter.SingleToInt32Bits(num1153);
				num1151 = ((num1154 == num1153) ? global::System.BitConverter.Int32BitsToSingle((int)(num1155 | num1156)) : (((num1155 & 0x7FFFFFFF) > 2139095040 && (num1155 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1155 | 0x400000)) : (((num1156 & 0x7FFFFFFF) > 2139095040 && (num1156 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1156 | 0x400000)) : (((num1155 & 0x7FFFFFFF) > 2139095040) ? (((num1156 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1155 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1156)) : (((num1156 & 0x7FFFFFFF) > 2139095040) ? (((num1155 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1156 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1155)) : ((!(num1154 < num1153)) ? num1153 : num1154))))));
			}
			long num1157;
			if (num1151 * (float)height9 == float.PositiveInfinity)
			{
				num1157 = long.MinValue;
			}
			else
			{
				float num1158 = streamingLiveDefaultDpi / dpi5;
				float num1159 = (float)minHeight5 / (float)height9;
				float num1160 = 1f;
				float num1161 = num1159;
				uint num1162 = (uint)global::System.BitConverter.SingleToInt32Bits(num1161);
				uint num1163 = (uint)global::System.BitConverter.SingleToInt32Bits(num1160);
				float num1175;
				if (!(num1158 < ((num1161 == num1160) ? global::System.BitConverter.Int32BitsToSingle((int)(num1162 | num1163)) : (((num1162 & 0x7FFFFFFF) > 2139095040 && (num1162 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1162 | 0x400000)) : (((num1163 & 0x7FFFFFFF) > 2139095040 && (num1163 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1163 | 0x400000)) : (((num1162 & 0x7FFFFFFF) > 2139095040) ? (((num1163 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1162 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1163)) : (((num1163 & 0x7FFFFFFF) > 2139095040) ? (((num1162 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1163 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1162)) : ((!(num1161 < num1160)) ? num1160 : num1161))))))))
				{
					float num1164 = streamingLiveDefaultDpi / dpi5;
					float num1165 = (float)maxHeight4 / (float)height9;
					float num1166 = 1f;
					float num1167 = num1165;
					uint num1168 = (uint)global::System.BitConverter.SingleToInt32Bits(num1167);
					uint num1169 = (uint)global::System.BitConverter.SingleToInt32Bits(num1166);
					if (num1164 > ((num1167 == num1166) ? global::System.BitConverter.Int32BitsToSingle((int)(num1168 | num1169)) : (((num1168 & 0x7FFFFFFF) > 2139095040 && (num1168 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1168 | 0x400000)) : (((num1169 & 0x7FFFFFFF) > 2139095040 && (num1169 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1169 | 0x400000)) : (((num1168 & 0x7FFFFFFF) > 2139095040) ? (((num1169 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1168 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1169)) : (((num1169 & 0x7FFFFFFF) > 2139095040) ? (((num1168 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1169 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1168)) : ((!(num1167 < num1166)) ? num1166 : num1167)))))))
					{
						float num1170 = (float)maxHeight4 / (float)height9;
						float num1171 = 1f;
						float num1172 = num1170;
						uint num1173 = (uint)global::System.BitConverter.SingleToInt32Bits(num1172);
						uint num1174 = (uint)global::System.BitConverter.SingleToInt32Bits(num1171);
						num1175 = ((num1172 == num1171) ? global::System.BitConverter.Int32BitsToSingle((int)(num1173 | num1174)) : (((num1173 & 0x7FFFFFFF) > 2139095040 && (num1173 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1173 | 0x400000)) : (((num1174 & 0x7FFFFFFF) > 2139095040 && (num1174 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1174 | 0x400000)) : (((num1173 & 0x7FFFFFFF) > 2139095040) ? (((num1174 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1173 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1174)) : (((num1174 & 0x7FFFFFFF) > 2139095040) ? (((num1173 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1174 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1173)) : ((!(num1172 < num1171)) ? num1171 : num1172))))));
					}
					else
					{
						num1175 = streamingLiveDefaultDpi / dpi5;
					}
				}
				else
				{
					float num1176 = (float)minHeight5 / (float)height9;
					float num1177 = 1f;
					float num1178 = num1176;
					uint num1179 = (uint)global::System.BitConverter.SingleToInt32Bits(num1178);
					uint num1180 = (uint)global::System.BitConverter.SingleToInt32Bits(num1177);
					num1175 = ((num1178 == num1177) ? global::System.BitConverter.Int32BitsToSingle((int)(num1179 | num1180)) : (((num1179 & 0x7FFFFFFF) > 2139095040 && (num1179 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1179 | 0x400000)) : (((num1180 & 0x7FFFFFFF) > 2139095040 && (num1180 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1180 | 0x400000)) : (((num1179 & 0x7FFFFFFF) > 2139095040) ? (((num1180 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1179 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1180)) : (((num1180 & 0x7FFFFFFF) > 2139095040) ? (((num1179 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1180 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1179)) : ((!(num1178 < num1177)) ? num1177 : num1178))))));
				}
				float num1181 = num1175 * (float)height9;
				num1157 = (long)((ulong)(uint)((num1181 == num1181) ? ((!(num1181 < 2.1474836E+09f)) ? int.MaxValue : ((num1181 > -2.1474836E+09f) ? ((int)num1181) : int.MinValue)) : 0) << 32);
			}
			uint num1182 = (uint)((ulong)num1157 >> 32);
			float num1183 = streamingLiveDefaultDpi / dpi5;
			float num1184 = (float)minHeight5 / (float)height9;
			float num1185 = 1f;
			float num1186 = num1184;
			uint num1187 = (uint)global::System.BitConverter.SingleToInt32Bits(num1186);
			uint num1188 = (uint)global::System.BitConverter.SingleToInt32Bits(num1185);
			float num1200;
			if (!(num1183 < ((num1186 == num1185) ? global::System.BitConverter.Int32BitsToSingle((int)(num1187 | num1188)) : (((num1187 & 0x7FFFFFFF) > 2139095040 && (num1187 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1187 | 0x400000)) : (((num1188 & 0x7FFFFFFF) > 2139095040 && (num1188 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1188 | 0x400000)) : (((num1187 & 0x7FFFFFFF) > 2139095040) ? (((num1188 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1187 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1188)) : (((num1188 & 0x7FFFFFFF) > 2139095040) ? (((num1187 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1188 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1187)) : ((!(num1186 < num1185)) ? num1185 : num1186))))))))
			{
				float num1189 = streamingLiveDefaultDpi / dpi5;
				float num1190 = (float)maxHeight4 / (float)height9;
				float num1191 = 1f;
				float num1192 = num1190;
				uint num1193 = (uint)global::System.BitConverter.SingleToInt32Bits(num1192);
				uint num1194 = (uint)global::System.BitConverter.SingleToInt32Bits(num1191);
				if (num1189 > ((num1192 == num1191) ? global::System.BitConverter.Int32BitsToSingle((int)(num1193 | num1194)) : (((num1193 & 0x7FFFFFFF) > 2139095040 && (num1193 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1193 | 0x400000)) : (((num1194 & 0x7FFFFFFF) > 2139095040 && (num1194 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1194 | 0x400000)) : (((num1193 & 0x7FFFFFFF) > 2139095040) ? (((num1194 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1193 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1194)) : (((num1194 & 0x7FFFFFFF) > 2139095040) ? (((num1193 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1194 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1193)) : ((!(num1192 < num1191)) ? num1191 : num1192)))))))
				{
					float num1195 = (float)maxHeight4 / (float)height9;
					float num1196 = 1f;
					float num1197 = num1195;
					uint num1198 = (uint)global::System.BitConverter.SingleToInt32Bits(num1197);
					uint num1199 = (uint)global::System.BitConverter.SingleToInt32Bits(num1196);
					num1200 = ((num1197 == num1196) ? global::System.BitConverter.Int32BitsToSingle((int)(num1198 | num1199)) : (((num1198 & 0x7FFFFFFF) > 2139095040 && (num1198 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1198 | 0x400000)) : (((num1199 & 0x7FFFFFFF) > 2139095040 && (num1199 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1199 | 0x400000)) : (((num1198 & 0x7FFFFFFF) > 2139095040) ? (((num1199 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1198 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1199)) : (((num1199 & 0x7FFFFFFF) > 2139095040) ? (((num1198 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1199 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1198)) : ((!(num1197 < num1196)) ? num1196 : num1197))))));
				}
				else
				{
					num1200 = streamingLiveDefaultDpi / dpi5;
				}
			}
			else
			{
				float num1201 = (float)minHeight5 / (float)height9;
				float num1202 = 1f;
				float num1203 = num1201;
				uint num1204 = (uint)global::System.BitConverter.SingleToInt32Bits(num1203);
				uint num1205 = (uint)global::System.BitConverter.SingleToInt32Bits(num1202);
				num1200 = ((num1203 == num1202) ? global::System.BitConverter.Int32BitsToSingle((int)(num1204 | num1205)) : (((num1204 & 0x7FFFFFFF) > 2139095040 && (num1204 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1204 | 0x400000)) : (((num1205 & 0x7FFFFFFF) > 2139095040 && (num1205 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1205 | 0x400000)) : (((num1204 & 0x7FFFFFFF) > 2139095040) ? (((num1205 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1204 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1205)) : (((num1205 & 0x7FFFFFFF) > 2139095040) ? (((num1204 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1205 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1204)) : ((!(num1203 < num1202)) ? num1202 : num1203))))));
			}
			long num1206;
			if (num1200 * (float)width9 == float.PositiveInfinity)
			{
				num1206 = 2147483648L;
			}
			else
			{
				float num1207 = streamingLiveDefaultDpi / dpi5;
				float num1208 = (float)minHeight5 / (float)height9;
				float num1209 = 1f;
				float num1210 = num1208;
				uint num1211 = (uint)global::System.BitConverter.SingleToInt32Bits(num1210);
				uint num1212 = (uint)global::System.BitConverter.SingleToInt32Bits(num1209);
				float num1224;
				if (!(num1207 < ((num1210 == num1209) ? global::System.BitConverter.Int32BitsToSingle((int)(num1211 | num1212)) : (((num1211 & 0x7FFFFFFF) > 2139095040 && (num1211 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1211 | 0x400000)) : (((num1212 & 0x7FFFFFFF) > 2139095040 && (num1212 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1212 | 0x400000)) : (((num1211 & 0x7FFFFFFF) > 2139095040) ? (((num1212 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1211 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1212)) : (((num1212 & 0x7FFFFFFF) > 2139095040) ? (((num1211 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1212 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1211)) : ((!(num1210 < num1209)) ? num1209 : num1210))))))))
				{
					float num1213 = streamingLiveDefaultDpi / dpi5;
					float num1214 = (float)maxHeight4 / (float)height9;
					float num1215 = 1f;
					float num1216 = num1214;
					uint num1217 = (uint)global::System.BitConverter.SingleToInt32Bits(num1216);
					uint num1218 = (uint)global::System.BitConverter.SingleToInt32Bits(num1215);
					if (num1213 > ((num1216 == num1215) ? global::System.BitConverter.Int32BitsToSingle((int)(num1217 | num1218)) : (((num1217 & 0x7FFFFFFF) > 2139095040 && (num1217 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1217 | 0x400000)) : (((num1218 & 0x7FFFFFFF) > 2139095040 && (num1218 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1218 | 0x400000)) : (((num1217 & 0x7FFFFFFF) > 2139095040) ? (((num1218 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1217 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1218)) : (((num1218 & 0x7FFFFFFF) > 2139095040) ? (((num1217 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1218 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1217)) : ((!(num1216 < num1215)) ? num1215 : num1216)))))))
					{
						float num1219 = (float)maxHeight4 / (float)height9;
						float num1220 = 1f;
						float num1221 = num1219;
						uint num1222 = (uint)global::System.BitConverter.SingleToInt32Bits(num1221);
						uint num1223 = (uint)global::System.BitConverter.SingleToInt32Bits(num1220);
						num1224 = ((num1221 == num1220) ? global::System.BitConverter.Int32BitsToSingle((int)(num1222 | num1223)) : (((num1222 & 0x7FFFFFFF) > 2139095040 && (num1222 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1222 | 0x400000)) : (((num1223 & 0x7FFFFFFF) > 2139095040 && (num1223 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1223 | 0x400000)) : (((num1222 & 0x7FFFFFFF) > 2139095040) ? (((num1223 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1222 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1223)) : (((num1223 & 0x7FFFFFFF) > 2139095040) ? (((num1222 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1223 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1222)) : ((!(num1221 < num1220)) ? num1220 : num1221))))));
					}
					else
					{
						num1224 = streamingLiveDefaultDpi / dpi5;
					}
				}
				else
				{
					float num1225 = (float)minHeight5 / (float)height9;
					float num1226 = 1f;
					float num1227 = num1225;
					uint num1228 = (uint)global::System.BitConverter.SingleToInt32Bits(num1227);
					uint num1229 = (uint)global::System.BitConverter.SingleToInt32Bits(num1226);
					num1224 = ((num1227 == num1226) ? global::System.BitConverter.Int32BitsToSingle((int)(num1228 | num1229)) : (((num1228 & 0x7FFFFFFF) > 2139095040 && (num1228 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1228 | 0x400000)) : (((num1229 & 0x7FFFFFFF) > 2139095040 && (num1229 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1229 | 0x400000)) : (((num1228 & 0x7FFFFFFF) > 2139095040) ? (((num1229 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1228 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1229)) : (((num1229 & 0x7FFFFFFF) > 2139095040) ? (((num1228 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1229 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1228)) : ((!(num1227 < num1226)) ? num1226 : num1227))))));
				}
				float num1230 = num1224 * (float)width9;
				num1206 = (uint)((num1230 == num1230) ? ((!(num1230 < 2.1474836E+09f)) ? int.MaxValue : ((num1230 > -2.1474836E+09f) ? ((int)num1230) : int.MinValue)) : 0);
			}
			streamingLiveDefaultDPISize.height = (int)num1182 | (int)((ulong)num1206 >> 32);
			StreamingLiveDefaultDPISize = streamingLiveDefaultDPISize;
			float streamingLiveHighDpi = StreamingLiveHighDpi;
			float dpi6 = global::UnityEngine.Screen.dpi;
			int minHeight6 = MinHeight;
			int maxHeight5 = MaxHeight;
			int width10 = DefaultSize.width;
			int height10 = DefaultSize.height;
			ScreenSize streamingLiveHighDPISize = default;
			float num1231 = streamingLiveHighDpi / dpi6;
			float num1232 = (float)minHeight6 / (float)height10;
			float num1233 = 1f;
			float num1234 = num1232;
			uint num1235 = (uint)global::System.BitConverter.SingleToInt32Bits(num1234);
			uint num1236 = (uint)global::System.BitConverter.SingleToInt32Bits(num1233);
			float num1248;
			if (!(num1231 < ((num1234 == num1233) ? global::System.BitConverter.Int32BitsToSingle((int)(num1235 | num1236)) : (((num1235 & 0x7FFFFFFF) > 2139095040 && (num1235 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1235 | 0x400000)) : (((num1236 & 0x7FFFFFFF) > 2139095040 && (num1236 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1236 | 0x400000)) : (((num1235 & 0x7FFFFFFF) > 2139095040) ? (((num1236 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1235 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1236)) : (((num1236 & 0x7FFFFFFF) > 2139095040) ? (((num1235 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1236 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1235)) : ((!(num1234 < num1233)) ? num1233 : num1234))))))))
			{
				float num1237 = streamingLiveHighDpi / dpi6;
				float num1238 = (float)maxHeight5 / (float)height10;
				float num1239 = 1f;
				float num1240 = num1238;
				uint num1241 = (uint)global::System.BitConverter.SingleToInt32Bits(num1240);
				uint num1242 = (uint)global::System.BitConverter.SingleToInt32Bits(num1239);
				if (num1237 > ((num1240 == num1239) ? global::System.BitConverter.Int32BitsToSingle((int)(num1241 | num1242)) : (((num1241 & 0x7FFFFFFF) > 2139095040 && (num1241 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1241 | 0x400000)) : (((num1242 & 0x7FFFFFFF) > 2139095040 && (num1242 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1242 | 0x400000)) : (((num1241 & 0x7FFFFFFF) > 2139095040) ? (((num1242 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1241 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1242)) : (((num1242 & 0x7FFFFFFF) > 2139095040) ? (((num1241 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1242 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1241)) : ((!(num1240 < num1239)) ? num1239 : num1240)))))))
				{
					float num1243 = (float)maxHeight5 / (float)height10;
					float num1244 = 1f;
					float num1245 = num1243;
					uint num1246 = (uint)global::System.BitConverter.SingleToInt32Bits(num1245);
					uint num1247 = (uint)global::System.BitConverter.SingleToInt32Bits(num1244);
					num1248 = ((num1245 == num1244) ? global::System.BitConverter.Int32BitsToSingle((int)(num1246 | num1247)) : (((num1246 & 0x7FFFFFFF) > 2139095040 && (num1246 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1246 | 0x400000)) : (((num1247 & 0x7FFFFFFF) > 2139095040 && (num1247 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1247 | 0x400000)) : (((num1246 & 0x7FFFFFFF) > 2139095040) ? (((num1247 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1246 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1247)) : (((num1247 & 0x7FFFFFFF) > 2139095040) ? (((num1246 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1247 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1246)) : ((!(num1245 < num1244)) ? num1244 : num1245))))));
				}
				else
				{
					num1248 = streamingLiveHighDpi / dpi6;
				}
			}
			else
			{
				float num1249 = (float)minHeight6 / (float)height10;
				float num1250 = 1f;
				float num1251 = num1249;
				uint num1252 = (uint)global::System.BitConverter.SingleToInt32Bits(num1251);
				uint num1253 = (uint)global::System.BitConverter.SingleToInt32Bits(num1250);
				num1248 = ((num1251 == num1250) ? global::System.BitConverter.Int32BitsToSingle((int)(num1252 | num1253)) : (((num1252 & 0x7FFFFFFF) > 2139095040 && (num1252 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1252 | 0x400000)) : (((num1253 & 0x7FFFFFFF) > 2139095040 && (num1253 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1253 | 0x400000)) : (((num1252 & 0x7FFFFFFF) > 2139095040) ? (((num1253 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1252 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1253)) : (((num1253 & 0x7FFFFFFF) > 2139095040) ? (((num1252 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1253 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1252)) : ((!(num1251 < num1250)) ? num1250 : num1251))))));
			}
			long num1254;
			if (num1248 * (float)height10 == float.PositiveInfinity)
			{
				num1254 = long.MinValue;
			}
			else
			{
				float num1255 = streamingLiveHighDpi / dpi6;
				float num1256 = (float)minHeight6 / (float)height10;
				float num1257 = 1f;
				float num1258 = num1256;
				uint num1259 = (uint)global::System.BitConverter.SingleToInt32Bits(num1258);
				uint num1260 = (uint)global::System.BitConverter.SingleToInt32Bits(num1257);
				float num1272;
				if (!(num1255 < ((num1258 == num1257) ? global::System.BitConverter.Int32BitsToSingle((int)(num1259 | num1260)) : (((num1259 & 0x7FFFFFFF) > 2139095040 && (num1259 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1259 | 0x400000)) : (((num1260 & 0x7FFFFFFF) > 2139095040 && (num1260 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1260 | 0x400000)) : (((num1259 & 0x7FFFFFFF) > 2139095040) ? (((num1260 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1259 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1260)) : (((num1260 & 0x7FFFFFFF) > 2139095040) ? (((num1259 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1260 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1259)) : ((!(num1258 < num1257)) ? num1257 : num1258))))))))
				{
					float num1261 = streamingLiveHighDpi / dpi6;
					float num1262 = (float)maxHeight5 / (float)height10;
					float num1263 = 1f;
					float num1264 = num1262;
					uint num1265 = (uint)global::System.BitConverter.SingleToInt32Bits(num1264);
					uint num1266 = (uint)global::System.BitConverter.SingleToInt32Bits(num1263);
					if (num1261 > ((num1264 == num1263) ? global::System.BitConverter.Int32BitsToSingle((int)(num1265 | num1266)) : (((num1265 & 0x7FFFFFFF) > 2139095040 && (num1265 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1265 | 0x400000)) : (((num1266 & 0x7FFFFFFF) > 2139095040 && (num1266 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1266 | 0x400000)) : (((num1265 & 0x7FFFFFFF) > 2139095040) ? (((num1266 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1265 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1266)) : (((num1266 & 0x7FFFFFFF) > 2139095040) ? (((num1265 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1266 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1265)) : ((!(num1264 < num1263)) ? num1263 : num1264)))))))
					{
						float num1267 = (float)maxHeight5 / (float)height10;
						float num1268 = 1f;
						float num1269 = num1267;
						uint num1270 = (uint)global::System.BitConverter.SingleToInt32Bits(num1269);
						uint num1271 = (uint)global::System.BitConverter.SingleToInt32Bits(num1268);
						num1272 = ((num1269 == num1268) ? global::System.BitConverter.Int32BitsToSingle((int)(num1270 | num1271)) : (((num1270 & 0x7FFFFFFF) > 2139095040 && (num1270 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1270 | 0x400000)) : (((num1271 & 0x7FFFFFFF) > 2139095040 && (num1271 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1271 | 0x400000)) : (((num1270 & 0x7FFFFFFF) > 2139095040) ? (((num1271 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1270 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1271)) : (((num1271 & 0x7FFFFFFF) > 2139095040) ? (((num1270 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1271 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1270)) : ((!(num1269 < num1268)) ? num1268 : num1269))))));
					}
					else
					{
						num1272 = streamingLiveHighDpi / dpi6;
					}
				}
				else
				{
					float num1273 = (float)minHeight6 / (float)height10;
					float num1274 = 1f;
					float num1275 = num1273;
					uint num1276 = (uint)global::System.BitConverter.SingleToInt32Bits(num1275);
					uint num1277 = (uint)global::System.BitConverter.SingleToInt32Bits(num1274);
					num1272 = ((num1275 == num1274) ? global::System.BitConverter.Int32BitsToSingle((int)(num1276 | num1277)) : (((num1276 & 0x7FFFFFFF) > 2139095040 && (num1276 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1276 | 0x400000)) : (((num1277 & 0x7FFFFFFF) > 2139095040 && (num1277 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1277 | 0x400000)) : (((num1276 & 0x7FFFFFFF) > 2139095040) ? (((num1277 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1276 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1277)) : (((num1277 & 0x7FFFFFFF) > 2139095040) ? (((num1276 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1277 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1276)) : ((!(num1275 < num1274)) ? num1274 : num1275))))));
				}
				float num1278 = num1272 * (float)height10;
				num1254 = (long)((ulong)(uint)((num1278 == num1278) ? ((!(num1278 < 2.1474836E+09f)) ? int.MaxValue : ((num1278 > -2.1474836E+09f) ? ((int)num1278) : int.MinValue)) : 0) << 32);
			}
			uint num1279 = (uint)(num1254 & 0xFFFFFFFFL);
			float num1280 = streamingLiveHighDpi / dpi6;
			float num1281 = (float)minHeight6 / (float)height10;
			float num1282 = 1f;
			float num1283 = num1281;
			uint num1284 = (uint)global::System.BitConverter.SingleToInt32Bits(num1283);
			uint num1285 = (uint)global::System.BitConverter.SingleToInt32Bits(num1282);
			float num1297;
			if (!(num1280 < ((num1283 == num1282) ? global::System.BitConverter.Int32BitsToSingle((int)(num1284 | num1285)) : (((num1284 & 0x7FFFFFFF) > 2139095040 && (num1284 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1284 | 0x400000)) : (((num1285 & 0x7FFFFFFF) > 2139095040 && (num1285 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1285 | 0x400000)) : (((num1284 & 0x7FFFFFFF) > 2139095040) ? (((num1285 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1284 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1285)) : (((num1285 & 0x7FFFFFFF) > 2139095040) ? (((num1284 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1285 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1284)) : ((!(num1283 < num1282)) ? num1282 : num1283))))))))
			{
				float num1286 = streamingLiveHighDpi / dpi6;
				float num1287 = (float)maxHeight5 / (float)height10;
				float num1288 = 1f;
				float num1289 = num1287;
				uint num1290 = (uint)global::System.BitConverter.SingleToInt32Bits(num1289);
				uint num1291 = (uint)global::System.BitConverter.SingleToInt32Bits(num1288);
				if (num1286 > ((num1289 == num1288) ? global::System.BitConverter.Int32BitsToSingle((int)(num1290 | num1291)) : (((num1290 & 0x7FFFFFFF) > 2139095040 && (num1290 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1290 | 0x400000)) : (((num1291 & 0x7FFFFFFF) > 2139095040 && (num1291 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1291 | 0x400000)) : (((num1290 & 0x7FFFFFFF) > 2139095040) ? (((num1291 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1290 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1291)) : (((num1291 & 0x7FFFFFFF) > 2139095040) ? (((num1290 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1291 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1290)) : ((!(num1289 < num1288)) ? num1288 : num1289)))))))
				{
					float num1292 = (float)maxHeight5 / (float)height10;
					float num1293 = 1f;
					float num1294 = num1292;
					uint num1295 = (uint)global::System.BitConverter.SingleToInt32Bits(num1294);
					uint num1296 = (uint)global::System.BitConverter.SingleToInt32Bits(num1293);
					num1297 = ((num1294 == num1293) ? global::System.BitConverter.Int32BitsToSingle((int)(num1295 | num1296)) : (((num1295 & 0x7FFFFFFF) > 2139095040 && (num1295 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1295 | 0x400000)) : (((num1296 & 0x7FFFFFFF) > 2139095040 && (num1296 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1296 | 0x400000)) : (((num1295 & 0x7FFFFFFF) > 2139095040) ? (((num1296 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1295 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1296)) : (((num1296 & 0x7FFFFFFF) > 2139095040) ? (((num1295 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1296 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1295)) : ((!(num1294 < num1293)) ? num1293 : num1294))))));
				}
				else
				{
					num1297 = streamingLiveHighDpi / dpi6;
				}
			}
			else
			{
				float num1298 = (float)minHeight6 / (float)height10;
				float num1299 = 1f;
				float num1300 = num1298;
				uint num1301 = (uint)global::System.BitConverter.SingleToInt32Bits(num1300);
				uint num1302 = (uint)global::System.BitConverter.SingleToInt32Bits(num1299);
				num1297 = ((num1300 == num1299) ? global::System.BitConverter.Int32BitsToSingle((int)(num1301 | num1302)) : (((num1301 & 0x7FFFFFFF) > 2139095040 && (num1301 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1301 | 0x400000)) : (((num1302 & 0x7FFFFFFF) > 2139095040 && (num1302 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1302 | 0x400000)) : (((num1301 & 0x7FFFFFFF) > 2139095040) ? (((num1302 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1301 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1302)) : (((num1302 & 0x7FFFFFFF) > 2139095040) ? (((num1301 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1302 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1301)) : ((!(num1300 < num1299)) ? num1299 : num1300))))));
			}
			long num1303;
			if (num1297 * (float)width10 == float.PositiveInfinity)
			{
				num1303 = 2147483648L;
			}
			else
			{
				float num1304 = streamingLiveHighDpi / dpi6;
				float num1305 = (float)minHeight6 / (float)height10;
				float num1306 = 1f;
				float num1307 = num1305;
				uint num1308 = (uint)global::System.BitConverter.SingleToInt32Bits(num1307);
				uint num1309 = (uint)global::System.BitConverter.SingleToInt32Bits(num1306);
				float num1321;
				if (!(num1304 < ((num1307 == num1306) ? global::System.BitConverter.Int32BitsToSingle((int)(num1308 | num1309)) : (((num1308 & 0x7FFFFFFF) > 2139095040 && (num1308 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1308 | 0x400000)) : (((num1309 & 0x7FFFFFFF) > 2139095040 && (num1309 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1309 | 0x400000)) : (((num1308 & 0x7FFFFFFF) > 2139095040) ? (((num1309 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1308 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1309)) : (((num1309 & 0x7FFFFFFF) > 2139095040) ? (((num1308 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1309 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1308)) : ((!(num1307 < num1306)) ? num1306 : num1307))))))))
				{
					float num1310 = streamingLiveHighDpi / dpi6;
					float num1311 = (float)maxHeight5 / (float)height10;
					float num1312 = 1f;
					float num1313 = num1311;
					uint num1314 = (uint)global::System.BitConverter.SingleToInt32Bits(num1313);
					uint num1315 = (uint)global::System.BitConverter.SingleToInt32Bits(num1312);
					if (num1310 > ((num1313 == num1312) ? global::System.BitConverter.Int32BitsToSingle((int)(num1314 | num1315)) : (((num1314 & 0x7FFFFFFF) > 2139095040 && (num1314 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1314 | 0x400000)) : (((num1315 & 0x7FFFFFFF) > 2139095040 && (num1315 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1315 | 0x400000)) : (((num1314 & 0x7FFFFFFF) > 2139095040) ? (((num1315 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1314 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1315)) : (((num1315 & 0x7FFFFFFF) > 2139095040) ? (((num1314 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1315 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1314)) : ((!(num1313 < num1312)) ? num1312 : num1313)))))))
					{
						float num1316 = (float)maxHeight5 / (float)height10;
						float num1317 = 1f;
						float num1318 = num1316;
						uint num1319 = (uint)global::System.BitConverter.SingleToInt32Bits(num1318);
						uint num1320 = (uint)global::System.BitConverter.SingleToInt32Bits(num1317);
						num1321 = ((num1318 == num1317) ? global::System.BitConverter.Int32BitsToSingle((int)(num1319 | num1320)) : (((num1319 & 0x7FFFFFFF) > 2139095040 && (num1319 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1319 | 0x400000)) : (((num1320 & 0x7FFFFFFF) > 2139095040 && (num1320 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1320 | 0x400000)) : (((num1319 & 0x7FFFFFFF) > 2139095040) ? (((num1320 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1319 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1320)) : (((num1320 & 0x7FFFFFFF) > 2139095040) ? (((num1319 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1320 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1319)) : ((!(num1318 < num1317)) ? num1317 : num1318))))));
					}
					else
					{
						num1321 = streamingLiveHighDpi / dpi6;
					}
				}
				else
				{
					float num1322 = (float)minHeight6 / (float)height10;
					float num1323 = 1f;
					float num1324 = num1322;
					uint num1325 = (uint)global::System.BitConverter.SingleToInt32Bits(num1324);
					uint num1326 = (uint)global::System.BitConverter.SingleToInt32Bits(num1323);
					num1321 = ((num1324 == num1323) ? global::System.BitConverter.Int32BitsToSingle((int)(num1325 | num1326)) : (((num1325 & 0x7FFFFFFF) > 2139095040 && (num1325 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1325 | 0x400000)) : (((num1326 & 0x7FFFFFFF) > 2139095040 && (num1326 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1326 | 0x400000)) : (((num1325 & 0x7FFFFFFF) > 2139095040) ? (((num1326 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1325 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1326)) : (((num1326 & 0x7FFFFFFF) > 2139095040) ? (((num1325 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1326 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1325)) : ((!(num1324 < num1323)) ? num1323 : num1324))))));
				}
				float num1327 = num1321 * (float)width10;
				num1303 = (uint)((num1327 == num1327) ? ((!(num1327 < 2.1474836E+09f)) ? int.MaxValue : ((num1327 > -2.1474836E+09f) ? ((int)num1327) : int.MinValue)) : 0);
			}
			streamingLiveHighDPISize.width = (int)num1279 | (int)(num1303 & 0xFFFFFFFFL);
			float num1328 = streamingLiveHighDpi / dpi6;
			float num1329 = (float)minHeight6 / (float)height10;
			float num1330 = 1f;
			float num1331 = num1329;
			uint num1332 = (uint)global::System.BitConverter.SingleToInt32Bits(num1331);
			uint num1333 = (uint)global::System.BitConverter.SingleToInt32Bits(num1330);
			float num1345;
			if (!(num1328 < ((num1331 == num1330) ? global::System.BitConverter.Int32BitsToSingle((int)(num1332 | num1333)) : (((num1332 & 0x7FFFFFFF) > 2139095040 && (num1332 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1332 | 0x400000)) : (((num1333 & 0x7FFFFFFF) > 2139095040 && (num1333 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1333 | 0x400000)) : (((num1332 & 0x7FFFFFFF) > 2139095040) ? (((num1333 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1332 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1333)) : (((num1333 & 0x7FFFFFFF) > 2139095040) ? (((num1332 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1333 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1332)) : ((!(num1331 < num1330)) ? num1330 : num1331))))))))
			{
				float num1334 = streamingLiveHighDpi / dpi6;
				float num1335 = (float)maxHeight5 / (float)height10;
				float num1336 = 1f;
				float num1337 = num1335;
				uint num1338 = (uint)global::System.BitConverter.SingleToInt32Bits(num1337);
				uint num1339 = (uint)global::System.BitConverter.SingleToInt32Bits(num1336);
				if (num1334 > ((num1337 == num1336) ? global::System.BitConverter.Int32BitsToSingle((int)(num1338 | num1339)) : (((num1338 & 0x7FFFFFFF) > 2139095040 && (num1338 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1338 | 0x400000)) : (((num1339 & 0x7FFFFFFF) > 2139095040 && (num1339 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1339 | 0x400000)) : (((num1338 & 0x7FFFFFFF) > 2139095040) ? (((num1339 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1338 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1339)) : (((num1339 & 0x7FFFFFFF) > 2139095040) ? (((num1338 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1339 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1338)) : ((!(num1337 < num1336)) ? num1336 : num1337)))))))
				{
					float num1340 = (float)maxHeight5 / (float)height10;
					float num1341 = 1f;
					float num1342 = num1340;
					uint num1343 = (uint)global::System.BitConverter.SingleToInt32Bits(num1342);
					uint num1344 = (uint)global::System.BitConverter.SingleToInt32Bits(num1341);
					num1345 = ((num1342 == num1341) ? global::System.BitConverter.Int32BitsToSingle((int)(num1343 | num1344)) : (((num1343 & 0x7FFFFFFF) > 2139095040 && (num1343 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1343 | 0x400000)) : (((num1344 & 0x7FFFFFFF) > 2139095040 && (num1344 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1344 | 0x400000)) : (((num1343 & 0x7FFFFFFF) > 2139095040) ? (((num1344 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1343 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1344)) : (((num1344 & 0x7FFFFFFF) > 2139095040) ? (((num1343 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1344 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1343)) : ((!(num1342 < num1341)) ? num1341 : num1342))))));
				}
				else
				{
					num1345 = streamingLiveHighDpi / dpi6;
				}
			}
			else
			{
				float num1346 = (float)minHeight6 / (float)height10;
				float num1347 = 1f;
				float num1348 = num1346;
				uint num1349 = (uint)global::System.BitConverter.SingleToInt32Bits(num1348);
				uint num1350 = (uint)global::System.BitConverter.SingleToInt32Bits(num1347);
				num1345 = ((num1348 == num1347) ? global::System.BitConverter.Int32BitsToSingle((int)(num1349 | num1350)) : (((num1349 & 0x7FFFFFFF) > 2139095040 && (num1349 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1349 | 0x400000)) : (((num1350 & 0x7FFFFFFF) > 2139095040 && (num1350 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1350 | 0x400000)) : (((num1349 & 0x7FFFFFFF) > 2139095040) ? (((num1350 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1349 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1350)) : (((num1350 & 0x7FFFFFFF) > 2139095040) ? (((num1349 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1350 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1349)) : ((!(num1348 < num1347)) ? num1347 : num1348))))));
			}
			long num1351;
			if (num1345 * (float)height10 == float.PositiveInfinity)
			{
				num1351 = long.MinValue;
			}
			else
			{
				float num1352 = streamingLiveHighDpi / dpi6;
				float num1353 = (float)minHeight6 / (float)height10;
				float num1354 = 1f;
				float num1355 = num1353;
				uint num1356 = (uint)global::System.BitConverter.SingleToInt32Bits(num1355);
				uint num1357 = (uint)global::System.BitConverter.SingleToInt32Bits(num1354);
				float num1369;
				if (!(num1352 < ((num1355 == num1354) ? global::System.BitConverter.Int32BitsToSingle((int)(num1356 | num1357)) : (((num1356 & 0x7FFFFFFF) > 2139095040 && (num1356 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1356 | 0x400000)) : (((num1357 & 0x7FFFFFFF) > 2139095040 && (num1357 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1357 | 0x400000)) : (((num1356 & 0x7FFFFFFF) > 2139095040) ? (((num1357 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1356 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1357)) : (((num1357 & 0x7FFFFFFF) > 2139095040) ? (((num1356 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1357 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1356)) : ((!(num1355 < num1354)) ? num1354 : num1355))))))))
				{
					float num1358 = streamingLiveHighDpi / dpi6;
					float num1359 = (float)maxHeight5 / (float)height10;
					float num1360 = 1f;
					float num1361 = num1359;
					uint num1362 = (uint)global::System.BitConverter.SingleToInt32Bits(num1361);
					uint num1363 = (uint)global::System.BitConverter.SingleToInt32Bits(num1360);
					if (num1358 > ((num1361 == num1360) ? global::System.BitConverter.Int32BitsToSingle((int)(num1362 | num1363)) : (((num1362 & 0x7FFFFFFF) > 2139095040 && (num1362 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1362 | 0x400000)) : (((num1363 & 0x7FFFFFFF) > 2139095040 && (num1363 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1363 | 0x400000)) : (((num1362 & 0x7FFFFFFF) > 2139095040) ? (((num1363 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1362 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1363)) : (((num1363 & 0x7FFFFFFF) > 2139095040) ? (((num1362 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1363 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1362)) : ((!(num1361 < num1360)) ? num1360 : num1361)))))))
					{
						float num1364 = (float)maxHeight5 / (float)height10;
						float num1365 = 1f;
						float num1366 = num1364;
						uint num1367 = (uint)global::System.BitConverter.SingleToInt32Bits(num1366);
						uint num1368 = (uint)global::System.BitConverter.SingleToInt32Bits(num1365);
						num1369 = ((num1366 == num1365) ? global::System.BitConverter.Int32BitsToSingle((int)(num1367 | num1368)) : (((num1367 & 0x7FFFFFFF) > 2139095040 && (num1367 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1367 | 0x400000)) : (((num1368 & 0x7FFFFFFF) > 2139095040 && (num1368 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1368 | 0x400000)) : (((num1367 & 0x7FFFFFFF) > 2139095040) ? (((num1368 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1367 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1368)) : (((num1368 & 0x7FFFFFFF) > 2139095040) ? (((num1367 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1368 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1367)) : ((!(num1366 < num1365)) ? num1365 : num1366))))));
					}
					else
					{
						num1369 = streamingLiveHighDpi / dpi6;
					}
				}
				else
				{
					float num1370 = (float)minHeight6 / (float)height10;
					float num1371 = 1f;
					float num1372 = num1370;
					uint num1373 = (uint)global::System.BitConverter.SingleToInt32Bits(num1372);
					uint num1374 = (uint)global::System.BitConverter.SingleToInt32Bits(num1371);
					num1369 = ((num1372 == num1371) ? global::System.BitConverter.Int32BitsToSingle((int)(num1373 | num1374)) : (((num1373 & 0x7FFFFFFF) > 2139095040 && (num1373 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1373 | 0x400000)) : (((num1374 & 0x7FFFFFFF) > 2139095040 && (num1374 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1374 | 0x400000)) : (((num1373 & 0x7FFFFFFF) > 2139095040) ? (((num1374 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1373 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1374)) : (((num1374 & 0x7FFFFFFF) > 2139095040) ? (((num1373 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1374 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1373)) : ((!(num1372 < num1371)) ? num1371 : num1372))))));
				}
				float num1375 = num1369 * (float)height10;
				num1351 = (long)((ulong)(uint)((num1375 == num1375) ? ((!(num1375 < 2.1474836E+09f)) ? int.MaxValue : ((num1375 > -2.1474836E+09f) ? ((int)num1375) : int.MinValue)) : 0) << 32);
			}
			uint num1376 = (uint)((ulong)num1351 >> 32);
			float num1377 = streamingLiveHighDpi / dpi6;
			float num1378 = (float)minHeight6 / (float)height10;
			float num1379 = 1f;
			float num1380 = num1378;
			uint num1381 = (uint)global::System.BitConverter.SingleToInt32Bits(num1380);
			uint num1382 = (uint)global::System.BitConverter.SingleToInt32Bits(num1379);
			float num1394;
			if (!(num1377 < ((num1380 == num1379) ? global::System.BitConverter.Int32BitsToSingle((int)(num1381 | num1382)) : (((num1381 & 0x7FFFFFFF) > 2139095040 && (num1381 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1381 | 0x400000)) : (((num1382 & 0x7FFFFFFF) > 2139095040 && (num1382 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1382 | 0x400000)) : (((num1381 & 0x7FFFFFFF) > 2139095040) ? (((num1382 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1381 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1382)) : (((num1382 & 0x7FFFFFFF) > 2139095040) ? (((num1381 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1382 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1381)) : ((!(num1380 < num1379)) ? num1379 : num1380))))))))
			{
				float num1383 = streamingLiveHighDpi / dpi6;
				float num1384 = (float)maxHeight5 / (float)height10;
				float num1385 = 1f;
				float num1386 = num1384;
				uint num1387 = (uint)global::System.BitConverter.SingleToInt32Bits(num1386);
				uint num1388 = (uint)global::System.BitConverter.SingleToInt32Bits(num1385);
				if (num1383 > ((num1386 == num1385) ? global::System.BitConverter.Int32BitsToSingle((int)(num1387 | num1388)) : (((num1387 & 0x7FFFFFFF) > 2139095040 && (num1387 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1387 | 0x400000)) : (((num1388 & 0x7FFFFFFF) > 2139095040 && (num1388 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1388 | 0x400000)) : (((num1387 & 0x7FFFFFFF) > 2139095040) ? (((num1388 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1387 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1388)) : (((num1388 & 0x7FFFFFFF) > 2139095040) ? (((num1387 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1388 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1387)) : ((!(num1386 < num1385)) ? num1385 : num1386)))))))
				{
					float num1389 = (float)maxHeight5 / (float)height10;
					float num1390 = 1f;
					float num1391 = num1389;
					uint num1392 = (uint)global::System.BitConverter.SingleToInt32Bits(num1391);
					uint num1393 = (uint)global::System.BitConverter.SingleToInt32Bits(num1390);
					num1394 = ((num1391 == num1390) ? global::System.BitConverter.Int32BitsToSingle((int)(num1392 | num1393)) : (((num1392 & 0x7FFFFFFF) > 2139095040 && (num1392 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1392 | 0x400000)) : (((num1393 & 0x7FFFFFFF) > 2139095040 && (num1393 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1393 | 0x400000)) : (((num1392 & 0x7FFFFFFF) > 2139095040) ? (((num1393 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1392 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1393)) : (((num1393 & 0x7FFFFFFF) > 2139095040) ? (((num1392 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1393 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1392)) : ((!(num1391 < num1390)) ? num1390 : num1391))))));
				}
				else
				{
					num1394 = streamingLiveHighDpi / dpi6;
				}
			}
			else
			{
				float num1395 = (float)minHeight6 / (float)height10;
				float num1396 = 1f;
				float num1397 = num1395;
				uint num1398 = (uint)global::System.BitConverter.SingleToInt32Bits(num1397);
				uint num1399 = (uint)global::System.BitConverter.SingleToInt32Bits(num1396);
				num1394 = ((num1397 == num1396) ? global::System.BitConverter.Int32BitsToSingle((int)(num1398 | num1399)) : (((num1398 & 0x7FFFFFFF) > 2139095040 && (num1398 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1398 | 0x400000)) : (((num1399 & 0x7FFFFFFF) > 2139095040 && (num1399 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1399 | 0x400000)) : (((num1398 & 0x7FFFFFFF) > 2139095040) ? (((num1399 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1398 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1399)) : (((num1399 & 0x7FFFFFFF) > 2139095040) ? (((num1398 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1399 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1398)) : ((!(num1397 < num1396)) ? num1396 : num1397))))));
			}
			long num1400;
			if (num1394 * (float)width10 == float.PositiveInfinity)
			{
				num1400 = 2147483648L;
			}
			else
			{
				float num1401 = streamingLiveHighDpi / dpi6;
				float num1402 = (float)minHeight6 / (float)height10;
				float num1403 = 1f;
				float num1404 = num1402;
				uint num1405 = (uint)global::System.BitConverter.SingleToInt32Bits(num1404);
				uint num1406 = (uint)global::System.BitConverter.SingleToInt32Bits(num1403);
				float num1418;
				if (!(num1401 < ((num1404 == num1403) ? global::System.BitConverter.Int32BitsToSingle((int)(num1405 | num1406)) : (((num1405 & 0x7FFFFFFF) > 2139095040 && (num1405 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1405 | 0x400000)) : (((num1406 & 0x7FFFFFFF) > 2139095040 && (num1406 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1406 | 0x400000)) : (((num1405 & 0x7FFFFFFF) > 2139095040) ? (((num1406 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1405 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1406)) : (((num1406 & 0x7FFFFFFF) > 2139095040) ? (((num1405 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1406 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1405)) : ((!(num1404 < num1403)) ? num1403 : num1404))))))))
				{
					float num1407 = streamingLiveHighDpi / dpi6;
					float num1408 = (float)maxHeight5 / (float)height10;
					float num1409 = 1f;
					float num1410 = num1408;
					uint num1411 = (uint)global::System.BitConverter.SingleToInt32Bits(num1410);
					uint num1412 = (uint)global::System.BitConverter.SingleToInt32Bits(num1409);
					if (num1407 > ((num1410 == num1409) ? global::System.BitConverter.Int32BitsToSingle((int)(num1411 | num1412)) : (((num1411 & 0x7FFFFFFF) > 2139095040 && (num1411 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1411 | 0x400000)) : (((num1412 & 0x7FFFFFFF) > 2139095040 && (num1412 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1412 | 0x400000)) : (((num1411 & 0x7FFFFFFF) > 2139095040) ? (((num1412 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1411 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1412)) : (((num1412 & 0x7FFFFFFF) > 2139095040) ? (((num1411 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1412 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1411)) : ((!(num1410 < num1409)) ? num1409 : num1410)))))))
					{
						float num1413 = (float)maxHeight5 / (float)height10;
						float num1414 = 1f;
						float num1415 = num1413;
						uint num1416 = (uint)global::System.BitConverter.SingleToInt32Bits(num1415);
						uint num1417 = (uint)global::System.BitConverter.SingleToInt32Bits(num1414);
						num1418 = ((num1415 == num1414) ? global::System.BitConverter.Int32BitsToSingle((int)(num1416 | num1417)) : (((num1416 & 0x7FFFFFFF) > 2139095040 && (num1416 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1416 | 0x400000)) : (((num1417 & 0x7FFFFFFF) > 2139095040 && (num1417 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1417 | 0x400000)) : (((num1416 & 0x7FFFFFFF) > 2139095040) ? (((num1417 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1416 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1417)) : (((num1417 & 0x7FFFFFFF) > 2139095040) ? (((num1416 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1417 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1416)) : ((!(num1415 < num1414)) ? num1414 : num1415))))));
					}
					else
					{
						num1418 = streamingLiveHighDpi / dpi6;
					}
				}
				else
				{
					float num1419 = (float)minHeight6 / (float)height10;
					float num1420 = 1f;
					float num1421 = num1419;
					uint num1422 = (uint)global::System.BitConverter.SingleToInt32Bits(num1421);
					uint num1423 = (uint)global::System.BitConverter.SingleToInt32Bits(num1420);
					num1418 = ((num1421 == num1420) ? global::System.BitConverter.Int32BitsToSingle((int)(num1422 | num1423)) : (((num1422 & 0x7FFFFFFF) > 2139095040 && (num1422 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1422 | 0x400000)) : (((num1423 & 0x7FFFFFFF) > 2139095040 && (num1423 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num1423 | 0x400000)) : (((num1422 & 0x7FFFFFFF) > 2139095040) ? (((num1423 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1422 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1423)) : (((num1423 & 0x7FFFFFFF) > 2139095040) ? (((num1422 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num1423 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num1422)) : ((!(num1421 < num1420)) ? num1420 : num1421))))));
				}
				float num1424 = num1418 * (float)width10;
				num1400 = (uint)((num1424 == num1424) ? ((!(num1424 < 2.1474836E+09f)) ? int.MaxValue : ((num1424 > -2.1474836E+09f) ? ((int)num1424) : int.MinValue)) : 0);
			}
			streamingLiveHighDPISize.height = (int)num1376 | (int)((ulong)num1400 >> 32);
			StreamingLiveHighDPISize = streamingLiveHighDPISize;
		}

		public static void DownResolution(global::Sekai.MVQualityType qualityType)
		{
			ResolutionQuality resolutionQuality;
			if (qualityType == global::Sekai.MVQualityType.High)
			{
				SetScreen(HighDPISize.width, HighDPISize.height);
				resolutionQuality = ResolutionQuality.High;
			}
			else
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(ScreenConfig).TypeHandle);
				if (qualityType == global::Sekai.MVQualityType.VirtualLiveDefault)
				{
					SetScreen(VirtualLiveDefaultDPISize.width, VirtualLiveDefaultDPISize.height);
					resolutionQuality = ResolutionQuality.Middle;
				}
				else
				{
					SetScreen(LowDPISize.width, LowDPISize.height);
					resolutionQuality = ResolutionQuality.Low;
				}
			}
			CurrentResolutionQuality = resolutionQuality;
		}

		public static void DownResolution(ResolutionQuality resolutionQuality)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(ScreenConfig).TypeHandle);
			if (CurrentResolutionQuality == resolutionQuality)
			{
				return;
			}
			ResolutionQuality resolutionQuality2;
			if (resolutionQuality != ResolutionQuality.High)
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(ScreenConfig).TypeHandle);
				if (resolutionQuality == ResolutionQuality.Middle)
				{
					SetScreen(VirtualLiveDefaultDPISize.width, VirtualLiveDefaultDPISize.height);
					resolutionQuality2 = ResolutionQuality.Middle;
				}
				else
				{
					SetScreen(LowDPISize.width, LowDPISize.height);
					resolutionQuality2 = ResolutionQuality.Low;
				}
			}
			else
			{
				SetScreen(HighDPISize.width, HighDPISize.height);
				resolutionQuality2 = ResolutionQuality.High;
			}
			CurrentResolutionQuality = resolutionQuality2;
		}

		public static void DownResolutionStreaming(ResolutionQuality resolutionQuality)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(ScreenConfig).TypeHandle);
			if (CurrentResolutionQuality == resolutionQuality)
			{
				return;
			}
			ResolutionQuality resolutionQuality2;
			if (resolutionQuality != ResolutionQuality.High)
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(ScreenConfig).TypeHandle);
				if (resolutionQuality == ResolutionQuality.Middle)
				{
					SetScreen(StreamingLiveDefaultDPISize.width, StreamingLiveDefaultDPISize.height);
					resolutionQuality2 = ResolutionQuality.Middle;
				}
				else
				{
					SetScreen(StreamingLiveLowDPISize.width, StreamingLiveLowDPISize.height);
					resolutionQuality2 = ResolutionQuality.Low;
				}
			}
			else
			{
				SetScreen(StreamingLiveHighDPISize.width, StreamingLiveHighDPISize.height);
				resolutionQuality2 = ResolutionQuality.High;
			}
			CurrentResolutionQuality = resolutionQuality2;
		}

		/// <summary>
		/// SekaiMV: the phone game sets the screen size and goes full screen when a live or MV starts and ends. On a
		/// computer that took over the window, and Unity kept full screen for the next start; the player sizes its own
		/// render targets, so the window stays the user's there.
		/// </summary>
		private static void SetScreen(int width, int height)
		{
			if (global::UnityEngine.Application.isMobilePlatform)
			{
				global::UnityEngine.Screen.SetResolution(width, height, fullscreen: true);
			}
		}

		public static void ResetResolution()
		{
			SetScreen(DefaultSize.width, DefaultSize.height);
			CurrentResolutionQuality = ResolutionQuality.Default;
		}
	}
}
