using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	[global::Unity.Burst.BurstCompileAttribute(FloatMode = global::Unity.Burst.FloatMode.Fast, DisableSafetyChecks = true, OptimizeFor = global::Unity.Burst.OptimizeFor.Performance)]
	internal struct TileRangeExpansionJob : global::Unity.Jobs.IJobFor
	{
		[global::Unity.Collections.ReadOnlyAttribute]
		public global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.InclusiveRange> tileRanges;

		[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
		public global::Unity.Collections.NativeArray<uint> tileMasks;

		public int rangesPerItem;

		public int itemsPerTile;

		public int wordsPerTile;

		public global::Unity.Mathematics.int2 tileResolution;

		public unsafe void Execute(int jobIndex)
		{
			int y = tileResolution.y;
			int length = itemsPerTile;
			global::Unity.Collections.NativeArray<short> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<short>(length, global::Unity.Collections.Allocator.Temp);
			int length2 = itemsPerTile;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.InclusiveRange> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.InclusiveRange>(length2, global::Unity.Collections.Allocator.Temp);
			int num = itemsPerTile;
			int num3;
			if (num >= 1)
			{
				int num2 = 0;
				num3 = 0;
				short num4 = 0;
				while (true)
				{
					int num5 = rangesPerItem;
					void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileRanges);
					int num6 = jobIndex;
					int num7 = jobIndex;
					int num8 = y;
					int num9 = num7;
					int num10 = num6 - num8 switch
					{
						0 => 0, 
						-1 => -num9, 
						_ => num9 / num8, 
					} * y + 1;
					int num11 = num2;
					int num12 = num;
					int num13 = jobIndex;
					int num14 = y;
					int num15 = num13;
					InclusiveRange inclusiveRange = *(InclusiveRange*)((byte*)unsafeBufferPointerWithoutChecks + ((num10 + (num11 + num12 * num14 switch
					{
						0 => 0, 
						-1 => -num15, 
						_ => num15 / num14, 
					}) * num5) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange));
					if (inclusiveRange.end >= inclusiveRange.start)
					{
						*(short*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (num3 & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(short)) = num4;
						*(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(InclusiveRange)) = inclusiveRange;
						num = itemsPerTile;
						num3++;
					}
					if (num2 + 1 >= num)
					{
						break;
					}
					num2++;
					num4 = (short)((ushort)num4 + (ushort)1);
				}
			}
			else
			{
				num3 = 0;
			}
			int x = tileResolution.x;
			if (x >= 1)
			{
				int y2 = tileResolution.y;
				int num16 = wordsPerTile;
				short num17 = 0;
				int num18 = num16;
				int num19 = 0;
				int num20 = x;
				while (true)
				{
					if (num3 >= 1)
					{
						long num21 = 0L;
						long num22 = 0L;
						long num23 = (uint)num3;
						while (true)
						{
							InclusiveRange inclusiveRange2 = *(InclusiveRange*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + num21 * (uint)sizeof(InclusiveRange));
							if (num17 >= inclusiveRange2.start && inclusiveRange2.end >= num17)
							{
								short num24 = *(short*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num22 * (uint)sizeof(short));
								int num25 = num18 * num19 + ((int)((uint)(short)((ushort)num24 + (ushort)(((uint)num24 >> 26) & 0x1F)) >> 5 << 5) >> 5);
								void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tileMasks);
								int num26 = num25;
								int num27 = x * num16;
								int num28 = jobIndex;
								int num29 = jobIndex;
								int num30 = y;
								int num31 = num29;
								int num32 = num28 - num30 switch
								{
									0 => 0, 
									-1 => -num31, 
									_ => num31 / num30, 
								} * y;
								int num33 = y2;
								int num34 = jobIndex;
								int num35 = y;
								int num36 = num34;
								uint num37 = *(uint*)((byte*)unsafeBufferPointerWithoutChecks2 + ((num26 + num27 * (num32 + num33 * num35 switch
								{
									0 => 0, 
									-1 => -num36, 
									_ => num36 / num35, 
								})) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
								int num38 = num25;
								int num39 = x * num16;
								int num40 = jobIndex;
								int num41 = jobIndex;
								int num42 = y;
								int num43 = num41;
								int num44 = num40 - num42 switch
								{
									0 => 0, 
									-1 => -num43, 
									_ => num43 / num42, 
								} * y;
								int num45 = y2;
								int num46 = jobIndex;
								int num47 = y;
								int num48 = num46;
								*(uint*)((byte*)unsafeBufferPointerWithoutChecks2 + ((num38 + num39 * (num44 + num45 * num47 switch
								{
									0 => 0, 
									-1 => -num48, 
									_ => num48 / num47, 
								})) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint)) = num37 | (uint)(1 << (int)(ushort)num24);
							}
							if (num23 == 1L)
							{
								break;
							}
							num21++;
							num22++;
							num23 += -1L;
						}
						num20 = tileResolution.x;
					}
					if (num19 + 1 >= num20)
					{
						break;
					}
					num18 = wordsPerTile;
					num17 = (short)((ushort)num17 + (ushort)1);
					num19++;
				}
				nativeArray.Dispose();
				nativeArray2.Dispose();
			}
			else
			{
				nativeArray.Dispose();
				nativeArray2.Dispose();
			}
		}
	}
}
