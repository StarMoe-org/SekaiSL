using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct ModuleHandle
	{
		internal static readonly int kMaxArea = 65536;

		internal static readonly int kMaxEdgeCount = 65536;

		internal static readonly int kMaxIndexCount = 65536;

		internal static readonly int kMaxVertexCount = 65536;

		internal static readonly int kMaxTriangleCount = 21845;

		internal static readonly int kMaxRefineIterations = 48;

		internal static readonly int kMaxSmoothenIterations = 256;

		internal static readonly float kIncrementAreaFactor = 1.2f;

		internal static void Copy<T>(global::Unity.Collections.NativeArray<T> src, int srcIndex, global::Unity.Collections.NativeArray<T> dst, int dstIndex, int length) where T : struct
		{
			global::Unity.Collections.NativeArray<T>.Copy(src, srcIndex, dst, dstIndex, length);
		}

		internal static void Copy<T>(global::Unity.Collections.NativeArray<T> src, global::Unity.Collections.NativeArray<T> dst, int length) where T : struct
		{
			Copy(src, 0, dst, 0, length);
		}

		internal unsafe static void InsertionSort<T, U>(void* array, int lo, int hi, U comp) where T : struct where U : global::System.Collections.Generic.IComparer<T>
		{
			T val = default;
			if (lo >= hi)
			{
				return;
			}
			int num = lo;
			while (true)
			{
				val = global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.ReadArrayElement<T>(array, num + 1);
				int index;
				if (num >= lo)
				{
					int num2 = num;
					while (true)
					{
						T x = val;
						T y = global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.ReadArrayElement<T>(array, num2);
						if ((uint)comp.Compare(x, y) >> 31 << 31 == 0)
						{
							break;
						}
						global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.WriteArrayElement(array, num2 + 1, global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.ReadArrayElement<T>(array, num2));
						if (num2 + -1 < lo)
						{
							num2 += -1;
							break;
						}
						num2 += -1;
					}
					index = num2 + 1;
				}
				else
				{
					index = num + 1;
				}
				global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.WriteArrayElement(array, index, val);
				if (num + 1 == hi)
				{
					break;
				}
				num++;
			}
		}

		internal unsafe static int GetLower<T, U, X>(global::Unity.Collections.NativeArray<T> values, int count, U check, X condition) where T : struct where U : struct where X : ICondition2<T, U>
		{
			int result;
			if (count + -1 >= 0)
			{
				int num = 0;
				int num2 = count + -1;
				Tessellator.TestHullEventLe testHullEventLe = (Tessellator.TestHullEventLe)(object)condition;
				result = -1;
				while (true)
				{
					int num3 = (int)((uint)(num + num2) >> 1 << 1) >> 1;
					UHull h = *(UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(values) + num3 * (uint)sizeof(UHull));
					float t = 0f;
					if (!testHullEventLe.Test(h, (UEvent)(object)check, ref t))
					{
						if (num >= num3)
						{
							break;
						}
						num2 = num3 + -1;
						continue;
					}
					if (num3 < num2)
					{
						num = num3 + 1;
						result = num3;
						continue;
					}
					result = num3;
					break;
				}
			}
			else
			{
				result = -1;
			}
			return result;
		}

		internal unsafe static int GetUpper<T, U, X>(global::Unity.Collections.NativeArray<T> values, int count, U check, X condition) where T : struct where U : struct where X : ICondition2<T, U>
		{
			int result;
			if (count + -1 < 0)
			{
				result = count;
			}
			else
			{
				int num = 0;
				int num2 = count + -1;
				Tessellator.TestHullPointU testHullPointU = (Tessellator.TestHullPointU)(object)condition;
				result = count;
				while (true)
				{
					int num3 = (int)((uint)(num + num2) >> 1 << 1) >> 1;
					UHull h = *(UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(values) + num3 * (uint)sizeof(UHull));
					float t = 0f;
					if (!testHullPointU.Test(h, (global::Unity.Mathematics.float2)(object)check, ref t))
					{
						if (num3 >= num2)
						{
							break;
						}
						num = num3 + 1;
						continue;
					}
					if (num < num3)
					{
						num2 = num3 + -1;
						result = num3;
						continue;
					}
					result = num3;
					break;
				}
			}
			return result;
		}

		internal unsafe static int GetEqual<T, U, X>(global::Unity.Collections.NativeArray<T> values, int count, U check, X condition) where T : struct where U : struct where X : ICondition2<T, U>
		{
			if (count + -1 >= 0)
			{
				int num = 0;
				int num2 = count + -1;
				Tessellator.TestHullEventE testHullEventE = (Tessellator.TestHullEventE)(object)condition;
				int num3;
				while (true)
				{
					num3 = (int)((uint)(num + num2) >> 1 << 1) >> 1;
					UHull h = *(UHull*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(values) + num3 * (uint)sizeof(UHull));
					float t = 0f;
					bool flag = testHullEventE.Test(h, (UEvent)(object)check, ref t);
					if (t == 0f)
					{
						break;
					}
					if (t <= 0f)
					{
						if (num3 >= num2)
						{
							return -1;
						}
						num = num3 + 1;
					}
					else
					{
						if (num >= num3)
						{
							return -1;
						}
						num2 = num3 + -1;
					}
				}
				return num3;
			}
			return -1;
		}

		internal static float OrientFast(global::Unity.Mathematics.float2 a, global::Unity.Mathematics.float2 b, global::Unity.Mathematics.float2 c)
		{
			return (global::System.Math.Abs((b.y - a.y) * (c.x - b.x) - (b.x - a.x) * (c.y - b.y)) < 1.110223E-16f) ? 0f : ((b.y - a.y) * (c.x - b.x) - (b.x - a.x) * (c.y - b.y));
		}

		internal static double OrientFastDouble(global::Unity.Mathematics.double2 a, global::Unity.Mathematics.double2 b, global::Unity.Mathematics.double2 c)
		{
			return (global::System.Math.Abs((b.y - a.y) * (c.x - b.x) - (b.x - a.x) * (c.y - b.y)) < 1.1102230246251565E-16) ? 0.0 : ((b.y - a.y) * (c.x - b.x) - (b.x - a.x) * (c.y - b.y));
		}

		internal static UCircle CircumCircle(UTriangle tri)
		{
			return new UCircle
			{
				center = 
				{
					x = ((tri.vc.y - tri.va.y) * (tri.vb.x * tri.vb.x - tri.va.x * tri.va.x + tri.vb.y * tri.vb.y - tri.va.y * tri.va.y) + (tri.va.y - tri.vb.y) * (tri.vc.x * tri.vc.x - tri.va.x * tri.va.x + tri.vc.y * tri.vc.y - tri.va.y * tri.va.y)) / ((tri.vb.x - tri.va.x) * (tri.vc.y - tri.va.y) - (tri.vc.x - tri.va.x) * (tri.vb.y - tri.va.y) + ((tri.vb.x - tri.va.x) * (tri.vc.y - tri.va.y) - (tri.vc.x - tri.va.x) * (tri.vb.y - tri.va.y))),
					y = ((tri.va.x - tri.vc.x) * (tri.vb.x * tri.vb.x - tri.va.x * tri.va.x + tri.vb.y * tri.vb.y - tri.va.y * tri.va.y) + (tri.vb.x - tri.va.x) * (tri.vc.x * tri.vc.x - tri.va.x * tri.va.x + tri.vc.y * tri.vc.y - tri.va.y * tri.va.y)) / ((tri.vb.x - tri.va.x) * (tri.vc.y - tri.va.y) - (tri.vc.x - tri.va.x) * (tri.vb.y - tri.va.y) + ((tri.vb.x - tri.va.x) * (tri.vc.y - tri.va.y) - (tri.vc.x - tri.va.x) * (tri.vb.y - tri.va.y)))
				},
				radius = (float)global::System.Math.Sqrt((tri.va.x - ((tri.vc.y - tri.va.y) * (tri.vb.x * tri.vb.x - tri.va.x * tri.va.x + tri.vb.y * tri.vb.y - tri.va.y * tri.va.y) + (tri.va.y - tri.vb.y) * (tri.vc.x * tri.vc.x - tri.va.x * tri.va.x + tri.vc.y * tri.vc.y - tri.va.y * tri.va.y)) / ((tri.vb.x - tri.va.x) * (tri.vc.y - tri.va.y) - (tri.vc.x - tri.va.x) * (tri.vb.y - tri.va.y) + ((tri.vb.x - tri.va.x) * (tri.vc.y - tri.va.y) - (tri.vc.x - tri.va.x) * (tri.vb.y - tri.va.y)))) * (tri.va.x - ((tri.vc.y - tri.va.y) * (tri.vb.x * tri.vb.x - tri.va.x * tri.va.x + tri.vb.y * tri.vb.y - tri.va.y * tri.va.y) + (tri.va.y - tri.vb.y) * (tri.vc.x * tri.vc.x - tri.va.x * tri.va.x + tri.vc.y * tri.vc.y - tri.va.y * tri.va.y)) / ((tri.vb.x - tri.va.x) * (tri.vc.y - tri.va.y) - (tri.vc.x - tri.va.x) * (tri.vb.y - tri.va.y) + ((tri.vb.x - tri.va.x) * (tri.vc.y - tri.va.y) - (tri.vc.x - tri.va.x) * (tri.vb.y - tri.va.y)))) + (tri.va.y - ((tri.va.x - tri.vc.x) * (tri.vb.x * tri.vb.x - tri.va.x * tri.va.x + tri.vb.y * tri.vb.y - tri.va.y * tri.va.y) + (tri.vb.x - tri.va.x) * (tri.vc.x * tri.vc.x - tri.va.x * tri.va.x + tri.vc.y * tri.vc.y - tri.va.y * tri.va.y)) / ((tri.vb.x - tri.va.x) * (tri.vc.y - tri.va.y) - (tri.vc.x - tri.va.x) * (tri.vb.y - tri.va.y) + ((tri.vb.x - tri.va.x) * (tri.vc.y - tri.va.y) - (tri.vc.x - tri.va.x) * (tri.vb.y - tri.va.y)))) * (tri.va.y - ((tri.va.x - tri.vc.x) * (tri.vb.x * tri.vb.x - tri.va.x * tri.va.x + tri.vb.y * tri.vb.y - tri.va.y * tri.va.y) + (tri.vb.x - tri.va.x) * (tri.vc.x * tri.vc.x - tri.va.x * tri.va.x + tri.vc.y * tri.vc.y - tri.va.y * tri.va.y)) / ((tri.vb.x - tri.va.x) * (tri.vc.y - tri.va.y) - (tri.vc.x - tri.va.x) * (tri.vb.y - tri.va.y) + ((tri.vb.x - tri.va.x) * (tri.vc.y - tri.va.y) - (tri.vc.x - tri.va.x) * (tri.vb.y - tri.va.y)))))
			};
		}

		internal static bool IsInsideCircle(UCircle c, global::Unity.Mathematics.float2 v)
		{
			return (float)global::System.Math.Sqrt((c.center.x - v.x) * (c.center.x - v.x) + (c.center.y - v.y) * (c.center.y - v.y)) < c.radius;
		}

		internal static float TriangleArea(global::Unity.Mathematics.float2 va, global::Unity.Mathematics.float2 vb, global::Unity.Mathematics.float2 vc)
		{
			return global::System.Math.Abs((va.x - vb.x) * (va.y - vc.y) - (va.y - vb.y) * (va.x - vc.x)) * 0.5f;
		}

		internal static float Sign(global::Unity.Mathematics.float2 p1, global::Unity.Mathematics.float2 p2, global::Unity.Mathematics.float2 p3)
		{
			return (p1.x - p3.x) * (p2.y - p3.y) - (p2.x - p3.x) * (p1.y - p3.y);
		}

		internal static bool IsInsideTriangle(global::Unity.Mathematics.float2 pt, global::Unity.Mathematics.float2 v1, global::Unity.Mathematics.float2 v2, global::Unity.Mathematics.float2 v3)
		{
			return (byte)(sbyte)((byte)(sbyte)((byte)(sbyte)((byte)(sbyte)((byte)((((pt.x - v2.x) * (v1.y - v2.y) - (v1.x - v2.x) * (pt.y - v2.y) < 0f) ? 1 : 0) & 1) | (byte)((((pt.x - v3.x) * (v2.y - v3.y) - (v2.x - v3.x) * (pt.y - v3.y) < 0f) ? 1 : 0) & 1)) | (byte)((((pt.x - v1.x) * (v3.y - v1.y) - (pt.y - v1.y) * (v3.x - v1.x) < 0f) ? 1 : 0) & 1)) & (byte)(sbyte)((byte)((((pt.x - v1.x) * (v3.y - v1.y) - (pt.y - v1.y) * (v3.x - v1.x) > 0f) ? 1 : 0) & 1) | (byte)(sbyte)((byte)((((pt.x - v3.x) * (v2.y - v3.y) - (v2.x - v3.x) * (pt.y - v3.y) > 0f) ? 1 : 0) & 1) | (byte)((((pt.x - v2.x) * (v1.y - v2.y) - (v1.x - v2.x) * (pt.y - v2.y) > 0f) ? 1 : 0) & 1)))) ^ (byte)1) != 0;
		}

		internal static bool IsInsideTriangleApproximate(global::Unity.Mathematics.float2 pt, global::Unity.Mathematics.float2 v1, global::Unity.Mathematics.float2 v2, global::Unity.Mathematics.float2 v3)
		{
			return global::System.Math.Abs(global::System.Math.Abs((v1.x - v2.x) * (v1.y - v3.y) - (v1.y - v2.y) * (v1.x - v3.x)) * 0.5f - (global::System.Math.Abs((pt.y - v1.y) * (pt.x - v3.x) - (pt.x - v1.x) * (pt.y - v3.y)) * 0.5f + (global::System.Math.Abs((pt.x - v1.x) * (pt.y - v2.y) - (pt.y - v1.y) * (pt.x - v2.x)) * 0.5f + global::System.Math.Abs((pt.x - v2.x) * (pt.y - v3.y) - (pt.y - v2.y) * (pt.x - v3.x)) * 0.5f))) < 1.110223E-16f;
		}

		internal static bool IsInsideCircle(global::Unity.Mathematics.float2 a, global::Unity.Mathematics.float2 b, global::Unity.Mathematics.float2 c, global::Unity.Mathematics.float2 p)
		{
			return (float)global::System.Math.Sqrt((((c.y - b.y) * (a.x * a.x + a.y * a.y) + (a.y - c.y) * (b.x * b.x + b.y * b.y) + (b.y - a.y) * (c.x * c.x + c.y * c.y)) / (c.x * (b.y - a.y) + (a.x * (c.y - b.y) + b.x * (a.y - c.y))) * 0.5f - a.x) * (((c.y - b.y) * (a.x * a.x + a.y * a.y) + (a.y - c.y) * (b.x * b.x + b.y * b.y) + (b.y - a.y) * (c.x * c.x + c.y * c.y)) / (c.x * (b.y - a.y) + (a.x * (c.y - b.y) + b.x * (a.y - c.y))) * 0.5f - a.x) + (((c.x - b.x) * (a.x * a.x + a.y * a.y) + (a.x - c.x) * (b.x * b.x + b.y * b.y) + (b.x - a.x) * (c.x * c.x + c.y * c.y)) / (c.y * (b.x - a.x) + (a.y * (c.x - b.x) + b.y * (a.x - c.x))) * 0.5f - a.y) * (((c.x - b.x) * (a.x * a.x + a.y * a.y) + (a.x - c.x) * (b.x * b.x + b.y * b.y) + (b.x - a.x) * (c.x * c.x + c.y * c.y)) / (c.y * (b.x - a.x) + (a.y * (c.x - b.x) + b.y * (a.x - c.x))) * 0.5f - a.y)) - (float)global::System.Math.Sqrt((((c.y - b.y) * (a.x * a.x + a.y * a.y) + (a.y - c.y) * (b.x * b.x + b.y * b.y) + (b.y - a.y) * (c.x * c.x + c.y * c.y)) / (c.x * (b.y - a.y) + (a.x * (c.y - b.y) + b.x * (a.y - c.y))) * 0.5f - p.x) * (((c.y - b.y) * (a.x * a.x + a.y * a.y) + (a.y - c.y) * (b.x * b.x + b.y * b.y) + (b.y - a.y) * (c.x * c.x + c.y * c.y)) / (c.x * (b.y - a.y) + (a.x * (c.y - b.y) + b.x * (a.y - c.y))) * 0.5f - p.x) + (((c.x - b.x) * (a.x * a.x + a.y * a.y) + (a.x - c.x) * (b.x * b.x + b.y * b.y) + (b.x - a.x) * (c.x * c.x + c.y * c.y)) / (c.y * (b.x - a.x) + (a.y * (c.x - b.x) + b.y * (a.x - c.x))) * 0.5f - p.y) * (((c.x - b.x) * (a.x * a.x + a.y * a.y) + (a.x - c.x) * (b.x * b.x + b.y * b.y) + (b.x - a.x) * (c.x * c.x + c.y * c.y)) / (c.y * (b.x - a.x) + (a.y * (c.x - b.x) + b.y * (a.x - c.x))) * 0.5f - p.y)) > 1E-05f;
		}

		internal unsafe static void BuildTriangles(global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> vertices, int vertexCount, global::Unity.Collections.NativeArray<int> indices, int indexCount, ref global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UTriangle> triangles, ref int triangleCount, ref float maxArea, ref float avgArea, ref float minArea)
		{
			if (indexCount >= 1)
			{
				int num = 0;
				while (true)
				{
					int num2 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(indices) + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					int num3 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(indices) + ((num + 1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					float x = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					global::Unity.Mathematics.float2 va = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
					float y = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					int num4 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(indices) + ((num + 2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					float x2 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num3 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					global::Unity.Mathematics.float2 vb = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num3 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
					float y2 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num3 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					float x3 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					global::Unity.Mathematics.float2 vc = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
					float y3 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					UCircle c = CircumCircle(new UTriangle
					{
						va = va,
						vb = vb,
						vc = vc
					});
					float num5 = maxArea;
					maxArea = (((uint)(global::System.BitConverter.SingleToInt32Bits(num5) & 0x7FFFFFFF) <= 2139095040u && !(global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f > num5)) ? num5 : (global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f));
					float num6 = minArea;
					minArea = (((uint)(global::System.BitConverter.SingleToInt32Bits(num6) & 0x7FFFFFFF) <= 2139095040u && !(global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f < num6)) ? num6 : (global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f));
					float num7 = avgArea;
					avgArea = global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f + num7;
					int num8 = triangleCount;
					triangleCount = num8 + 1;
					*(UTriangle*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(triangles) + num8 * (uint)sizeof(UTriangle)) = new UTriangle
					{
						va = va,
						vb = vb,
						vc = vc,
						c = c,
						area = global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f
					};
					if (num + 3 >= indexCount)
					{
						break;
					}
					num += 3;
				}
				int num9 = triangleCount;
				avgArea /= (float)num9;
			}
			else
			{
				int num9 = triangleCount;
				avgArea /= (float)num9;
			}
		}

		internal unsafe static void BuildTriangles(global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> vertices, int vertexCount, global::Unity.Collections.NativeArray<int> indices, int indexCount, ref global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UTriangle> triangles, ref int triangleCount, ref float maxArea, ref float avgArea, ref float minArea, ref float maxEdge, ref float avgEdge, ref float minEdge)
		{
			if (indexCount >= 1)
			{
				int num = 0;
				while (true)
				{
					int num2 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(indices) + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					int num3 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(indices) + ((num + 1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					float x = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					global::Unity.Mathematics.float2 va = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
					float y = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					int num4 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(indices) + ((num + 2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					float x2 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num3 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					global::Unity.Mathematics.float2 vb = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num3 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
					float y2 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num3 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					float x3 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					global::Unity.Mathematics.float2 vc = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
					float y3 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					UCircle c = CircumCircle(new UTriangle
					{
						va = va,
						vb = vb,
						vc = vc
					});
					float num5 = maxArea;
					maxArea = (((uint)(global::System.BitConverter.SingleToInt32Bits(num5) & 0x7FFFFFFF) <= 2139095040u && !(global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f > num5)) ? num5 : (global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f));
					float num6 = minArea;
					minArea = (((uint)(global::System.BitConverter.SingleToInt32Bits(num6) & 0x7FFFFFFF) <= 2139095040u && !(global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f < num6)) ? num6 : (global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f));
					float num7 = avgArea;
					avgArea = global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f + num7;
					float num8 = maxEdge;
					maxEdge = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num8) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) > num8)) ? num8 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2)) > (((uint)(global::System.BitConverter.SingleToInt32Bits(num8) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) > num8)) ? num8 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))))) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num8) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) > num8)) ? num8 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))) : ((float)global::System.Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2)))) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x - x3) * (x - x3) + (y - y3) * (y - y3)) > (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num8) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) > num8)) ? num8 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2)) > (((uint)(global::System.BitConverter.SingleToInt32Bits(num8) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) > num8)) ? num8 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))))) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num8) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) > num8)) ? num8 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))) : ((float)global::System.Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2)))))) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num8) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) > num8)) ? num8 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2)) > (((uint)(global::System.BitConverter.SingleToInt32Bits(num8) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) > num8)) ? num8 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))))) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num8) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) > num8)) ? num8 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))) : ((float)global::System.Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2)))) : ((float)global::System.Math.Sqrt((x - x3) * (x - x3) + (y - y3) * (y - y3))));
					float num9 = minEdge;
					minEdge = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num9) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) < num9)) ? num9 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2)) < (((uint)(global::System.BitConverter.SingleToInt32Bits(num9) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) < num9)) ? num9 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))))) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num9) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) < num9)) ? num9 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))) : ((float)global::System.Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2)))) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x - x3) * (x - x3) + (y - y3) * (y - y3)) < (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num9) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) < num9)) ? num9 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2)) < (((uint)(global::System.BitConverter.SingleToInt32Bits(num9) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) < num9)) ? num9 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))))) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num9) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) < num9)) ? num9 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))) : ((float)global::System.Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2)))))) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num9) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) < num9)) ? num9 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2)) < (((uint)(global::System.BitConverter.SingleToInt32Bits(num9) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) < num9)) ? num9 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))))) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num9) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) < num9)) ? num9 : ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))) : ((float)global::System.Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2)))) : ((float)global::System.Math.Sqrt((x - x3) * (x - x3) + (y - y3) * (y - y3))));
					float num10 = avgEdge;
					avgEdge = (float)global::System.Math.Sqrt((x - x3) * (x - x3) + (y - y3) * (y - y3)) + ((float)global::System.Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2)) + ((float)global::System.Math.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)) + num10));
					int num11 = triangleCount;
					triangleCount = num11 + 1;
					*(UTriangle*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(triangles) + num11 * (uint)sizeof(UTriangle)) = new UTriangle
					{
						va = va,
						vb = vb,
						vc = vc,
						c = c,
						area = global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f
					};
					if (num + 3 >= indexCount)
					{
						break;
					}
					num += 3;
				}
			}
			int num12 = triangleCount;
			avgArea /= (float)num12;
			avgEdge /= (float)indexCount;
		}

		internal unsafe static void BuildTrianglesAndEdges(global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> vertices, int vertexCount, global::Unity.Collections.NativeArray<int> indices, int indexCount, ref global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.UTess.UTriangle> triangles, ref int triangleCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int4> delaEdges, ref int delaEdgeCount, ref float maxArea, ref float avgArea, ref float minArea)
		{
			if (indexCount >= 1)
			{
				int num = 0;
				while (true)
				{
					int num2 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(indices) + (num & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					int num3 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(indices) + ((num + 1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					int num4 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(indices) + ((num + 2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					float x = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					global::Unity.Mathematics.float2 va = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
					float y = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					float x2 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num3 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					global::Unity.Mathematics.float2 vb = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num3 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
					float y2 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num3 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					float x3 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					global::Unity.Mathematics.float2 vc = *(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
					float y3 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices) + (num4 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					UCircle c = CircumCircle(new UTriangle
					{
						va = va,
						vb = vb,
						vc = vc
					});
					float num5 = maxArea;
					maxArea = (((uint)(global::System.BitConverter.SingleToInt32Bits(num5) & 0x7FFFFFFF) <= 2139095040u && !(global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f > num5)) ? num5 : (global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f));
					float num6 = minArea;
					minArea = (((uint)(global::System.BitConverter.SingleToInt32Bits(num6) & 0x7FFFFFFF) <= 2139095040u && !(global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f < num6)) ? num6 : (global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f));
					float num7 = avgArea;
					avgArea = global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f + num7;
					int num8 = delaEdgeCount;
					delaEdgeCount = num8 + 1;
					void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(delaEdges);
					int z = triangleCount;
					*(global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks + (num8 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)) = new global::Unity.Mathematics.int4
					{
						x = ((num2 >= num3) ? num3 : num2),
						y = ((num2 <= num3) ? num3 : num2),
						z = z,
						w = -1
					};
					int num9 = delaEdgeCount;
					delaEdgeCount = num9 + 1;
					void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(delaEdges);
					int z2 = triangleCount;
					*(global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks2 + (num9 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)) = new global::Unity.Mathematics.int4
					{
						x = ((num3 >= num4) ? num4 : num3),
						y = ((num3 <= num4) ? num4 : num3),
						z = z2,
						w = -1
					};
					int num10 = delaEdgeCount;
					delaEdgeCount = num10 + 1;
					void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(delaEdges);
					int z3 = triangleCount;
					*(global::Unity.Mathematics.int4*)((byte*)unsafeBufferPointerWithoutChecks3 + (num10 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int4)) = new global::Unity.Mathematics.int4
					{
						x = ((num4 >= num2) ? num2 : num4),
						y = ((num4 <= num2) ? num2 : num4),
						z = z3,
						w = -1
					};
					int num11 = triangleCount;
					triangleCount = num11 + 1;
					*(UTriangle*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(triangles) + num11 * (uint)sizeof(UTriangle)) = new UTriangle
					{
						va = va,
						vb = vb,
						vc = vc,
						c = c,
						area = global::System.Math.Abs((x - x2) * (y - y3) - (y - y2) * (x - x3)) * 0.5f,
						indices = 
						{
							x = num2,
							y = num3,
							z = num4
						}
					};
					if (num + 3 >= indexCount)
					{
						break;
					}
					num += 3;
				}
				int num12 = triangleCount;
				avgArea /= (float)num12;
			}
			else
			{
				int num12 = triangleCount;
				avgArea /= (float)num12;
			}
		}

		private static void CopyGraph(global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> srcPoints, int srcPointCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> dstPoints, ref int dstPointCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> srcEdges, int srcEdgeCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> dstEdges, ref int dstEdgeCount)
		{
			dstEdgeCount = srcEdgeCount;
			dstPointCount = srcPointCount;
			Copy(srcEdges, dstEdges, srcEdgeCount);
			Copy(srcPoints, dstPoints, srcPointCount);
		}

		private static void CopyGeometry(global::Unity.Collections.NativeArray<int> srcIndices, int srcIndexCount, ref global::Unity.Collections.NativeArray<int> dstIndices, ref int dstIndexCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> srcVertices, int srcVertexCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> dstVertices, ref int dstVertexCount)
		{
			dstIndexCount = srcIndexCount;
			dstVertexCount = srcVertexCount;
			Copy(srcIndices, dstIndices, srcIndexCount);
			Copy(srcVertices, dstVertices, srcVertexCount);
		}

		private static void TransferOutput(global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> srcEdges, int srcEdgeCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> dstEdges, ref int dstEdgeCount, global::Unity.Collections.NativeArray<int> srcIndices, int srcIndexCount, ref global::Unity.Collections.NativeArray<int> dstIndices, ref int dstIndexCount, global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> srcVertices, int srcVertexCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> dstVertices, ref int dstVertexCount)
		{
			dstEdgeCount = srcEdgeCount;
			dstIndexCount = srcIndexCount;
			dstVertexCount = srcVertexCount;
			Copy(srcEdges, dstEdges, srcEdgeCount);
			Copy(srcIndices, dstIndices, srcIndexCount);
			Copy(srcVertices, dstVertices, srcVertexCount);
		}

		private unsafe static void GraphConditioner(global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> points, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> pgPoints, ref int pgPointCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> pgEdges, ref int pgEdgeCount, bool resetTopology)
		{
			float num = global::Unity.Mathematics.float2.zero.x;
			float num2 = global::Unity.Mathematics.float2.zero.y;
			float num16;
			float num17;
			int num21;
			if (points.Length >= 1)
			{
				ulong num3 = (uint)points.Length;
				float num4 = float.PositiveInfinity;
				float num5 = float.PositiveInfinity;
				long num6 = (long)num3;
				long num7 = 0L;
				float x;
				float y;
				while (true)
				{
					x = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + num7 * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					y = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(points) + num7 * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					if (num6 == 1L)
					{
						break;
					}
					long num8 = num7 + 1L;
					long num9 = num6 + -1L;
					float num10 = ((!(x < num5) && (uint)(global::System.BitConverter.SingleToInt32Bits(num5) & 0x7FFFFFFF) <= 2139095040u) ? num5 : x);
					float num11 = ((!(y < num4) && (uint)(global::System.BitConverter.SingleToInt32Bits(num4) & 0x7FFFFFFF) <= 2139095040u) ? num4 : y);
					float num12 = ((!(y > num2) && (uint)(global::System.BitConverter.SingleToInt32Bits(num2) & 0x7FFFFFFF) <= 2139095040u) ? num2 : y);
					num = ((!(x > num) && (uint)(global::System.BitConverter.SingleToInt32Bits(num) & 0x7FFFFFFF) <= 2139095040u) ? num : x);
					num2 = num12;
					num4 = num11;
					num5 = num10;
					num6 = num9;
					num7 = num8;
				}
				if (!resetTopology)
				{
					float num13 = ((!(x < num5) && (uint)(global::System.BitConverter.SingleToInt32Bits(num5) & 0x7FFFFFFF) <= 2139095040u) ? num5 : x);
					float num14 = ((!(y < num4) && (uint)(global::System.BitConverter.SingleToInt32Bits(num4) & 0x7FFFFFFF) <= 2139095040u) ? num4 : y);
					float num15 = ((!(y > num2) && (uint)(global::System.BitConverter.SingleToInt32Bits(num2) & 0x7FFFFFFF) <= 2139095040u) ? num2 : y);
					num = ((!(x > num) && (uint)(global::System.BitConverter.SingleToInt32Bits(num) & 0x7FFFFFFF) <= 2139095040u) ? num : x);
					num2 = num15;
					num16 = num14;
					num17 = num13;
					num21 = pgPointCount;
					goto IL_052d;
				}
				float num18 = ((!(x < num5) && (uint)(global::System.BitConverter.SingleToInt32Bits(num5) & 0x7FFFFFFF) <= 2139095040u) ? num5 : x);
				float num19 = ((!(y < num4) && (uint)(global::System.BitConverter.SingleToInt32Bits(num4) & 0x7FFFFFFF) <= 2139095040u) ? num4 : y);
				float num20 = ((!(y > num2) && (uint)(global::System.BitConverter.SingleToInt32Bits(num2) & 0x7FFFFFFF) <= 2139095040u) ? num2 : y);
				num = ((!(x > num) && (uint)(global::System.BitConverter.SingleToInt32Bits(num) & 0x7FFFFFFF) <= 2139095040u) ? num : x);
				num2 = num20;
				num16 = num19;
				num17 = num18;
			}
			else
			{
				if (!resetTopology)
				{
					num17 = float.PositiveInfinity;
					num16 = float.PositiveInfinity;
					num21 = pgPointCount;
					goto IL_052d;
				}
				num17 = float.PositiveInfinity;
				num16 = float.PositiveInfinity;
			}
			num21 = 0;
			IL_052d:
			pgPointCount = num21 + 1;
			*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (num21 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = new global::Unity.Mathematics.float2
			{
				x = num17,
				y = num16
			};
			int num22 = pgPointCount;
			pgPointCount = num22 + 1;
			*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (num22 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = new global::Unity.Mathematics.float2
			{
				x = num17 + -0.0001f,
				y = num16 + (num2 - num16) * 0.5f
			};
			int num23 = pgPointCount;
			pgPointCount = num23 + 1;
			*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (num23 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = new global::Unity.Mathematics.float2
			{
				x = num17,
				y = num2
			};
			int num24 = pgPointCount;
			pgPointCount = num24 + 1;
			*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (num24 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = new global::Unity.Mathematics.float2
			{
				x = num17 + (num - num17) * 0.5f,
				y = num2 + 0.0001f
			};
			int num25 = pgPointCount;
			pgPointCount = num25 + 1;
			*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (num25 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = new global::Unity.Mathematics.float2
			{
				x = num,
				y = num2
			};
			int num26 = pgPointCount;
			pgPointCount = num26 + 1;
			*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (num26 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = new global::Unity.Mathematics.float2
			{
				x = num + 0.0001f,
				y = num16 + (num2 - num16) * 0.5f
			};
			int num27 = pgPointCount;
			pgPointCount = num27 + 1;
			*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (num27 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = new global::Unity.Mathematics.float2
			{
				x = num,
				y = num16
			};
			int num28 = pgPointCount;
			pgPointCount = num28 + 1;
			*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgPoints) + (num28 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = new global::Unity.Mathematics.float2
			{
				x = num17 + (num - num17) * 0.5f,
				y = num16 + -0.0001f
			};
			pgEdgeCount = 8;
			*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges) + 0L * (long)(uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
			{
				x = num21,
				y = num21 + 1
			};
			*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges) + 1L * (long)(uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
			{
				x = num21 + 1,
				y = num21 + 2
			};
			*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges) + 2L * (long)(uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
			{
				x = num21 + 2,
				y = num21 + 3
			};
			*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges) + 3L * (long)(uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
			{
				x = num21 + 3,
				y = num21 + 4
			};
			*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges) + 4L * (long)(uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
			{
				x = num21 + 4,
				y = num21 + 5
			};
			*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges) + 5L * (long)(uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
			{
				x = num21 + 5,
				y = num21 + 6
			};
			*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges) + 6L * (long)(uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
			{
				x = num21 + 6,
				y = num21 + 7
			};
			*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pgEdges) + 7L * (long)(uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
			{
				x = num21 + 7,
				y = num21
			};
			return;
		}

		private unsafe static void Reorder(int startVertexCount, int index, ref global::Unity.Collections.NativeArray<int> indices, ref int indexCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> vertices, ref int vertexCount)
		{
			int num = indexCount;
			if (num >= 1)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(indices);
				long num2 = 0L;
				while (true)
				{
					if (*(int*)((byte*)unsafeBufferPointerWithoutChecks + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) == index)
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
			int num3 = vertexCount;
			vertexCount = num3 + -1;
			void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertices);
			*(global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks2 + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = *(global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks2 + ((num3 + -1) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2));
			int num4 = indexCount;
			if (num4 < 1)
			{
				return;
			}
			void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(indices);
			long num5 = 0L;
			while (true)
			{
				if (*(int*)((byte*)unsafeBufferPointerWithoutChecks3 + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) == vertexCount)
				{
					*(int*)((byte*)unsafeBufferPointerWithoutChecks3 + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = index;
					num4 = indexCount;
				}
				if (num5 + 1L >= num4)
				{
					break;
				}
				num5++;
			}
		}

		internal static void VertexCleanupConditioner(int startVertexCount, ref global::Unity.Collections.NativeArray<int> indices, ref int indexCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> vertices, ref int vertexCount)
		{
			if (vertexCount <= startVertexCount)
			{
				return;
			}
			int num = startVertexCount;
			while (true)
			{
				Reorder(startVertexCount, num, ref indices, ref indexCount, ref vertices, ref vertexCount);
				if (num + 1 >= vertexCount)
				{
					break;
				}
				num++;
			}
		}

		public static global::Unity.Mathematics.float4 ConvexQuad(global::Unity.Collections.Allocator allocator, global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> points, global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> edges, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> outVertices, ref int outVertexCount, ref global::Unity.Collections.NativeArray<int> outIndices, ref int outIndexCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> outEdges, ref int outEdgeCount)
		{
			global::Unity.Mathematics.float4 zero = global::Unity.Mathematics.float4.zero;
			outEdgeCount = 0;
			outIndexCount = 0;
			outVertexCount = 0;
			if (points.Length >= 3)
			{
				if (kMaxVertexCount <= points.Length)
				{
					return zero;
				}
				int length = kMaxEdgeCount;
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> nativeArray = default;
				nativeArray = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2>(length, allocator);
				int length2 = kMaxVertexCount;
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> nativeArray2 = default;
				nativeArray2 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2>(length2, allocator);
				int pgPointCount = 0;
				int pgEdgeCount = 0;
				GraphConditioner(points, ref nativeArray2, ref pgPointCount, ref nativeArray, ref pgEdgeCount, resetTopology: true);
				bool flag = Tessellator.Tessellate(allocator, nativeArray2, pgPointCount, nativeArray, pgEdgeCount, ref outVertices, ref outVertexCount, ref outIndices, ref outIndexCount);
				nativeArray2.Dispose();
				nativeArray.Dispose();
			}
			return zero;
		}

		public static global::Unity.Mathematics.float4 Tessellate(global::Unity.Collections.Allocator allocator, global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> points, global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> edges, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> outVertices, ref int outVertexCount, ref global::Unity.Collections.NativeArray<int> outIndices, ref int outIndexCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> outEdges, ref int outEdgeCount)
		{
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> nativeArray = default;
			global::Unity.Collections.NativeArray<int> nativeArray2 = default;
			global::Unity.Mathematics.float4 zero = global::Unity.Mathematics.float4.zero;
			outEdgeCount = 0;
			outIndexCount = 0;
			outVertexCount = 0;
			if (points.Length >= 3)
			{
				if (kMaxVertexCount <= points.Length)
				{
					return zero;
				}
				int outputPointCount = 0;
				int outputEdgeCount = 0;
				nativeArray = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2>((edges.Length & 0x1FFFFFFF) << 3, allocator);
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> nativeArray3 = default;
				nativeArray3 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2>((points.Length & 0x3FFFFFFF) << 2, allocator);
				if (edges.Length == 0 || !PlanarGraph.Validate(allocator, points, points.Length, edges, edges.Length, ref nativeArray3, ref outputPointCount, ref nativeArray, ref outputEdgeCount))
				{
					outEdgeCount = edges.Length;
					outVertexCount = points.Length;
					Copy(src: edges, dst: outEdges, length: edges.Length);
					Copy(src: points, dst: outVertices, length: points.Length);
				}
				if (outputPointCount >= 3 && outputEdgeCount >= 3)
				{
					nativeArray2 = new global::Unity.Collections.NativeArray<int>((outputPointCount & 0x1FFFFFFF) << 3, allocator);
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> nativeArray4 = default;
					nativeArray4 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2>((outputPointCount & 0x3FFFFFFF) << 2, allocator);
					int vertexCount = 0;
					int indexCount = 0;
					if (Tessellator.Tessellate(allocator, nativeArray3, outputPointCount, nativeArray, outputEdgeCount, ref nativeArray4, ref vertexCount, ref nativeArray2, ref indexCount))
					{
						TransferOutput(nativeArray, outputEdgeCount, ref outEdges, ref outEdgeCount, nativeArray2, indexCount, ref outIndices, ref outIndexCount, nativeArray4, vertexCount, ref outVertices, ref outVertexCount);
					}
					nativeArray4.Dispose();
					nativeArray2.Dispose();
				}
				nativeArray3.Dispose();
				nativeArray.Dispose();
			}
			return zero;
		}

		public static global::Unity.Mathematics.float4 Subdivide(global::Unity.Collections.Allocator allocator, global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> points, global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> edges, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> outVertices, ref int outVertexCount, ref global::Unity.Collections.NativeArray<int> outIndices, ref int outIndexCount, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> outEdges, ref int outEdgeCount, float areaFactor, float targetArea, int refineIterations, int smoothenIterations)
		{
			int num = 0;
			int num2 = 0;
			global::Unity.Collections.NativeArray<int> nativeArray = default;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> nativeArray2 = default;
			global::Unity.Collections.NativeArray<int> nativeArray3 = default;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> nativeArray4 = default;
			float num3 = global::Unity.Mathematics.float4.zero.x;
			float num4 = global::Unity.Mathematics.float4.zero.y;
			float z = global::Unity.Mathematics.float4.zero.z;
			float w = global::Unity.Mathematics.float4.zero.w;
			outEdgeCount = 0;
			outIndexCount = 0;
			outVertexCount = 0;
			if (points.Length < 3)
			{
				return new global::Unity.Mathematics.float4
				{
					x = num3,
					y = num4,
					z = z,
					w = w
				};
			}
			if (edges.Length == 0)
			{
				return new global::Unity.Mathematics.float4
				{
					x = num3,
					y = num4,
					z = z,
					w = w
				};
			}
			if (kMaxVertexCount <= points.Length)
			{
				return new global::Unity.Mathematics.float4
				{
					x = num3,
					y = num4,
					z = z,
					w = w
				};
			}
			num = 0;
			num2 = 0;
			nativeArray = new global::Unity.Collections.NativeArray<int>(kMaxIndexCount, allocator);
			int length = kMaxVertexCount;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> nativeArray5 = default;
			nativeArray5 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2>(length, allocator);
			bool flag = Tessellator.Tessellate(allocator, points, points.Length, edges, edges.Length, ref nativeArray5, ref num, ref nativeArray, ref num2);
			int dstEdgeCount;
			int dstIndexCount;
			int dstVertexCount;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> nativeArray6;
			int dstPointCount;
			bool flag2;
			int srcIndexCount;
			int startVertexCount;
			if ((areaFactor != 0f || targetArea != 0f) && flag)
			{
				dstEdgeCount = 0;
				float maxArea = 0f;
				dstIndexCount = 0;
				dstVertexCount = 0;
				nativeArray2 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2>(kMaxEdgeCount, allocator);
				int length2 = kMaxVertexCount;
				nativeArray6 = default;
				nativeArray6 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2>(length2, allocator);
				nativeArray3 = new global::Unity.Collections.NativeArray<int>(kMaxIndexCount, allocator);
				nativeArray4 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2>(kMaxVertexCount, allocator);
				int num5 = global::System.Math.Min(refineIterations, kMaxRefineIterations);
				if (targetArea == 0f)
				{
					if (areaFactor != 0f)
					{
						if (num5 >= 1)
						{
							if ((areaFactor + -0.05f) / 0.45f * 0.44000003f + 0.1f < 0.8f)
							{
								dstPointCount = 0;
								num3 = (areaFactor + -0.05f) / 0.45f * 0.44000003f + 0.1f;
								while (true)
								{
									CopyGraph(points, points.Length, ref nativeArray6, ref dstPointCount, edges, edges.Length, ref nativeArray2, ref dstEdgeCount);
									CopyGeometry(nativeArray, num2, ref nativeArray3, ref dstIndexCount, nativeArray5, num, ref nativeArray4, ref dstVertexCount);
									if (Refinery.Condition(allocator, num3, targetArea, ref nativeArray6, ref dstPointCount, ref nativeArray2, ref dstEdgeCount, ref nativeArray4, ref dstVertexCount, ref nativeArray3, ref dstIndexCount, ref maxArea) && dstIndexCount > dstPointCount)
									{
										break;
									}
									if (num5 < 2)
									{
										flag2 = false;
										num3 = 0f;
										goto IL_09b0;
									}
									if (!(((areaFactor + -0.05f) / 0.45f * 0.44000003f + 0.1f) / 10f + num3 < 0.8f))
									{
										flag2 = false;
										num3 = 0f;
										goto IL_09b0;
									}
									num3 = ((areaFactor + -0.05f) / 0.45f * 0.44000003f + 0.1f) / 10f + num3;
									num5 += -1;
								}
								srcIndexCount = dstIndexCount;
								startVertexCount = num;
								goto IL_070f;
							}
							flag2 = false;
							num3 = 0f;
						}
						else
						{
							flag2 = false;
							num3 = 0f;
						}
						goto IL_09b0;
					}
				}
				else
				{
					float num6 = targetArea;
					dstPointCount = 0;
					while (num5 >= 1 && num6 < (float)kMaxArea)
					{
						CopyGraph(points, points.Length, ref nativeArray6, ref dstPointCount, edges, edges.Length, ref nativeArray2, ref dstEdgeCount);
						CopyGeometry(nativeArray, num2, ref nativeArray3, ref dstIndexCount, nativeArray5, num, ref nativeArray4, ref dstVertexCount);
						if (!Refinery.Condition(allocator, areaFactor, num6, ref nativeArray6, ref dstPointCount, ref nativeArray2, ref dstEdgeCount, ref nativeArray4, ref dstVertexCount, ref nativeArray3, ref dstIndexCount, ref maxArea) || dstIndexCount <= dstPointCount)
						{
							num5 += -1;
							num6 = targetArea / 10f + num6;
							continue;
						}
						srcIndexCount = dstIndexCount;
						num3 = areaFactor;
						startVertexCount = num;
						goto IL_070f;
					}
				}
				flag2 = false;
				num3 = 0f;
				goto IL_09b0;
			}
			if (0 == 0)
			{
				goto IL_0a08;
			}
			goto IL_0a69;
			IL_070f:
			TransferOutput(nativeArray2, dstEdgeCount, ref outEdges, ref outEdgeCount, nativeArray3, srcIndexCount, ref outIndices, ref outIndexCount, nativeArray4, dstVertexCount, ref outVertices, ref outVertexCount);
			if (num3 != 0f)
			{
				VertexCleanupConditioner(startVertexCount, ref nativeArray3, ref dstIndexCount, ref nativeArray4, ref dstVertexCount);
			}
			int num7 = kMaxSmoothenIterations;
			if (((num7 >= smoothenIterations) ? smoothenIterations : num7) < 1)
			{
				num4 = 0f;
				flag2 = true;
			}
			else
			{
				int num8 = ((num7 >= smoothenIterations) ? smoothenIterations : num7);
				num4 = 0f;
				int num9 = num8;
				while (Smoothen.Condition(allocator, ref nativeArray6, dstPointCount, nativeArray2, dstEdgeCount, ref nativeArray4, ref dstVertexCount, ref nativeArray3, ref dstIndexCount))
				{
					TransferOutput(nativeArray2, dstEdgeCount, ref outEdges, ref outEdgeCount, nativeArray3, dstIndexCount, ref outIndices, ref outIndexCount, nativeArray4, dstVertexCount, ref outVertices, ref outVertexCount);
					if (num9 <= 1)
					{
						num4 = num9;
						break;
					}
					num4 = num9;
					num9 += -1;
				}
				if (num4 == 0f)
				{
					flag2 = true;
				}
				else
				{
					VertexCleanupConditioner(startVertexCount, ref outIndices, ref outIndexCount, ref outVertices, ref outVertexCount);
					flag2 = true;
				}
			}
			IL_09b0:
			nativeArray4.Dispose();
			nativeArray3.Dispose();
			nativeArray6.Dispose();
			nativeArray2.Dispose();
			if (flag2)
			{
				goto IL_0a69;
			}
			IL_0a08:
			if (flag)
			{
				TransferOutput(edges, edges.Length, ref outEdges, ref outEdgeCount, nativeArray, num2, ref outIndices, ref outIndexCount, nativeArray5, num, ref outVertices, ref outVertexCount);
			}
			IL_0a69:
			nativeArray5.Dispose();
			nativeArray.Dispose();
			return new global::Unity.Mathematics.float4
			{
				x = num3,
				y = num4,
				z = z,
				w = w
			};
		}
	}
}
