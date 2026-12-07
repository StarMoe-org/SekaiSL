using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.Rendering
{
	public static class CoreUnsafeUtils
	{
		public struct FixedBufferStringQueue
		{
			private unsafe byte* m_ReadCursor;

			private unsafe byte* m_WriteCursor;

			private unsafe byte* m_BufferEnd;

			private unsafe byte* m_BufferStart;

			private int m_BufferLength;

			public int Count { get; private set; }

			public unsafe FixedBufferStringQueue(byte* ptr, int length)
			{
				this = default;
				this.m_ReadCursor = ptr;
				this.m_WriteCursor = ptr;
				this.m_BufferEnd = ptr + length;
				this.m_BufferStart = ptr;
				this.m_BufferLength = length;
				global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.MemClear(ptr, length);
			}

			public unsafe bool TryPush(string v)
			{
				int length = v.Length;
				byte* writeCursor = m_WriteCursor;
				byte* bufferEnd = m_BufferEnd;
				if (writeCursor + (((length & 0x7FFFFFFF) << 1) + 4) < bufferEnd)
				{
					*(int*)writeCursor = length;
					m_WriteCursor = writeCursor + 4L;
					int length2 = v.Length;
					byte* ptr;
					long num2;
					if (length2 < 1)
					{
						ulong num = (uint)length2;
						ptr = writeCursor + 4L;
						num2 = (long)num;
					}
					else
					{
						byte* ptr2 = writeCursor + 4L;
						int num3 = 0;
						int length3;
						while (true)
						{
							*(char*)ptr2 = v[num3];
							length3 = v.Length;
							if (num3 + 1 >= length3)
							{
								break;
							}
							int num4 = num3 + 1;
							ptr2 += 2L;
							num3 = num4;
						}
						ptr = m_WriteCursor;
						num2 = (uint)length3;
					}
					int num5 = Count;
					m_WriteCursor = ptr + ((((long)((ulong)(uint)(num2 & 0x7FFFFFFFL) << 33) >> 33) & 0x7FFFFFFFFFFFFFFFL) << 1);
					Count = num5 + 1;
				}
				return writeCursor + (((length & 0x7FFFFFFF) << 1) + 4) < bufferEnd;
			}

			public unsafe bool TryPop(out string v)
			{
				byte* readCursor = m_ReadCursor;
				uint num = *(uint*)readCursor;
				if (num != 0)
				{
					m_ReadCursor = readCursor + 4L;
					v = new string((char*)(readCursor + 4L), 0, (int)num);
					m_ReadCursor += (((long)((ulong)(num & 0x7FFFFFFF) << 33) >> 33) & 0x7FFFFFFFFFFFFFFFL) << 1;
				}
				else
				{
					v = null;
				}
				return num != 0;
			}

			public unsafe void Clear()
			{
				byte* bufferStart = m_BufferStart;
				int bufferLength = m_BufferLength;
				Count = 0;
				m_ReadCursor = bufferStart;
				m_WriteCursor = bufferStart;
				global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.MemClear(bufferStart, bufferLength);
			}
		}

		public interface IKeyGetter<TValue, TKey>
		{
			TKey Get(ref TValue v);
		}

		internal struct DefaultKeyGetter<T> : IKeyGetter<T, T>
		{
			public T Get(ref T v)
			{
				return v;
			}
		}

		internal struct UintKeyGetter : IKeyGetter<uint, uint>
		{
			public uint Get(ref uint v)
			{
				return v;
			}
		}

		public unsafe static void CopyTo<T>(this global::System.Collections.Generic.List<T> list, void* dest, int count) where T : struct
		{
			int count2 = list.Count;
			if (((count2 <= count) ? count2 : count) < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.WriteArrayElement(dest, num, list[num]);
				if (((count2 <= count) ? count2 : count) == num + 1)
				{
					break;
				}
				num++;
			}
		}

		public unsafe static void CopyTo<T>(this T[] list, void* dest, int count) where T : struct
		{
			int num = list.Length;
			if (((num <= count) ? num : count) < 1)
			{
				return;
			}
			ulong num2 = (uint)num;
			long num3 = ((num <= count) ? ((uint)num) : ((uint)count));
			long num4 = 0L;
			long num5 = 0L;
			long num6 = (long)num2;
			while (true)
			{
				if (num6 == 0L)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				System.Runtime.CompilerServices.Unsafe.Write((byte*)dest + num4 * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>(), list[(nint)num5]);
				if (num3 == 1L)
				{
					break;
				}
				num6 += -1L;
				num5++;
				num4++;
				num3 += -1L;
			}
		}

		private static void CalculateRadixParams(int radixBits, out int bitStates)
		{
			if ((uint)radixBits <= 8u && (((((uint)(1 << radixBits) >> 2) & 1) << 2) | ((((uint)(1 << radixBits) >> 4) & 1) << 4) | ((((uint)(1 << radixBits) >> 8) & 1) << 8)) != 0)
			{
				bitStates = 1 << radixBits;
				return;
			}
			throw new global::System.Exception("Radix bits must be 2, 4 or 8 for uint radix sort.");
		}

		private static int CalculateRadixSupportSize(int bitStates, int arrayLength)
		{
			return bitStates * 3 + arrayLength;
		}

		private unsafe static void CalculateRadixSortSupportArrays(int bitStates, int arrayLength, uint* supportArray, out uint* bucketIndices, out uint* bucketSizes, out uint* bucketPrefix, out uint* arrayOutput)
		{
			bucketIndices = supportArray;
			bucketSizes = (uint*)((byte*)supportArray + ((bitStates & 0x3FFFFFFFFFFFFFFFL) << 2));
			bucketPrefix = (uint*)((byte*)supportArray + ((bitStates & 0x3FFFFFFFFFFFFFFFL) << 2) + ((bitStates & 0x3FFFFFFFFFFFFFFFL) << 2));
			arrayOutput = (uint*)((byte*)supportArray + ((bitStates & 0x3FFFFFFFFFFFFFFFL) << 2) + ((bitStates & 0x3FFFFFFFFFFFFFFFL) << 2) + ((bitStates & 0x3FFFFFFFFFFFFFFFL) << 2));
		}

		private unsafe static void MergeSort(uint* array, uint* support, int length)
		{
			if (length < 2)
			{
				return;
			}
			int num = 1;
			long num2 = 1L;
			while (true)
			{
				if (num < length)
				{
					int num3 = num;
					int num4 = 0;
					while (true)
					{
						int num5;
						int num6;
						int num7;
						if (num3 >= ((num3 + num <= length) ? (num3 + num) : length))
						{
							num5 = num4;
							num6 = num3;
							num7 = num4;
						}
						else if (num4 >= num3)
						{
							num5 = num4;
							num6 = num3;
							num7 = num4;
						}
						else
						{
							int num8 = num4;
							int num9 = num3;
							int num10 = num4;
							while (true)
							{
								uint num11 = *(uint*)((byte*)array + num8 * 4L);
								uint num12 = *(uint*)((byte*)array + num9 * 4L);
								*(uint*)((byte*)support + num10 * 4L) = ((num11 <= num12) ? num11 : num12);
								if (((num11 > num12) ? (num9 + 1) : num9) >= ((num3 + num <= length) ? (num3 + num) : length))
								{
									int num13 = ((num11 <= num12) ? (num8 + 1) : num8);
									int num14 = ((num11 > num12) ? (num9 + 1) : num9);
									num7 = num10 + 1;
									num6 = num14;
									num5 = num13;
									break;
								}
								if (((num11 <= num12) ? (num8 + 1) : num8) >= num3)
								{
									int num15 = ((num11 <= num12) ? (num8 + 1) : num8);
									int num16 = ((num11 > num12) ? (num9 + 1) : num9);
									num7 = num10 + 1;
									num6 = num16;
									num5 = num15;
									break;
								}
								int num17 = ((num11 <= num12) ? (num8 + 1) : num8);
								int num18 = ((num11 > num12) ? (num9 + 1) : num9);
								num10++;
								num9 = num18;
								num8 = num17;
							}
						}
						if (num5 < num3)
						{
							byte* num19 = (byte*)array + ((num5 & 0x3FFFFFFFFFFFFFFFL) << 2);
							long num20 = num5;
							uint* ptr = (uint*)num19;
							while (true)
							{
								*(uint*)((byte*)support + num7 * 4L) = *ptr;
								if (num20 + 1L >= num3)
								{
									break;
								}
								uint* num21 = ptr + 1;
								int num22 = num7 + 1;
								num20++;
								num7 = num22;
								ptr = num21;
							}
							num7++;
						}
						if (num6 < ((num3 + num <= length) ? (num3 + num) : length))
						{
							byte* num23 = (byte*)array + ((num6 & 0x3FFFFFFFFFFFFFFFL) << 2);
							long num24 = num6;
							uint* ptr2 = (uint*)num23;
							while (true)
							{
								*(uint*)((byte*)support + num7 * 4L) = *ptr2;
								if (num24 + 1L >= ((num3 + num <= length) ? (num3 + num) : length))
								{
									break;
								}
								uint* num25 = ptr2 + 1;
								int num26 = num7 + 1;
								num24++;
								num7 = num26;
								ptr2 = num25;
							}
						}
						if (num4 < ((num3 + num <= length) ? (num3 + num) : length))
						{
							byte* num27 = (byte*)support + ((num4 & 0x3FFFFFFFFFFFFFFFL) << 2);
							byte* num28 = (byte*)array + ((num4 & 0x3FFFFFFFFFFFFFFFL) << 2);
							long num29 = num4;
							uint* ptr3 = (uint*)num28;
							uint* ptr4 = (uint*)num27;
							while (true)
							{
								*ptr3 = *ptr4;
								if (num29 + 1L >= ((num3 + num <= length) ? (num3 + num) : length))
								{
									break;
								}
								uint* num30 = ptr4 + 1;
								uint* num31 = ptr3 + 1;
								num29++;
								ptr3 = num31;
								ptr4 = num30;
							}
						}
						int num32 = ((int)(num2 & 0x7FFFFFFFL) << 1) + num4;
						int num33 = num32 + num;
						if (num33 >= length)
						{
							break;
						}
						num3 = num33;
						num4 = num32;
					}
				}
				long num34 = num2 & 0x7FFFFFFFL;
				int num35 = (int)num34 << 1;
				if (num35 >= length)
				{
					break;
				}
				num = num35;
				num2 = num34 << 1;
			}
		}

		public unsafe static void MergeSort(uint[] arr, int sortSize, ref uint[] supportArray)
		{
			//The blocks IL_0238 are reachable both inside and outside the pinned region starting at IL_0094. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			//The blocks IL_0238, IL_024b, IL_0250, IL_0254 are reachable both inside and outside the pinned region starting at IL_011c. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			//The blocks IL_024b, IL_0250, IL_0254 are reachable both inside and outside the pinned region starting at IL_01aa. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			int num = global::System.Math.Min(sortSize, arr.Length);
			if (num == 0)
			{
				return;
			}
			uint[] array = supportArray;
			if (array != null && num <= array.Length)
			{
				int num2 = arr.Length;
				fixed (uint* ptr = arr)
				{
					uint* array2 = ptr;
					int num3 = array.Length;
					fixed (uint* support = array)
					{
						MergeSort(array2, support, num);
					}
				}
				return;
			}
			supportArray = new uint[num];
			int num4 = arr.Length;
			array = supportArray;
			if (array != null)
			{
				fixed (uint* ptr2 = arr)
				{
					uint* array2 = ptr2;
					int num3 = array.Length;
					fixed (uint* support2 = array)
					{
						MergeSort(array2, support2, num);
					}
					return;
				}
			}
			fixed (uint* array3 = arr)
			{
				MergeSort(array3, null, num);
			}
		}

		public unsafe static void MergeSort(global::Unity.Collections.NativeArray<uint> arr, int sortSize, ref global::Unity.Collections.NativeArray<uint> supportArray)
		{
			int num = global::System.Math.Min(sortSize, arr.Length);
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(arr) == null || num == 0)
			{
				return;
			}
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(supportArray) != null)
			{
				if (supportArray.Length < num)
				{
					ArrayExtensions.ResizeArray(ref supportArray, arr.Length);
				}
			}
			else
			{
				ArrayExtensions.ResizeArray(ref supportArray, arr.Length);
			}
			MergeSort((uint*)arr.GetUnsafePtr(), (uint*)supportArray.GetUnsafePtr(), num);
		}

		private unsafe static void InsertionSort(uint* arr, int length)
		{
			if (length < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			long num3 = 1L;
			while (true)
			{
				if (num != 0)
				{
					int num4 = num;
					int num5 = num;
					long num6 = num3;
					while (true)
					{
						uint num7 = *(uint*)((byte*)arr + (long)(uint)num4 * 4L);
						uint num8 = *(uint*)((byte*)arr + ((long)(uint)num5 * 4L + -4L));
						if (num7 >= num8)
						{
							break;
						}
						*(uint*)((byte*)arr + (long)(uint)num4 * 4L) = num8;
						*(uint*)((byte*)arr + ((long)(uint)num5 * 4L + -4L)) = num7;
						if (num6 + -1L <= 1L)
						{
							break;
						}
						num4 += -1;
						num5 += -1;
						num6 += -1L;
					}
				}
				if (num2 + 1L == (uint)length)
				{
					break;
				}
				num++;
				num2++;
				num3++;
			}
		}

		public unsafe static void InsertionSort(uint[] arr, int sortSize)
		{
			int num = global::System.Math.Min(arr.Length, sortSize);
			if (num != 0)
			{
				int num2 = arr.Length;
				fixed (uint* arr2 = arr)
				{
					InsertionSort(arr2, num);
				}
			}
		}

		public unsafe static void InsertionSort(global::Unity.Collections.NativeArray<uint> arr, int sortSize)
		{
			int num = global::System.Math.Min(arr.Length, sortSize);
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(arr) != null && num != 0)
			{
				InsertionSort((uint*)arr.GetUnsafePtr(), num);
			}
		}

		private unsafe static void RadixSort(uint* array, uint* support, int radixBits, int bitStates, int length)
		{
			int num = 32;
			int num2 = radixBits;
			int num3 = num;
			if (num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			} < 1)
			{
				return;
			}
			long num4 = (bitStates & 0x3FFFFFFFFFFFFFFFL) << 2;
			byte* num5 = (byte*)support + num4 + num4 + num4;
			uint* ptr = array;
			int num6 = 0;
			uint* ptr2 = (uint*)num5;
			long num7 = 0L;
			while (true)
			{
				if (bitStates * 3 >= 1)
				{
					long num8 = 0L;
					uint* ptr3 = support;
					long num9 = 1L;
					long num10 = (long)((((ulong)((long)(uint)(bitStates * 3) + 1L) >> 1) & 0xFFFFFFFFL) << 1);
					while (true)
					{
						if ((ulong)((uint)(bitStates * 3) + -1L) >= (ulong)num8)
						{
							*ptr3 = 0u;
						}
						if ((ulong)((uint)(bitStates * 3) + -1L) >= (ulong)num9)
						{
							ptr3[1] = 0u;
						}
						if (num10 == 2L)
						{
							break;
						}
						long num11 = num8 + 2L;
						uint* num12 = ptr3 + 2;
						long num13 = num9 + 2L;
						num10 += -2L;
						num9 = num13;
						ptr3 = num12;
						num8 = num11;
					}
				}
				if (length >= 1)
				{
					uint* ptr4 = ptr;
					long num14 = (uint)length;
					while (true)
					{
						long num15 = ((bitStates & 0x3FFFFFFFFFFFFFFFL) << 2) + (long)((((ulong)(*ptr4) >> (((int)(num7 & 0x1FL) * (radixBits & 0x1F)) & 0x1F)) & 0x3FFFFFFFFFFFFFFFL & (uint)(bitStates + -1) & 0x3FFFFFFFFFFFFFFFL) << 2);
						*(int*)((byte*)support + num15) = *(int*)((byte*)support + num15) + 1;
						if (num14 == 1L)
						{
							break;
						}
						uint* num16 = ptr4 + 1;
						num14 += -1L;
						ptr4 = num16;
					}
				}
				if (bitStates > 1)
				{
					long num17 = (bitStates & 0x3FFFFFFFFFFFFFFFL) << 2;
					byte* num18 = (byte*)support + num17 + num17;
					byte* num19 = (byte*)support + num17;
					long num20 = (uint)bitStates + -1L;
					uint* ptr5 = (uint*)num19;
					uint* ptr6 = (uint*)num18;
					while (true)
					{
						uint num21 = *ptr6;
						ptr6[1] = *ptr5 + num21;
						if (num20 == 1L)
						{
							break;
						}
						uint* num22 = ptr6 + 1;
						uint* num23 = ptr5 + 1;
						num20 += -1L;
						ptr5 = num23;
						ptr6 = num22;
					}
				}
				if (length >= 1)
				{
					uint* ptr7 = ptr;
					long num24 = (uint)length;
					while (true)
					{
						long num25 = (bitStates & 0x3FFFFFFFFFFFFFFFL) << 2;
						int num26 = ((int)(num7 & 0x1FL) * (radixBits & 0x1F)) & 0x1F;
						uint num27 = *ptr7;
						long num28 = (long)(((ulong)num27 >> num26) & 0x3FFFFFFFFFFFFFFFL & (uint)(bitStates + -1) & 0x3FFFFFFFFFFFFFFFL);
						long num29 = num28 * 4L;
						uint num30 = *(uint*)((byte*)support + num29);
						uint num31 = *(uint*)((byte*)support + (num25 + num25 + (num28 << 2)));
						*(uint*)((byte*)support + num29) = num30 + 1;
						*(uint*)((byte*)ptr2 + (long)(num30 + num31) * 4L) = num27;
						if (num24 == 1L)
						{
							break;
						}
						uint* num32 = ptr7 + 1;
						num24 += -1L;
						ptr7 = num32;
					}
				}
				int num33 = num6 + 1;
				int num34 = 32;
				int num35 = radixBits;
				int num36 = num34;
				if (num33 == num35 switch
				{
					0 => 0, 
					-1 => -num36, 
					_ => num36 / num35, 
				})
				{
					break;
				}
				ulong num37 = (uint)(num6 + 1);
				uint* ptr8 = ptr;
				int num38 = num6 + 1;
				ptr = ptr2;
				num6 = num38;
				ptr2 = ptr8;
				num7 = (long)num37;
			}
		}

		public unsafe static void RadixSort(uint[] arr, int sortSize, ref uint[] supportArray, int radixBits = 8)
		{
			//The blocks IL_0267 are reachable both inside and outside the pinned region starting at IL_00b2. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			//The blocks IL_0267 are reachable both inside and outside the pinned region starting at IL_014b. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			int num = global::System.Math.Min(sortSize, arr.Length);
			CalculateRadixParams(radixBits, out var bitStates);
			if (num == 0)
			{
				return;
			}
			uint[] array = supportArray;
			if (array != null && bitStates * 3 + num <= array.Length)
			{
				int num2 = arr.Length;
				fixed (uint* ptr = arr)
				{
					uint* array2 = ptr;
					int num3 = array.Length;
					fixed (uint* support = array)
					{
						RadixSort(array2, support, radixBits, bitStates, num);
					}
				}
				return;
			}
			supportArray = new uint[bitStates * 3 + num];
			int num4 = arr.Length;
			array = supportArray;
			if (array != null)
			{
				fixed (uint* ptr2 = arr)
				{
					uint* array2 = ptr2;
					int num3 = array.Length;
					fixed (uint* support2 = array)
					{
						RadixSort(array2, support2, radixBits, bitStates, num);
					}
				}
			}
			else
			{
				fixed (uint* array3 = arr)
				{
					RadixSort(array3, null, radixBits, bitStates, num);
				}
			}
		}

		public unsafe static void RadixSort(global::Unity.Collections.NativeArray<uint> array, int sortSize, ref global::Unity.Collections.NativeArray<uint> supportArray, int radixBits = 8)
		{
			int num = global::System.Math.Min(sortSize, array.Length);
			CalculateRadixParams(radixBits, out var bitStates);
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(array) == null || num == 0)
			{
				return;
			}
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(supportArray) != null)
			{
				if (supportArray.Length < bitStates * 3 + num)
				{
					ArrayExtensions.ResizeArray(ref supportArray, bitStates * 3 + num);
				}
			}
			else
			{
				ArrayExtensions.ResizeArray(ref supportArray, bitStates * 3 + num);
			}
			RadixSort((uint*)array.GetUnsafePtr(), (uint*)supportArray.GetUnsafePtr(), radixBits, bitStates, num);
		}

		public unsafe static void QuickSort(uint[] arr, int left, int right)
		{
			if (arr == null || arr.Length != 0)
			{
			}
			fixed (uint* ptr = arr)
			{
				QuickSort<uint, uint, UintKeyGetter>(ptr, left, right);
			}
		}

		public unsafe static void QuickSort<T>(int count, void* data) where T : struct, global::System.IComparable<T>
		{
			QuickSort<T, T, DefaultKeyGetter<T>>(data, 0, count + -1);
		}

		public unsafe static void QuickSort<TValue, TKey, TGetter>(int count, void* data) where TValue : struct where TKey : struct, global::System.IComparable<TKey> where TGetter : struct, IKeyGetter<TValue, TKey>
		{
			QuickSort<TValue, TKey, TGetter>(data, 0, count + -1);
		}

		public unsafe static void QuickSort<TValue, TKey, TGetter>(void* data, int left, int right) where TValue : struct where TKey : struct, global::System.IComparable<TKey> where TGetter : struct, IKeyGetter<TValue, TKey>
		{
			int num = left;
			while (num < right)
			{
				int num2 = Partition<int, int, DefaultKeyGetter<int>>(data, num, right);
				if (num2 >= 1)
				{
					QuickSort<int, int, DefaultKeyGetter<int>>(data, num, num2);
				}
				if (num2 + 1 >= right)
				{
					break;
				}
				num = num2 + 1;
			}
		}

		public unsafe static int IndexOf<T>(void* data, int count, T v) where T : struct, global::System.IEquatable<T>
		{
			T val = default;
			int num;
			if (count >= 1)
			{
				num = 0;
				while (!global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.ReadArrayElement<T>(data, num).Equals(v))
				{
					if (count != num + 1)
					{
						num++;
						continue;
					}
					num = -1;
					break;
				}
			}
			else
			{
				num = -1;
			}
			return num;
		}

		public unsafe static int CompareHashes<TOldValue, TOldGetter, TNewValue, TNewGetter>(int oldHashCount, void* oldHashes, int newHashCount, void* newHashes, int* addIndices, int* removeIndices, out int addCount, out int remCount) where TOldValue : struct where TOldGetter : struct, IKeyGetter<TOldValue, global::UnityEngine.Hash128> where TNewValue : struct where TNewGetter : struct, IKeyGetter<TNewValue, global::UnityEngine.Hash128>
		{
			global::UnityEngine.Hash128 hash = default;
			global::UnityEngine.Hash128 hash2 = default;
			TOldGetter val = new TOldGetter();
			TNewGetter val2 = new TNewGetter();
			addCount = 0;
			remCount = 0;
			int num;
			if (oldHashCount == newHashCount)
			{
				hash = default;
				hash2 = default;
				CombineHashes<TOldValue, TOldGetter>(oldHashCount, oldHashes, &hash);
				CombineHashes<TNewValue, TNewGetter>(oldHashCount, newHashes, &hash2);
				if (hash == hash2)
				{
					num = 0;
					return num;
				}
			}
			if (newHashCount <= 0 && oldHashCount < 1)
			{
				num = 0;
				return num;
			}
			bool flag = newHashCount > 0;
			num = 0;
			int num2 = 0;
			bool flag2 = flag;
			int num3 = 0;
			do
			{
				IL_015c:
				if (num2 != oldHashCount)
				{
					if (num3 == newHashCount)
					{
						if (num2 >= oldHashCount)
						{
							continue;
						}
						int num4 = num2;
						while (true)
						{
							int num5 = remCount;
							remCount = num5 + 1;
							*(int*)((byte*)removeIndices + num5 * 4L) = num4;
							if (oldHashCount == num4 + 1)
							{
								break;
							}
							num4++;
						}
						num = num + oldHashCount - num2;
						num2 = oldHashCount;
						continue;
					}
					TNewValue v = System.Runtime.CompilerServices.Unsafe.Read<TNewValue>((byte*)newHashes + num3 * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<TNewValue>());
					TOldValue v2 = System.Runtime.CompilerServices.Unsafe.Read<TOldValue>((byte*)oldHashes + num2 * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<TOldValue>());
					global::UnityEngine.Hash128 hash3 = val2.Get(ref v);
					global::UnityEngine.Hash128 hash4 = val.Get(ref v2);
					int num9;
					int num12;
					if (!(hash3 == hash4))
					{
						if (!(hash3 < hash4))
						{
							if (num2 >= oldHashCount)
							{
								continue;
							}
							int num6 = num2;
							int num7 = num;
							while (true)
							{
								if (!(hash4 < hash3))
								{
									num2 = num6;
									num = num7;
									break;
								}
								int num8 = remCount;
								remCount = num8 + 1;
								*(int*)((byte*)removeIndices + num8 * 4L) = num6;
								if (oldHashCount != num6 + 1)
								{
									num6++;
									num7++;
									continue;
								}
								num = num + oldHashCount - num2;
								num2 = oldHashCount;
								break;
							}
							continue;
						}
						if (num3 >= newHashCount)
						{
							goto IL_0750;
						}
						num9 = num3;
						long num10 = (num3 & 0xFFFFFFFFFFFFFFFL) + 1L;
						long num11 = (long)newHashCount - (long)num3;
						num12 = num;
						while (hash3 < hash4)
						{
							int num13 = addCount;
							addCount = num13 + 1;
							*(int*)((byte*)addIndices + num13 * 4L) = num9;
							TNewValue v3 = System.Runtime.CompilerServices.Unsafe.Read<TNewValue>((byte*)newHashes + num10 * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<TNewValue>());
							hash3 = val2.Get(ref v3);
							if (num11 == 1L)
							{
								num = num + newHashCount - num3;
								num3 = newHashCount;
								goto IL_0750;
							}
							num9++;
							num10++;
							num11 += -1L;
							num12++;
						}
					}
					else
					{
						num9 = num3 + 1;
						num2++;
						num12 = num;
					}
					num3 = num9;
					num = num12;
				}
				else
				{
					if (num3 < newHashCount)
					{
						int num14 = num3;
						while (true)
						{
							int num15 = addCount;
							addCount = num15 + 1;
							*(int*)((byte*)addIndices + num15 * 4L) = num14;
							if (newHashCount == num14 + 1)
							{
								break;
							}
							num14++;
						}
						num = num + newHashCount - num3;
						num3 = newHashCount;
					}
					num2 = oldHashCount;
				}
				IL_0750:
				if (num3 < newHashCount)
				{
					flag2 = num3 < newHashCount;
				}
				else
				{
					if (num2 >= oldHashCount)
					{
						break;
					}
					flag2 = num3 < newHashCount;
				}
				goto IL_015c;
			}
			while (flag2 || num2 < oldHashCount);
			return num;
		}

		public unsafe static int CompareHashes(int oldHashCount, global::UnityEngine.Hash128* oldHashes, int newHashCount, global::UnityEngine.Hash128* newHashes, int* addIndices, int* removeIndices, out int addCount, out int remCount)
		{
			return CompareHashes<global::UnityEngine.Hash128, DefaultKeyGetter<global::UnityEngine.Hash128>, global::UnityEngine.Hash128, DefaultKeyGetter<global::UnityEngine.Hash128>>(oldHashCount, oldHashes, newHashCount, newHashes, addIndices, removeIndices, out addCount, out remCount);
		}

		public unsafe static void CombineHashes<TValue, TGetter>(int count, void* hashes, global::UnityEngine.Hash128* outHash) where TValue : struct where TGetter : struct, IKeyGetter<TValue, global::UnityEngine.Hash128>
		{
			TGetter val = new TGetter();
			if (count < 1)
			{
				return;
			}
			long num = 0L;
			long num2 = (uint)count;
			while (true)
			{
				TValue v = System.Runtime.CompilerServices.Unsafe.Read<TValue>((byte*)hashes + num * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<TValue>());
				global::UnityEngine.Hash128 inHash = val.Get(ref v);
				global::UnityEngine.HashUtilities.AppendHash(ref inHash, ref *outHash);
				if (num2 == 1L)
				{
					break;
				}
				num++;
				num2 += -1L;
			}
		}

		public unsafe static void CombineHashes(int count, global::UnityEngine.Hash128* hashes, global::UnityEngine.Hash128* outHash)
		{
			CombineHashes<global::UnityEngine.Hash128, DefaultKeyGetter<global::UnityEngine.Hash128>>(count, hashes, outHash);
		}

		private unsafe static int Partition<TValue, TKey, TGetter>(void* data, int left, int right) where TValue : struct where TKey : struct, global::System.IComparable<TKey> where TGetter : struct, IKeyGetter<TValue, TKey>
		{
			//IL_00c4: Expected I4, but got VT
			//IL_00d1: Expected I4, but got VT
			//IL_0175: Expected I4, but got VT
			//IL_0182: Expected I4, but got VT
			TValue v = System.Runtime.CompilerServices.Unsafe.Read<TValue>((byte*)data + left * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<TValue>());
			TGetter val = default;
			TKey val2 = val.Get(ref v);
			int num = left + -1;
			int num2 = right + 1;
			while (true)
			{
				TValue v2 = System.Runtime.CompilerServices.Unsafe.Read<TValue>((byte*)data + (num + 1) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<TValue>());
				if ((uint)((int)(object)val.Get(ref v2)).CompareTo((int)(object)val2) >> 31 << 31 != 0)
				{
					num++;
					continue;
				}
				TValue v3;
				while (true)
				{
					v3 = System.Runtime.CompilerServices.Unsafe.Read<TValue>((byte*)data + (num2 + -1) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<TValue>());
					if (((int)(object)val.Get(ref v3)).CompareTo((int)(object)val2) <= 0)
					{
						break;
					}
					num2 += -1;
				}
				if (num + 1 >= num2 + -1)
				{
					break;
				}
				System.Runtime.CompilerServices.Unsafe.Write((byte*)data + (num2 + -1) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<TValue>(), v2);
				System.Runtime.CompilerServices.Unsafe.Write((byte*)data + (num + 1) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<TValue>(), v3);
				num++;
				num2 += -1;
			}
			return num2 + -1;
		}

		public unsafe static bool HaveDuplicates(int[] arr)
		{
			int num = arr.Length;
			if ((ulong)(uint)num << 32 != 0L)
			{
			}
			int* ptr = stackalloc int[num];
			arr.CopyTo(ptr, num);
			QuickSort<int>(arr.Length, ptr);
			int num2 = arr.Length;
			byte* num3 = (byte*)ptr + ((ulong)(uint)(num2 + -1) << 2);
			int num4 = num2 + -2;
			int* ptr2 = (int*)num3;
			while (num2 + -1 > 0)
			{
				if (((int)(*ptr2)).CompareTo(*(int*)((byte*)ptr + num4 * 4L)) != 0)
				{
					int num5 = num2 + -1;
					byte* num6 = (byte*)ptr2 + -4L;
					num4 += -1;
					ptr2 = (int*)num6;
					num2 = num5;
					continue;
				}
				return num2 + -1 > 0;
			}
			return num2 + -1 > 0;
		}
	}
}
