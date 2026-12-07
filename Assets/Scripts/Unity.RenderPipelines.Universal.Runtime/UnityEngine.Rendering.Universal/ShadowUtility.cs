using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine.Rendering.Universal.LibTessDotNet;

namespace UnityEngine.Rendering.Universal
{
	internal class ShadowUtility
	{
		internal struct Edge : global::System.IComparable<global::UnityEngine.Rendering.Universal.ShadowUtility.Edge>
		{
			public int vertexIndex0;

			public int vertexIndex1;

			public global::UnityEngine.Vector4 tangent;

			internal bool compareReversed;

			public void AssignVertexIndices(int vi0, int vi1)
			{
				vertexIndex0 = vi0;
				vertexIndex1 = vi1;
				compareReversed = vi0 > vi1;
			}

			public unsafe int Compare(Edge a, Edge b)
			{
				bool flag = a.compareReversed;
				bool flag2 = b.compareReversed;
				int result;
				fixed (int* ptr = &System.Runtime.CompilerServices.Unsafe.AsRef<int>(&a.vertexIndex0))
				{
					int num = ptr[flag ? 1u : 0u];
					int num2 = ((!flag) ? a.vertexIndex1 : a.vertexIndex0);
					fixed (int* ptr2 = &System.Runtime.CompilerServices.Unsafe.AsRef<int>(&b.vertexIndex0))
					{
						int num3 = ptr2[flag2 ? 1u : 0u];
						int num4 = ((!flag2) ? b.vertexIndex1 : b.vertexIndex0);
						result = ((num != num3) ? (num - num3) : (num2 - num4));
					}
				}
				return result;
			}

			public int CompareTo(Edge edgeToCompare)
			{
				bool flag = compareReversed;
				int num = vertexIndex0;
				int num2 = vertexIndex1;
				return ((flag ? num2 : num) != (edgeToCompare.compareReversed ? edgeToCompare.vertexIndex1 : edgeToCompare.vertexIndex0)) ? ((flag ? num2 : num) - (edgeToCompare.compareReversed ? edgeToCompare.vertexIndex1 : edgeToCompare.vertexIndex0)) : ((flag ? num : num2) - (edgeToCompare.compareReversed ? edgeToCompare.vertexIndex0 : edgeToCompare.vertexIndex1));
			}
		}

		private static Edge CreateEdge(int triangleIndexA, int triangleIndexB, global::System.Collections.Generic.List<global::UnityEngine.Vector3> vertices, global::System.Collections.Generic.List<int> triangles)
		{
			int num = triangles[triangleIndexA];
			int num2 = triangles[triangleIndexB];
			global::UnityEngine.Vector3 vector = vertices[num];
			global::UnityEngine.Vector3 vector2 = vertices[num2];
			float num5;
			float num6;
			float num7;
			if ((float)global::System.Math.Sqrt((vector2.x - vector.x) * (vector2.x - vector.x) + (vector2.y - vector.y) * (vector2.y - vector.y) + 0f) > 1E-05f)
			{
				float num3 = (vector2.y - vector.y) / (float)global::System.Math.Sqrt((vector2.x - vector.x) * (vector2.x - vector.x) + (vector2.y - vector.y) * (vector2.y - vector.y) + 0f);
				float num4 = 0f / (float)global::System.Math.Sqrt((vector2.x - vector.x) * (vector2.x - vector.x) + (vector2.y - vector.y) * (vector2.y - vector.y) + 0f);
				num5 = (vector2.x - vector.x) / (float)global::System.Math.Sqrt((vector2.x - vector.x) * (vector2.x - vector.x) + (vector2.y - vector.y) * (vector2.y - vector.y) + 0f);
				num6 = num4;
				num7 = num3;
			}
			else
			{
				num5 = global::UnityEngine.Vector3.zero.x;
				num7 = global::UnityEngine.Vector3.zero.y;
				num6 = global::UnityEngine.Vector3.zero.z;
			}
			float x = global::UnityEngine.Vector3.forward.x;
			float y = global::UnityEngine.Vector3.forward.y;
			float z = global::UnityEngine.Vector3.forward.z;
			return new Edge
			{
				vertexIndex0 = num,
				vertexIndex1 = num2,
				tangent = 
				{
					x = num7 * z - num6 * y,
					y = num6 * x - num5 * z,
					z = num5 * y - num7 * x
				},
				compareReversed = (num > num2)
			};
		}

		private static void PopulateEdgeArray(global::System.Collections.Generic.List<global::UnityEngine.Vector3> vertices, global::System.Collections.Generic.List<int> triangles, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowUtility.Edge> edges)
		{
			if (triangles.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				edges.Add(CreateEdge(num, num + 1, vertices, triangles));
				edges.Add(CreateEdge(num + 1, num + 2, vertices, triangles));
				edges.Add(CreateEdge(num + 2, num, vertices, triangles));
				if (num + 3 >= triangles.Count)
				{
					break;
				}
				num += 3;
			}
		}

