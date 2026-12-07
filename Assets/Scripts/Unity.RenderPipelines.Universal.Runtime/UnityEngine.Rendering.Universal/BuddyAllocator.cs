using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.Rendering.Universal
{
	internal struct BuddyAllocator : global::System.IDisposable
	{
		private struct Header
		{
			public int branchingOrder;

			public int levelCount;

			public int allocationCount;

			public int freeAllocationIdsCount;
		}

		private unsafe void* m_Data;

		private (int, int) m_ActiveFreeMaskCounts;

		private (int, int) m_FreeMasksStorage;

		private (int, int) m_FreeMaskIndicesStorage;

		private global::Unity.Collections.Allocator m_Allocator;

		private unsafe ref Header header => ref *(Header*)m_Data;

		private global::Unity.Collections.NativeArray<int> freeMaskCounts => GetNativeArray<int>(m_ActiveFreeMaskCounts.Item1, m_ActiveFreeMaskCounts.Item2);

		private global::Unity.Collections.NativeArray<ulong> freeMasksStorage => GetNativeArray<ulong>(m_FreeMasksStorage.Item1, m_FreeMasksStorage.Item2);

		private global::Unity.Collections.NativeArray<int> freeMaskIndicesStorage => GetNativeArray<int>(m_FreeMaskIndicesStorage.Item1, m_FreeMaskIndicesStorage.Item2);

		public unsafe int levelCount => *(int*)((byte*)m_Data + 4L);

		private unsafe global::Unity.Collections.NativeArray<ulong> FreeMasks(int level)
		{
			global::Unity.Collections.NativeArray<ulong> nativeArray = freeMasksStorage;
			uint num = *(uint*)m_Data;
			uint num2 = uint.MaxValue;
			int num3 = level;
			int num4 = 6;
			int num5 = (int)num;
			int num6 = num4;
			int num7 = num3 - num5 switch
			{
				0 => 0, 
				-1 => -num6, 
				_ => num6 / num5, 
			};
			int num8 = level;
			int num9 = 6;
			int num10 = (int)num;
			int num11 = num9;
			uint num12 = ~(num2 << (num7 & ~((int)((uint)(num8 - num10 switch
			{
				0 => 0, 
				-1 => -num11, 
				_ => num11 / num10, 
			}) >> 31 << 31) >> 31)) * (int)num) << (int)num;
			int num13 = ~(-1 << (int)num);
			int num14 = (int)num12;
			uint num15 = num13 switch
			{
				0 => 0u, 
				-1 => (uint)(-num14), 
				_ => (uint)(num14 / num13), 
			};
			int num16 = 6;
			int num17 = (int)num;
			int num18 = num16;
			int num19;
			if (level < num17 switch
			{
				0 => 0, 
				-1 => -num18, 
				_ => num18 / num17, 
			})
			{
				num19 = level;
			}
			else
			{
				int num20 = 6;
				int num21 = (int)num;
				int num22 = num20;
				num19 = num21 switch
				{
					0 => 0, 
					-1 => -num22, 
					_ => num22 / num21, 
				};
			}
			int start = (int)num15 + num19;
			uint num23 = 1u;
			int num24 = level;
			int num25 = 6;
			int num26 = (int)num;
			int num27 = num25;
			int num28 = num24 - num26 switch
			{
				0 => 0, 
				-1 => -num27, 
				_ => num27 / num26, 
			} + 1;
			int num29 = level;
			int num30 = 6;
			int num31 = (int)num;
			int num32 = num30;
			return nativeArray.GetSubArray(start, (int)(num23 << (num28 & ~((int)((uint)(num29 - num31 switch
			{
				0 => 0, 
				-1 => -num32, 
				_ => num32 / num31, 
			} + 1) >> 31 << 31) >> 31)) * (int)num));
		}

		private unsafe global::Unity.Collections.NativeArray<int> FreeMaskIndices(int level)
		{
			global::Unity.Collections.NativeArray<int> nativeArray = freeMaskIndicesStorage;
			uint num = *(uint*)m_Data;
			uint num2 = uint.MaxValue;
			int num3 = level;
			int num4 = 6;
			int num5 = (int)num;
			int num6 = num4;
			int num7 = num3 - num5 switch
			{
				0 => 0, 
				-1 => -num6, 
				_ => num6 / num5, 
			};
			int num8 = level;
			int num9 = 6;
			int num10 = (int)num;
			int num11 = num9;
			uint num12 = ~(num2 << (num7 & ~((int)((uint)(num8 - num10 switch
			{
				0 => 0, 
				-1 => -num11, 
				_ => num11 / num10, 
			}) >> 31 << 31) >> 31)) * (int)num) << (int)num;
			int num13 = ~(-1 << (int)num);
			int num14 = (int)num12;
			uint num15 = num13 switch
			{
				0 => 0u, 
				-1 => (uint)(-num14), 
				_ => (uint)(num14 / num13), 
			};
			int num16 = 6;
			int num17 = (int)num;
			int num18 = num16;
			int num19;
			if (level < num17 switch
			{
				0 => 0, 
				-1 => -num18, 
				_ => num18 / num17, 
			})
			{
				num19 = level;
			}
			else
			{
				int num20 = 6;
				int num21 = (int)num;
				int num22 = num20;
				num19 = num21 switch
				{
					0 => 0, 
					-1 => -num22, 
					_ => num22 / num21, 
				};
			}
			int start = (int)num15 + num19;
			uint num23 = 1u;
			int num24 = level;
			int num25 = 6;
			int num26 = (int)num;
			int num27 = num25;
			int num28 = num24 - num26 switch
			{
				0 => 0, 
				-1 => -num27, 
				_ => num27 / num26, 
			} + 1;
			int num29 = level;
			int num30 = 6;
			int num31 = (int)num;
			int num32 = num30;
			return nativeArray.GetSubArray(start, (int)(num23 << (num28 & ~((int)((uint)(num29 - num31 switch
			{
				0 => 0, 
				-1 => -num32, 
				_ => num32 / num31, 
			} + 1) >> 31 << 31) >> 31)) * (int)num));
		}

		public unsafe BuddyAllocator(int levelCount, int branchingOrder, global::Unity.Collections.Allocator allocator = global::Unity.Collections.Allocator.Persistent)
		{
			this = default;
			int dataSize = 16;
			m_ActiveFreeMaskCounts = AllocateRange<int>(levelCount, ref dataSize);
			int num = 6;
			int num2 = branchingOrder;
			int num3 = num;
			int num4;
			if (levelCount < num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			})
			{
				num4 = levelCount;
			}
			else
			{
				int num5 = 6;
				int num6 = branchingOrder;
				int num7 = num5;
				num4 = num6 switch
				{
					0 => 0, 
					-1 => -num7, 
					_ => num7 / num6, 
				};
			}
			int num8 = num4;
			uint num9 = uint.MaxValue;
			int num10 = levelCount;
			int num11 = 6;
			int num12 = branchingOrder;
			int num13 = num11;
			int num14 = num10 - num12 switch
			{
				0 => 0, 
				-1 => -num13, 
				_ => num13 / num12, 
			};
			int num15 = levelCount;
			int num16 = 6;
			int num17 = branchingOrder;
			int num18 = num16;
			uint num19 = ~(num9 << (num14 & ~((int)((uint)(num15 - num17 switch
			{
				0 => 0, 
				-1 => -num18, 
				_ => num18 / num17, 
			}) >> 31 << 31) >> 31)) * branchingOrder) << branchingOrder;
			int num20 = ~(-1 << branchingOrder);
			int num21 = (int)num19;
			m_FreeMasksStorage = AllocateRange<ulong>(num8 + num20 switch
			{
				0 => 0, 
				-1 => -num21, 
				_ => num21 / num20, 
			}, ref dataSize);
			int num22 = 6;
			int num23 = branchingOrder;
			int num24 = num22;
			int num25;
			if (levelCount < num23 switch
			{
				0 => 0, 
				-1 => -num24, 
				_ => num24 / num23, 
			})
			{
				num25 = levelCount;
			}
			else
			{
				int num26 = 6;
				int num27 = branchingOrder;
				int num28 = num26;
				num25 = num27 switch
				{
					0 => 0, 
					-1 => -num28, 
					_ => num28 / num27, 
				};
			}
			int num29 = num25;
			uint num30 = uint.MaxValue;
			int num31 = levelCount;
			int num32 = 6;
			int num33 = branchingOrder;
			int num34 = num32;
			int num35 = num31 - num33 switch
			{
				0 => 0, 
				-1 => -num34, 
				_ => num34 / num33, 
			};
			int num36 = levelCount;
			int num37 = 6;
			int num38 = branchingOrder;
			int num39 = num37;
			uint num40 = ~(num30 << (num35 & ~((int)((uint)(num36 - num38 switch
			{
				0 => 0, 
				-1 => -num39, 
				_ => num39 / num38, 
			}) >> 31 << 31) >> 31)) * branchingOrder) << branchingOrder;
			int num41 = ~(-1 << branchingOrder);
			int num42 = (int)num40;
			m_FreeMaskIndicesStorage = AllocateRange<int>(num29 + num41 switch
			{
				0 => 0, 
				-1 => -num42, 
				_ => num42 / num41, 
			}, ref dataSize);
			global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.MemClear(m_Data = global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.Malloc(dataSize, 64, allocator), dataSize);
			m_Allocator = allocator;
			void* data = m_Data;
			*(int*)data = branchingOrder;
			*(int*)((byte*)data + 4L) = levelCount;
			*(ulong*)((byte*)data + 8L) = 0uL;
			*(ulong*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(FreeMasks(0)) + 0L * (long)(uint)sizeof(ulong)) = 15uL;
			*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(freeMaskCounts) + 0L * (long)(uint)sizeof(int)) = 1;
		}

		public unsafe bool TryAllocate(int requestedLevel, out BuddyAllocation allocation)
		{
			allocation = default;
			global::Unity.Collections.NativeArray<int> nativeArray = freeMaskCounts;
			if ((uint)requestedLevel >> 31 << 31 == 0)
			{
				int num = 1;
				long num2 = 1L;
				while (*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (long)(uint)(requestedLevel + num + -1) * (long)(uint)sizeof(int)) <= 0)
				{
					if (requestedLevel + (num + -1) > 0)
					{
						num += -1;
						num2 += -1L;
						continue;
					}
					return false;
				}
				global::Unity.Collections.NativeArray<int> nativeArray2 = FreeMaskIndices(num + requestedLevel + -1);
				int num3 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (long)(uint)(num + requestedLevel + -1) * (long)(uint)sizeof(int));
				*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (long)(uint)(num + requestedLevel + -1) * (long)(uint)sizeof(int)) = num3 + -1;
				int num4 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + ((num3 + -1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				global::Unity.Collections.NativeArray<ulong> nativeArray3 = FreeMasks(num + requestedLevel + -1);
				ulong num5 = *(ulong*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(ulong));
				int num8;
				int num9;
				if (num5 != 0L)
				{
					uint num6 = (uint)((int)(num5 & 0xFFFFFFFFL) & (0 - (int)(num5 & 0xFFFFFFFFL)));
					int num7 = ((num6 != 0) ? (-1023) : (-991)) + (int)(((long)((ulong)global::System.BitConverter.DoubleToInt64Bits((uint)(((num6 != 0) ? (num5 & (0L - num5)) : ((uint)((int)(num5 >> 32) & (int)(0L - num5 >> 32)))) & 0xFFFFFFFFL)) >> 52 << 52) >> 52) & 0xFFFFFFFFL);
					num8 = ((num6 != 0) ? (-1023) : (-991)) + (int)(((long)((ulong)global::System.BitConverter.DoubleToInt64Bits((uint)(((num6 != 0) ? (num5 & (0L - num5)) : ((uint)((int)(num5 >> 32) & (int)(0L - num5 >> 32)))) & 0xFFFFFFFFL)) >> 52 << 52) >> 52) & 0xFFFFFFFFL);
					num9 = num7;
				}
				else
				{
					num9 = 64;
					num8 = 64;
				}
				*(ulong*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(ulong)) = (ulong)(1L << num9) ^ num5;
				if (((1L << num9) ^ (long)num5) != 0L)
				{
					int num10 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (long)(uint)(num + requestedLevel + -1) * (long)(uint)sizeof(int));
					*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (long)(uint)(num + requestedLevel + -1) * (long)(uint)sizeof(int)) = num10 + 1;
					*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (num10 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num4;
				}
				int num11 = num8 + ((num4 & 0x3FFFFFF) << 6);
				int level;
				int index;
				if (num + requestedLevel + -1 >= requestedLevel)
				{
					level = num + requestedLevel + -1;
					index = num11;
				}
				else
				{
					int num12 = num11;
					uint num13;
					while (true)
					{
						num13 = *(uint*)m_Data;
						int num14 = (int)((uint)(num12 << (int)num13) >> 6 << 6) >> 6;
						global::Unity.Collections.NativeArray<ulong> nativeArray4 = FreeMasks(requestedLevel + num);
						ulong num15 = *(ulong*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray4) + (num14 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(ulong));
						if (num15 == 0L)
						{
							global::Unity.Collections.NativeArray<int> nativeArray5 = FreeMaskIndices(requestedLevel + num);
							int num16 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + ((requestedLevel & 0x3FFFFFFFFFFFFFFFL) + (num2 & 0x3FFFFFFFFFFFFFFFL)) * (uint)sizeof(int));
							*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + ((requestedLevel & 0x3FFFFFFFFFFFFFFFL) + (num2 & 0x3FFFFFFFFFFFFFFFL)) * (uint)sizeof(int)) = num16 + 1;
							*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + (num16 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num14;
						}
						uint num17 = *(uint*)m_Data;
						*(ulong*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray4) + (((long)((ulong)((uint)(num12 << (int)num13) >> 6) << 38) >> 38) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(ulong)) = (ulong)((1L << (int)(1L << (int)(num17 & 0x1F))) + -2L << ((num12 << (int)num13) & 0x3F)) | num15;
						if (num2 + 1L == 1L)
						{
							break;
						}
						num++;
						num12 <<= (int)num13;
						num2++;
					}
					level = requestedLevel;
					index = num12 << (int)num13;
				}
				allocation = new BuddyAllocation
				{
					level = level,
					index = index
				};
				return true;
			}
			return false;
		}

		public unsafe void Free(BuddyAllocation allocation)
		{
			if ((uint)allocation.level >> 31 << 31 != 0)
			{
				return;
			}
			int level = allocation.level;
			uint num = (uint)allocation.index >> 6;
			long num2 = allocation.level;
			int index = allocation.index;
			int num3 = allocation.index;
			int num4 = index;
			long num5 = num2;
			int num6 = (int)num;
			int num7 = level;
			global::Unity.Collections.NativeArray<ulong> nativeArray;
			ulong num8;
			global::Unity.Collections.NativeArray<int> nativeArray2;
			global::Unity.Collections.NativeArray<int> nativeArray3;
			while (true)
			{
				nativeArray = FreeMasks(num7);
				num8 = *(ulong*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + ((num6 << 6 >> 6) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(ulong));
				nativeArray2 = FreeMaskIndices(num7);
				nativeArray3 = freeMaskCounts;
				if (num5 == 0L)
				{
					break;
				}
				ulong num9 = num8 | (ulong)(1L << num3);
				void* data = m_Data;
				uint num10 = *(uint*)data;
				long num11 = ~(-1L << (int)(1L << (int)(num10 & 0x1F))) << ((-1 << (int)num10) & (num4 & 0x3F));
				if ((num11 & (long)(~num9)) != 0L)
				{
					break;
				}
				num9 &= (ulong)(~num11);
				*(ulong*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (((long)num6 << 38 >> 38) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(ulong)) = num9;
				if (num9 == 0L && num8 != 0L && nativeArray2.Length >= 1)
				{
					long num12 = 0L;
					int num13 = 0;
					while (true)
					{
						if (*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (num12 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) != num6 << 6 >> 6)
						{
							if (nativeArray2.Length == num12 + 1L)
							{
								break;
							}
							num12++;
							num13++;
							continue;
						}
						int num14 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num14 + -1;
						int num15 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + ((num14 + -1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (long)(uint)num13 * (long)(uint)sizeof(int)) = num15;
						break;
					}
				}
				uint num16 = *(uint*)data;
				num7 += -1;
				num6 = (int)((uint)(num4 >> (int)num16) >> 6);
				num5 += -1L;
				num3 = num4 >> (int)num16;
				num4 >>= (int)num16;
			}
			*(ulong*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (((long)num6 << 38 >> 38) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(ulong)) = num8 | (ulong)(1L << num3);
			if (num8 == 0L)
			{
				int num17 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + (long)(uint)num7 * (long)(uint)sizeof(int));
				*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + (long)(uint)num7 * (long)(uint)sizeof(int)) = num17 + 1;
				*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (num17 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num6 << 6 >> 6;
			}
		}

		public unsafe void Dispose()
		{
			global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.Free(m_Data, m_Allocator);
			m_Data = null;
			m_Allocator = global::Unity.Collections.Allocator.Invalid;
		}

		private unsafe global::Unity.Collections.NativeArray<T> GetNativeArray<T>(int offset, int length) where T : struct
		{
			return global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<T>(PtrAdd(m_Data, offset), length, m_Allocator);
		}

		private static int LevelOffset(int level, int branchingOrder)
		{
			int num = ~(-1 << branchingOrder * level) << branchingOrder;
			int num2 = ~(-1 << branchingOrder);
			int num3 = num;
			return num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			};
		}

		private static int LevelLength(int level, int branchingOrder)
		{
			return 1 << (level + 1) * branchingOrder;
		}

		private static int LevelOffset64(int level, int branchingOrder)
		{
			int num = 6;
			int num2 = branchingOrder;
			int num3 = num;
			int num4;
			if (level < num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			})
			{
				num4 = level;
			}
			else
			{
				int num5 = 6;
				int num6 = branchingOrder;
				int num7 = num5;
				num4 = num6 switch
				{
					0 => 0, 
					-1 => -num7, 
					_ => num7 / num6, 
				};
			}
			int num8 = num4;
			uint num9 = uint.MaxValue;
			int num10 = level;
			int num11 = 6;
			int num12 = branchingOrder;
			int num13 = num11;
			int num14 = num10 - num12 switch
			{
				0 => 0, 
				-1 => -num13, 
				_ => num13 / num12, 
			};
			int num15 = level;
			int num16 = 6;
			int num17 = branchingOrder;
			int num18 = num16;
			uint num19 = ~(num9 << (num14 & ~((int)((uint)(num15 - num17 switch
			{
				0 => 0, 
				-1 => -num18, 
				_ => num18 / num17, 
			}) >> 31 << 31) >> 31)) * branchingOrder) << branchingOrder;
			int num20 = ~(-1 << branchingOrder);
			int num21 = (int)num19;
			return num8 + num20 switch
			{
				0 => 0, 
				-1 => -num21, 
				_ => num21 / num20, 
			};
		}

		private static int LevelLength64(int level, int branchingOrder)
		{
			uint num = 1u;
			int num2 = level;
			int num3 = 6;
			int num4 = branchingOrder;
			int num5 = num3;
			int num6 = num2 - num4 switch
			{
				0 => 0, 
				-1 => -num5, 
				_ => num5 / num4, 
			} + 1;
			int num7 = level;
			int num8 = 6;
			int num9 = branchingOrder;
			int num10 = num8;
			return (int)(num << (num6 & ~((int)((uint)(num7 - num9 switch
			{
				0 => 0, 
				-1 => -num10, 
				_ => num10 / num9, 
			} + 1) >> 31 << 31) >> 31)) * branchingOrder);
		}

		private static (int, int) AllocateRange<T>(int length, ref int dataSize) where T : struct
		{
			int item = (dataSize = AlignForward(dataSize, global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.AlignOf<T>()));
			(int, int) tuple = default;
			tuple = (item, length);
			dataSize += (length & 0x3FFFFFFF) << 2;
			return tuple;
		}

		private static int AlignForward(int offset, int alignment)
		{
			int num = offset;
			int num2 = offset;
			int num3 = alignment;
			int num4 = num2;
			int num5;
			if (num - num3 switch
			{
				0 => 0, 
				-1 => -num4, 
				_ => num4 / num3, 
			} * alignment == 0)
			{
				num5 = 0;
			}
			else
			{
				int num6 = alignment;
				int num7 = offset;
				int num8 = offset;
				int num9 = alignment;
				int num10 = num8;
				num5 = num6 - (num7 - num9 switch
				{
					0 => 0, 
					-1 => -num10, 
					_ => num10 / num9, 
				} * alignment);
			}
			return num5 + offset;
		}

		private unsafe static void* PtrAdd(void* ptr, int bytes)
		{
			return (void*)((global::System.IntPtr)ptr + bytes);
		}

		private static int Pow2(int n)
		{
			return 1 << n;
		}

		private static int Pow2N(int x, int n)
		{
			return 1 << n * x;
		}
	}
}
