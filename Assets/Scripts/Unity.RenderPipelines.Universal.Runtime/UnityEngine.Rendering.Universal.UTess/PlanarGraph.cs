using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct PlanarGraph
	{
		private static readonly double kEpsilon = 1E-05;

		private static readonly int kMaxIntersectionTolerance = 4;

		internal unsafe static void RemoveDuplicateEdges(ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> edges, ref int edgeCount, global::Unity.Collections.NativeArray<int> duplicates, int duplicateCount)
		{
			int num = edgeCount;
			if (duplicateCount != 0)
			{
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges);
						int x = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks + num2 * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
						int y = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks + num2 * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
						int num3 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(duplicates) + (x & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						int num4 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(duplicates) + (y & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						*(global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks + num2 * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
						{
							x = ((num3 >= num4) ? num4 : num3),
							y = ((num3 <= num4) ? num4 : num3)
						};
						if (num2 + 1L >= edgeCount)
						{
							break;
						}
						num2++;
					}
				}
			}
			else if (num >= 1)
			{
				long num5 = 0L;
				while (true)
				{
					void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges);
					int x2 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks2 + num5 * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
					int y2 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks2 + num5 * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
					*(global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks2 + num5 * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
					{
						x = ((x2 >= y2) ? y2 : x2),
						y = ((x2 <= y2) ? y2 : x2)
					};
					if (num5 + 1L >= edgeCount)
					{
						break;
					}
					num5++;
				}
			}
			ModuleHandle.InsertionSort<global::Unity.Mathematics.int2, TessEdgeCompare>(global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges), 0, edgeCount + -1, default);
			int num6 = edgeCount;
			int num8;
			if (num6 >= 2)
			{
				int num7 = 0;
				num8 = 1;
				long num9 = 1L;
				while (true)
				{
					void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges);
					int y3 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks3 + num7 * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
					int x3 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks3 + ((long)(uint)num7 + 1L) * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
					global::Unity.Mathematics.int2 int5 = *(global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks3 + ((long)(uint)num7 + 1L) * (uint)sizeof(global::Unity.Mathematics.int2));
					int x4 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks3 + num7 * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
					int y4 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks3 + ((long)(uint)num7 + 1L) * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
					if (x3 != y4 && (x3 != x4 || y4 != y3))
					{
						*(global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks3 + (num8 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = int5;
						num6 = edgeCount;
						num8++;
					}
					if (num9 + 1L >= num6)
					{
						break;
					}
					num7++;
					num9++;
				}
			}
			else
			{
				num8 = 1;
			}
			edgeCount = num8;
		}

		internal static bool CheckCollinear(global::Unity.Mathematics.double2 a0, global::Unity.Mathematics.double2 a1, global::Unity.Mathematics.double2 b0, global::Unity.Mathematics.double2 b1)
		{
			if (global::System.Math.Abs((a1.y - a0.y) / (a1.x - a0.x)) != double.PositiveInfinity || global::System.Math.Abs((b0.y - a0.y) / (b0.x - a0.x)) != double.PositiveInfinity || global::System.Math.Abs((b1.y - a0.y) / (b1.x - a0.x)) != double.PositiveInfinity)
			{
				if (!(kEpsilon < global::System.Math.Abs((a1.y - a0.y) / (a1.x - a0.x) - (b0.y - a0.y) / (b0.x - a0.x))))
				{
					return false;
				}
				return kEpsilon < global::System.Math.Abs((a1.y - a0.y) / (a1.x - a0.x) - (b1.y - a0.y) / (b1.x - a0.x));
			}
			return false;
		}

		internal static bool LineLineIntersection(global::Unity.Mathematics.double2 a0, global::Unity.Mathematics.double2 a1, global::Unity.Mathematics.double2 b0, global::Unity.Mathematics.double2 b1)
		{
			double num = kEpsilon;
			if (((global::System.Math.Abs((b0.y - a0.y) * (b1.x - b0.x) - (b0.x - a0.x) * (b1.y - b0.y)) < 1.1102230246251565E-16) ? 0.0 : ((b0.y - a0.y) * (b1.x - b0.x) - (b0.x - a0.x) * (b1.y - b0.y))) > num)
			{
				double num2 = kEpsilon;
				if (((global::System.Math.Abs((b0.y - a1.y) * (b1.x - b0.x) - (b0.x - a1.x) * (b1.y - b0.y)) < 1.1102230246251565E-16) ? 0.0 : ((b0.y - a1.y) * (b1.x - b0.x) - (b0.x - a1.x) * (b1.y - b0.y))) > num2)
				{
					return false;
				}
			}
			double num3 = kEpsilon;
			if (((global::System.Math.Abs((b0.y - a0.y) * (b1.x - b0.x) - (b0.x - a0.x) * (b1.y - b0.y)) < 1.1102230246251565E-16) ? 0.0 : ((b0.y - a0.y) * (b1.x - b0.x) - (b0.x - a0.x) * (b1.y - b0.y))) < -num3)
			{
				double num4 = kEpsilon;
				if (((global::System.Math.Abs((b0.y - a1.y) * (b1.x - b0.x) - (b0.x - a1.x) * (b1.y - b0.y)) < 1.1102230246251565E-16) ? 0.0 : ((b0.y - a1.y) * (b1.x - b0.x) - (b0.x - a1.x) * (b1.y - b0.y))) < -num4)
				{
					return false;
				}
			}
			double num5 = kEpsilon;
			if (((global::System.Math.Abs((a1.x - a0.x) * (a0.y - b0.y) - (a1.y - a0.y) * (a0.x - b0.x)) < 1.1102230246251565E-16) ? 0.0 : ((a1.x - a0.x) * (a0.y - b0.y) - (a1.y - a0.y) * (a0.x - b0.x))) > num5)
			{
				double num6 = kEpsilon;
				if (((global::System.Math.Abs((a1.x - a0.x) * (a0.y - b1.y) - (a1.y - a0.y) * (a0.x - b1.x)) < 1.1102230246251565E-16) ? 0.0 : ((a1.x - a0.x) * (a0.y - b1.y) - (a1.y - a0.y) * (a0.x - b1.x))) > num6)
				{
					return false;
				}
			}
			double num7 = kEpsilon;
			if (((global::System.Math.Abs((a1.x - a0.x) * (a0.y - b0.y) - (a1.y - a0.y) * (a0.x - b0.x)) < 1.1102230246251565E-16) ? 0.0 : ((a1.x - a0.x) * (a0.y - b0.y) - (a1.y - a0.y) * (a0.x - b0.x))) < -num7)
			{
				double num8 = kEpsilon;
				if (((global::System.Math.Abs((a1.x - a0.x) * (a0.y - b1.y) - (a1.y - a0.y) * (a0.x - b1.x)) < 1.1102230246251565E-16) ? 0.0 : ((a1.x - a0.x) * (a0.y - b1.y) - (a1.y - a0.y) * (a0.x - b1.x))) < -num8)
				{
					return false;
				}
			}
			if (kEpsilon > global::System.Math.Abs((global::System.Math.Abs((b0.y - a0.y) * (b1.x - b0.x) - (b0.x - a0.x) * (b1.y - b0.y)) < 1.1102230246251565E-16) ? 0.0 : ((b0.y - a0.y) * (b1.x - b0.x) - (b0.x - a0.x) * (b1.y - b0.y))))
			{
				if (!(kEpsilon > global::System.Math.Abs((global::System.Math.Abs((b0.y - a1.y) * (b1.x - b0.x) - (b0.x - a1.x) * (b1.y - b0.y)) < 1.1102230246251565E-16) ? 0.0 : ((b0.y - a1.y) * (b1.x - b0.x) - (b0.x - a1.x) * (b1.y - b0.y)))))
				{
					return true;
				}
				if (!(kEpsilon > global::System.Math.Abs((global::System.Math.Abs((a1.x - a0.x) * (a0.y - b0.y) - (a1.y - a0.y) * (a0.x - b0.x)) < 1.1102230246251565E-16) ? 0.0 : ((a1.x - a0.x) * (a0.y - b0.y) - (a1.y - a0.y) * (a0.x - b0.x)))))
				{
					return true;
				}
				if (!(kEpsilon > global::System.Math.Abs((global::System.Math.Abs((a1.x - a0.x) * (a0.y - b1.y) - (a1.y - a0.y) * (a0.x - b1.x)) < 1.1102230246251565E-16) ? 0.0 : ((a1.x - a0.x) * (a0.y - b1.y) - (a1.y - a0.y) * (a0.x - b1.x)))))
				{
					return true;
				}
				return CheckCollinear(a0, a1, b0, b1);
			}
			return true;
		}

		internal static bool LineLineIntersection(global::Unity.Mathematics.double2 p1, global::Unity.Mathematics.double2 p2, global::Unity.Mathematics.double2 p3, global::Unity.Mathematics.double2 p4, ref global::Unity.Mathematics.double2 result)
		{
			if (!(kEpsilon > global::System.Math.Abs((p2.x - p1.x) * (p4.y - p3.y) - (p2.y - p1.y) * (p4.x - p3.x))))
			{
				double num = kEpsilon;
				if (!(((p3.x - p1.x) * (p4.y - p3.y) - (p3.y - p1.y) * (p4.x - p3.x)) / ((p2.x - p1.x) * (p4.y - p3.y) - (p2.y - p1.y) * (p4.x - p3.x)) >= -num))
				{
					return false;
				}
				double num2 = kEpsilon;
				if (!(((p3.x - p1.x) * (p4.y - p3.y) - (p3.y - p1.y) * (p4.x - p3.x)) / ((p2.x - p1.x) * (p4.y - p3.y) - (p2.y - p1.y) * (p4.x - p3.x)) <= num2 + 1.0))
				{
					return false;
				}
				result = new global::Unity.Mathematics.double2
				{
					x = p1.x + (p2.x - p1.x) * (((p3.x - p1.x) * (p4.y - p3.y) - (p3.y - p1.y) * (p4.x - p3.x)) / ((p2.x - p1.x) * (p4.y - p3.y) - (p2.y - p1.y) * (p4.x - p3.x))),
					y = p1.y + (p2.y - p1.y) * (((p3.x - p1.x) * (p4.y - p3.y) - (p3.y - p1.y) * (p4.x - p3.x)) / ((p2.x - p1.x) * (p4.y - p3.y) - (p2.y - p1.y) * (p4.x - p3.x)))
				};
				return true;
			}
			return false;
		}

		internal unsafe static bool CalculateEdgeIntersections(global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> edges, int edgeCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.double2> points, int pointCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> results, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.double2> intersects, ref int resultCount)
		{
			resultCount = 0;
			int num12;
			if (edgeCount >= 1)
			{
				long num = 0L;
				int num2 = 0;
				uint num3 = 0u;
				long num4 = 1L;
				long num5 = 1L;
				while (true)
				{
					if ((ulong)(num + 1L) < (ulong)(uint)edgeCount)
					{
						long num6 = num5;
						int num7 = 0;
						int num8 = num2 + 1;
						long num9 = (uint)edgeCount;
						while (true)
						{
							int y = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
							int y2 = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + num6 * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
							if (y != y2)
							{
								int x = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + num6 * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
								if (y != x)
								{
									int x2 = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
									if (x2 != x && x2 != y2)
									{
										global::Unity.Mathematics.double2 double3 = *(global::Unity.Mathematics.double2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (x2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2));
										global::Unity.Mathematics.double2 double4 = *(global::Unity.Mathematics.double2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (y & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2));
										global::Unity.Mathematics.double2 double5 = *(global::Unity.Mathematics.double2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (x & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2));
										global::Unity.Mathematics.double2 result = global::Unity.Mathematics.double2.zero;
										global::Unity.Mathematics.double2 double6 = *(global::Unity.Mathematics.double2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (y2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2));
										if (LineLineIntersection(double3, double4, double5, double6) && LineLineIntersection(double3, double4, double5, double6, ref result))
										{
											int num10 = resultCount;
											if (num10 >= intersects.Length)
											{
												return false;
											}
											*(global::Unity.Mathematics.double2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(intersects) + (num10 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)) = result;
											int num11 = resultCount;
											resultCount = num11 + 1;
											*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(results) + (num11 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
											{
												x = (num7 | num2),
												y = (num8 | (int)num3)
											};
										}
									}
								}
							}
							if (num4 == num9 + -1L)
							{
								break;
							}
							num6++;
							num8++;
							num9 += -1L;
						}
					}
					if (num + 1L == (uint)edgeCount)
					{
						break;
					}
					num2++;
					num3 = (uint)((ulong)(num + 1L) >> 32);
					num++;
					num4++;
					num5++;
				}
				num12 = resultCount;
			}
			else
			{
				num12 = 0;
			}
			if (num12 > kMaxIntersectionTolerance * edgeCount)
			{
				return false;
			}
			ModuleHandle.InsertionSort<global::Unity.Mathematics.int2, IntersectionCompare>(global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(results), 0, resultCount + -1, new IntersectionCompare
			{
				points = points,
				edges = edges
			});
			return true;
		}

		internal unsafe static bool CalculateTJunctions(global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> edges, int edgeCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.double2> points, int pointCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> results, ref int resultCount)
		{
			resultCount = 0;
			bool flag;
			if (edgeCount >= 1)
			{
				long num = 0L;
				int num2 = 0;
				uint num3 = 0u;
				flag = true;
				while (true)
				{
					if (!(pointCount < 1))
					{
						long num4 = 0L;
						long num5 = 0L;
						int num6 = 0;
						while (true)
						{
							int x = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
							if (num4 != (uint)x)
							{
								int y = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
								if (num4 != (uint)y)
								{
									global::Unity.Mathematics.double2 a = *(global::Unity.Mathematics.double2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (x & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2));
									global::Unity.Mathematics.double2 a2 = *(global::Unity.Mathematics.double2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (y & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2));
									global::Unity.Mathematics.double2 double3 = *(global::Unity.Mathematics.double2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + num5 * (uint)sizeof(global::Unity.Mathematics.double2));
									if (LineLineIntersection(a, a2, double3, double3))
									{
										int num7 = resultCount;
										if (num7 >= results.Length)
										{
											break;
										}
										resultCount = num7 + 1;
										*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(results) + (num7 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
										{
											x = num2,
											y = (num6 | (int)num3)
										};
									}
								}
							}
							if ((uint)pointCount == num4 + 1L)
							{
								goto IL_0321;
							}
							num4++;
							num5++;
							num6++;
						}
						break;
					}
					IL_0321:
					if (num + 1L != (uint)edgeCount)
					{
						long num8 = num + 1L;
						int num9 = num2 + 1;
						uint num10 = (uint)((ulong)(num + 1L) >> 32);
						flag = (ulong)(num + 1L) < (ulong)(uint)edgeCount;
						num3 = num10;
						num2 = num9;
						num = num8;
						continue;
					}
					flag = (ulong)(num + 1L) < (ulong)(uint)edgeCount;
					break;
				}
			}
			else
			{
				flag = false;
			}
			return !flag;
		}

		internal unsafe static bool CutEdges(ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.double2> points, ref int pointCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> edges, ref int edgeCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> tJunctions, ref int tJunctionCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> intersections, global::Unity.Collections.NativeArray<global::Unity.Mathematics.double2> intersects, int intersectionCount)
		{
			int num16 = default;
			bool flag;
			if (intersectionCount >= 1)
			{
				long num = 0L;
				long num2 = 0L;
				long num3 = 0L;
				flag = true;
				while (true)
				{
					int num4 = tJunctionCount;
					int x = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(intersections) + num * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
					int y = ((global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(intersections) + num * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
					int y2 = pointCount;
					tJunctionCount = num4 + 1;
					*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tJunctions) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
					{
						x = x,
						y = y2
					};
					int num5 = tJunctionCount;
					int y3 = pointCount;
					tJunctionCount = num5 + 1;
					*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tJunctions) + (num5 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
					{
						x = y,
						y = y3
					};
					int num6 = pointCount;
					if (num6 < points.Length)
					{
						pointCount = num6 + 1;
						global::Unity.Mathematics.double2 double3 = *(global::Unity.Mathematics.double2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(intersects) + num2 * (uint)sizeof(global::Unity.Mathematics.double2));
						*(global::Unity.Mathematics.double2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + (num6 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)) = double3;
						if ((uint)intersectionCount == num3 + 1L)
						{
							break;
						}
						long num7 = num + 1L;
						long num8 = num2 + 1L;
						long num9 = num3 + 1L;
						flag = (ulong)(num3 + 1L) < (ulong)(uint)intersectionCount;
						num3 = num9;
						num2 = num8;
						num = num7;
						continue;
					}
					return !flag;
				}
				flag = (ulong)(num3 + 1L) < (ulong)(uint)intersectionCount;
			}
			else
			{
				flag = false;
			}
			ModuleHandle.InsertionSort<global::Unity.Mathematics.int2, TessJunctionCompare>(global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tJunctions), 0, tJunctionCount + -1, default);
			int num10 = tJunctionCount;
			if (num10 + -1 >= 0)
			{
				int num11 = num10 + -1;
				while (true)
				{
					void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tJunctions);
					void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges);
					int x2 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks + (long)(uint)num11 * (long)(uint)sizeof(global::Unity.Mathematics.int2)))->x;
					int num12 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks + (long)(uint)num11 * (long)(uint)sizeof(global::Unity.Mathematics.int2)))->y;
					int num13 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks2 + (x2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->x;
					int num14 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks2 + (x2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
					void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points);
					double x3 = ((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks3 + (num13 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)))->x;
					double x4 = ((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks3 + (num14 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)))->x;
					if (x3 - x4 < 0.0)
					{
						goto IL_0606;
					}
					if (x3 == x4)
					{
						double y4 = ((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks3 + (num14 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)))->y;
						if (((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks3 + (num13 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)))->y - y4 < 0.0)
						{
							goto IL_0606;
						}
					}
					goto IL_061c;
					IL_084a:
					int num15 = edgeCount;
					edgeCount = num15 + 1;
					*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + (num15 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
					{
						x = num16,
						y = num14
					};
					if (num11 + -1 < 0)
					{
						break;
					}
					num11 += -1;
					continue;
					IL_0606:
					int num17 = num14;
					num14 = num13;
					num13 = num17;
					IL_061c:
					*(global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks2 + (x2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
					{
						x = num13,
						y = num12
					};
					if (num11 >= 1)
					{
						long num18 = (uint)num11;
						int num19 = num11;
						while (true)
						{
							void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tJunctions);
							if (((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks4 + ((uint)num11 + -1L) * (uint)sizeof(global::Unity.Mathematics.int2)))->x != x2)
							{
								break;
							}
							int num20 = edgeCount;
							num16 = ((global::Unity.Mathematics.int2*)((byte*)unsafeBufferPointerWithoutChecks4 + ((uint)num11 + -1L) * (uint)sizeof(global::Unity.Mathematics.int2)))->y;
							edgeCount = num20 + 1;
							*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(edges) + (num20 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
							{
								x = num12,
								y = num16
							};
							if (num18 < 2L)
							{
								num11 = 0;
								goto IL_084a;
							}
							num11 += -1;
							num12 = num16;
							num18 += -1L;
							num19 += -1;
						}
						num11 = num19;
					}
					num16 = num12;
					goto IL_084a;
				}
				return !flag;
			}
			return !flag;
		}

		internal unsafe static void RemoveDuplicatePoints(ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.double2> points, ref int pointCount, ref global::Unity.Collections.NativeArray<int> duplicates, ref int duplicateCount, global::Unity.Collections.Allocator allocator)
		{
			TessLink link = TessLink.CreateLink(pointCount, allocator);
			int num = pointCount;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				int num4 = 1;
				while (true)
				{
					if (num2 + 1L < num)
					{
						int num5 = num3;
						int num6 = num4;
						while (true)
						{
							void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points);
							double x = ((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks + (num2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)))->x;
							double y = ((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks + (num2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)))->y;
							double x2 = ((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks + ((long)(uint)num5 + 1L) * (uint)sizeof(global::Unity.Mathematics.double2)))->x;
							double y2 = ((global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks + ((long)(uint)num5 + 1L) * (uint)sizeof(global::Unity.Mathematics.double2)))->y;
							double num7 = kEpsilon;
							if (global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) < num7)
							{
								link.Link(num3, num6);
							}
							num = pointCount;
							if (num <= num6 + 1)
							{
								break;
							}
							num5++;
							num6++;
						}
					}
					if (num2 + 1L >= num)
					{
						break;
					}
					num2++;
					num3++;
					num4++;
				}
			}
			duplicateCount = 0;
			if (pointCount >= 1)
			{
				long num8 = 0L;
				int num9 = 0;
				int num15;
				while (true)
				{
					int num10 = num9;
					while (true)
					{
						int num11 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(link.roots) + (num10 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						if (num11 == num10)
						{
							break;
						}
						num10 = num11;
					}
					int num12 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(link.roots) + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					long num13 = num8 & 0x3FFFFFFFFFFFFFFFL;
					while (num12 != num10)
					{
						*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(link.roots) + num13 * (uint)sizeof(int)) = num10;
						int num14 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(link.roots) + (num12 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						num13 = num12 & 0x3FFFFFFFFFFFFFFFL;
						num12 = num14;
					}
					if (num8 != (uint)num10)
					{
						duplicateCount++;
						void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points);
						global::Unity.Mathematics.double2 double3 = *(global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks2 + (num10 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2));
						global::Unity.Mathematics.double2 double4 = *(global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks2 + (num8 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2));
						*(global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks2 + (num10 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)) = new global::Unity.Mathematics.double2
						{
							x = global::System.BitConverter.Int64BitsToDouble(global::System.BitConverter.DoubleToInt64Bits(double3.x) ^ ((global::System.BitConverter.DoubleToInt64Bits(double3.x) ^ global::System.BitConverter.DoubleToInt64Bits(double4.x)) & (((!(double3.x > double4.x)) ? 0L : (-1L)) | (((ulong)(global::System.BitConverter.DoubleToInt64Bits(double3.x) & 0x7FFFFFFFFFFFFFFFL) <= 9218868437227405312uL) ? 0L : (-1L))))),
							y = global::System.BitConverter.Int64BitsToDouble(global::System.BitConverter.DoubleToInt64Bits(double3.y) ^ ((global::System.BitConverter.DoubleToInt64Bits(double3.y) ^ global::System.BitConverter.DoubleToInt64Bits(double4.y)) & (((!(double3.y > double4.y)) ? 0L : (-1L)) | (((ulong)(global::System.BitConverter.DoubleToInt64Bits(double3.y) & 0x7FFFFFFFFFFFFFFFL) <= 9218868437227405312uL) ? 0L : (-1L)))))
						};
					}
					num15 = pointCount;
					if (num8 + 1L >= num15)
					{
						break;
					}
					num8++;
					num9++;
				}
				if (duplicateCount == 0)
				{
					TessLink.DestroyLink(link);
					return;
				}
				pointCount = 0;
				if (num15 < 1)
				{
					TessLink.DestroyLink(link);
					return;
				}
				long num16 = 0L;
				int num17 = 0;
				while (true)
				{
					int num18 = num17;
					while (true)
					{
						int num19 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(link.roots) + (num18 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						if (num19 == num18)
						{
							break;
						}
						num18 = num19;
					}
					int num20 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(link.roots) + (num16 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					long num21 = num16 & 0x3FFFFFFFFFFFFFFFL;
					while (num20 != num18)
					{
						*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(link.roots) + num21 * (uint)sizeof(int)) = num18;
						int num22 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(link.roots) + (num20 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						num21 = num20 & 0x3FFFFFFFFFFFFFFFL;
						num20 = num22;
					}
					if (num16 == (uint)num18)
					{
						int num23 = pointCount;
						*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(duplicates) + (num16 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num23;
						int num24 = pointCount;
						pointCount = num24 + 1;
						void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points);
						*(global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks3 + (num24 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)) = *(global::Unity.Mathematics.double2*)((byte*)unsafeBufferPointerWithoutChecks3 + (num16 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2));
					}
					else
					{
						*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(duplicates) + (num16 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = -1;
					}
					if (num16 + 1L == (uint)num15)
					{
						break;
					}
					num16++;
					num17++;
				}
				if (num15 < 1)
				{
					TessLink.DestroyLink(link);
					return;
				}
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(duplicates);
				long num25 = 0L;
				int num26 = 0;
				while (true)
				{
					if ((uint)(*(int*)((byte*)unsafeBufferPointerWithoutChecks4 + (num25 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int))) >> 31 << 31 != 0)
					{
						int num27 = num26;
						while (true)
						{
							int num28 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(link.roots) + (num27 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
							if (num28 == num27)
							{
								break;
							}
							num27 = num28;
						}
						int num29 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(link.roots) + (num25 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						long num30 = num25 & 0x3FFFFFFFFFFFFFFFL;
						while (num29 != num27)
						{
							*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(link.roots) + num30 * (uint)sizeof(int)) = num27;
							int num31 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(link.roots) + (num29 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
							num30 = num29 & 0x3FFFFFFFFFFFFFFFL;
							num29 = num31;
						}
						*(int*)((byte*)unsafeBufferPointerWithoutChecks4 + (num25 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = *(int*)((byte*)unsafeBufferPointerWithoutChecks4 + (num27 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					}
					if (num25 + 1L == (uint)num15)
					{
						break;
					}
					num25++;
					num26++;
				}
				TessLink.DestroyLink(link);
			}
			else
			{
				TessLink.DestroyLink(link);
			}
		}

		internal unsafe static bool Validate(global::Unity.Collections.Allocator allocator, global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> inputPoints, int pointCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> inputEdges, int edgeCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> outputPoints, ref int outputPointCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> outputEdges, ref int outputEdgeCount)
		{
			int num = 0;
			int num2 = 0;
			int kMaxEdgeCount = ModuleHandle.kMaxEdgeCount;
			global::Unity.Collections.NativeArray<int> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<int>(kMaxEdgeCount, allocator);
			int kMaxEdgeCount2 = ModuleHandle.kMaxEdgeCount;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2>(kMaxEdgeCount2, allocator);
			int kMaxEdgeCount3 = ModuleHandle.kMaxEdgeCount;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> nativeArray3 = default;
			nativeArray3 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2>(kMaxEdgeCount3, allocator);
			int kMaxEdgeCount4 = ModuleHandle.kMaxEdgeCount;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> nativeArray4 = default;
			nativeArray4 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2>(kMaxEdgeCount4, allocator);
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.double2> nativeArray5 = default;
			nativeArray5 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.double2>((pointCount & 0x1FFFFFFF) << 3, allocator);
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.double2> nativeArray6 = default;
			nativeArray6 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.double2>((pointCount & 0x1FFFFFFF) << 3, allocator);
			if (pointCount >= 1)
			{
				long num3 = 0L;
				while (true)
				{
					global::Unity.Mathematics.float2 float5 = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(inputPoints) + (num3 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
					*(global::Unity.Mathematics.double2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + (num3 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2)) = new global::Unity.Mathematics.double2
					{
						x = float5.x * 10000f,
						y = float5.y * 10000f
					};
					if ((uint)pointCount == num3 + 1L)
					{
						break;
					}
					num3++;
				}
			}
			int num4 = edgeCount + -1;
			int num5 = num4 & ((int)((uint)num4 >> 31 << 31) >> 31);
			ModuleHandle.Copy(inputEdges, nativeArray2, edgeCount);
			int edgeCount2 = edgeCount;
			RemoveDuplicateEdges(ref nativeArray2, ref edgeCount2, nativeArray, 0);
			int num6;
			bool flag;
			if (num4 < 1)
			{
				num6 = num5;
				flag = false;
			}
			else
			{
				int pointCount2 = pointCount;
				num6 = num4;
				while (true)
				{
					num2 = 0;
					if (CalculateEdgeIntersections(nativeArray2, edgeCount2, nativeArray5, pointCount, ref nativeArray4, ref nativeArray6, ref num2))
					{
						num = 0;
						if (CalculateTJunctions(nativeArray2, edgeCount2, nativeArray5, pointCount2, nativeArray3, ref num) && CutEdges(ref nativeArray5, ref pointCount2, ref nativeArray2, ref edgeCount2, ref nativeArray3, ref num, nativeArray4, nativeArray6, num2))
						{
							int duplicateCount = 0;
							RemoveDuplicatePoints(ref nativeArray5, ref pointCount2, ref nativeArray, ref duplicateCount, allocator);
							RemoveDuplicateEdges(ref nativeArray2, ref edgeCount2, nativeArray, duplicateCount);
							if ((num | num2) != 0)
							{
								if (num6 + -1 > 0)
								{
									num6 += -1;
									continue;
								}
								int num7 = edgeCount + -1;
								int num8 = num7 & ((int)((uint)num7 >> 31 << 31) >> 31);
								if (num7 < 1)
								{
									num6 = num8;
									goto IL_06a6;
								}
								num6 = num8;
							}
							outputEdgeCount = edgeCount2;
							outputPointCount = pointCount2;
							ModuleHandle.Copy(src: nativeArray2, dst: outputEdges, length: edgeCount2);
							if (pointCount2 >= 1)
							{
								long num9 = 0L;
								while (true)
								{
									global::Unity.Mathematics.double2 double3 = *(global::Unity.Mathematics.double2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + (num9 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.double2));
									*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(outputPoints) + (num9 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = new global::Unity.Mathematics.float2
									{
										x = (float)(double3.x / 10000.0),
										y = (float)(double3.y / 10000.0)
									};
									if ((uint)pointCount2 == num9 + 1L)
									{
										break;
									}
									num9++;
								}
							}
							flag = true;
							break;
						}
					}
					IL_06a6:
					flag = false;
					break;
				}
			}
			nativeArray2.Dispose();
			nativeArray5.Dispose();
			nativeArray6.Dispose();
			nativeArray.Dispose();
			nativeArray3.Dispose();
			nativeArray4.Dispose();
			return flag && num6 > 0;
		}
	}
}