		private static bool IsOutsideEdge(int edgeIndex, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowUtility.Edge> edgesToProcess)
		{
			int count = edgesToProcess.Count;
			Edge edge = edgesToProcess[edgeIndex];
			if (edgeIndex + -1 >= 0)
			{
				Edge edge2 = edgesToProcess[edgeIndex + -1];
				if ((((edge.compareReversed ? edge.vertexIndex1 : edge.vertexIndex0) != (edge2.compareReversed ? edge2.vertexIndex1 : edge2.vertexIndex0)) ? ((edge.compareReversed ? edge.vertexIndex1 : edge.vertexIndex0) - (edge2.compareReversed ? edge2.vertexIndex1 : edge2.vertexIndex0)) : ((edge.compareReversed ? edge.vertexIndex0 : edge.vertexIndex1) - (edge2.compareReversed ? edge2.vertexIndex0 : edge2.vertexIndex1))) == 0)
				{
					return false;
				}
			}
			if (edgeIndex + 1 < count)
			{
				Edge edge3 = edgesToProcess[edgeIndex + 1];
				return (((edge.compareReversed ? edge.vertexIndex1 : edge.vertexIndex0) != (edge3.compareReversed ? edge3.vertexIndex1 : edge3.vertexIndex0)) ? ((edge.compareReversed ? edge.vertexIndex1 : edge.vertexIndex0) - (edge3.compareReversed ? edge3.vertexIndex1 : edge3.vertexIndex0)) : ((edge.compareReversed ? edge.vertexIndex0 : edge.vertexIndex1) - (edge3.compareReversed ? edge3.vertexIndex0 : edge3.vertexIndex1))) != 0;
			}
			return true;
		}

		private static void SortEdges(global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowUtility.Edge> edgesToProcess)
		{
			edgesToProcess.Sort();
		}

		private static void CreateShadowTriangles(global::System.Collections.Generic.List<global::UnityEngine.Vector3> vertices, global::System.Collections.Generic.List<global::UnityEngine.Color> colors, global::System.Collections.Generic.List<int> triangles, global::System.Collections.Generic.List<global::UnityEngine.Vector4> tangents, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowUtility.Edge> edges)
		{
			if (edges.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				if (IsOutsideEdge(num, edges))
				{
					Edge edge = edges[num];
					tangents[edge.vertexIndex1] = new global::UnityEngine.Vector4
					{
						x = -edge.tangent.x,
						y = -edge.tangent.y,
						z = -edge.tangent.z,
						w = -edge.tangent.w
					};
					int count = vertices.Count;
					vertices.Add(vertices[edge.vertexIndex0]);
					colors.Add(colors[edge.vertexIndex0]);
					tangents.Add(new global::UnityEngine.Vector4
					{
						x = -edge.tangent.x,
						y = -edge.tangent.y,
						z = -edge.tangent.z,
						w = -edge.tangent.w
					});
					triangles.Add(edge.vertexIndex0);
					triangles.Add(count);
					triangles.Add(edge.vertexIndex1);
				}
				if (num + 1 >= edges.Count)
				{
					break;
				}
				num++;
			}
		}

		private static object InterpCustomVertexData(global::UnityEngine.Rendering.Universal.LibTessDotNet.Vec3 position, object[] data, float[] weights)
		{
			return data[0];
		}

