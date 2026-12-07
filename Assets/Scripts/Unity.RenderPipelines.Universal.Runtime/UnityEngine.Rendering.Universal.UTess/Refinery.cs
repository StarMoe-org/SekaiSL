using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct Refinery
	{
		private static readonly float kMinAreaFactor = 0.0482f;

		private static readonly float kMaxAreaFactor = 0.482f;

		private static readonly int kMaxSteinerCount = 4084;

		private static bool RequiresRefining(UTriangle tri, float maxArea)
		{
			return tri.area > maxArea;
		}

		private unsafe static void FetchEncroachedSegments(global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> pgPoints, int pgPointCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> pgEdges, int pgEdgeCount, ref global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UEncroachingSegment> encroach, ref int encroachCount, UCircle c)
		{
			if (pgEdgeCount < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				int x = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges) + num * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
				int y = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges) + num * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
				float x2 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (x & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
				global::Unity.Mathematics.float2 a = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (x & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
				float y2 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (x & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
				float x3 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (y & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
				global::Unity.Mathematics.float2 b = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (y & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
				float y3 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (y & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
				if ((c.center.x - x2 != 0f || c.center.y - y2 != 0f) && (c.center.x - x3 != 0f || c.center.y - y3 != 0f) && !((float)global::System.Math.Sqrt(((x2 + x3) * 0.5f - c.center.x) * ((x2 + x3) * 0.5f - c.center.x) + ((y2 + y3) * 0.5f - c.center.y) * ((y2 + y3) * 0.5f - c.center.y)) > (float)global::System.Math.Sqrt((x2 - x3) * (x2 - x3) + (y2 - y3) * (y2 - y3)) * 0.5f))
				{
					int num4 = encroachCount;
					encroachCount = num4 + 1;
					*(UEncroachingSegment*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(encroach) + num4 * (uint)sizeof(UEncroachingSegment)) = new UEncroachingSegment
					{
						a = a,
						b = b,
						index = num2
					};
				}
				if ((uint)pgEdgeCount == num3 + 1L)
				{
					break;
				}
				num++;
				num2++;
				num3++;
			}
		}

		private unsafe static void InsertVertex(ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> pgPoints, ref int pgPointCount, global::Unity.Mathematics.float2 newVertex, ref int nid)
		{
			int num = (nid = pgPointCount);
			*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = newVertex;
			pgPointCount++;
		}

		private unsafe static int FindSegment(global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> pgPoints, int pgPointCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> pgEdges, int pgEdgeCount, UEncroachingSegment es)
		{
			int num2;
			if (es.index < pgEdgeCount)
			{
				long num = es.index & 0x1FFFFFFFFFFFFFFFL;
				num2 = es.index;
				long num3 = num;
				while (true)
				{
					int x = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges) + num3 * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
					global::Unity.Mathematics.float2 float5 = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (x & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
					if (float5.y - es.a.y == 0f && float5.x - es.a.x == 0f)
					{
						int y = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges) + num3 * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
						global::Unity.Mathematics.float2 float6 = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (y & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
						if (float6.y - es.b.y == 0f && float6.x - es.b.x == 0f)
						{
							break;
						}
					}
					if (pgEdgeCount != num2 + 1)
					{
						num3++;
						num2++;
						continue;
					}
					num2 = -1;
					break;
				}
			}
			else
			{
				num2 = -1;
			}
			return num2;
		}

		private unsafe static void SplitSegments(ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> pgPoints, ref int pgPointCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> pgEdges, ref int pgEdgeCount, UEncroachingSegment es)
		{
			int num = FindSegment(pgPoints, 0, pgEdges, pgEdgeCount, es);
			if (num == -1)
			{
				return;
			}
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges);
			void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints);
			int x = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
			int y = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
			global::Unity.Mathematics.float2 float5 = *(global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks2 + (x & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
			global::Unity.Mathematics.float2 float6 = *(global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks2 + (y & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
			if (((x - y < 0 - (x - y)) ? (-(x - y)) : (x - y)) == 1)
			{
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints);
				int num2 = pgPointCount;
				*(global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks3 + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = new global::Unity.Mathematics.float2
				{
					x = (float5.x + float6.x) * 0.5f,
					y = (float5.y + float6.y) * 0.5f
				};
				pgPointCount++;
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges);
				int x2 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks4 + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
				int y2 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks4 + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
				*(global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks4 + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
				{
					x = x2,
					y = num2
				};
				int num3 = pgEdgeCount;
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges);
				if (num3 > num + 1)
				{
					long num4 = num3;
					while (true)
					{
						*(global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks5 + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = *(global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num4 & 0x1FFFFFFFFFFFFFFFL) + -1L) * (uint)sizeof(global::Unity.Mathematics.int2));
						unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges);
						if (num4 + -1L <= num + 1)
						{
							break;
						}
						num4 += -1L;
					}
				}
				*(global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num + 1) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
				{
					x = num2,
					y = y2
				};
				pgEdgeCount++;
			}
			else
			{
				int num5 = pgPointCount;
				pgPointCount = num5 + 1;
				*(global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks2 + (num5 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = new global::Unity.Mathematics.float2
				{
					x = (float5.x + float6.x) * 0.5f,
					y = (float5.y + float6.y) * 0.5f
				};
				*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
				{
					x = ((x <= y) ? y : x),
					y = num5
				};
				int num6 = pgEdgeCount;
				pgEdgeCount = num6 + 1;
				*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges) + (num6 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
				{
					x = ((x >= y) ? y : x),
					y = num5
				};
			}
		}

		internal unsafe static bool Condition(global::Unity.Collections.Allocator allocator, float factorArea, float targetArea, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> pgPoints, ref int pgPointCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> pgEdges, ref int pgEdgeCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> vertices, ref int vertexCount, ref global::Unity.Collections.NativeArray<int> indices, ref int indexCount, ref float maxArea)
		{
			maxArea = 0f;
			float avgArea = 0f;
			float minArea = 0f;
			int num = pgPointCount;
			int kMaxEdgeCount = ModuleHandle.kMaxEdgeCount;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UEncroachingSegment> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UEncroachingSegment>(kMaxEdgeCount, allocator);
			int kMaxTriangleCount = ModuleHandle.kMaxTriangleCount;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UTriangle> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UTriangle>(kMaxTriangleCount, allocator);
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> vertices2 = vertices;
			global::Unity.Collections.NativeArray<int> indices2 = indices;
			int indexCount2 = indexCount;
			int triangleCount = 0;
			ModuleHandle.BuildTriangles(vertices2, 0, indices2, indexCount2, ref nativeArray2, ref triangleCount, ref maxArea, ref avgArea, ref minArea);
			float num2;
			if (factorArea == 0f)
			{
				num2 = factorArea;
			}
			else
			{
				float num3 = kMinAreaFactor;
				float num4 = kMaxAreaFactor;
				num2 = (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num4 < factorArea) && (uint)(global::System.BitConverter.SingleToInt32Bits(factorArea) & 0x7FFFFFFF) <= 2139095040u) ? factorArea : num4) & 0x7FFFFFFF) <= 2139095040u && !(((!(num4 < factorArea) && (uint)(global::System.BitConverter.SingleToInt32Bits(factorArea) & 0x7FFFFFFF) <= 2139095040u) ? factorArea : num4) < num3)) ? ((!(num4 < factorArea) && (uint)(global::System.BitConverter.SingleToInt32Bits(factorArea) & 0x7FFFFFFF) <= 2139095040u) ? factorArea : num4) : num3);
			}
			float num5 = maxArea;
			bool flag = true;
			bool flag2 = false;
			while (flag && !flag2)
			{
				int num7;
				if (triangleCount < 1)
				{
					num7 = -1;
				}
				else
				{
					long num6 = 0L;
					num7 = 0;
					while (!(((UTriangle*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + num6 * (uint)sizeof(UTriangle)))->area > ((!(num2 * num5 > targetArea) && (uint)(global::System.BitConverter.SingleToInt32Bits(targetArea) & 0x7FFFFFFF) <= 2139095040u) ? targetArea : (num2 * num5))))
					{
						if ((uint)triangleCount == num6 + 1L)
						{
							num7 = -1;
							break;
						}
						num6++;
						num7++;
					}
				}
				if (num7 == -1)
				{
					flag2 = true;
					continue;
				}
				global::Unity.Mathematics.float2 center = ((UTriangle*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + num7 * (uint)sizeof(UTriangle)))->c.center;
				UCircle c = ((UTriangle*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + num7 * (uint)sizeof(UTriangle)))->c;
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> pgPoints2 = pgPoints;
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> pgEdges2 = pgEdges;
				int pgEdgeCount2 = pgEdgeCount;
				int encroachCount = 0;
				FetchEncroachedSegments(pgPoints2, 0, pgEdges2, pgEdgeCount2, ref nativeArray, ref encroachCount, c);
				if (encroachCount != 0)
				{
					if (encroachCount >= 1)
					{
						int num8 = 0;
						long num9 = 0L;
						while (true)
						{
							SplitSegments(ref pgPoints, ref pgPointCount, ref pgEdges, ref pgEdgeCount, *(UEncroachingSegment*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num8 * (uint)sizeof(UEncroachingSegment)));
							if ((long)(uint)encroachCount * 20L == num9 + 20L)
							{
								break;
							}
							num8++;
							num9 += 20L;
						}
					}
				}
				else
				{
					int num10 = pgPointCount;
					pgPointCount = num10 + 1;
					*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (num10 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = center;
				}
				indexCount = 0;
				vertexCount = 0;
				flag = Tessellator.Tessellate(allocator, pgPoints, pgPointCount, pgEdges, pgEdgeCount, ref vertices, ref vertexCount, ref indices, ref indexCount);
				if (!flag)
				{
					triangleCount = 0;
				}
				else
				{
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> vertices3 = vertices;
					global::Unity.Collections.NativeArray<int> indices3 = indices;
					int indexCount3 = indexCount;
					triangleCount = 0;
					ModuleHandle.BuildTriangles(vertices3, 0, indices3, indexCount3, ref nativeArray2, ref triangleCount, ref maxArea, ref avgArea, ref minArea);
				}
				if (pgPointCount - num <= kMaxSteinerCount)
				{
					continue;
				}
				nativeArray2.Dispose();
				nativeArray.Dispose();
				return flag2;
			}
			nativeArray2.Dispose();
			nativeArray.Dispose();
			return flag2;
		}
	}
}
