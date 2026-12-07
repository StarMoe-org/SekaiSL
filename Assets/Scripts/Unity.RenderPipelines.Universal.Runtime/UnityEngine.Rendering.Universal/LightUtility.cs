using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;
using UnityEngine.Rendering.Universal.UTess;
using UnityEngine.U2D;

namespace UnityEngine.Rendering.Universal
{
	internal static class LightUtility
	{
		private enum PivotType
		{
			PivotBase,
			PivotCurve,
			PivotIntersect,
			PivotSkip,
			PivotClip
		}

		[global::System.SerializableAttribute]
		internal struct LightMeshVertex
		{
			public global::UnityEngine.Vector3 position;

			public global::UnityEngine.Color color;

			public global::UnityEngine.Vector2 uv;

			public static readonly global::UnityEngine.Rendering.VertexAttributeDescriptor[] VertexLayout;

			static LightMeshVertex()
			{
				global::UnityEngine.Rendering.VertexAttributeDescriptor[] array = new global::UnityEngine.Rendering.VertexAttributeDescriptor[3];
				global::UnityEngine.Rendering.VertexAttributeDescriptor vertexAttributeDescriptor = default;
				array[0] = new global::UnityEngine.Rendering.VertexAttributeDescriptor(global::UnityEngine.Rendering.VertexAttribute.Position, global::UnityEngine.Rendering.VertexAttributeFormat.Float32, 3, 0);
				global::UnityEngine.Rendering.VertexAttributeDescriptor vertexAttributeDescriptor2 = default;
				array[1] = new global::UnityEngine.Rendering.VertexAttributeDescriptor(global::UnityEngine.Rendering.VertexAttribute.Color, global::UnityEngine.Rendering.VertexAttributeFormat.Float32, 4);
				global::UnityEngine.Rendering.VertexAttributeDescriptor vertexAttributeDescriptor3 = default;
				array[2] = new global::UnityEngine.Rendering.VertexAttributeDescriptor(global::UnityEngine.Rendering.VertexAttribute.TexCoord0, global::UnityEngine.Rendering.VertexAttributeFormat.Float32, 2);
				VertexLayout = array;
			}
		}

		public static bool CheckForChange(Light2D.LightType a, ref Light2D.LightType b)
		{
			Light2D.LightType lightType = b;
			b = a;
			return lightType != a;
		}

		public static bool CheckForChange(int a, ref int b)
		{
			int num = b;
			b = a;
			return num != a;
		}

		public static bool CheckForChange(float a, ref float b)
		{
			float num = b;
			b = a;
			return num != a;
		}

		public static bool CheckForChange(bool a, ref bool b)
		{
			bool flag = b;
			b = a;
			return flag != a;
		}

		private static bool TestPivot(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> path, int activePoint, long lastPoint)
		{
			if (path.Count > activePoint)
			{
				int num = activePoint;
				while (path[num].N <= lastPoint)
				{
					if (num + 1 < path.Count)
					{
						num++;
						continue;
					}
					return path[activePoint].N + 1L == 0L;
				}
				return true;
			}
			return path[activePoint].N + 1L == 0L;
		}

		private static global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> DegeneratePivots(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> path, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> inPath, ref int interiorStart)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>();
			IntPoint intPoint = path[0];
			IntPoint intPoint2 = path[0];
			int count = path.Count;
			uint num2;
			long num3;
			uint index;
			long num4;
			if (count < 2)
			{
				long n = intPoint.N;
				uint num = (uint)(intPoint.N & 0xFFFFFFFFL);
				long n2 = intPoint2.N;
				num2 = (uint)(intPoint2.N & 0xFFFFFFFFL);
				num3 = n2;
				index = num;
				num4 = n;
			}
			else
			{
				long n3 = intPoint.N;
				long n4 = intPoint2.N;
				uint num5 = (uint)(intPoint.N & 0xFFFFFFFFL);
				num2 = (uint)(intPoint2.N & 0xFFFFFFFFL);
				index = num5;
				num3 = n4;
				num4 = n3;
				int num6 = 1;
				while (true)
				{
					if (path[num6].N + 1L != 0L)
					{
						num4 = global::System.Math.Min(num4, path[num6].N);
						num3 = global::System.Math.Max(num3, path[num6].N);
						index = (uint)(num4 & 0xFFFFFFFFL);
						num2 = (uint)(num3 & 0xFFFFFFFFL);
					}
					count = path.Count;
					if (num6 + 1 >= count)
					{
						break;
					}
					num6++;
				}
			}
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> range;
			if (num4 >= 1L)
			{
				long num7 = 0L;
				while (true)
				{
					IntPoint intPoint3 = path[(int)index];
					list.Add(new IntPoint
					{
						N = num7,
						X = intPoint3.X,
						Y = intPoint3.Y,
						D = intPoint3.D,
						NX = intPoint3.NX,
						NY = intPoint3.NY
					});
					if (num4 == num7 + 1L)
					{
						break;
					}
					num7++;
				}
				range = path.GetRange(0, path.Count);
			}
			else
			{
				range = path.GetRange(0, count);
			}
			list.AddRange(range);
			interiorStart = list.Count;
			if (num3 + 1L < inPath.Count)
			{
				uint num8 = num2 + 1;
				long num9 = num3 + 1L;
				while (true)
				{
					IntPoint intPoint4 = inPath[(int)num8];
					list.Add(new IntPoint
					{
						N = num9,
						X = intPoint4.X,
						Y = intPoint4.Y,
						D = intPoint4.D,
						NX = intPoint4.NX,
						NY = intPoint4.NY
					});
					if (num9 + 1L >= inPath.Count)
					{
						break;
					}
					num8++;
					num9++;
				}
				return list;
			}
			return list;
		}