		private static void InitializeTangents(int tangentsToAdd, global::System.Collections.Generic.List<global::UnityEngine.Vector4> tangents)
		{
			if (tangentsToAdd < 1)
			{
				return;
			}
			int num = tangentsToAdd;
			while (true)
			{
				tangents.Add(global::UnityEngine.Vector4.zero);
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		internal static global::UnityEngine.Bounds CalculateLocalBounds(global::UnityEngine.Vector3[] inVertices)
		{
			if (inVertices.Length != 0)
			{
				global::UnityEngine.Vector2 positiveInfinity = global::UnityEngine.Vector2.positiveInfinity;
				int num = inVertices.Length;
				global::UnityEngine.Vector2 negativeInfinity = global::UnityEngine.Vector2.negativeInfinity;
				float y2;
				float num2;
				float num3;
				float num4;
				if (num < 1)
				{
					float x = positiveInfinity.x;
					float x2 = negativeInfinity.x;
					float y = positiveInfinity.y;
					y2 = negativeInfinity.y;
					num2 = y;
					num3 = x2;
					num4 = x;
					return new global::UnityEngine.Bounds
					{
						center = new global::UnityEngine.Vector3
						{
							x = num4 + (num3 * 0.5f + (num3 * 0.5f + 0f) - num4) * 0.5f,
							y = num2 + (y2 * 0.5f + (y2 * 0.5f + 0f) - num2) * 0.5f
						},
						extents = new global::UnityEngine.Vector3
						{
							x = (num3 * 0.5f + (num3 * 0.5f + 0f) - num4) * 0.5f,
							y = (y2 * 0.5f + (y2 * 0.5f + 0f) - num2) * 0.5f
						}
					};
				}
				ulong num5 = (uint)num;
				int num6 = global::System.BitConverter.SingleToInt32Bits(positiveInfinity.x);
				int num7 = global::System.BitConverter.SingleToInt32Bits(negativeInfinity.x);
				int num8 = global::System.BitConverter.SingleToInt32Bits(positiveInfinity.y);
				int num9 = global::System.BitConverter.SingleToInt32Bits(negativeInfinity.y);
				int num10 = num8;
				int num11 = num7;
				int num12 = num6;
				long num13 = (long)num5;
				long num14 = 0L;
				float x3;
				float y3;
				while (true)
				{
					x3 = inVertices[(nint)num14].x;
					y3 = inVertices[(nint)num14].y;
					if (num13 == 1L)
					{
						break;
					}
					long num15 = num14 + 1L;
					long num16 = num13 + -1L;
					int num17 = num12 ^ ((num12 ^ global::System.BitConverter.SingleToInt32Bits(x3)) & ~((x3 > global::System.BitConverter.Int32BitsToSingle(num12)) ? (-1) : 0));
					int num18 = num11 ^ ((num11 ^ global::System.BitConverter.SingleToInt32Bits(x3)) & ~((global::System.BitConverter.Int32BitsToSingle(num11) > x3) ? (-1) : 0));
					int num19 = num10 ^ ((num10 ^ global::System.BitConverter.SingleToInt32Bits(y3)) & ~((y3 > global::System.BitConverter.Int32BitsToSingle(num10)) ? (-1) : 0));
					num9 ^= (num9 ^ global::System.BitConverter.SingleToInt32Bits(y3)) & ~((global::System.BitConverter.Int32BitsToSingle(num9) > y3) ? (-1) : 0);
					num10 = num19;
					num11 = num18;
					num12 = num17;
					num13 = num16;
					num14 = num15;
				}
				float num20 = global::System.BitConverter.Int32BitsToSingle(num12 ^ ((num12 ^ global::System.BitConverter.SingleToInt32Bits(x3)) & ~((x3 > global::System.BitConverter.Int32BitsToSingle(num12)) ? (-1) : 0)));
				float num21 = global::System.BitConverter.Int32BitsToSingle(num11 ^ ((num11 ^ global::System.BitConverter.SingleToInt32Bits(x3)) & ~((global::System.BitConverter.Int32BitsToSingle(num11) > x3) ? (-1) : 0)));
				float num22 = global::System.BitConverter.Int32BitsToSingle(num10 ^ ((num10 ^ global::System.BitConverter.SingleToInt32Bits(y3)) & ~((y3 > global::System.BitConverter.Int32BitsToSingle(num10)) ? (-1) : 0)));
				y2 = global::System.BitConverter.Int32BitsToSingle(num9 ^ ((num9 ^ global::System.BitConverter.SingleToInt32Bits(y3)) & ~((global::System.BitConverter.Int32BitsToSingle(num9) > y3) ? (-1) : 0)));
				num2 = num22;
				num3 = num21;
				num4 = num20;
				return new global::UnityEngine.Bounds
				{
					center = new global::UnityEngine.Vector3
					{
						x = num4 + (num3 * 0.5f + (num3 * 0.5f + 0f) - num4) * 0.5f,
						y = num2 + (y2 * 0.5f + (y2 * 0.5f + 0f) - num2) * 0.5f
					},
					extents = new global::UnityEngine.Vector3
					{
						x = (num3 * 0.5f + (num3 * 0.5f + 0f) - num4) * 0.5f,
						y = (y2 * 0.5f + (y2 * 0.5f + 0f) - num2) * 0.5f
					}
				};
			}
			float x4 = global::UnityEngine.Vector3.zero.x;
			float y4 = global::UnityEngine.Vector3.zero.y;
			float z = global::UnityEngine.Vector3.zero.z;
			return new global::UnityEngine.Bounds
			{
				center = new global::UnityEngine.Vector3
				{
					x = x4,
					y = y4,
					z = z
				},
				extents = new global::UnityEngine.Vector3
				{
					x = x4 * 0.5f,
					y = y4 * 0.5f,
					z = z * 0.5f
				}
			};
		}

		public static global::UnityEngine.Bounds GenerateShadowMesh(global::UnityEngine.Mesh mesh, global::UnityEngine.Vector3[] shapePath)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector4> list3 = new global::System.Collections.Generic.List<global::UnityEngine.Vector4>();
			global::System.Collections.Generic.List<global::UnityEngine.Color> list4 = new global::System.Collections.Generic.List<global::UnityEngine.Color>();
			int num = shapePath.Length;
			global::UnityEngine.Rendering.Universal.LibTessDotNet.ContourVertex[] array = new global::UnityEngine.Rendering.Universal.LibTessDotNet.ContourVertex[(num & 0x7FFFFFFF) << 1];
			if (num >= 1)
			{
				long num2 = 0L;
				long num3 = 0L;
				int num4 = 0;
				int num5 = 0;
				while (true)
				{
					if ((uint)num2 >= (uint)shapePath.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x = shapePath[(nint)num3].x;
					float y = shapePath[(nint)num3].y;
					object data = new global::UnityEngine.Color
					{
						r = x,
						g = y,
						b = x,
						a = y
					};
					if ((uint)(num3 * 2L) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[num4 * 2] = new global::UnityEngine.Rendering.Universal.LibTessDotNet.ContourVertex
					{
						Position = 
						{
							X = x,
							Y = y
						},
						Data = data
					};
					int num6 = shapePath.Length;
					if ((uint)num2 >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)((num2 + 1L != (uint)num) ? (num5 + 1) : 0) >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x2 = shapePath[(nint)num3].x;
					float y2 = shapePath[(nint)num3].y;
					float x3 = shapePath[(num2 + 1L != (uint)num) ? (num5 + 1) : 0].x;
					float y3 = shapePath[(num2 + 1L != (uint)num) ? (num5 + 1) : 0].y;
					object data2 = new global::UnityEngine.Color
					{
						r = x2,
						g = y2,
						b = x3,
						a = y3
					};
					if ((uint)(num3 * 2L + 1L) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[num4 * 2 + 1] = new global::UnityEngine.Rendering.Universal.LibTessDotNet.ContourVertex
					{
						Position = 
						{
							X = (x2 + x3) * 0.5f,
							Y = (y2 + y3) * 0.5f
						},
						Data = data2
					};
					if (num2 + 1L == (uint)num)
					{
						break;
					}
					num2++;
					num3++;
					num4++;
					num5++;
				}
			}
			global::UnityEngine.Rendering.Universal.LibTessDotNet.Tess tess = new global::UnityEngine.Rendering.Universal.LibTessDotNet.Tess();
			tess.AddContour(array, global::UnityEngine.Rendering.Universal.LibTessDotNet.ContourOrientation.Original);
			tess.Tessellate(global::UnityEngine.Rendering.Universal.LibTessDotNet.WindingRule.EvenOdd, global::UnityEngine.Rendering.Universal.LibTessDotNet.ElementType.Polygons, 3, InterpCustomVertexData);
			int[] collection = tess.Elements.Select((int i) => i).ToArray();
			global::UnityEngine.Vector3[] collection2 = tess.Vertices.Select((global::UnityEngine.Rendering.Universal.LibTessDotNet.ContourVertex v) => new global::UnityEngine.Vector3
			{
				x = v.Position.X,
				y = v.Position.Y
			}).ToArray();
			global::UnityEngine.Color[] collection3 = tess.Vertices.Select((global::UnityEngine.Rendering.Universal.LibTessDotNet.ContourVertex v) =>
			{
				if (v.Data == null)
				{
					throw new global::System.NullReferenceException();
				}
				float r = ((global::UnityEngine.Color)v.Data).r;
				float g = ((global::UnityEngine.Color)v.Data).g;
				float b = ((global::UnityEngine.Color)v.Data).b;
				float a = ((global::UnityEngine.Color)v.Data).a;
				return new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
			}).ToArray();
			list.AddRange(collection2);
			list2.AddRange(collection);
			list4.AddRange(collection3);
			InitializeTangents(list.Count, list3);
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowUtility.Edge> list5 = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowUtility.Edge>();
			PopulateEdgeArray(list, list2, list5);
			SortEdges(list5);
			CreateShadowTriangles(list, list4, list2, list3, list5);
			global::UnityEngine.Color[] colors = list4.ToArray();
			global::UnityEngine.Vector3[] array2 = list.ToArray();
			int[] triangles = list2.ToArray();
			global::UnityEngine.Vector4[] tangents = list3.ToArray();
			mesh.Clear();
			mesh.vertices = array2;
			mesh.triangles = triangles;
			mesh.tangents = tangents;
			mesh.colors = colors;
			return CalculateLocalBounds(array2);
		}
	}
}
