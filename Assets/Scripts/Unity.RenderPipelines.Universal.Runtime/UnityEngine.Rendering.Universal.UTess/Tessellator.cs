using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct Tessellator
	{
		private struct TestHullPointL : ICondition2<UHull, global::Unity.Mathematics.float2>
		{
			public bool Test(UHull h, global::Unity.Mathematics.float2 p, ref float t)
			{
				t = ((global::System.Math.Abs((p.x - h.b.x) * (h.b.y - h.a.y) - (h.b.x - h.a.x) * (p.y - h.b.y)) < 1.110223E-16f) ? 0f : ((p.x - h.b.x) * (h.b.y - h.a.y) - (h.b.x - h.a.x) * (p.y - h.b.y)));
				return ((global::System.Math.Abs((p.x - h.b.x) * (h.b.y - h.a.y) - (h.b.x - h.a.x) * (p.y - h.b.y)) < 1.110223E-16f) ? 0f : ((p.x - h.b.x) * (h.b.y - h.a.y) - (h.b.x - h.a.x) * (p.y - h.b.y))) < 0f;
			}
		}

		internal struct TestHullPointU : ICondition2<UHull, global::Unity.Mathematics.float2>
		{
			public bool Test(UHull h, global::Unity.Mathematics.float2 p, ref float t)
			{
				t = ((global::System.Math.Abs((p.x - h.b.x) * (h.b.y - h.a.y) - (h.b.x - h.a.x) * (p.y - h.b.y)) < 1.110223E-16f) ? 0f : ((p.x - h.b.x) * (h.b.y - h.a.y) - (h.b.x - h.a.x) * (p.y - h.b.y)));
				return ((global::System.Math.Abs((p.x - h.b.x) * (h.b.y - h.a.y) - (h.b.x - h.a.x) * (p.y - h.b.y)) < 1.110223E-16f) ? 0f : ((p.x - h.b.x) * (h.b.y - h.a.y) - (h.b.x - h.a.x) * (p.y - h.b.y))) > 0f;
			}
		}

		internal struct TestHullEventLe : ICondition2<UHull, UEvent>
		{
			public bool Test(UHull h, UEvent p, ref float t)
			{
				return (t = FindSplit(h, p)) <= 0f;
			}
		}

		internal struct TestHullEventE : ICondition2<UHull, UEvent>
		{
			public bool Test(UHull h, UEvent p, ref float t)
			{
				return (t = FindSplit(h, p)) == 0f;
			}
		}

		private struct TestEdgePointE : ICondition2<global::Unity.Mathematics.int2, global::Unity.Mathematics.int2>
		{
			public bool Test(global::Unity.Mathematics.int2 h, global::Unity.Mathematics.int2 p, ref float t)
			{
				t = ((h.x != p.x) ? (h.x - p.x) : (h.y - p.y));
				return ((h.x != p.x) ? (h.x - p.x) : (h.y - p.y)) == 0;
			}
		}

		private struct TestCellE : ICondition2<global::Unity.Mathematics.int3, global::Unity.Mathematics.int3>
		{
			public bool Test(global::Unity.Mathematics.int3 h, global::Unity.Mathematics.int3 p, ref float t)
			{
				int num = ((h.x == p.x) ? ((h.y != p.y) ? (h.y - p.y) : (h.z - p.z)) : (h.x - p.x));
				t = num;
				return num == 0;
			}
		}

		private global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> m_Edges;

		private global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UStar> m_Stars;

		private global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3> m_Cells;

		private int m_CellCount;

		private global::Unity.Collections.NativeArray<int> m_ILArray;

		private global::Unity.Collections.NativeArray<int> m_IUArray;

		private global::Unity.Collections.NativeArray<int> m_SPArray;

		private int m_NumEdges;

		private int m_NumHulls;

		private int m_NumPoints;

		private int m_StarCount;

		private global::Unity.Collections.NativeArray<int> m_Flags;

		private global::Unity.Collections.NativeArray<int> m_Neighbors;

		private global::Unity.Collections.NativeArray<int> m_Constraints;

		private global::Unity.Collections.Allocator m_Allocator;

		private static float FindSplit(UHull hull, UEvent edge)
		{
			float y2;
			float num4;
			float num5;
			float num6;
			float num7;
			if (hull.a.x < edge.a.x)
			{
				float num = edge.a.x - hull.b.x;
				float num2 = hull.b.y - hull.a.y;
				float num3 = hull.b.x - hull.a.x;
				float y = edge.a.y;
				y2 = hull.b.y;
				num4 = y;
				num5 = num3;
				num6 = num2;
				num7 = num;
			}
			else
			{
				float num8 = hull.a.x - edge.a.x;
				float num9 = edge.a.y - edge.b.y;
				float num10 = edge.a.x - edge.b.x;
				float y3 = hull.a.y;
				y2 = edge.a.y;
				num4 = y3;
				num5 = num10;
				num6 = num9;
				num7 = num8;
			}
			if (!(global::System.Math.Abs(num7 * num6 - num5 * (num4 - y2)) < 1.110223E-16f) && num7 * num6 - num5 * (num4 - y2) != 0f)
			{
				return num7 * num6 - num5 * (num4 - y2);
			}
			float num14;
			float num15;
			float num16;
			float num17;
			if (edge.b.x < hull.b.x)
			{
				float num11 = edge.b.x - hull.b.x;
				float num12 = hull.b.y - hull.a.y;
				float num13 = hull.b.x - hull.a.x;
				num14 = edge.b.y - hull.b.y;
				num15 = num13;
				num16 = num12;
				num17 = num11;
			}
			else
			{
				float num18 = hull.b.x - edge.a.x;
				float num19 = edge.a.y - edge.b.y;
				float num20 = edge.a.x - edge.b.x;
				num14 = hull.b.y - edge.a.y;
				num15 = num20;
				num16 = num19;
				num17 = num18;
			}
			if (!(global::System.Math.Abs(num17 * num16 - num15 * num14) < 1.110223E-16f) && num17 * num16 - num15 * num14 != 0f)
			{
				return num17 * num16 - num15 * num14;
			}
			return hull.idx - edge.idx;
		}

		private void SetAllocator(global::Unity.Collections.Allocator allocator)
		{
			m_Allocator = allocator;
		}

		private unsafe bool AddPoint(global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UHull> hulls, int hullCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> points, global::Unity.Mathematics.float2 p, int idx)
		{
			int lower = ModuleHandle.GetLower<UHull, global::Unity.Mathematics.float2, TestHullPointL>(hulls, hullCount, p, default);
			int upper = ModuleHandle.GetUpper<UHull, global::Unity.Mathematics.float2, TestHullPointU>(hulls, hullCount, p, default);
			if (!((uint)lower >> 31 != 0 || (uint)upper >> 31 != 0))
			{
				if (lower < upper)
				{
					long num = lower;
					while (true)
					{
						global::Unity.Mathematics.float2 a = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + num * (uint)sizeof(UHull)))->a;
						global::Unity.Mathematics.float2 b = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + num * (uint)sizeof(UHull)))->b;
						int idx2 = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + num * (uint)sizeof(UHull)))->idx;
						ArraySlice<int> ilarray = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + num * (uint)sizeof(UHull)))->ilarray;
						int stride = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + num * (uint)sizeof(UHull)))->ilarray.m_Stride;
						int length = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + num * (uint)sizeof(UHull)))->ilarray.m_Length;
						int num2 = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + num * (uint)sizeof(UHull)))->ilcount;
						ArraySlice<int> iuarray = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + num * (uint)sizeof(UHull)))->iuarray;
						int num3 = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + num * (uint)sizeof(UHull)))->iucount;
						if (num2 >= 2)
						{
							while (true)
							{
								int num4 = ilarray[num2 + -2];
								float x = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
								float y = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
								int num5 = ilarray[num2 + -1];
								float x2 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num5 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
								float y2 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num5 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
								if (!(((global::System.Math.Abs((p.x - x2) * (y2 - y) - (x2 - x) * (p.y - y2)) < 1.110223E-16f) ? 0f : ((p.x - x2) * (y2 - y) - (x2 - x) * (p.y - y2))) > 0f))
								{
									length = ilarray.m_Length;
									break;
								}
								int x3 = ilarray[num2 + -1];
								int y3 = ilarray[num2 + -2];
								int cellCount = m_CellCount;
								void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Cells);
								m_CellCount = cellCount + 1;
								*(global::Unity.Mathematics.int3*)((byte*)unsafeBufferPointerWithoutChecks + cellCount * (uint)sizeof(global::Unity.Mathematics.int3)) = new global::Unity.Mathematics.int3
								{
									x = x3,
									y = y3,
									z = idx
								};
								if (num2 >= 3)
								{
									num2 += -1;
									continue;
								}
								length = ilarray.m_Length;
								num2 = 1;
								break;
							}
						}
						if (num2 + 1 > length)
						{
							return false;
						}
						ilarray[num2] = idx;
						if (num3 >= 2)
						{
							while (true)
							{
								int num6 = iuarray[num3 + -2];
								float x4 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num6 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
								float y4 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num6 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
								int num7 = iuarray[num3 + -1];
								float x5 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num7 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
								float y5 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num7 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
								if (!(((global::System.Math.Abs((p.x - x5) * (y5 - y4) - (x5 - x4) * (p.y - y5)) < 1.110223E-16f) ? 0f : ((p.x - x5) * (y5 - y4) - (x5 - x4) * (p.y - y5))) < 0f))
								{
									break;
								}
								int x6 = iuarray[num3 + -2];
								int y6 = iuarray[num3 + -1];
								int cellCount2 = m_CellCount;
								void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Cells);
								m_CellCount = cellCount2 + 1;
								*(global::Unity.Mathematics.int3*)((byte*)unsafeBufferPointerWithoutChecks2 + cellCount2 * (uint)sizeof(global::Unity.Mathematics.int3)) = new global::Unity.Mathematics.int3
								{
									x = x6,
									y = y6,
									z = idx
								};
								if (num3 >= 3)
								{
									num3 += -1;
									continue;
								}
								num3 = 1;
								break;
							}
						}
						if (num3 + 1 > iuarray.m_Length)
						{
							return false;
						}
						iuarray[num3] = idx;
						*(UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + num * (uint)sizeof(UHull)) = new UHull
						{
							a = a,
							b = b,
							idx = idx2,
							ilarray = ilarray,
							ilcount = num2 + 1,
							iuarray = iuarray,
							iucount = num3 + 1
						};
						if (num + 1L == upper)
						{
							break;
						}
						num++;
					}
					return true;
				}
				return true;
			}
			return false;
		}

		private unsafe static void InsertHull(global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UHull> Hulls, int Pos, ref int Count, UHull Value)
		{
			int num = Count;
			if (num >= Hulls.Length + -1)
			{
				return;
			}
			if (num > Pos)
			{
				long num2 = num;
				long num3 = num;
				while (true)
				{
					UHull uHull = *(UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(Hulls) + (num2 + -1L) * (uint)sizeof(UHull));
					*(UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(Hulls) + num2 * (uint)sizeof(UHull)) = uHull;
					if (num3 + -1L <= Pos)
					{
						break;
					}
					num2 += -1L;
					num3 += -1L;
				}
			}
			*(UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(Hulls) + Pos * (uint)sizeof(UHull)) = Value;
			Count++;
		}

		private unsafe static void EraseHull(global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UHull> Hulls, int Pos, ref int Count)
		{
			int num = Count;
			if (num >= Hulls.Length)
			{
				return;
			}
			if (num + -1 <= Pos)
			{
				Count = num + -1;
				return;
			}
			long num2 = Pos;
			long num3 = Pos;
			int num4;
			while (true)
			{
				UHull uHull = *(UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(Hulls) + (num2 + 1L) * (uint)sizeof(UHull));
				*(UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(Hulls) + num2 * (uint)sizeof(UHull)) = uHull;
				num4 = Count;
				if (num3 + 1L >= num4 + -1)
				{
					break;
				}
				num2++;
				num3++;
			}
			Count = num4 + -1;
		}

		private unsafe bool SplitHulls(global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UHull> hulls, ref int hullCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> points, UEvent evt)
		{
			int lower = ModuleHandle.GetLower<UHull, UEvent, TestHullEventLe>(hulls, hullCount, evt, default);
			if ((uint)lower >> 31 << 31 == 0)
			{
				global::Unity.Mathematics.float2 a = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (long)(uint)lower * (long)(uint)sizeof(UHull)))->a;
				global::Unity.Mathematics.float2 b = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (long)(uint)lower * (long)(uint)sizeof(UHull)))->b;
				int idx = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (long)(uint)lower * (long)(uint)sizeof(UHull)))->idx;
				ArraySlice<int> ilarray = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (long)(uint)lower * (long)(uint)sizeof(UHull)))->ilarray;
				int ilcount = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (long)(uint)lower * (long)(uint)sizeof(UHull)))->ilcount;
				ArraySlice<int> iuarray = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (long)(uint)lower * (long)(uint)sizeof(UHull)))->iuarray;
				int iucount = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (long)(uint)lower * (long)(uint)sizeof(UHull)))->iucount;
				int value = iuarray[iucount + -1];
				int numHulls = m_NumHulls;
				global::Unity.Collections.NativeArray<int> iUArray = m_IUArray;
				ArraySlice<int> arraySlice = default;
				arraySlice = new ArraySlice<int>(iUArray, numHulls * evt.idx, numHulls);
				if (iucount >= 1)
				{
					int num = 0;
					while (true)
					{
						arraySlice[num] = iuarray[num];
						if (num + 1 >= iucount)
						{
							break;
						}
						num++;
					}
				}
				iuarray[0] = value;
				*(UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (long)(uint)lower * (long)(uint)sizeof(UHull)) = new UHull
				{
					a = a,
					b = b,
					idx = idx,
					ilarray = ilarray,
					ilcount = ilcount,
					iuarray = iuarray,
					iucount = 1
				};
				global::Unity.Collections.NativeArray<int> iLArray = m_ILArray;
				int numHulls2 = m_NumHulls;
				ArraySlice<int> arraySlice2 = default;
				arraySlice2 = new ArraySlice<int>(iLArray, numHulls2 * evt.idx, numHulls2);
				arraySlice2[0] = value;
				InsertHull(hulls, lower + 1, ref hullCount, new UHull
				{
					a = evt.a,
					b = evt.b,
					idx = evt.idx,
					ilarray = arraySlice2,
					ilcount = 1,
					iuarray = arraySlice,
					iucount = iucount
				});
			}
			return (uint)lower >> 31 == 0;
		}

		private unsafe bool MergeHulls(global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UHull> hulls, ref int hullCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> points, UEvent evt)
		{
			int num = ModuleHandle.GetEqual<UHull, UEvent, TestHullEventE>(values: hulls, count: hullCount, check: new UEvent
			{
				a = evt.b,
				b = evt.a,
				idx = evt.idx,
				type = evt.type
			}, condition: default);
			if ((uint)num >> 31 << 31 == 0)
			{
				ArraySlice<int> iuarray = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (long)(uint)num * (long)(uint)sizeof(UHull)))->iuarray;
				int iucount = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (long)(uint)num * (long)(uint)sizeof(UHull)))->iucount;
				global::Unity.Mathematics.float2 a = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (num + -1) * (uint)sizeof(UHull)))->a;
				global::Unity.Mathematics.float2 b = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (num + -1) * (uint)sizeof(UHull)))->b;
				int idx = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (num + -1) * (uint)sizeof(UHull)))->idx;
				ArraySlice<int> ilarray = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (num + -1) * (uint)sizeof(UHull)))->ilarray;
				int ilcount = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (num + -1) * (uint)sizeof(UHull)))->ilcount;
				ArraySlice<int> iuarray2 = ((UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (num + -1) * (uint)sizeof(UHull)))->iuarray;
				if (iucount >= 1)
				{
					int num2 = 0;
					while (true)
					{
						iuarray2[num2] = iuarray[num2];
						if (num2 + 1 >= iucount)
						{
							break;
						}
						num2++;
					}
				}
				*(UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (num + -1) * (uint)sizeof(UHull)) = new UHull
				{
					a = a,
					b = b,
					idx = idx,
					ilarray = ilarray,
					ilcount = ilcount,
					iuarray = iuarray2,
					iucount = iucount
				};
				int num3 = hullCount;
				if (num3 >= hulls.Length)
				{
					return (uint)num >> 31 == 0;
				}
				if (num3 + -1 > num)
				{
					long num4 = (uint)num;
					long num5 = (uint)num;
					int num6;
					while (true)
					{
						UHull uHull = *(UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + (num4 + 1L) * (uint)sizeof(UHull));
						*(UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(hulls) + num4 * (uint)sizeof(UHull)) = uHull;
						num6 = hullCount;
						if (num5 + 1L >= num6 + -1)
						{
							break;
						}
						num4++;
						num5++;
					}
					hullCount = num6 + -1;
				}
				else
				{
					hullCount = num3 + -1;
				}
			}
			return (uint)num >> 31 == 0;
		}

		private unsafe static void InsertUniqueEdge(global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> edges, global::Unity.Mathematics.int2 e, ref int edgeCount)
		{
			int num = edgeCount;
			ulong num2 = (uint)(num & ~((int)((uint)num >> 31 << 31) >> 31));
			long num3 = 0L;
			long num4 = (long)num2;
			while (num4 != 0L)
			{
				global::Unity.Mathematics.int2 int5 = *(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + num3 * (uint)sizeof(global::Unity.Mathematics.int2));
				if (((e.x != int5.x) ? (e.x - int5.x) : (e.y - int5.y)) == 0)
				{
					return;
				}
				num4 += -1L;
				num3++;
			}
			edgeCount = num + 1;
			*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = e;
		}

		private unsafe void PrepareDelaunay(global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> edges, int edgeCount)
		{
			int cellCount = m_CellCount;
			global::Unity.Collections.Allocator allocator = m_Allocator;
			m_StarCount = cellCount * 3;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UStar> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UStar>(cellCount * 3, allocator);
			int starCount = m_StarCount;
			global::Unity.Collections.Allocator allocator2 = m_Allocator;
			m_Stars = nativeArray;
			global::Unity.Collections.NativeArray<int> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<int>(starCount * starCount, allocator2);
			int starCount2 = m_StarCount;
			global::Unity.Collections.Allocator allocator3 = m_Allocator;
			m_SPArray = nativeArray2;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> nativeArray3 = default;
			nativeArray3 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2>(starCount2, allocator3);
			int num2;
			if (edgeCount >= 1)
			{
				long num = 0L;
				num2 = 0;
				bool flag = false;
				while (true)
				{
					int x = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
					int y = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
					int x2 = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
					int y2 = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
					*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
					{
						x = ((x >= y) ? y : x),
						y = ((x2 <= y2) ? y2 : x2)
					};
					ulong num3 = (uint)(num2 & ~((int)((flag ? 1u : 0u) << 31) >> 31));
					long num4 = 0L;
					long num5 = (long)num3;
					while (true)
					{
						if (num5 != 0L)
						{
							global::Unity.Mathematics.int2 int5 = *(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + num4 * (uint)sizeof(global::Unity.Mathematics.int2));
							if (((((x >= y) ? y : x) != int5.x) ? (((x >= y) ? y : x) - int5.x) : (((x2 <= y2) ? y2 : x2) - int5.y)) == 0)
							{
								break;
							}
							num5 += -1L;
							num4++;
							continue;
						}
						*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
						{
							x = ((x >= y) ? y : x),
							y = ((x2 <= y2) ? y2 : x2)
						};
						int num6 = num2 + 1;
						flag = (uint)(num2 + 1) >> 31 != 0;
						num2 = num6;
						break;
					}
					if (num + 1L == (uint)edgeCount)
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
			global::Unity.Collections.Allocator allocator4 = m_Allocator;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> nativeArray4 = default;
			m_Edges = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2>(num2, allocator4);
			if (num2 >= 1)
			{
				int num7 = 0;
				long num8 = 0L;
				while (true)
				{
					*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Edges) + num7 * (uint)sizeof(global::Unity.Mathematics.int2)) = *(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + num7 * (uint)sizeof(global::Unity.Mathematics.int2));
					if ((ulong)(uint)num2 << 3 == (ulong)(num8 + 8L))
					{
						break;
					}
					num7++;
					num8 += 8L;
				}
			}
			nativeArray3.Dispose();
			ModuleHandle.InsertionSort<global::Unity.Mathematics.int2, TessEdgeCompare>(global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Edges), 0, ((global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2>)m_Edges).Length + -1, default);
			int starCount3 = m_StarCount;
			if (starCount3 >= 1)
			{
				int num9 = 0;
				long num10 = 0L;
				while (true)
				{
					global::Unity.Collections.NativeArray<int> sPArray = m_SPArray;
					ArraySlice<int> arraySlice = default;
					arraySlice = new ArraySlice<int>(sPArray, starCount3 * num9, starCount3);
					*(UStar*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars) + num10 * (uint)sizeof(UStar)) = new UStar
					{
						points = arraySlice
					};
					starCount3 = m_StarCount;
					if (num10 + 1L >= starCount3)
					{
						break;
					}
					num9++;
					num10++;
				}
			}
			if (m_CellCount < 1)
			{
				return;
			}
			long num11 = 0L;
			while (true)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Cells);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars);
				int x3 = ((global::Unity.Mathematics.int3*)((byte*)unsafeBufferPointerWithoutChecks + num11 * (uint)sizeof(global::Unity.Mathematics.int3)))->x;
				int y3 = ((global::Unity.Mathematics.int3*)((byte*)unsafeBufferPointerWithoutChecks + num11 * (uint)sizeof(global::Unity.Mathematics.int3)))->y;
				int z = ((global::Unity.Mathematics.int3*)((byte*)unsafeBufferPointerWithoutChecks + num11 * (uint)sizeof(global::Unity.Mathematics.int3)))->z;
				int pointCount = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks2 + x3 * (uint)sizeof(UStar)))->pointCount;
				ArraySlice<int> points = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks2 + x3 * (uint)sizeof(UStar)))->points;
				int pointCount2 = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks2 + y3 * (uint)sizeof(UStar)))->pointCount;
				ArraySlice<int> points2 = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks2 + y3 * (uint)sizeof(UStar)))->points;
				int pointCount3 = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks2 + z * (uint)sizeof(UStar)))->pointCount;
				ArraySlice<int> points3 = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks2 + z * (uint)sizeof(UStar)))->points;
				points[pointCount] = y3;
				points[pointCount + 1] = z;
				points2[pointCount2] = z;
				points2[pointCount2 + 1] = x3;
				points3[pointCount3] = x3;
				points3[pointCount3 + 1] = y3;
				*(UStar*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars) + x3 * (uint)sizeof(UStar)) = new UStar
				{
					points = points,
					pointCount = pointCount + 2
				};
				*(UStar*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars) + y3 * (uint)sizeof(UStar)) = new UStar
				{
					points = points2,
					pointCount = pointCount2 + 2
				};
				*(UStar*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars) + z * (uint)sizeof(UStar)) = new UStar
				{
					points = points3,
					pointCount = pointCount3 + 2
				};
				if (num11 + 1L >= m_CellCount)
				{
					break;
				}
				num11++;
			}
		}

		private unsafe int OppositeOf(int a, int b)
		{
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars);
			ArraySlice<int> points = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks + b * (uint)sizeof(UStar)))->points;
			int pointCount = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks + b * (uint)sizeof(UStar)))->pointCount;
			if (pointCount >= 2)
			{
				int num = 0;
				while (points[num + 1] != a)
				{
					if (num + 3 < pointCount)
					{
						num += 2;
						continue;
					}
					return -1;
				}
				return points[num];
			}
			return -1;
		}

		private int FindConstraint(int a, int b)
		{
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> edges = m_Edges;
			int length = ((global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2>)m_Edges).Length;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> edges2 = m_Edges;
			return ModuleHandle.GetEqual<global::Unity.Mathematics.int2, global::Unity.Mathematics.int2, TestEdgePointE>(edges, length, new global::Unity.Mathematics.int2
			{
				x = ((a >= b) ? b : a),
				y = ((a <= b) ? b : a)
			}, default);
		}

		private unsafe void AddTriangle(int i, int j, int k)
		{
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars);
			int pointCount = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks + i * (uint)sizeof(UStar)))->pointCount;
			ArraySlice<int> points = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks + i * (uint)sizeof(UStar)))->points;
			int pointCount2 = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks + j * (uint)sizeof(UStar)))->pointCount;
			ArraySlice<int> points2 = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks + j * (uint)sizeof(UStar)))->points;
			int pointCount3 = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks + k * (uint)sizeof(UStar)))->pointCount;
			ArraySlice<int> points3 = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks + k * (uint)sizeof(UStar)))->points;
			points[pointCount] = j;
			points[pointCount + 1] = k;
			points2[pointCount2] = k;
			points2[pointCount2 + 1] = i;
			points3[pointCount3] = i;
			points3[pointCount3 + 1] = j;
			*(UStar*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars) + i * (uint)sizeof(UStar)) = new UStar
			{
				points = points,
				pointCount = pointCount + 2
			};
			*(UStar*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars) + j * (uint)sizeof(UStar)) = new UStar
			{
				points = points2,
				pointCount = pointCount2 + 2
			};
			*(UStar*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars) + k * (uint)sizeof(UStar)) = new UStar
			{
				points = points3,
				pointCount = pointCount3 + 2
			};
		}

		private unsafe void RemovePair(int r, int j, int k)
		{
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars);
			int pointCount = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks + r * (uint)sizeof(UStar)))->pointCount;
			ArraySlice<int> points = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks + r * (uint)sizeof(UStar)))->points;
			if (pointCount < 2)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				if (points[num + -1] == j && points[num] == k)
				{
					points[num + -1] = points[pointCount + -2];
					points[num] = points[pointCount + -1];
					*(UStar*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars) + r * (uint)sizeof(UStar)) = new UStar
					{
						points = points,
						pointCount = pointCount + -2
					};
					break;
				}
				if (num + 2 >= pointCount)
				{
					break;
				}
				num += 2;
			}
		}

		private void RemoveTriangle(int i, int j, int k)
		{
			RemovePair(i, j, k);
			RemovePair(j, k, i);
			RemovePair(k, i, j);
		}

		private void EdgeFlip(int i, int j)
		{
			int num = OppositeOf(i, j);
			int num2 = OppositeOf(j, i);
			RemoveTriangle(i, j, num);
			RemoveTriangle(j, i, num2);
			AddTriangle(i, num2, num);
			AddTriangle(j, num, num2);
		}

		private unsafe bool Flip(global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> points, ref global::Unity.Collections.NativeArray<int> stack, ref int stackCount, int a, int b, int x)
		{
			int num = OppositeOf(a, b);
			if ((uint)num >> 31 << 31 == 0)
			{
				int num2;
				int num3;
				int num4;
				if (b < a)
				{
					num2 = b;
					num3 = a;
					num4 = x;
				}
				else
				{
					num2 = a;
					num3 = b;
					num4 = num;
					num = x;
				}
				if (FindConstraint(num2, num3) != -1)
				{
					return true;
				}
				if (!ModuleHandle.IsInsideCircle(*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)), *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num3 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)), *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)), *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2))))
				{
					return true;
				}
				int num5 = stackCount;
				if (num5 + 2 < stack.Length)
				{
					stackCount = num5 + 1;
					void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(stack);
					*(int*)((byte*)unsafeBufferPointerWithoutChecks + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num2;
					int num6 = stackCount;
					stackCount = num6 + 1;
					*(int*)((byte*)unsafeBufferPointerWithoutChecks + (num6 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num3;
					return true;
				}
				return false;
			}
			return true;
		}

		private unsafe global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3> GetCells(ref int count)
		{
			int numPoints = m_NumPoints;
			global::Unity.Collections.Allocator allocator = m_Allocator;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3>((numPoints + 1) * numPoints, allocator);
			count = 0;
			int length = ((global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UStar>)m_Stars).Length;
			if (length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars);
					ArraySlice<int> points = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(UStar)))->points;
					int pointCount = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(UStar)))->pointCount;
					if (pointCount >= 1)
					{
						int num3 = 0;
						while (true)
						{
							int num4 = points[num3];
							int num5 = points[num3 + 1];
							if (num < ((num4 >= num5) ? num5 : num4))
							{
								int num6 = count;
								count = num6 + 1;
								*(global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num6 * (uint)sizeof(global::Unity.Mathematics.int3)) = new global::Unity.Mathematics.int3
								{
									x = num2,
									y = num4,
									z = num5
								};
							}
							if (num3 + 2 >= pointCount)
							{
								break;
							}
							num3 += 2;
						}
					}
					if (num + 1L == (uint)length)
					{
						break;
					}
					num++;
					num2++;
				}
				return nativeArray;
			}
			return nativeArray;
		}

		internal unsafe bool ApplyDelaunay(global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> points, global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> edges)
		{
			bool result;
			if (m_CellCount != 0)
			{
				int numPoints = m_NumPoints;
				global::Unity.Collections.Allocator allocator = m_Allocator;
				global::Unity.Collections.NativeArray<int> nativeArray = default;
				nativeArray = new global::Unity.Collections.NativeArray<int>((numPoints + 1) * numPoints, allocator);
				PrepareDelaunay(edges, m_NumEdges);
				int numPoints2 = m_NumPoints;
				bool flag;
				int stackCount;
				if (numPoints2 >= 1)
				{
					flag = numPoints2 > 0;
					stackCount = 0;
					int num = 0;
					long num2 = 0L;
					while (true)
					{
						void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars);
						int pointCount = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks + num2 * (uint)sizeof(UStar)))->pointCount;
						ArraySlice<int> points2 = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks + num2 * (uint)sizeof(UStar)))->points;
						if (!(pointCount < 2))
						{
							int num3 = 1;
							while (true)
							{
								int num4 = points2[num3];
								if (num2 <= num4 && (uint)FindConstraint(num, num4) >> 31 << 31 != 0)
								{
									int num5 = points2[num3 + -1];
									if (pointCount >= 2)
									{
										int num6 = 1;
										while (points2[num6 + -1] != num4)
										{
											if (num6 + 2 >= pointCount)
											{
												goto IL_04a0;
											}
											num6 += 2;
										}
										int num7 = points2[num6];
										if ((uint)num7 >> 31 << 31 == 0 && ModuleHandle.IsInsideCircle(*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)), *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)), *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num5 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)), *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (long)(uint)num7 * (long)(uint)sizeof(global::Unity.Mathematics.float2))))
										{
											if (stackCount + 2 >= nativeArray.Length)
											{
												break;
											}
											*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (stackCount & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num;
											*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + ((stackCount + 1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num4;
											stackCount += 2;
										}
									}
								}
								IL_04a0:
								if (num3 + 2 >= pointCount)
								{
									goto IL_04d5;
								}
								num3 += 2;
							}
							numPoints2 = m_NumPoints;
							break;
						}
						IL_04d5:
						numPoints2 = m_NumPoints;
						if (num2 + 1L < numPoints2)
						{
							long num8 = num2 + 1L;
							int num9 = num + 1;
							flag = num2 + 1L < numPoints2;
							num = num9;
							num2 = num8;
							continue;
						}
						flag = num2 + 1L < numPoints2;
						break;
					}
				}
				else
				{
					flag = numPoints2 > 0;
					stackCount = 0;
				}
				if (stackCount < 1)
				{
					result = !flag;
				}
				else if (flag)
				{
					result = !flag;
				}
				else
				{
					int num10 = numPoints2 * numPoints2;
					while (true)
					{
						int num11 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (((stackCount & 0x3FFFFFFFFFFFFFFFL) + 4611686018427387902L) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						int num12 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + ((stackCount & 0x3FFFFFFFFFFFFFFFL) + -1L) * (uint)sizeof(int));
						void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars);
						ArraySlice<int> points3 = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks2 + num11 * (uint)sizeof(UStar)))->points;
						int pointCount2 = ((UStar*)((byte*)unsafeBufferPointerWithoutChecks2 + num11 * (uint)sizeof(UStar)))->pointCount;
						int num21;
						int num22;
						bool flag8;
						bool flag9;
						if (pointCount2 >= 2)
						{
							int num13 = 1;
							bool flag2 = true;
							bool flag3 = true;
							int num14 = -1;
							int num15 = -1;
							int num16;
							int num17;
							while (true)
							{
								num16 = points3[num13 + -1];
								num17 = points3[num13];
								if (num13 + 2 >= pointCount2)
								{
									break;
								}
								int num18 = num13 + 2;
								bool flag4 = ((num16 != num12) ? ((num17 != num12) ? flag2 : ((uint)num16 >> 31 != 0)) : flag2);
								bool flag5 = ((num16 != num12) ? flag3 : ((uint)num17 >> 31 != 0));
								int num19 = ((num16 != num12) ? ((num17 != num12) ? num14 : num16) : num14);
								num15 = ((num16 != num12) ? num15 : num17);
								num14 = num19;
								flag3 = flag5;
								flag2 = flag4;
								num13 = num18;
							}
							bool flag6 = ((num16 == num12) ? flag2 : ((num17 != num12) ? flag2 : ((uint)num16 >> 31 != 0)));
							bool flag7 = ((num16 != num12) ? flag3 : ((uint)num17 >> 31 != 0));
							int num20 = ((num16 == num12) ? num14 : ((num17 != num12) ? num14 : num16));
							num21 = ((num16 != num12) ? num15 : num17);
							num22 = num20;
							flag8 = flag7;
							flag9 = flag6;
						}
						else
						{
							flag9 = true;
							flag8 = true;
							num22 = -1;
							num21 = -1;
						}
						if (!(flag9 || flag8) && ModuleHandle.IsInsideCircle(*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num11 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)), *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num12 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)), *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (long)(uint)num22 * (long)(uint)sizeof(global::Unity.Mathematics.float2)), *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (long)(uint)num21 * (long)(uint)sizeof(global::Unity.Mathematics.float2))))
						{
							EdgeFlip(num11, num12);
							stackCount += -2;
							if (!Flip(points, ref nativeArray, ref stackCount, num22, num11, num21))
							{
								result = false;
								break;
							}
							if (!Flip(points, ref nativeArray, ref stackCount, num11, num21, num22))
							{
								result = false;
								break;
							}
							if (!Flip(points, ref nativeArray, ref stackCount, num21, num12, num22))
							{
								result = false;
								break;
							}
							if (!Flip(points, ref nativeArray, ref stackCount, num12, num22, num21))
							{
								result = false;
								break;
							}
							if (num10 + -1 < 1)
							{
								result = num10 + -1 > 0;
								break;
							}
							if (stackCount < 1)
							{
								result = num10 + -1 > 0;
								break;
							}
							num10 += -1;
						}
						else
						{
							if (stackCount <= 2)
							{
								result = true;
								break;
							}
							stackCount += -2;
						}
					}
				}
				nativeArray.Dispose();
			}
			else
			{
				result = false;
			}
			return result;
		}

		private int FindNeighbor(global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3> cells, int count, int a, int b, int c)
		{
			int x;
			int y;
			int z;
			if (b < c)
			{
				if (b >= a)
				{
					goto IL_010f;
				}
				if ((uint)b >> 31 << 31 != 0)
				{
					return -1;
				}
				x = b;
				y = c;
				z = a;
			}
			else
			{
				if (c >= a)
				{
					goto IL_010f;
				}
				if ((uint)c >> 31 << 31 != 0)
				{
					return -1;
				}
				x = c;
				y = a;
				z = b;
			}
			goto IL_016d;
			IL_010f:
			if ((uint)a >> 31 << 31 == 0)
			{
				x = a;
				y = b;
				z = c;
			}
			else
			{
				return -1;
			}
			IL_016d:
			return ModuleHandle.GetEqual<global::Unity.Mathematics.int3, global::Unity.Mathematics.int3, TestCellE>(cells, count, new global::Unity.Mathematics.int3
			{
				x = x,
				y = y,
				z = z
			}, default);
		}

		private unsafe global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3> Constrain(ref int count)
		{
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3> cells = GetCells(ref count);
			int num = count;
			if (num >= 1)
			{
				long num2 = 0L;
				long num3 = (uint)num;
				while (true)
				{
					int num4 = ((global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cells) + num2 * (uint)sizeof(global::Unity.Mathematics.int3)))->y;
					int num5 = ((global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cells) + num2 * (uint)sizeof(global::Unity.Mathematics.int3)))->z;
					int num6 = ((global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cells) + num2 * (uint)sizeof(global::Unity.Mathematics.int3)))->x;
					if (num4 < num5)
					{
						if (num4 >= num6)
						{
							goto IL_014d;
						}
					}
					else
					{
						if (num5 >= num6)
						{
							goto IL_014d;
						}
						int num7 = num5;
						int num8 = num6;
						num6 = num4;
						num5 = num8;
						num4 = num7;
					}
					IL_016b:
					*(global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cells) + num2 * (uint)sizeof(global::Unity.Mathematics.int3)) = new global::Unity.Mathematics.int3
					{
						x = num4,
						y = num5,
						z = num6
					};
					if (num3 == 1L)
					{
						break;
					}
					num2++;
					num3 += -1L;
					continue;
					IL_014d:
					int num9 = num6;
					int num10 = num4;
					num6 = num5;
					num5 = num10;
					num4 = num9;
					goto IL_016b;
				}
			}
			ModuleHandle.InsertionSort<global::Unity.Mathematics.int3, TessCellCompare>(global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cells), 0, m_CellCount + -1, default);
			global::Unity.Collections.Allocator allocator = m_Allocator;
			global::Unity.Collections.NativeArray<int> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<int>(num, allocator);
			global::Unity.Collections.Allocator allocator2 = m_Allocator;
			m_Flags = nativeArray;
			global::Unity.Collections.NativeArray<int> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<int>(num * 3, allocator2);
			global::Unity.Collections.Allocator allocator3 = m_Allocator;
			m_Neighbors = nativeArray2;
			global::Unity.Collections.NativeArray<int> nativeArray3 = default;
			nativeArray3 = new global::Unity.Collections.NativeArray<int>(num * 3, allocator3);
			global::Unity.Collections.Allocator allocator4 = m_Allocator;
			m_Constraints = nativeArray3;
			global::Unity.Collections.NativeArray<int> nativeArray4 = default;
			nativeArray4 = new global::Unity.Collections.NativeArray<int>(num * 3, allocator4);
			global::Unity.Collections.Allocator allocator5 = m_Allocator;
			global::Unity.Collections.NativeArray<int> nativeArray5 = default;
			nativeArray5 = new global::Unity.Collections.NativeArray<int>(num * 3, allocator5);
			int num15;
			int num17;
			if (num >= 1)
			{
				long num11 = 0L;
				int num12 = 0;
				int num13 = 0;
				int num14 = 0;
				bool flag = false;
				num15 = 0;
				int num16 = 0;
				bool flag2 = false;
				num17 = 0;
				while (true)
				{
					int x = ((global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cells) + num11 * (uint)sizeof(global::Unity.Mathematics.int3)))->x;
					int y = ((global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cells) + num11 * (uint)sizeof(global::Unity.Mathematics.int3)))->y;
					int z = ((global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(cells) + num11 * (uint)sizeof(global::Unity.Mathematics.int3)))->z;
					int num18 = 0;
					long num19 = 0L;
					int num22;
					int num23;
					while (true)
					{
						int num20 = num18 switch
						{
							0 => x, 
							1 => y, 
							_ => z, 
						};
						int num21 = ((num19 != 2L && num18 + 1 != 0) ? ((((num19 != 2L) ? (num18 + 1) : 0) != 1) ? z : y) : x);
						num22 = FindNeighbor(cells, count, num21, num20, OppositeOf(num21, num20));
						*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Neighbors) + ((num12 + num18) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num22;
						num23 = FindConstraint(num20, num21);
						if (num23 != -1)
						{
							*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Constraints) + (((num23 != -1) ? (num12 + num18) : num14) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = 1;
							if (((num23 != -1) ? ((int)((uint)num22 >> 31)) : (flag ? 1 : 0)) << 31 != 0)
							{
								*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray4) + (num15 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num13;
								num15++;
							}
						}
						else
						{
							*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Constraints) + (((num23 != -1) ? num16 : (num12 + num18)) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = 0;
							if (((num23 != -1) ? (flag2 ? 1 : 0) : ((int)((uint)num22 >> 31))) << 31 != 0)
							{
								*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + (num17 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num13;
								*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Flags) + (num11 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = 1;
								num17++;
							}
						}
						if (num19 + 1L == 3L)
						{
							break;
						}
						int num24 = num18 + 1;
						long num25 = num19 + 1L;
						int num26 = ((num23 != -1) ? (num12 + num18) : num14);
						bool flag3 = ((num23 != -1) ? ((uint)num22 >> 31 != 0) : flag);
						int num27 = ((num23 != -1) ? num16 : (num12 + num18));
						flag2 = ((num23 != -1) ? flag2 : ((uint)num22 >> 31 != 0));
						num16 = num27;
						flag = flag3;
						num14 = num26;
						num19 = num25;
						num18 = num24;
					}
					if (num11 + 1L == (uint)num)
					{
						break;
					}
					long num28 = num11 + 1L;
					int num29 = num12 + 3;
					int num30 = num13 + 1;
					int num31 = ((num23 != -1) ? (num12 + num18) : num14);
					bool flag4 = ((num23 != -1) ? ((uint)num22 >> 31 != 0) : flag);
					int num32 = ((num23 != -1) ? num16 : (num12 + num18));
					flag2 = ((num23 != -1) ? flag2 : ((uint)num22 >> 31 != 0));
					num16 = num32;
					flag = flag4;
					num14 = num31;
					num13 = num30;
					num12 = num29;
					num11 = num28;
				}
			}
			else
			{
				num17 = 0;
				num15 = 0;
			}
			if (num17 > 0 || num15 >= 1)
			{
				int num33 = 1;
				while (true)
				{
					long num34 = num17;
					while (true)
					{
						if (num34 > 0L)
						{
							int num35 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + ((num34 & 0x3FFFFFFFFFFFFFFFL) + -1L) * (uint)sizeof(int));
							void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Flags);
							if (*(int*)((byte*)unsafeBufferPointerWithoutChecks + (num35 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) == 0 - num33)
							{
								num34 += -1L;
								num17 += -1;
								continue;
							}
							*(int*)((byte*)unsafeBufferPointerWithoutChecks + (num35 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num33;
							void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Neighbors);
							int num36 = 0;
							num17 += -1;
							long num37 = 0L;
							while (true)
							{
								long num38 = (num35 * 3 + num36) & 0x3FFFFFFFFFFFFFFFL;
								int num39 = *(int*)((byte*)unsafeBufferPointerWithoutChecks2 + num38 * (uint)sizeof(int));
								if ((uint)num39 >> 31 << 31 == 0 && *(int*)((byte*)unsafeBufferPointerWithoutChecks + (long)(uint)num39 * (long)(uint)sizeof(int)) == 0)
								{
									if (*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Constraints) + num38 * (uint)sizeof(int)) != 0)
									{
										*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray4) + (num15 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num39;
										num15++;
									}
									else
									{
										*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + (num17 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num39;
										*(int*)((byte*)unsafeBufferPointerWithoutChecks + (long)(uint)num39 * (long)(uint)sizeof(int)) = num33;
										num17++;
									}
								}
								if (num37 + 1L == 3L)
								{
									break;
								}
								num36++;
								num37++;
							}
							break;
						}
						if (num15 < 1)
						{
							nativeArray5.Dispose();
							nativeArray4.Dispose();
							return cells;
						}
						long num40 = 0L;
						long num41 = 0L;
						long num42 = (uint)num15;
						while (true)
						{
							int num43 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray4) + num40 * (uint)sizeof(int));
							*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + num41 * (uint)sizeof(int)) = num43;
							if (num42 == 1L)
							{
								break;
							}
							num40++;
							num41++;
							num42 += -1L;
						}
						if (num15 >= 1)
						{
							num33 = 0 - num33;
							num17 = num15;
							num15 = 0;
							break;
						}
						nativeArray5.Dispose();
						nativeArray4.Dispose();
						return cells;
					}
				}
			}
			nativeArray5.Dispose();
			nativeArray4.Dispose();
			return cells;
		}

		internal unsafe global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3> RemoveExterior(ref int cellCount)
		{
			int count = 0;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3> nativeArray = Constrain(ref count);
			global::Unity.Collections.Allocator allocator = m_Allocator;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3>(count, allocator);
			cellCount = 0;
			if (count >= 1)
			{
				long num = 0L;
				while (true)
				{
					if (*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Flags) + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) == -1)
					{
						int num2 = cellCount;
						cellCount = num2 + 1;
						global::Unity.Mathematics.int3 int5 = *(global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num * (uint)sizeof(global::Unity.Mathematics.int3));
						*(global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + num2 * (uint)sizeof(global::Unity.Mathematics.int3)) = int5;
					}
					if (num + 1L == (uint)count)
					{
						break;
					}
					num++;
				}
				nativeArray.Dispose();
				return nativeArray2;
			}
			nativeArray.Dispose();
			return nativeArray2;
		}

		internal unsafe global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3> RemoveInterior(int cellCount)
		{
			int count = 0;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3> nativeArray = Constrain(ref count);
			global::Unity.Collections.Allocator allocator = m_Allocator;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3>(count, allocator);
			if (count >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					if (*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Flags) + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) == 1)
					{
						global::Unity.Mathematics.int3 int5 = *(global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num * (uint)sizeof(global::Unity.Mathematics.int3));
						*(global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + num2 * (uint)sizeof(global::Unity.Mathematics.int3)) = int5;
						num2++;
					}
					if (num + 1L == (uint)count)
					{
						break;
					}
					num++;
				}
				nativeArray.Dispose();
				return nativeArray2;
			}
			nativeArray.Dispose();
			return nativeArray2;
		}

		internal unsafe bool Triangulate(global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> points, int pointCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> edges, int edgeCount)
		{
			m_NumHulls = (edgeCount & 0x7FFFFFFF) << 1;
			m_NumPoints = pointCount;
			m_NumEdges = edgeCount;
			m_CellCount = 0;
			global::Unity.Collections.Allocator allocator = m_Allocator;
			int kMaxTriangleCount = ModuleHandle.kMaxTriangleCount;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3>(kMaxTriangleCount, allocator);
			int numHulls = m_NumHulls;
			global::Unity.Collections.Allocator allocator2 = m_Allocator;
			m_Cells = nativeArray;
			global::Unity.Collections.NativeArray<int> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<int>((numHulls + 1) * numHulls, allocator2);
			int numHulls2 = m_NumHulls;
			global::Unity.Collections.Allocator allocator3 = m_Allocator;
			m_ILArray = nativeArray2;
			global::Unity.Collections.NativeArray<int> nativeArray3 = default;
			nativeArray3 = new global::Unity.Collections.NativeArray<int>((numHulls2 + 1) * numHulls2, allocator3);
			int numPoints = m_NumPoints;
			global::Unity.Collections.Allocator allocator4 = m_Allocator;
			m_IUArray = nativeArray3;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UHull> nativeArray4 = default;
			nativeArray4 = new global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UHull>((numPoints & 0x1FFFFFFF) << 3, allocator4);
			int numPoints2 = m_NumPoints;
			int numEdges = m_NumEdges;
			global::Unity.Collections.Allocator allocator5 = m_Allocator;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UEvent> nativeArray5 = default;
			nativeArray5 = new global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UEvent>(numPoints2 + ((numEdges & 0x7FFFFFFF) << 1), allocator5);
			int num3;
			if (m_NumPoints >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Unity.Mathematics.float2 a = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
					*(UEvent*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + num * (uint)sizeof(UEvent)) = new UEvent
					{
						a = a,
						idx = num2
					};
					if (num + 1L >= m_NumPoints)
					{
						break;
					}
					num++;
					num2++;
				}
				num3 = num2 + 1;
			}
			else
			{
				num3 = 0;
			}
			if (m_NumEdges >= 1)
			{
				long num4 = 0L;
				int num5 = 0;
				long num6 = 0L;
				while (true)
				{
					int x = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + num4 * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
					int y = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + num4 * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
					float x2 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (y & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					global::Unity.Mathematics.float2 float5 = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (y & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
					float x3 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (x & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					global::Unity.Mathematics.float2 float6 = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (x & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
					if (x3 < x2)
					{
						*(UEvent*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + num3 * (uint)sizeof(UEvent)) = new UEvent
						{
							a = float6,
							b = float5,
							idx = num5,
							type = 2
						};
						((UEvent*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + (num3 + 1) * (uint)sizeof(UEvent)))->a = float5;
						((UEvent*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + (num3 + 1) * (uint)sizeof(UEvent)))->b = float6;
					}
					else
					{
						if (!(x3 > x2))
						{
							goto IL_06ef;
						}
						*(UEvent*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + num3 * (uint)sizeof(UEvent)) = new UEvent
						{
							a = float5,
							b = float6,
							idx = num5,
							type = 2
						};
						((UEvent*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + (num3 + 1) * (uint)sizeof(UEvent)))->a = float6;
						((UEvent*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + (num3 + 1) * (uint)sizeof(UEvent)))->b = float5;
					}
					((UEvent*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + (num3 + 1) * (uint)sizeof(UEvent)))->idx = num5;
					((UEvent*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + (num3 + 1) * (uint)sizeof(UEvent)))->type = 1;
					num3 += 2;
					IL_06ef:
					if (num6 + 1L >= m_NumEdges)
					{
						break;
					}
					num4++;
					num5++;
					num6++;
				}
			}
			ModuleHandle.InsertionSort<UEvent, TessEventCompare>(global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5), 0, num3 + -1, default);
			float x4 = ((UEvent*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + 0L * (long)(uint)sizeof(UEvent)))->a.x;
			double num7 = global::System.Math.Pow(2.0, -16.0);
			int numHulls3 = m_NumHulls;
			global::Unity.Collections.NativeArray<int> iLArray = m_ILArray;
			ArraySlice<int> arraySlice = default;
			arraySlice = new ArraySlice<int>(iLArray, numHulls3 * numHulls3, numHulls3);
			int numHulls4 = m_NumHulls;
			global::Unity.Collections.NativeArray<int> iUArray = m_IUArray;
			ArraySlice<int> arraySlice2 = default;
			arraySlice2 = new ArraySlice<int>(iUArray, numHulls4 * numHulls4, numHulls4);
			*(UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray4) + 0L * (long)(uint)sizeof(UHull)) = new UHull
			{
				a = 
				{
					x = x4 - (global::System.Math.Abs(x4) + 1f) * (float)num7,
					y = 1f
				},
				b = 
				{
					x = x4 - (global::System.Math.Abs(x4) + 1f) * (float)num7
				},
				idx = -1,
				ilarray = arraySlice,
				iuarray = arraySlice2
			};
			bool result;
			if (num3 < 1)
			{
				result = true;
			}
			else
			{
				int num8 = 0;
				int hullCount = 1;
				long num9 = 0L;
				while (true)
				{
					int type = ((UEvent*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + num8 * (uint)sizeof(UEvent)))->type;
					if (type != 2)
					{
						if (type == 0)
						{
							if (!AddPoint(p: ((UEvent*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + num8 * (uint)sizeof(UEvent)))->a, idx: ((UEvent*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + num8 * (uint)sizeof(UEvent)))->idx, hulls: nativeArray4, hullCount: hullCount, points: points))
							{
								result = false;
								break;
							}
						}
						else if (!MergeHulls(evt: *(UEvent*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + num8 * (uint)sizeof(UEvent)), hulls: nativeArray4, hullCount: ref hullCount, points: default))
						{
							result = false;
							break;
						}
					}
					else if (!SplitHulls(evt: *(UEvent*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + num8 * (uint)sizeof(UEvent)), hulls: nativeArray4, hullCount: ref hullCount, points: default))
					{
						result = false;
						break;
					}
					if ((long)(uint)num3 * 24L != num9 + 24L)
					{
						num8++;
						num9 += 24L;
						continue;
					}
					result = true;
					break;
				}
			}
			nativeArray5.Dispose();
			nativeArray4.Dispose();
			return result;
		}

		internal unsafe static bool Tessellate(global::Unity.Collections.Allocator allocator, global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> pgPoints, int pgPointCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> pgEdges, int pgEdgeCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> outputVertices, ref int vertexCount, ref global::Unity.Collections.NativeArray<int> outputIndices, ref int indexCount)
		{
			Tessellator tessellator = new Tessellator
			{
				m_Allocator = allocator
			};
			bool result;
			if (!tessellator.Triangulate(pgPoints, pgPointCount, pgEdges, pgEdgeCount))
			{
				result = false;
			}
			else if (tessellator.ApplyDelaunay(pgPoints, pgEdges))
			{
				int cellCount = 0;
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.int3> nativeArray = tessellator.RemoveExterior(ref cellCount);
				if (cellCount >= 1)
				{
					long num = 0L;
					long num2 = (uint)cellCount;
					int num3 = 0;
					int x;
					int y;
					int z;
					while (true)
					{
						x = ((global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num * (uint)sizeof(global::Unity.Mathematics.int3)))->x;
						y = ((global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num * (uint)sizeof(global::Unity.Mathematics.int3)))->y;
						z = ((global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num * (uint)sizeof(global::Unity.Mathematics.int3)))->z;
						if ((x & 0xFFFF) != (z & 0xFFFF) && (x & 0xFFFF) != (y & 0xFFFF) && (y & 0xFFFF) != (z & 0xFFFF))
						{
							int num4 = indexCount;
							indexCount = num4 + 1;
							void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(outputIndices);
							*(int*)((byte*)unsafeBufferPointerWithoutChecks + (num4 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = x & 0xFFFF;
							int num5 = indexCount;
							indexCount = num5 + 1;
							*(int*)((byte*)unsafeBufferPointerWithoutChecks + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = z & 0xFFFF;
							int num6 = indexCount;
							indexCount = num6 + 1;
							*(int*)((byte*)unsafeBufferPointerWithoutChecks + (num6 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = y & 0xFFFF;
							x = ((global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num * (uint)sizeof(global::Unity.Mathematics.int3)))->x;
							y = ((global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num * (uint)sizeof(global::Unity.Mathematics.int3)))->y;
							z = ((global::Unity.Mathematics.int3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num * (uint)sizeof(global::Unity.Mathematics.int3)))->z;
						}
						if (num2 == 1L)
						{
							break;
						}
						long num7 = num + 1L;
						long num8 = num2 + -1L;
						num3 = ((((((x <= y) ? y : x) <= z) ? z : ((x <= y) ? y : x)) <= num3) ? num3 : ((((x <= y) ? y : x) <= z) ? z : ((x <= y) ? y : x)));
						num2 = num8;
						num = num7;
					}
					if (((((((x <= y) ? y : x) <= z) ? z : ((x <= y) ? y : x)) <= num3) ? num3 : ((((x <= y) ? y : x) <= z) ? z : ((x <= y) ? y : x))) == 0)
					{
						nativeArray.Dispose();
						result = true;
					}
					else if (((((((x <= y) ? y : x) <= z) ? z : ((x <= y) ? y : x)) <= num3) ? num3 : ((((x <= y) ? y : x) <= z) ? z : ((x <= y) ? y : x))) + 1 < 1)
					{
						nativeArray.Dispose();
						result = true;
					}
					else
					{
						long num9 = (uint)(((((((x <= y) ? y : x) <= z) ? z : ((x <= y) ? y : x)) <= num3) ? num3 : ((((x <= y) ? y : x) <= z) ? z : ((x <= y) ? y : x))) + 1);
						long num10 = 0L;
						while (true)
						{
							int num11 = vertexCount;
							vertexCount = num11 + 1;
							global::Unity.Mathematics.float2 float5 = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + num10 * (uint)sizeof(global::Unity.Mathematics.float2));
							*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(outputVertices) + (num11 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = float5;
							if (num9 == 1L)
							{
								break;
							}
							num10++;
							num9 += -1L;
						}
						nativeArray.Dispose();
						result = true;
					}
				}
				else
				{
					nativeArray.Dispose();
					result = true;
				}
			}
			else
			{
				result = false;
			}
			tessellator.Cleanup();
			return result;
		}

		internal unsafe void Cleanup()
		{
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Edges) != null)
			{
				this.m_Edges.Dispose();
			}
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Stars) != null)
			{
				m_Stars.Dispose();
			}
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_SPArray) != null)
			{
				m_SPArray.Dispose();
			}
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Cells) != null)
			{
				m_Cells.Dispose();
			}
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_ILArray) != null)
			{
				m_ILArray.Dispose();
			}
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_IUArray) != null)
			{
				m_IUArray.Dispose();
			}
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Flags) != null)
			{
				m_Flags.Dispose();
			}
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Neighbors) != null)
			{
				m_Neighbors.Dispose();
			}
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(m_Constraints) != null)
			{
				m_Constraints.Dispose();
			}
		}
	}
}