		private static global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> SortPivots(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> outPath, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> inPath)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>();
			IntPoint intPoint = outPath[0];
			IntPoint intPoint2 = outPath[0];
			int count = outPath.Count;
			int num;
			if (count >= 2)
			{
				long n = intPoint2.N;
				num = 0;
				long num2 = n;
				bool flag = true;
				int num3 = 1;
				while (true)
				{
					IntPoint intPoint3 = outPath[num3];
					if (flag && num2 > intPoint3.N && outPath[num3].N + 1L != 0L)
					{
						IntPoint intPoint4 = outPath[num3];
						long n2 = intPoint4.N;
						num = num3;
						num2 = n2;
						flag = false;
					}
					else if (outPath[num3].N >= num2)
					{
						IntPoint intPoint5 = outPath[num3];
						num2 = intPoint5.N;
						flag = true;
					}
					count = outPath.Count;
					if (num3 + 1 >= count)
					{
						break;
					}
					num3++;
				}
			}
			else
			{
				num = 0;
			}
			list.AddRange(outPath.GetRange(num, count - num));
			list.AddRange(outPath.GetRange(0, num));
			return list;
		}

		private static global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> FixPivots(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> outPath, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> inPath, ref int interiorStart)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list = SortPivots(outPath, inPath);
			IntPoint intPoint = list[0];
			int count = list.Count;
			if (count >= 2)
			{
				long n = intPoint.N;
				int num = 1;
				while (true)
				{
					IntPoint intPoint2 = list[num + -1];
					IntPoint intPoint3 = list[num];
					IntPoint intPoint4 = list[(num != count + -1) ? (num + 1) : 0];
					if (intPoint2.N > intPoint3.N && TestPivot(list, num, n))
					{
						long n2 = ((intPoint2.N != intPoint4.N) ? ((n + 1L < inPath.Count) ? (n + 1L) : 0L) : intPoint2.N);
						list[num] = new IntPoint
						{
							N = n2,
							X = intPoint3.X,
							Y = intPoint3.Y,
							D = 3L,
							NX = intPoint3.NX,
							NY = intPoint3.NY
						};
					}
					IntPoint intPoint5 = list[num];
					count = list.Count;
					if (num + 1 >= count)
					{
						break;
					}
					int num2 = num + 1;
					n = intPoint5.N;
					num = num2;
				}
			}
			if (count + -1 >= 2)
			{
				int num3 = 1;
				while (true)
				{
					IntPoint intPoint6 = list[num3 + -1];
					IntPoint intPoint7 = list[num3];
					IntPoint intPoint8 = list[num3 + 1];
					if (intPoint7.N - intPoint6.N > 1L)
					{
						if (intPoint7.N == intPoint8.N)
						{
							list[num3] = new IntPoint
							{
								N = intPoint7.N + -1L,
								X = intPoint7.X,
								Y = intPoint7.Y,
								D = intPoint7.D,
								NX = intPoint7.NX,
								NY = intPoint7.NY
							};
						}
						else
						{
							list.Insert(num3, new IntPoint
							{
								N = intPoint7.N + -1L,
								X = intPoint7.X,
								Y = intPoint7.Y,
								D = intPoint7.D,
								NX = intPoint7.NX,
								NY = intPoint7.NY
							});
						}
						if (num3 >= list.Count + -1)
						{
							break;
						}
					}
					else
					{
						if (num3 + 1 >= list.Count + -1)
						{
							return DegeneratePivots(list, inPath, ref interiorStart);
						}
						num3++;
					}
				}
			}
			return DegeneratePivots(list, inPath, ref interiorStart);
		}

		internal static global::System.Collections.Generic.List<global::UnityEngine.Vector2> GetOutlinePath(global::UnityEngine.Vector3[] shapePath, float offsetDistance)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector2> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Vector2>();
			if (shapePath.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					float x = shapePath[(nint)num].x;
					float y = shapePath[(nint)num].y;
					IntPoint item = default;
					long x2;
					if (x * 10000f == float.PositiveInfinity)
					{
						x2 = long.MinValue;
					}
					else
					{
						float num2 = x * 10000f;
						x2 = ((num2 != num2) ? 0L : ((!(num2 < 9.223372E+18f)) ? long.MaxValue : ((num2 > -9.223372E+18f) ? ((long)num2) : long.MinValue)));
					}
					long y2;
					if (y * 10000f == float.PositiveInfinity)
					{
						y2 = long.MinValue;
					}
					else
					{
						float num3 = y * 10000f;
						y2 = ((num3 != num3) ? 0L : ((!(num3 < 9.223372E+18f)) ? long.MaxValue : ((num3 > -9.223372E+18f) ? ((long)num3) : long.MinValue)));
					}
					item = new IntPoint(x2, y2);
					list.Add(item);
					if (num + 1L >= shapePath.Length)
					{
						break;
					}
					num++;
				}
			}
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> list3 = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>>();
			ClipperOffset clipperOffset = new ClipperOffset(24.0);
			clipperOffset.AddPath(list, JoinType.jtRound, EndType.etClosedPolygon);
			int count = list.Count;
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> solution = list3;
			clipperOffset.Execute(ref solution, offsetDistance * 10000f, count);
			if (list3.Count >= 1)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> outPath = list3[0];
				int interiorStart = 0;
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list4 = FixPivots(outPath, list, ref interiorStart);
				if (list4.Count < 1)
				{
					return list2;
				}
				int num4 = 0;
				while (true)
				{
					IntPoint intPoint = list4[num4];
					IntPoint intPoint2 = list4[num4];
					list2.Add(new global::UnityEngine.Vector2
					{
						x = (float)intPoint.X / 10000f,
						y = (float)intPoint2.Y / 10000f
					});
					if (num4 + 1 >= list4.Count)
					{
						break;
					}
					num4++;
				}
				return list2;
			}
			return list2;
		}

		private static void TransferToMesh(global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.LightUtility.LightMeshVertex> vertices, int vertexCount, global::Unity.Collections.NativeArray<ushort> indices, int indexCount, Light2D light)
		{
			global::UnityEngine.Mesh lightMesh = light.lightMesh;
			lightMesh.SetVertexBufferParams(vertexCount, LightMeshVertex.VertexLayout);
			lightMesh.SetVertexBufferData(vertices, 0, 0, vertexCount);
			lightMesh.SetIndices(indices, 0, indexCount, global::UnityEngine.MeshTopology.Triangles, 0);
			light.vertices = new LightMeshVertex[vertexCount];
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.LightUtility.LightMeshVertex>.Copy(vertices, light.vertices, vertexCount);
			light.indices = new ushort[indexCount];
			global::Unity.Collections.NativeArray<ushort>.Copy(indices, light.indices, indexCount);
		}

		public unsafe static global::UnityEngine.Bounds GenerateShapeMesh(Light2D light, global::UnityEngine.Vector3[] shapePath, float falloffDistance)
		{
			global::Unity.Collections.NativeArray<ushort> nativeArray = default;
			global::UnityEngine.Random.InitState(123456);
			int num = shapePath.Length;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2>(num, global::Unity.Collections.Allocator.Temp);
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> nativeArray3 = default;
			nativeArray3 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2>(num, global::Unity.Collections.Allocator.Temp);
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				uint num4 = 0u;
				while (true)
				{
					*(global::Unity.Mathematics.int2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.int2)) = new global::Unity.Mathematics.int2
					{
						x = ((int)((((uint)num + -1L != num2) ? (num2 * 4294967296L + 4294967296L) : 0L) & 0xFFFFFFFFL) | num3),
						y = ((int)((ulong)(((uint)num + -1L != num2) ? (num2 * 4294967296L + 4294967296L) : 0L) >> 32) | (int)num4)
					};
					if ((uint)num2 >= (uint)shapePath.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x = shapePath[(nint)num2].x;
					float y = shapePath[(nint)num2].y;
					*(global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + (num2 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)) = new global::Unity.Mathematics.float2
					{
						x = x,
						y = y
					};
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num3++;
					num4 = (uint)((ulong)(num2 + 1L) >> 32);
					num2++;
				}
			}
			global::Unity.Collections.NativeArray<int> nativeArray4 = default;
			nativeArray4 = new global::Unity.Collections.NativeArray<int>((nativeArray2.Length & 0x1FFFFFFF) << 3, global::Unity.Collections.Allocator.Temp);
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> nativeArray5 = default;
			nativeArray5 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2>((nativeArray2.Length & 0x1FFFFFFF) << 3, global::Unity.Collections.Allocator.Temp);
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2> nativeArray6 = default;
			nativeArray6 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.int2>((nativeArray2.Length & 0x1FFFFFFF) << 3, global::Unity.Collections.Allocator.Temp);
			int outVertexCount = 0;
			int outIndexCount = 0;
			int outEdgeCount = 0;
			global::Unity.Mathematics.float4 float5 = global::UnityEngine.Rendering.Universal.UTess.ModuleHandle.Tessellate(global::Unity.Collections.Allocator.Temp, nativeArray3, nativeArray2, ref nativeArray5, ref outVertexCount, ref nativeArray4, ref outIndexCount, ref nativeArray6, ref outEdgeCount);
			int num5 = shapePath.Length;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>();
			if (num5 >= 1)
			{
				IntPoint intPoint = default;
				long num6 = 0L;
				while (true)
				{
					float x2 = shapePath[(nint)num6].x;
					float y2 = shapePath[(nint)num6].y;
					int num7 = global::UnityEngine.Random.Range(-10, 10);
					int num8 = global::UnityEngine.Random.Range(-10, 10);
					long num9;
					if ((double)x2 * 10000.0 == double.PositiveInfinity)
					{
						num9 = long.MinValue;
					}
					else
					{
						double num10 = (double)x2 * 10000.0;
						num9 = ((num10 != num10) ? 0L : ((!(num10 < 9.223372036854776E+18)) ? long.MaxValue : ((num10 > -9.223372036854776E+18) ? ((long)num10) : long.MinValue)));
					}
					long x3 = num9 + num7;
					long num11;
					if ((double)y2 * 10000.0 == double.PositiveInfinity)
					{
						num11 = long.MinValue;
					}
					else
					{
						double num12 = (double)y2 * 10000.0;
						num11 = ((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue)));
					}
					intPoint = new IntPoint(x3, num11 + num8);
					list.Add(new IntPoint
					{
						N = num6,
						X = intPoint.X,
						Y = intPoint.Y,
						D = -1L,
						NX = intPoint.NX,
						NY = intPoint.NY
					});
					if ((uint)num5 == num6 + 1L)
					{
						break;
					}
					long num13 = num6 + 1L;
					intPoint = new IntPoint
					{
						N = num6,
						X = intPoint.X,
						Y = intPoint.Y,
						D = -1L,
						NX = intPoint.NX,
						NY = intPoint.NY
					};
					num6 = num13;
				}
			}
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> list2 = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>>();
			ClipperOffset clipperOffset = new ClipperOffset(24.0);
			clipperOffset.AddPath(list, JoinType.jtRound, EndType.etClosedPolygon);
			int count = list.Count;
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>> solution = list2;
			clipperOffset.Execute(ref solution, falloffDistance * 10000f, count);
			if (list2.Count >= 1)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list3 = list2[0];
				long num14;
				uint num15;
				if (list3.Count < 1)
				{
					num14 = num5;
					num15 = (uint)num5;
				}
				else
				{
					int num16 = 0;
					num14 = num5;
					num15 = (uint)num5;
					while (true)
					{
						if (list3[num16].N + 1L != 0L)
						{
							num14 = global::System.Math.Min(num14, list3[num16].N);
							num15 = (uint)(num14 & 0xFFFFFFFFL);
						}
						if (num16 + 1 >= list3.Count)
						{
							break;
						}
						num16++;
					}
				}
				int interiorStart = 0;
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> list4 = FixPivots(list3, list, ref interiorStart);
				int count2 = list4.Count;
				global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.LightUtility.LightMeshVertex> nativeArray7 = default;
				nativeArray7 = new global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.LightUtility.LightMeshVertex>(outVertexCount + num5 + count2, global::Unity.Collections.Allocator.Temp);
				nativeArray = new global::Unity.Collections.NativeArray<ushort>(outIndexCount + count2 * 6 + 6, global::Unity.Collections.Allocator.Temp);
				if (outIndexCount >= 1)
				{
					void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray);
					long num17 = 0L;
					long num18 = 0L;
					long num19 = (uint)outIndexCount;
					while (true)
					{
						*(ushort*)((byte*)unsafeBufferPointerWithoutChecks + num18 * (uint)sizeof(ushort)) = (ushort)(*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray4) + num17 * (uint)sizeof(int)) & 0xFFFF);
						if (num19 == 1L)
						{
							break;
						}
						num17++;
						num18++;
						num19 += -1L;
					}
				}
				if (outVertexCount >= 1)
				{
					long num20 = 0L;
					while (true)
					{
						float x4 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + num20 * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
						float y3 = ((global::Unity.Mathematics.float2*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray5) + num20 * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
						global::UnityEngine.Vector3 position = new global::Unity.Mathematics.float3
						{
							x = x4,
							y = y3
						};
						*(LightMeshVertex*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray7) + num20 * (uint)sizeof(LightMeshVertex)) = new LightMeshVertex
						{
							position = position,
							color = 
							{
								a = 1f
							}
						};
						if (num20 + 1L >= outVertexCount)
						{
							break;
						}
						num20++;
					}
				}
				ushort[] array = new ushort[num5];
				ushort num21;
				int num22;
				if (num5 < 1)
				{
					num21 = (ushort)(outVertexCount & 0xFFFF);
					num22 = outVertexCount;
				}
				else
				{
					long num23 = 0L;
					int num24 = 0;
					short num25 = 0;
					while (true)
					{
						float x5 = shapePath[(nint)num23].x;
						float y4 = shapePath[(nint)num23].y;
						global::UnityEngine.Vector3 position2 = new global::Unity.Mathematics.float3
						{
							x = x5,
							y = y4
						};
						*(LightMeshVertex*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray7) + (outVertexCount + num24) * (uint)sizeof(LightMeshVertex)) = new LightMeshVertex
						{
							position = position2,
							color = 
							{
								a = 1f
							}
						};
						array[(nint)num23] = (ushort)((ushort)(outVertexCount & 0xFFFF) + (ushort)num25);
						if ((uint)num5 == num23 + 1L)
						{
							break;
						}
						num23++;
						num24++;
						num25 = (short)((ushort)num25 + (ushort)1);
					}
					num21 = (ushort)((ushort)(outVertexCount & 0xFFFF) + (ushort)((ushort)num25 + (ushort)1));
					num22 = outVertexCount + (num24 + 1);
				}
				long num26 = ((list4[0].N + 1L == 0L) ? 0L : list4[0].N);
				ushort num28;
				void* unsafeBufferPointerWithoutChecks3;
				if (list4.Count >= 1)
				{
					int num27 = 0;
					num28 = num21;
					ushort num29 = num21;
					while (true)
					{
						IntPoint intPoint2 = list4[num27];
						global::UnityEngine.Vector3 position3 = new global::Unity.Mathematics.float3
						{
							x = (float)intPoint2.X / 10000f,
							y = (float)intPoint2.Y / 10000f
						};
						*(LightMeshVertex*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray7) + num22 * (uint)sizeof(LightMeshVertex)) = new LightMeshVertex
						{
							position = position3,
							color = 
							{
								a = ((interiorStart <= num27) ? 1f : 0f)
							}
						};
						int num30;
						if (num26 == ((intPoint2.N + 1L != 0L) ? intPoint2.N : 0L))
						{
							num30 = outIndexCount + 1;
						}
						else
						{
							ushort num31 = array[(nint)num26];
							void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray);
							*(ushort*)((byte*)unsafeBufferPointerWithoutChecks2 + (outIndexCount & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = num31;
							ushort num32 = array[(nint)((intPoint2.N + 1L != 0L) ? intPoint2.N : 0L)];
							*(ushort*)((byte*)unsafeBufferPointerWithoutChecks2 + ((outIndexCount + 1) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = num32;
							*(ushort*)((byte*)unsafeBufferPointerWithoutChecks2 + ((outIndexCount + 2) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = num28;
							num30 = outIndexCount + 4;
							outIndexCount += 3;
						}
						unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray);
						ushort num33 = array[(nint)num26];
						*(ushort*)((byte*)unsafeBufferPointerWithoutChecks3 + (outIndexCount & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = num33;
						*(ushort*)((byte*)unsafeBufferPointerWithoutChecks3 + (num30 & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = num29;
						*(ushort*)((byte*)unsafeBufferPointerWithoutChecks3 + ((outIndexCount + 2) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = num28;
						if (num27 + 1 >= list4.Count)
						{
							break;
						}
						int num34 = num27 + 1;
						int num35 = num22 + 1;
						long num36 = ((intPoint2.N + 1L != 0L) ? intPoint2.N : 0L);
						int num37 = outIndexCount + 3;
						ushort num38 = (ushort)(num28 + (ushort)1);
						num29 = num28;
						num28 = num38;
						outIndexCount = num37;
						num26 = num36;
						num22 = num35;
						num27 = num34;
					}
					*(ushort*)((byte*)unsafeBufferPointerWithoutChecks3 + ((outIndexCount + 3) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = num21;
					outIndexCount += 3;
					num22++;
				}
				else
				{
					unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray);
					*(ushort*)((byte*)unsafeBufferPointerWithoutChecks3 + (outIndexCount & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = num21;
					num28 = num21;
				}
				int num39 = array.Length;
				ushort num40 = array[(nint)num14];
				*(ushort*)((byte*)unsafeBufferPointerWithoutChecks3 + ((outIndexCount + 1) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = num40;
				global::Unity.Collections.NativeArray<ushort> referenceHolder = default;
				ref global::Unity.Collections.NativeArray<ushort> reference = ref referenceHolder;
				global::Unity.Collections.NativeArray<ushort> reference2Holder = default;
				ref global::Unity.Collections.NativeArray<ushort> reference2 = ref reference2Holder;
				ushort num43;
				if (num14 != 0L)
				{
					ushort num41 = num28;
					ushort num42 = num28;
					reference = ref *(global::Unity.Collections.NativeArray<ushort>*)null;
					reference2 = ref nativeArray;
					num21 = num42;
					num43 = num41;
				}
				else
				{
					num43 = array[num5 + -1];
					nuint num44 = 0u;
					reference = ref nativeArray;
					reference2 = ref *(global::Unity.Collections.NativeArray<ushort>*)num44;
				}
				*(ushort*)((byte*)unsafeBufferPointerWithoutChecks3 + ((outIndexCount + 2) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = num43;
				*(ushort*)((byte*)unsafeBufferPointerWithoutChecks3 + ((outIndexCount + 3) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = num21;
				ushort num46;
				if (num14 != 0L)
				{
					ushort num45 = array[(nint)num14];
					*(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(reference2) + ((outIndexCount + 4) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = num45;
					if ((uint)((int)num15 + -1) >= (uint)num39)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num46 = array[(nint)(((num14 & 0x7FFFFFFFFFFFFFFFL) + long.MaxValue) & 0x7FFFFFFFFFFFFFFFL)];
				}
				else
				{
					*(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(reference) + ((outIndexCount + 4) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = num28;
					num46 = array[num5 + -1];
					ushort num47 = *(ushort*)((byte*)unsafeBufferPointerWithoutChecks3 + ((outIndexCount + 4) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort));
					int num48;
					if (global::System.Math.Abs(((LightMeshVertex*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray7) + (long)num46 * (long)(uint)sizeof(LightMeshVertex)))->position.x - ((LightMeshVertex*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray7) + (long)num47 * (long)(uint)sizeof(LightMeshVertex)))->position.x) > 0.001f)
					{
						num48 = 1;
					}
					else
					{
						ushort num49 = *(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + ((outIndexCount + 4) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort));
						num48 = ((global::System.Math.Abs(((LightMeshVertex*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray7) + (long)num46 * (long)(uint)sizeof(LightMeshVertex)))->position.y - ((LightMeshVertex*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray7) + (long)num49 * (long)(uint)sizeof(LightMeshVertex)))->position.y) > 0.001f) ? 1 : 0) & 1;
					}
					ushort num50 = *(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + ((outIndexCount + 3) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort));
					int num51;
					if (global::System.Math.Abs(((LightMeshVertex*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray7) + (long)num46 * (long)(uint)sizeof(LightMeshVertex)))->position.x - ((LightMeshVertex*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray7) + (long)num50 * (long)(uint)sizeof(LightMeshVertex)))->position.x) > 0.001f)
					{
						num51 = 0;
					}
					else
					{
						ushort num52 = *(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + ((outIndexCount + 3) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort));
						num51 = ((!(global::System.Math.Abs(((LightMeshVertex*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray7) + (long)num46 * (long)(uint)sizeof(LightMeshVertex)))->position.y - ((LightMeshVertex*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray7) + (long)num52 * (long)(uint)sizeof(LightMeshVertex)))->position.y) > 0.001f)) ? 1 : 0) & 1;
					}
					if (num48 == 0 || num51 != 0)
					{
						num46 = (ushort)((ushort)((ushort)((ushort)(interiorStart & 0xFFFF) + (ushort)(num5 & 0xFFFF)) + (ushort)(outVertexCount & 0xFFFF)) + (ushort)ushort.MaxValue);
					}
					unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray);
				}
				*(ushort*)((byte*)unsafeBufferPointerWithoutChecks3 + ((outIndexCount + 5) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = num46;
				TransferToMesh(nativeArray7, num22, nativeArray, outIndexCount + 6, light);
			}
			return light.lightMesh.GetSubMesh(0).bounds;
		}

		public unsafe static global::UnityEngine.Bounds GenerateParametricMesh(Light2D light, float radius, float falloffDistance, float angle, int sides)
		{
			float num;
			long num2;
			int num3;
			float num4;
			if (sides > 2)
			{
				if (sides == 4)
				{
					num = radius;
					num2 = 4L;
					num3 = 4;
					num4 = (float)3.141592653589793 / 4f;
				}
				else
				{
					num2 = (uint)sides;
					num3 = sides;
					num4 = (float)3.141592653589793 / 2f;
					num = radius;
				}
			}
			else
			{
				num = radius * 0.70710677f;
				num2 = 4L;
				num3 = 4;
				num4 = (float)3.141592653589793 / 4f;
			}
			int length = ((int)(num2 & 0x7FFFFFFFL) << 1) | 1;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.LightUtility.LightMeshVertex> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.LightUtility.LightMeshVertex>(length, global::Unity.Collections.Allocator.Temp);
			global::Unity.Collections.NativeArray<ushort> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<ushort>(num3 * 9, global::Unity.Collections.Allocator.Temp);
			global::UnityEngine.Mesh lightMesh = light.lightMesh;
			global::UnityEngine.Vector3 position = global::Unity.Mathematics.float3.zero;
			*(LightMeshVertex*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (((num2 & 0x7FFFL) * 2L) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(LightMeshVertex)) = new LightMeshVertex
			{
				position = position,
				color = 
				{
					a = 1f
				}
			};
			int num5 = 0;
			int num6 = 0;
			short num7 = 0;
			long num8 = 0L;
			float num9 = float.MaxValue;
			float num10 = float.MaxValue;
			float num11 = 0f;
			float num12 = float.MinValue;
			float num13 = float.MinValue;
			float num14 = 0f;
			double num16;
			double num17;
			int num15;
			while (true)
			{
				num15 = (int)(num2 & 0x7FFFFFFFL) << 1;
				num16 = global::ReSekai.Decompiler.NativeImports.cos(angle * ((float)3.141592653589793 / 180f) + num4 + (float)3.141592653589793 * 2f / (float)num3 * (float)(num5 + 1));
				num17 = global::ReSekai.Decompiler.NativeImports.sin(angle * ((float)3.141592653589793 / 180f) + num4 + (float)3.141592653589793 * 2f / (float)num3 * (float)(num5 + 1));
				global::UnityEngine.Vector3 position2 = new global::Unity.Mathematics.float3
				{
					x = num * (float)num16,
					y = num * (float)num17,
					z = num * 0f
				};
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray);
				int num18 = num5 * 2 + 2;
				int num19 = num5 * 2 + 2;
				int num20 = num15;
				int num21 = num19;
				*(LightMeshVertex*)((byte*)unsafeBufferPointerWithoutChecks + (num18 - num20 switch
				{
					0 => 0, 
					-1 => -num21, 
					_ => num21 / num20, 
				} * num15) * (uint)sizeof(LightMeshVertex)) = new LightMeshVertex
				{
					position = position2,
					color = 
					{
						r = (float)num16,
						g = (float)num17
					}
				};
				global::UnityEngine.Vector3 position3 = new global::Unity.Mathematics.float3
				{
					x = num * (float)num16,
					y = num * (float)num17,
					z = num * 0f
				};
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray);
				int num22 = num5 * 2 + 2;
				int num23 = num5 * 2 + 2;
				int num24 = num15;
				int num25 = num23;
				*(LightMeshVertex*)((byte*)unsafeBufferPointerWithoutChecks2 + (num22 - num24 switch
				{
					0 => 0, 
					-1 => -num25, 
					_ => num25 / num24, 
				} * num15 + 1) * (uint)sizeof(LightMeshVertex)) = new LightMeshVertex
				{
					position = position3,
					color = 
					{
						a = 1f
					}
				};
				byte* num26 = (byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (num6 & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort);
				ushort num27 = (ushort)((ushort)((ushort)num7 * (ushort)2) + (ushort)2);
				int num28 = num5 * 2 + 2;
				int num29 = num15;
				int num30 = num28;
				*(ushort*)num26 = (ushort)((ushort)(num27 - (ushort)((ushort)((num29 switch
				{
					0 => 0, 
					-1 => -num30, 
					_ => num30 / num29, 
				}) & 0xFFFF) * (ushort)((ushort)(num2 & 0x7FFFL) << (1 & 0xF)))) + (ushort)1);
				*(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + ((num6 + 1) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = (ushort)((ushort)1 | (ushort)((ushort)(num8 & 0x7FFFL) << (1 & 0xF)));
				*(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + ((num6 + 2) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = (ushort)((ushort)(num2 & 0x7FFFL) << (1 & 0xF));
				byte* num31 = (byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + ((num6 + 3) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort);
				ushort num32 = (ushort)((ushort)((ushort)num7 * (ushort)2) + (ushort)2);
				int num33 = num5 * 2 + 2;
				int num34 = num15;
				int num35 = num33;
				*(ushort*)num31 = (ushort)(num32 - (ushort)((ushort)((num34 switch
				{
					0 => 0, 
					-1 => -num35, 
					_ => num35 / num34, 
				}) & 0xFFFF) * (ushort)((ushort)(num2 & 0x7FFFL) << (1 & 0xF))));
				*(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + ((num6 + 4) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = (ushort)((ushort)num7 * (ushort)2);
				*(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + ((num6 + 5) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = (ushort)((ushort)1 | (ushort)((ushort)(num8 & 0x7FFFL) << (1 & 0xF)));
				byte* num36 = (byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + ((num6 + 6) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort);
				ushort num37 = (ushort)((ushort)((ushort)num7 * (ushort)2) + (ushort)2);
				int num38 = num5 * 2 + 2;
				int num39 = num15;
				int num40 = num38;
				*(ushort*)num36 = (ushort)((ushort)(num37 - (ushort)((ushort)((num39 switch
				{
					0 => 0, 
					-1 => -num40, 
					_ => num40 / num39, 
				}) & 0xFFFF) * (ushort)((ushort)(num2 & 0x7FFFL) << (1 & 0xF)))) + (ushort)1);
				byte* num41 = (byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + ((num6 + 7) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort);
				ushort num42 = (ushort)((ushort)((ushort)num7 * (ushort)2) + (ushort)2);
				int num43 = num5 * 2 + 2;
				int num44 = num15;
				int num45 = num43;
				*(ushort*)num41 = (ushort)(num42 - (ushort)((ushort)((num44 switch
				{
					0 => 0, 
					-1 => -num45, 
					_ => num45 / num44, 
				}) & 0xFFFF) * (ushort)((ushort)(num2 & 0x7FFFL) << (1 & 0xF))));
				*(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + ((num6 + 8) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort)) = (ushort)((ushort)1 | (ushort)((ushort)(num8 & 0x7FFFL) << (1 & 0xF)));
				if ((uint)num3 == num8 + 1L)
				{
					break;
				}
				int num46 = num5 + 1;
				int num47 = num6 + 9;
				short num48 = (short)((ushort)num7 + (ushort)1);
				long num49 = num8 + 1L;
				float num50 = ((!((num9 < num * (float)num16 + (float)num16 * falloffDistance) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num * (float)num16 + (float)num16 * falloffDistance) & 0x7FFFFFFF) > 2139095040u))) ? (num * (float)num16 + (float)num16 * falloffDistance) : num9);
				float num51 = ((!((num10 < num * (float)num17 + (float)num17 * falloffDistance) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num * (float)num17 + (float)num17 * falloffDistance) & 0x7FFFFFFF) > 2139095040u))) ? (num * (float)num17 + (float)num17 * falloffDistance) : num10);
				float num52 = ((!(((uint)(global::System.BitConverter.SingleToInt32Bits(falloffDistance * 0f + num * 0f) & 0x7FFFFFFF) > 2139095040u) | (num11 < falloffDistance * 0f + num * 0f))) ? (falloffDistance * 0f + num * 0f) : num11);
				float num53 = ((!((num12 > num * (float)num16 + (float)num16 * falloffDistance) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num * (float)num16 + (float)num16 * falloffDistance) & 0x7FFFFFFF) > 2139095040u))) ? (num * (float)num16 + (float)num16 * falloffDistance) : num12);
				float num54 = ((!((num13 > num * (float)num17 + (float)num17 * falloffDistance) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num * (float)num17 + (float)num17 * falloffDistance) & 0x7FFFFFFF) > 2139095040u))) ? (num * (float)num17 + (float)num17 * falloffDistance) : num13);
				num14 = ((!(((uint)(global::System.BitConverter.SingleToInt32Bits(falloffDistance * 0f + num * 0f) & 0x7FFFFFFF) > 2139095040u) | (num14 > falloffDistance * 0f + num * 0f))) ? (falloffDistance * 0f + num * 0f) : num14);
				num13 = num54;
				num12 = num53;
				num11 = num52;
				num10 = num51;
				num9 = num50;
				num8 = num49;
				num7 = num48;
				num6 = num47;
				num5 = num46;
			}
			num15 |= 1;
			lightMesh.SetVertexBufferParams(num15, LightMeshVertex.VertexLayout);
			lightMesh.SetVertexBufferData(nativeArray, 0, 0, num15);
			lightMesh.SetIndices(nativeArray2, global::UnityEngine.MeshTopology.Triangles, 0, calculateBounds: false);
			light.vertices = new LightMeshVertex[num15];
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.LightUtility.LightMeshVertex>.Copy(nativeArray, light.vertices, num15);
			light.indices = new ushort[num3 * 9];
			global::Unity.Collections.NativeArray<ushort>.Copy(nativeArray2, light.indices, num3 * 9);
			global::UnityEngine.Vector3 vector = new global::Unity.Mathematics.float3
			{
				x = ((!((num9 < num * (float)num16 + (float)num16 * falloffDistance) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num * (float)num16 + (float)num16 * falloffDistance) & 0x7FFFFFFF) > 2139095040u))) ? (num * (float)num16 + (float)num16 * falloffDistance) : num9),
				y = ((!((num10 < num * (float)num17 + (float)num17 * falloffDistance) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num * (float)num17 + (float)num17 * falloffDistance) & 0x7FFFFFFF) > 2139095040u))) ? (num * (float)num17 + (float)num17 * falloffDistance) : num10),
				z = ((!(((uint)(global::System.BitConverter.SingleToInt32Bits(falloffDistance * 0f + num * 0f) & 0x7FFFFFFF) > 2139095040u) | (num11 < falloffDistance * 0f + num * 0f))) ? (falloffDistance * 0f + num * 0f) : num11)
			};
			global::UnityEngine.Vector3 vector2 = new global::Unity.Mathematics.float3
			{
				x = ((!((num12 > num * (float)num16 + (float)num16 * falloffDistance) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num * (float)num16 + (float)num16 * falloffDistance) & 0x7FFFFFFF) > 2139095040u))) ? (num * (float)num16 + (float)num16 * falloffDistance) : num12),
				y = ((!((num13 > num * (float)num17 + (float)num17 * falloffDistance) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num * (float)num17 + (float)num17 * falloffDistance) & 0x7FFFFFFF) > 2139095040u))) ? (num * (float)num17 + (float)num17 * falloffDistance) : num13),
				z = ((!(((uint)(global::System.BitConverter.SingleToInt32Bits(falloffDistance * 0f + num * 0f) & 0x7FFFFFFF) > 2139095040u) | (num14 > falloffDistance * 0f + num * 0f))) ? (falloffDistance * 0f + num * 0f) : num14)
			};
			return new global::UnityEngine.Bounds
			{
				center = new global::UnityEngine.Vector3
				{
					x = vector.x + (0f - vector.x) * 0.5f - (0f - vector.x) * 0.5f + (vector2.x - (vector.x + (0f - vector.x) * 0.5f - (0f - vector.x) * 0.5f)) * 0.5f,
					y = vector.y + (0f - vector.y) * 0.5f - (0f - vector.y) * 0.5f + (vector2.y - (vector.y + (0f - vector.y) * 0.5f - (0f - vector.y) * 0.5f)) * 0.5f,
					z = vector.z + (0f - vector.z) * 0.5f - (0f - vector.z) * 0.5f + (vector2.z - (vector.z + (0f - vector.z) * 0.5f - (0f - vector.z) * 0.5f)) * 0.5f
				},
				extents = new global::UnityEngine.Vector3
				{
					x = (vector2.x - (vector.x + (0f - vector.x) * 0.5f - (0f - vector.x) * 0.5f)) * 0.5f,
					y = (vector2.y - (vector.y + (0f - vector.y) * 0.5f - (0f - vector.y) * 0.5f)) * 0.5f,
					z = (vector2.z - (vector.z + (0f - vector.z) * 0.5f - (0f - vector.z) * 0.5f)) * 0.5f
				}
			};
		}

		public unsafe static global::UnityEngine.Bounds GenerateSpriteMesh(Light2D light, global::UnityEngine.Sprite sprite)
		{
			global::UnityEngine.Mesh lightMesh = light.lightMesh;
			if (sprite == null)
			{
				lightMesh.Clear();
				float x = global::UnityEngine.Vector3.zero.x;
				float y = global::UnityEngine.Vector3.zero.y;
				global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
				float z = global::UnityEngine.Vector3.zero.z;
				return new global::UnityEngine.Bounds
				{
					center = zero,
					extents = new global::UnityEngine.Vector3
					{
						x = x * 0.5f,
						y = y * 0.5f,
						z = z * 0.5f
					}
				};
			}
			global::UnityEngine.Vector2[] uv = sprite.uv;
			global::Unity.Collections.NativeSlice<global::UnityEngine.Vector3> vertexAttribute = sprite.GetVertexAttribute<global::UnityEngine.Vector3>(global::UnityEngine.Rendering.VertexAttribute.Position);
			global::Unity.Collections.NativeSlice<global::UnityEngine.Vector2> vertexAttribute2 = sprite.GetVertexAttribute<global::UnityEngine.Vector2>(global::UnityEngine.Rendering.VertexAttribute.TexCoord0);
			global::Unity.Collections.NativeArray<ushort> indices = sprite.GetIndices();
			global::UnityEngine.Bounds bounds = sprite.bounds;
			global::UnityEngine.Bounds bounds2 = sprite.bounds;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.LightUtility.LightMeshVertex> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.LightUtility.LightMeshVertex>(indices.Length, global::Unity.Collections.Allocator.Temp);
			if (vertexAttribute.Length >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					global::UnityEngine.Vector3 vector = vertexAttribute[num];
					global::UnityEngine.Vector3 vector2 = vertexAttribute[num];
					global::UnityEngine.Vector2 uv2 = vertexAttribute2[num];
					*(LightMeshVertex*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num2 * (uint)sizeof(LightMeshVertex)) = new LightMeshVertex
					{
						position = 
						{
							x = vector.x,
							y = vector2.y
						},
						color = 
						{
							a = 1f
						},
						uv = uv2
					};
					if (num2 + 1L >= vertexAttribute.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			lightMesh.SetVertexBufferParams(attributes: LightMeshVertex.VertexLayout, vertexCount: nativeArray.Length);
			lightMesh.SetVertexBufferData(nativeArray, 0, 0, nativeArray.Length);
			lightMesh.SetIndices(indices, global::UnityEngine.MeshTopology.Triangles, 0);
			light.vertices = new LightMeshVertex[nativeArray.Length];
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.Universal.LightUtility.LightMeshVertex>.Copy(nativeArray, light.vertices, nativeArray.Length);
			light.indices = new ushort[indices.Length];
			global::Unity.Collections.NativeArray<ushort>.Copy(indices, light.indices, indices.Length);
			return lightMesh.GetSubMesh(0).bounds;
		}

		public static int GetShapePathHash(global::UnityEngine.Vector3[] path)
		{
			if (path != null)
			{
				int num = path.Length;
				if (num < 1)
				{
					return -2128831035;
				}
				long num2 = 0L;
				uint num3 = (uint)num;
				int num4 = -2128831035;
				int num5;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x = path[(nint)num2].x;
					float y = path[(nint)num2].y;
					float z = path[(nint)num2].z;
					num5 = x.GetHashCode() ^ (num4 * 16777619) ^ ((y.GetHashCode() & 0x3FFFFFFF) << 2) ^ ((int)((uint)z.GetHashCode() >> 2 << 2) >> 2);
					int num6 = path.Length;
					if (num2 + 1L >= num6)
					{
						break;
					}
					num2++;
					num3 = (uint)num6;
					num4 = num5;
				}
				return num5;
			}
			return 0;
		}
	}
}
