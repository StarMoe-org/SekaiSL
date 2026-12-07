using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct Smoothen
	{
		private static readonly float kMaxAreaTolerance = 1.842f;

		private static readonly float kMaxEdgeTolerance = 2.482f;

		private unsafe static void RefineEdges(ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int4> refinedEdges, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int4> delaEdges, ref int delaEdgeCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int4> voronoiEdges)
		{
			int num = delaEdgeCount;
			delaEdgeCount = 0;
			if (num + -1 < 1)
			{
				ModuleHandle.Copy(refinedEdges, delaEdges, 0);
				return;
			}
			int num2 = 0;
			int num3 = 0;
			while (true)
			{
				long num4 = ((num2 & 0xFFFFFFFFFFFFFFFL) + 1L) & 0xFFFFFFFFFFFFFFFL;
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(delaEdges);
				int x = ((global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks + (num2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)))->x;
				int y = ((global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks + (num2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)))->y;
				int z = ((global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks + (num2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)))->z;
				int x2 = ((global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks + num4 * (uint)sizeof(global::Unity.Mathematics.int4)))->x;
				int y2 = ((global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks + num4 * (uint)sizeof(global::Unity.Mathematics.int4)))->y;
				int w = ((x != x2 || y != y2) ? ((global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks + (num2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)))->w : ((global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks + num4 * (uint)sizeof(global::Unity.Mathematics.int4)))->z);
				delaEdgeCount = num3 + 1;
				*(global::Unity.Mathematics.int4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(refinedEdges) + (num3 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)) = new global::Unity.Mathematics.int4
				{
					x = x,
					y = y,
					z = z,
					w = w
				};
				num3 = delaEdgeCount;
				if (((x != x2 || y != y2) ? num2 : (num2 + 1)) + 1 >= num + -1)
				{
					break;
				}
				num2 = ((x != x2 || y != y2) ? num2 : (num2 + 1)) + 1;
			}
			if (num3 < 1)
			{
				ModuleHandle.Copy(refinedEdges, delaEdges, num3);
				return;
			}
			long num5 = 0L;
			int num6 = 0;
			while (true)
			{
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(refinedEdges);
				int z2 = ((global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks2 + num5 * (uint)sizeof(global::Unity.Mathematics.int4)))->z;
				int w2 = ((global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks2 + num5 * (uint)sizeof(global::Unity.Mathematics.int4)))->w;
				if (z2 != -1 && w2 != -1)
				{
					*(global::Unity.Mathematics.int4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(voronoiEdges) + num5 * (uint)sizeof(global::Unity.Mathematics.int4)) = new global::Unity.Mathematics.int4
					{
						x = w2,
						y = z2,
						z = num6
					};
					num3 = delaEdgeCount;
				}
				if (num5 + 1L >= num3)
				{
					break;
				}
				num5++;
				num6++;
			}
			ModuleHandle.Copy(refinedEdges, delaEdges, num3);
		}

		private unsafe static void GetAffectingEdges(int pointIndex, global::Unity.Collections.NativeArray<global::Unity.Mathematics.int4> edges, int edgeCount, ref global::Unity.Collections.NativeArray<int> resultSet, ref global::Unity.Collections.NativeArray<int> checkSet, ref int resultCount)
		{
			resultCount = 0;
			if (edgeCount < 1)
			{
				return;
			}
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(checkSet);
			long num = 0L;
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if (((global::Unity.Mathematics.int4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + num * (uint)sizeof(global::Unity.Mathematics.int4)))->x == pointIndex || ((global::Unity.Mathematics.int4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + num * (uint)sizeof(global::Unity.Mathematics.int4)))->y == pointIndex)
				{
					int num4 = resultCount;
					resultCount = num4 + 1;
					*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(resultSet) + (num4 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num2;
				}
				*(int*)((byte*)unsafeBufferPointerWithoutChecks + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = 0;
				if ((uint)edgeCount == num3 + 1L)
				{
					break;
				}
				num++;
				num2++;
				num3++;
			}
		}

		private unsafe static void CentroidByPoints(int triIndex, global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UTriangle> triangles, ref global::Unity.Collections.NativeArray<int> centroidTris, ref int centroidCount, ref global::Unity.Mathematics.float2 aggregate, ref global::Unity.Mathematics.float2 point)
		{
			int num = centroidCount;
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(centroidTris);
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					if (*(int*)((byte*)unsafeBufferPointerWithoutChecks + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) == triIndex)
					{
						return;
					}
					if (num2 + 1L >= num)
					{
						break;
					}
					num2++;
				}
			}
			centroidCount = num + 1;
			*(int*)((byte*)unsafeBufferPointerWithoutChecks + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = triIndex;
			global::Unity.Mathematics.float2 float5 = aggregate;
			global::Unity.Mathematics.float2 center = ((UTriangle*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(triangles) + triIndex * (uint)sizeof(UTriangle)))->c.center;
			aggregate = new global::Unity.Mathematics.float2
			{
				x = float5.x + center.x,
				y = float5.y + center.y
			};
			int num3 = centroidCount;
			point = new global::Unity.Mathematics.float2
			{
				x = (float5.x + center.x) / (float)num3,
				y = (float5.y + center.y) / (float)num3
			};
		}

		private unsafe static void CentroidByPolygon(global::Unity.Mathematics.int4 e, global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UTriangle> triangles, ref global::Unity.Mathematics.float2 centroid, ref float area, ref float distance)
		{
			global::Unity.Mathematics.float2 center = ((UTriangle*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(triangles) + e.x * (uint)sizeof(UTriangle)))->c.center;
			global::Unity.Mathematics.float2 center2 = ((UTriangle*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(triangles) + e.y * (uint)sizeof(UTriangle)))->c.center;
			distance += (float)global::System.Math.Sqrt((center2.x - center.x) * (center2.x - center.x) + (center2.y - center.y) * (center2.y - center.y));
			float num = area;
			area = center.x * center2.y - center.y * center2.x + num;
			global::Unity.Mathematics.float2 float5 = centroid;
			centroid = new global::Unity.Mathematics.float2
			{
				x = (center.x + center2.x) * (center.x * center2.y - center.y * center2.x) + float5.x,
				y = (center.y + center2.y) * (center.x * center2.y - center.y * center2.x) + float5.y
			};
		}

		private unsafe static bool ConnectTriangles(ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int4> connectedTri, ref global::Unity.Collections.NativeArray<int> affectEdges, ref global::Unity.Collections.NativeArray<int> checkSet, global::Unity.Collections.NativeArray<global::Unity.Mathematics.int4> voronoiEdges, int triangleCount)
		{
			int num = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(affectEdges) + 0L * (long)(uint)sizeof(int));
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(connectedTri);
			int x = ((global::Unity.Mathematics.int4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(voronoiEdges) + (num & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)))->x;
			int y = ((global::Unity.Mathematics.int4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(voronoiEdges) + (num & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)))->y;
			*(global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks + 0L * (long)(uint)sizeof(global::Unity.Mathematics.int4)) = new global::Unity.Mathematics.int4
			{
				x = x,
				y = y
			};
			void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(checkSet);
			*(int*)((byte*)unsafeBufferPointerWithoutChecks2 + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = 1;
			bool flag;
			if (triangleCount < 2)
			{
				flag = false;
			}
			else
			{
				long num2 = 1L;
				flag = true;
				while (true)
				{
					void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(affectEdges);
					int num3 = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					long num4;
					if (*(int*)((byte*)unsafeBufferPointerWithoutChecks2 + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) == 0)
					{
						void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(connectedTri);
						int x2 = ((global::Unity.Mathematics.int4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(voronoiEdges) + (num3 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)))->x;
						int y2 = ((global::Unity.Mathematics.int4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(voronoiEdges) + (num3 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)))->y;
						int y3 = ((global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks4 + ((num2 & 0xFFFFFFFFFFFFFFFL) + -1L) * (uint)sizeof(global::Unity.Mathematics.int4)))->y;
						if (x2 == y3)
						{
							*(global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks4 + (num2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)) = new global::Unity.Mathematics.int4
							{
								x = x2,
								y = y2
							};
							num4 = num3;
						}
						else
						{
							if (y2 != y3)
							{
								goto IL_03cd;
							}
							*(global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks4 + (num2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)) = new global::Unity.Mathematics.int4
							{
								x = y3,
								y = x2
							};
							num4 = num3;
						}
						goto IL_0620;
					}
					IL_03cd:
					long num6 = 0L;
					long num7 = (uint)triangleCount;
					int num5;
					void* unsafeBufferPointerWithoutChecks5;
					int x3;
					int y5;
					while (true)
					{
						num5 = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + num6 * (uint)sizeof(int));
						if (*(int*)((byte*)unsafeBufferPointerWithoutChecks2 + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) != 1)
						{
							unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(connectedTri);
							int y4 = ((global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks5 + (((num2 & 0xFFFFFFFFFFFFFFFL) + 1152921504606846975L) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)))->y;
							x3 = ((global::Unity.Mathematics.int4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(voronoiEdges) + (num5 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)))->x;
							y5 = ((global::Unity.Mathematics.int4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(voronoiEdges) + (num5 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)))->y;
							if (x3 == y4)
							{
								break;
							}
							if (y5 == y4)
							{
								*(global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks5 + (num2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)) = new global::Unity.Mathematics.int4
								{
									x = y4,
									y = x3
								};
								num4 = num5;
								goto IL_0620;
							}
						}
						if (num7 == 1L)
						{
							goto end_IL_0185;
						}
						num6++;
						num7 += -1L;
					}
					*(global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks5 + (num2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)) = new global::Unity.Mathematics.int4
					{
						x = x3,
						y = y5
					};
					num4 = num5;
					IL_0620:
					unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(checkSet);
					*(int*)((byte*)unsafeBufferPointerWithoutChecks2 + (num4 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = 1;
					if (num2 + 1L == (uint)triangleCount)
					{
						return (ulong)(num2 + 1L) >= (ulong)(uint)triangleCount;
					}
					long num8 = num2 + 1L;
					flag = (ulong)(num2 + 1L) < (ulong)(uint)triangleCount;
					num2 = num8;
					continue;
					end_IL_0185:
					break;
				}
			}
			return !flag;
		}

		internal unsafe static bool Condition(global::Unity.Collections.Allocator allocator, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> pgPoints, int pgPointCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> pgEdges, int pgEdgeCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> vertices, ref int vertexCount, ref global::Unity.Collections.NativeArray<int> indices, ref int indexCount)
		{
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int4> nativeArray = default;
			float minArea = 0f;
			float maxArea = 0f;
			float avgArea = 0f;
			int delaEdgeCount = 0;
			int length = indexCount;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UTriangle> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UTriangle>(length, allocator);
			nativeArray = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int4>(indexCount, allocator);
			int length2 = indexCount;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int4> nativeArray3 = default;
			nativeArray3 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int4>(length2, allocator);
			int length3 = vertexCount;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int4> nativeArray4 = default;
			nativeArray4 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int4>(length3, allocator);
			int length4 = indexCount;
			global::Unity.Collections.NativeArray<int> nativeArray5 = default;
			nativeArray5 = new global::Unity.Collections.NativeArray<int>(length4, allocator);
			int length5 = indexCount;
			global::Unity.Collections.NativeArray<int> nativeArray6 = default;
			nativeArray6 = new global::Unity.Collections.NativeArray<int>(length5, allocator);
			int length6 = vertexCount;
			global::Unity.Collections.NativeArray<int> nativeArray7 = default;
			nativeArray7 = new global::Unity.Collections.NativeArray<int>(length6, allocator);
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> vertices2 = vertices;
			global::Unity.Collections.NativeArray<int> indices2 = indices;
			int indexCount2 = indexCount;
			int triangleCount = 0;
			ModuleHandle.BuildTrianglesAndEdges(vertices2, 0, indices2, indexCount2, ref nativeArray2, ref triangleCount, ref nativeArray, ref delaEdgeCount, ref maxArea, ref avgArea, ref minArea);
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int4> nativeArray8 = default;
			nativeArray8 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int4>(delaEdgeCount, allocator);
			ModuleHandle.InsertionSort<global::Unity.Mathematics.int4, DelaEdgeCompare>(global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray), 0, delaEdgeCount + -1, default);
			RefineEdges(ref nativeArray8, ref nativeArray, ref delaEdgeCount, ref nativeArray3);
			int num = vertexCount;
			if (num < 1)
			{
				goto IL_0898;
			}
			long num2 = 0L;
			while (true)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray);
				int num4;
				int num10;
				if (delaEdgeCount >= 1)
				{
					long num3 = 0L;
					num4 = 0;
					int num5 = 0;
					long num6 = 0L;
					while (true)
					{
						if (num2 == (uint)((global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks + num3 * (uint)sizeof(global::Unity.Mathematics.int4)))->x || num2 == (uint)((global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks + num3 * (uint)sizeof(global::Unity.Mathematics.int4)))->y)
						{
							*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray6) + (num4 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num5;
							num4++;
						}
						*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + (num6 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = 0;
						if ((uint)delaEdgeCount == num6 + 1L)
						{
							break;
						}
						num3++;
						num5++;
						num6++;
					}
					if (num4 >= 1)
					{
						void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray);
						long num7 = 0L;
						long num8 = (uint)num4;
						while (true)
						{
							int num9 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray6) + num7 * (uint)sizeof(int));
							if (((global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks2 + (num9 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)))->z == -1 || ((global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks2 + (num9 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)))->w == -1)
							{
								break;
							}
							if (num8 == 1L)
							{
								if (num4 == 0)
								{
									goto IL_084a;
								}
								num10 = ((num4 > 0) ? 1 : 0) & 1;
								goto IL_0629;
							}
							num7++;
							num8 += -1L;
						}
					}
					else if (num4 != 0)
					{
						num10 = 0;
						goto IL_0629;
					}
				}
				goto IL_084a;
				IL_0629:
				if (!ConnectTriangles(ref nativeArray4, ref nativeArray6, ref nativeArray5, nativeArray3, num4))
				{
					break;
				}
				global::Unity.Mathematics.float2 centroid = global::Unity.Mathematics.float2.zero;
				float area;
				float y;
				float num13;
				if (num10 != 0)
				{
					int num11 = 0;
					area = 0f;
					float distance = 0f;
					long num12 = (uint)num4;
					while (true)
					{
						CentroidByPolygon(*(global::Unity.Mathematics.int4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray4) + num11 * (uint)sizeof(global::Unity.Mathematics.int4)), nativeArray2, ref centroid, ref area, ref distance);
						if (num12 == 1L)
						{
							break;
						}
						num11++;
						num12 += -1L;
					}
					float x = centroid.x;
					y = centroid.y;
					num13 = x;
				}
				else
				{
					float x2 = centroid.x;
					y = centroid.y;
					area = 0f;
					num13 = x2;
				}
				*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = new global::Unity.Mathematics.float2
				{
					x = num13 / (area * 3f),
					y = y / (area * 3f)
				};
				IL_084a:
				num = vertexCount;
				if (num2 + 1L >= num)
				{
					goto IL_0898;
				}
				num2++;
				continue;
			}
			num = vertexCount;
			int num14 = indexCount;
			indexCount = 0;
			vertexCount = 0;
			int num15 = 1;
			IL_0a24:
			nativeArray2.Dispose();
			nativeArray.Dispose();
			nativeArray8.Dispose();
			nativeArray5.Dispose();
			nativeArray3.Dispose();
			nativeArray6.Dispose();
			nativeArray7.Dispose();
			nativeArray4.Dispose();
			if (num15 != 0)
			{
				if (num14 != indexCount)
				{
					return false;
				}
				return num == vertexCount;
			}
			return false;
			IL_0898:
			num14 = indexCount;
			indexCount = 0;
			vertexCount = 0;
			if (Tessellator.Tessellate(allocator, pgPoints, pgPointCount, pgEdges, pgEdgeCount, ref vertices, ref vertexCount, ref indices, ref indexCount))
			{
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> vertices3 = vertices;
				global::Unity.Collections.NativeArray<int> indices3 = indices;
				int indexCount3 = indexCount;
				int triangleCount2 = 0;
				float maxArea2 = 0f;
				float minArea2 = 0f;
				float maxEdge = 0f;
				float avgEdge = 0f;
				float minEdge = 0f;
				ModuleHandle.BuildTriangles(vertices3, 0, indices3, indexCount3, ref nativeArray2, ref triangleCount2, ref maxArea2, ref avgArea, ref minArea2, ref maxEdge, ref avgEdge, ref minEdge);
				float num16 = kMaxAreaTolerance;
				if (maxArea2 < maxArea * num16)
				{
					float num17 = kMaxEdgeTolerance;
					num15 = ((maxEdge < avgEdge * num17) ? 1 : 0) & 1;
				}
				else
				{
					num15 = 0;
				}
			}
			else
			{
				num15 = 0;
			}
			goto IL_0a24;
		}
	}
}
