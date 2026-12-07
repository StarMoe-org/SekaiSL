using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	[global::Unity.Burst.BurstCompileAttribute(FloatMode = global::Unity.Burst.FloatMode.Fast, DisableSafetyChecks = true, OptimizeFor = global::Unity.Burst.OptimizeFor.Performance)]
	internal struct ZBinningJob : global::Unity.Jobs.IJobFor
	{
		public const int batchSize = 128;

		public const int headerLength = 2;

		[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
		public global::Unity.Collections.NativeArray<uint> bins;

		[global::Unity.Collections.ReadOnlyAttribute]
		public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> minMaxZs;

		public float zBinScale;

		public float zBinOffset;

		public int binCount;

		public int wordsPerTile;

		public int lightCount;

		public int reflectionProbeCount;

		public int batchCount;

		public int viewCount;

		public bool isOrthographic;

		private static uint EncodeHeader(uint min, uint max)
		{
			return (min & 0xFFFF) | ((max & 0xFFFF) << 16);
		}

		private static (uint, uint) DecodeHeader(uint zBin)
		{
			(uint, uint) tuple = default;
			return (zBin & 0xFFFF, zBin >> 16);
		}

		public unsafe void Execute(int jobIndex)
		{
			int num = batchCount;
			int num2 = binCount;
			uint num3 = EncodeHeader(65535u, 0u);
			int num4 = jobIndex & 0x1FFFFFF;
			int num5 = jobIndex;
			int num6 = num;
			int num7 = num5;
			int num8 = ((num4 - ((((num6 switch
			{
				0 => 0, 
				-1 => -num7, 
				_ => num7 / num6, 
			}) & 0x1FFFFFF) * (num & 0x1FFFFFF)) & 0x1FFFFFF)) & 0x1FFFFFF) << 7;
			int num9 = jobIndex & 0x1FFFFFF;
			int num10 = jobIndex;
			int num11 = num;
			int num12 = num10;
			int num17;
			if ((((num9 - ((((num11 switch
			{
				0 => 0, 
				-1 => -num12, 
				_ => num12 / num11, 
			}) & 0x1FFFFFF) * (num & 0x1FFFFFF)) & 0x1FFFFFF)) & 0x1FFFFFF) << 7) + 128 < num2)
			{
				int num13 = jobIndex & 0x1FFFFFF;
				int num14 = jobIndex;
				int num15 = num;
				int num16 = num14;
				num17 = (((num13 - ((((num15 switch
				{
					0 => 0, 
					-1 => -num16, 
					_ => num16 / num15, 
				}) & 0x1FFFFFF) * (num & 0x1FFFFFF)) & 0x1FFFFFF)) & 0x1FFFFFF) << 7) + 128;
			}
			else
			{
				num17 = num2;
			}
			if (num8 <= num17 + -1)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bins);
				int num18 = jobIndex;
				int num19 = num;
				int num20 = num18;
				int num21 = num19 switch
				{
					0 => 0, 
					-1 => -num20, 
					_ => num20 / num19, 
				} * (num2 - ((num & 0x1FFFFFF) << 7)) + ((jobIndex & 0x1FFFFFF) << 7);
				int num22 = jobIndex & 0x1FFFFFF;
				int num23 = jobIndex;
				int num24 = num;
				int num25 = num23;
				int num26 = ((num22 - ((((num24 switch
				{
					0 => 0, 
					-1 => -num25, 
					_ => num25 / num24, 
				}) & 0x1FFFFFF) * (num & 0x1FFFFFF)) & 0x1FFFFFF)) & 0x1FFFFFF) << 7;
				int num27 = num21;
				while (true)
				{
					*(uint*)((byte*)unsafeBufferPointerWithoutChecks + (((wordsPerTile + 2) * num27) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint)) = num3;
					*(uint*)((byte*)unsafeBufferPointerWithoutChecks + (((wordsPerTile + 2) * num27 + 1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint)) = num3;
					int num28 = num26 + 1;
					int num29 = jobIndex & 0x1FFFFFF;
					int num30 = jobIndex;
					int num31 = num;
					int num32 = num30;
					int num37;
					if ((((num29 - ((((num31 switch
					{
						0 => 0, 
						-1 => -num32, 
						_ => num32 / num31, 
					}) & 0x1FFFFFF) * (num & 0x1FFFFFF)) & 0x1FFFFFF)) & 0x1FFFFFF) << 7) + 128 < num2)
					{
						int num33 = jobIndex & 0x1FFFFFF;
						int num34 = jobIndex;
						int num35 = num;
						int num36 = num34;
						num37 = (((num33 - ((((num35 switch
						{
							0 => 0, 
							-1 => -num36, 
							_ => num36 / num35, 
						}) & 0x1FFFFFF) * (num & 0x1FFFFFF)) & 0x1FFFFFF)) & 0x1FFFFFF) << 7) + 128;
					}
					else
					{
						num37 = num2;
					}
					if (num28 > num37 + -1)
					{
						break;
					}
					num27++;
					num26++;
				}
			}
			int num38 = lightCount;
			int num39 = jobIndex & 0x1FFFFFF;
			int num40 = jobIndex;
			int num41 = num;
			int num42 = num40;
			int binStart = ((num39 - ((((num41 switch
			{
				0 => 0, 
				-1 => -num42, 
				_ => num42 / num41, 
			}) & 0x1FFFFFF) * (num & 0x1FFFFFF)) & 0x1FFFFFF)) & 0x1FFFFFF) << 7;
			int num43 = jobIndex & 0x1FFFFFF;
			int num44 = jobIndex;
			int num45 = num;
			int num46 = num44;
			int num51;
			if ((((num43 - ((((num45 switch
			{
				0 => 0, 
				-1 => -num46, 
				_ => num46 / num45, 
			}) & 0x1FFFFFF) * (num & 0x1FFFFFF)) & 0x1FFFFFF)) & 0x1FFFFFF) << 7) + 128 < num2)
			{
				int num47 = jobIndex & 0x1FFFFFF;
				int num48 = jobIndex;
				int num49 = num;
				int num50 = num48;
				num51 = (((num47 - ((((num49 switch
				{
					0 => 0, 
					-1 => -num50, 
					_ => num50 / num49, 
				}) & 0x1FFFFFF) * (num & 0x1FFFFFF)) & 0x1FFFFFF)) & 0x1FFFFFF) << 7) + 128;
			}
			else
			{
				num51 = num2;
			}
			int binEnd = num51 + -1;
			int num52 = num38;
			int num53 = jobIndex;
			int num54 = num;
			int num55 = num53;
			int itemOffset = num52 * num54 switch
			{
				0 => 0, 
				-1 => -num55, 
				_ => num55 / num54, 
			};
			int num56 = num2;
			int num57 = jobIndex;
			int num58 = num;
			int num59 = num57;
			FillZBins(binStart, binEnd, 0, num38, 0, itemOffset, num56 * num58 switch
			{
				0 => 0, 
				-1 => -num59, 
				_ => num59 / num58, 
			});
			int num60 = lightCount;
			int num61 = reflectionProbeCount;
			int num62 = viewCount;
			int num63 = jobIndex & 0x1FFFFFF;
			int num64 = jobIndex;
			int num65 = num;
			int num66 = num64;
			int binStart2 = ((num63 - ((((num65 switch
			{
				0 => 0, 
				-1 => -num66, 
				_ => num66 / num65, 
			}) & 0x1FFFFFF) * (num & 0x1FFFFFF)) & 0x1FFFFFF)) & 0x1FFFFFF) << 7;
			int num67 = jobIndex & 0x1FFFFFF;
			int num68 = jobIndex;
			int num69 = num;
			int num70 = num68;
			int num75;
			if ((((num67 - ((((num69 switch
			{
				0 => 0, 
				-1 => -num70, 
				_ => num70 / num69, 
			}) & 0x1FFFFFF) * (num & 0x1FFFFFF)) & 0x1FFFFFF)) & 0x1FFFFFF) << 7) + 128 < num2)
			{
				int num71 = jobIndex & 0x1FFFFFF;
				int num72 = jobIndex;
				int num73 = num;
				int num74 = num72;
				num75 = (((num71 - ((((num73 switch
				{
					0 => 0, 
					-1 => -num74, 
					_ => num74 / num73, 
				}) & 0x1FFFFFF) * (num & 0x1FFFFFF)) & 0x1FFFFFF)) & 0x1FFFFFF) << 7) + 128;
			}
			else
			{
				num75 = num2;
			}
			int binEnd2 = num75 + -1;
			int itemEnd = num61 + num60;
			int num76 = num61;
			int num77 = jobIndex;
			int num78 = num;
			int num79 = num77;
			int itemOffset2 = num76 * num78 switch
			{
				0 => 0, 
				-1 => -num79, 
				_ => num79 / num78, 
			} + (num62 + -1) * num60;
			int num80 = num2;
			int num81 = jobIndex;
			int num82 = num;
			int num83 = num81;
			FillZBins(binStart2, binEnd2, num60, itemEnd, 1, itemOffset2, num80 * num82 switch
			{
				0 => 0, 
				-1 => -num83, 
				_ => num83 / num82, 
			});
		}

		private unsafe void FillZBins(int binStart, int binEnd, int itemStart, int itemEnd, int headerIndex, int itemOffset, int binOffset)
		{
			if (itemStart >= itemEnd)
			{
				return;
			}
			int num = itemStart;
			long num2 = itemStart;
			while (true)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(minMaxZs);
				bool flag = isOrthographic;
				float num3 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks + ((num + itemOffset) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
				float num4 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks + ((num + itemOffset) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
				int num5;
				if (flag)
				{
					num5 = 1;
				}
				else
				{
					double num6 = global::System.Math.Log(num3, 2.0);
					num5 = (isOrthographic ? 1 : 0);
					num3 = (float)num6;
				}
				float num7 = zBinScale;
				float num8 = zBinOffset;
				float num9;
				float num10;
				if (num5 != 0)
				{
					num9 = num7;
					num10 = num8;
				}
				else
				{
					double num11 = global::System.Math.Log(num4, 2.0);
					num9 = zBinScale;
					num10 = zBinOffset;
					num4 = (float)num11;
				}
				int num12;
				if (num3 * num7 + num8 == float.PositiveInfinity)
				{
					num12 = int.MinValue;
				}
				else
				{
					float num13 = num3 * num7 + num8;
					num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
				}
				int num14;
				if (num12 > binStart)
				{
					if (num3 * num7 + num8 == float.PositiveInfinity)
					{
						num14 = int.MinValue;
					}
					else
					{
						float num15 = num3 * num7 + num8;
						num14 = ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0);
					}
				}
				else
				{
					num14 = binStart;
				}
				int num16;
				if (num4 * num9 + num10 == float.PositiveInfinity)
				{
					num16 = int.MinValue;
				}
				else
				{
					float num17 = num4 * num9 + num10;
					num16 = ((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0);
				}
				int num18;
				if (num16 < binEnd)
				{
					if (num4 * num9 + num10 == float.PositiveInfinity)
					{
						num18 = int.MinValue;
					}
					else
					{
						float num19 = num4 * num9 + num10;
						num18 = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0);
					}
				}
				else
				{
					num18 = binEnd;
				}
				if (num14 <= num18)
				{
					void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bins);
					int num20;
					if (num3 * num7 + num8 == float.PositiveInfinity)
					{
						num20 = int.MinValue;
					}
					else
					{
						float num21 = num3 * num7 + num8;
						num20 = ((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0);
					}
					int num22;
					if (num20 > binStart)
					{
						if (num3 * num7 + num8 == float.PositiveInfinity)
						{
							num22 = int.MinValue;
						}
						else
						{
							float num23 = num3 * num7 + num8;
							num22 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
						}
					}
					else
					{
						num22 = binStart;
					}
					int num24 = num22;
					while (true)
					{
						int num25 = wordsPerTile;
						long num26 = ((num25 + 2) * (binOffset + num24) + headerIndex) & 0x3FFFFFFFFFFFFFFFL;
						(uint, uint) tuple = DecodeHeader(*(uint*)((byte*)unsafeBufferPointerWithoutChecks2 + num26 * (uint)sizeof(uint)));
						uint num27 = EncodeHeader(((uint)num <= tuple.Item1) ? ((uint)num) : tuple.Item1, ((uint)num >= tuple.Item2) ? ((uint)num) : tuple.Item2);
						unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bins);
						*(uint*)((byte*)unsafeBufferPointerWithoutChecks2 + num26 * (uint)sizeof(uint)) = num27;
						uint num28 = *(uint*)((byte*)unsafeBufferPointerWithoutChecks2 + ((((int)((uint)((num >= 0) ? num : (num + 31)) >> 5 << 5) >> 5) + 2 + (num25 + 2) * (binOffset + num24)) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
						*(uint*)((byte*)unsafeBufferPointerWithoutChecks2 + ((((int)((uint)((num >= 0) ? num : (num + 31)) >> 5 << 5) >> 5) + 2 + (num25 + 2) * (binOffset + num24)) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint)) = num28 | (uint)(1 << num);
						int num29 = num24 + 1;
						int num30;
						if (num4 * num9 + num10 == float.PositiveInfinity)
						{
							num30 = int.MinValue;
						}
						else
						{
							float num31 = num4 * num9 + num10;
							num30 = ((num31 == num31) ? ((!(num31 < 2.1474836E+09f)) ? int.MaxValue : ((num31 > -2.1474836E+09f) ? ((int)num31) : int.MinValue)) : 0);
						}
						int num32;
						if (num30 < binEnd)
						{
							if (num4 * num9 + num10 == float.PositiveInfinity)
							{
								num32 = int.MinValue;
							}
							else
							{
								float num33 = num4 * num9 + num10;
								num32 = ((num33 == num33) ? ((!(num33 < 2.1474836E+09f)) ? int.MaxValue : ((num33 > -2.1474836E+09f) ? ((int)num33) : int.MinValue)) : 0);
							}
						}
						else
						{
							num32 = binEnd;
						}
						if (num29 > num32)
						{
							break;
						}
						num24++;
					}
				}
				if (num2 + 1L == itemEnd)
				{
					break;
				}
				num++;
				num2++;
			}
		}
	}
}
