using System;
using ReSekai.Decompiler;

namespace UnityEngine.Rendering
{
	public class DebugShapes
	{
		private static DebugShapes s_Instance;

		private global::UnityEngine.Mesh m_sphereMesh;

		private global::UnityEngine.Mesh m_boxMesh;

		private global::UnityEngine.Mesh m_coneMesh;

		private global::UnityEngine.Mesh m_pyramidMesh;

		public static DebugShapes instance
		{
			get
			{
				DebugShapes debugShapes = s_Instance;
				if (debugShapes == null)
				{
					s_Instance = new DebugShapes();
					debugShapes = s_Instance;
				}
				return debugShapes;
			}
		}

		private void BuildSphere(ref global::UnityEngine.Mesh outputMesh, float radius, uint longSubdiv, uint latSubdiv)
		{
			outputMesh.Clear();
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[(longSubdiv + 1) * latSubdiv + 2];
			if (array.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float x = global::UnityEngine.Vector3.up.x;
			float y = global::UnityEngine.Vector3.up.y;
			float z = global::UnityEngine.Vector3.up.z;
			array[0] = new global::UnityEngine.Vector3
			{
				x = x * radius,
				y = y * radius,
				z = z * radius
			};
			if (latSubdiv != 0)
			{
				int num = 0;
				long num2 = 0L;
				float sine = default;
				float cosine = default;
				float sine2 = default;
				float cosine2 = default;
				while (true)
				{
					global::ReSekai.Decompiler.NativeImports.sincosf((float)(num + 1) * (float)3.141592653589793 / (float)(latSubdiv + 1), ref sine, ref cosine);
					int num3 = 0;
					long num4 = 0L;
					int num5 = 1;
					while (true)
					{
						if ((uint)(num * (int)(longSubdiv + 1) + 1 + num3) >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::ReSekai.Decompiler.NativeImports.sincosf(((num4 != longSubdiv) ? ((float)(num5 + -1) * ((float)3.141592653589793 * 2f)) : 0f) / (float)longSubdiv, ref sine2, ref cosine2);
						array[(nint)(num2 * (longSubdiv + 1) + 1L + num4)] = new global::UnityEngine.Vector3
						{
							x = sine * cosine2 * radius,
							y = cosine * radius,
							z = sine * sine2 * radius
						};
						if (num5 > longSubdiv)
						{
							break;
						}
						num3 = num5;
						num4 = num5;
						num5++;
					}
					if (num + 1 >= latSubdiv)
					{
						break;
					}
					num2 = num + 1;
					num++;
				}
			}
			int num6 = array.Length;
			if (num6 == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float z2 = global::UnityEngine.Vector3.up.z;
			float x2 = global::UnityEngine.Vector3.up.x;
			float y2 = global::UnityEngine.Vector3.up.y;
			array[num6 + -1] = new global::UnityEngine.Vector3
			{
				x = x2 * -radius,
				y = y2 * -radius,
				z = z2 * -radius
			};
			global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[array.Length];
			int num7 = array.Length;
			uint num8;
			if (num7 < 1)
			{
				num8 = (uint)num7;
			}
			else
			{
				long num9 = 0L;
				uint num10 = (uint)num7;
				int num13;
				while (true)
				{
					if ((uint)num9 >= num10)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x3 = array[(nint)num9].x;
					float y3 = array[(nint)num9].y;
					float z3 = array[(nint)num9].z;
					float z4;
					float y4;
					float x4;
					if ((float)global::System.Math.Sqrt(z3 * z3 + (x3 * x3 + y3 * y3)) > 1E-05f)
					{
						float num11 = x3 / (float)global::System.Math.Sqrt(z3 * z3 + (x3 * x3 + y3 * y3));
						float num12 = y3 / (float)global::System.Math.Sqrt(z3 * z3 + (x3 * x3 + y3 * y3));
						z4 = z3 / (float)global::System.Math.Sqrt(z3 * z3 + (x3 * x3 + y3 * y3));
						y4 = num12;
						x4 = num11;
					}
					else
					{
						x4 = global::UnityEngine.Vector3.zero.x;
						y4 = global::UnityEngine.Vector3.zero.y;
						z4 = global::UnityEngine.Vector3.zero.z;
					}
					if ((uint)num9 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)num9] = new global::UnityEngine.Vector3
					{
						x = x4,
						y = y4,
						z = z4
					};
					num13 = array.Length;
					if (num9 + 1L >= num13)
					{
						break;
					}
					num9++;
					num10 = (uint)num13;
				}
				num8 = (uint)num13;
			}
			global::UnityEngine.Vector2[] array3 = new global::UnityEngine.Vector2[num8];
			array3[0] = global::UnityEngine.Vector2.up;
			int num14 = array3.Length;
			if (num14 == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[num14 + -1] = global::UnityEngine.Vector2.zero;
			if (latSubdiv != 0)
			{
				int num15 = 0;
				long num16 = 0L;
				while (true)
				{
					int num17 = 0;
					long num18 = 0L;
					while (true)
					{
						if ((uint)(num15 * (int)(longSubdiv + 1) + 1 + num17) >= (uint)array3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array3[(nint)(((((((num16 & 0x1FFFFFFFFFFFFFFFL) * (longSubdiv + 1)) & 0x1FFFFFFFFFFFFFFFL) + 1L) & 0x1FFFFFFFFFFFFFFFL) + (num18 & 0x1FFFFFFFFFFFFFFFL)) & 0x1FFFFFFFFFFFFFFFL)] = new global::UnityEngine.Vector2
						{
							x = (float)num17 / (float)longSubdiv,
							y = 1f - (float)(num15 + 1) / (float)(latSubdiv + 1)
						};
						if (num17 + 1 > longSubdiv)
						{
							break;
						}
						num18 = num17 + 1;
						num17++;
					}
					if (num15 + 1 >= latSubdiv)
					{
						break;
					}
					num16 = num15 + 1;
					num15++;
				}
			}
			int[] array4 = new int[array.Length * 6];
			long num22;
			int num23;
			if (longSubdiv != 0)
			{
				long num19 = 0L;
				int num20 = 1;
				int num21 = 0;
				while (true)
				{
					array4[(nint)num19] = num20 + 1;
					array4[num21 + 1] = num20;
					array4[num21 + 2] = 0;
					if (longSubdiv <= num20)
					{
						break;
					}
					num19 = (uint)(num21 + 3);
					num20++;
					num21 += 3;
				}
				num22 = (uint)(num21 + 3);
				num23 = num21 + 3;
			}
			else
			{
				num22 = 0L;
				num23 = 0;
			}
			if (latSubdiv != 1)
			{
				int num24 = 0;
				int num25 = 1;
				while (true)
				{
					if (longSubdiv != 0)
					{
						int num26 = num25;
						uint num27 = longSubdiv;
						while (true)
						{
							array4[(nint)num22] = num26;
							array4[num23 + 1] = num26 + 1;
							array4[num23 + 2] = (int)longSubdiv + num26 + 2;
							array4[num23 + 3] = num26;
							array4[num23 + 4] = (int)longSubdiv + num26 + 2;
							array4[num23 + 5] = (int)longSubdiv + num26 + 1;
							if (num27 == 1)
							{
								break;
							}
							num22 = (uint)(num23 + 6);
							num26++;
							num23 += 6;
							num27 += uint.MaxValue;
						}
						num22 = (uint)(num23 + 6);
						num23 += 6;
					}
					if (num24 + 1 == (int)latSubdiv + -1)
					{
						break;
					}
					num24++;
					num25 += (int)(longSubdiv + 1);
				}
			}
			if (longSubdiv != 0)
			{
				int num28 = array.Length;
				int num29 = num28 + -3;
				int num30 = 1;
				while (true)
				{
					array4[(nint)num22] = num28 + -1;
					array4[num23 + 1] = num29;
					array4[num23 + 2] = num29 + 1;
					if (longSubdiv <= num30)
					{
						break;
					}
					num22 = (uint)(num23 + 3);
					num23 += 3;
					num29 += -1;
					num30++;
				}
			}
			outputMesh.vertices = array;
			outputMesh.normals = array2;
			outputMesh.uv = array3;
			outputMesh.triangles = array4;
			outputMesh.RecalculateBounds();
		}

		private void BuildBox(ref global::UnityEngine.Mesh outputMesh, float length, float width, float height)
		{
			outputMesh.Clear();
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[24];
			int num = array.Length;
			array[0] = new global::UnityEngine.Vector3
			{
				x = length * -0.5f,
				y = width * -0.5f,
				z = height * 0.5f
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Vector3
			{
				x = length * 0.5f,
				y = width * -0.5f,
				z = height * 0.5f
			};
			array[2] = new global::UnityEngine.Vector3
			{
				x = length * 0.5f,
				y = width * -0.5f,
				z = height * -0.5f
			};
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = new global::UnityEngine.Vector3
			{
				x = length * -0.5f,
				y = width * -0.5f,
				z = height * -0.5f
			};
			array[4] = new global::UnityEngine.Vector3
			{
				x = length * -0.5f,
				y = width * 0.5f,
				z = height * -0.5f
			};
			if (num == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = new global::UnityEngine.Vector3
			{
				x = length * -0.5f,
				y = width * 0.5f,
				z = height * 0.5f
			};
			array[6] = new global::UnityEngine.Vector3
			{
				x = length * -0.5f,
				y = width * -0.5f,
				z = height * 0.5f
			};
			if (num == 7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[7] = new global::UnityEngine.Vector3
			{
				x = length * -0.5f,
				y = width * -0.5f,
				z = height * -0.5f
			};
			array[8] = new global::UnityEngine.Vector3
			{
				x = length * -0.5f,
				y = width * 0.5f,
				z = height * 0.5f
			};
			if (num == 9)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[9] = new global::UnityEngine.Vector3
			{
				x = length * 0.5f,
				y = width * 0.5f,
				z = height * 0.5f
			};
			array[10] = new global::UnityEngine.Vector3
			{
				x = length * 0.5f,
				y = width * -0.5f,
				z = height * 0.5f
			};
			if (num == 11)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[11] = new global::UnityEngine.Vector3
			{
				x = length * -0.5f,
				y = width * -0.5f,
				z = height * 0.5f
			};
			array[12] = new global::UnityEngine.Vector3
			{
				x = length * 0.5f,
				y = width * 0.5f,
				z = height * -0.5f
			};
			if (num == 13)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[13] = new global::UnityEngine.Vector3
			{
				x = length * -0.5f,
				y = width * 0.5f,
				z = height * -0.5f
			};
			array[14] = new global::UnityEngine.Vector3
			{
				x = length * -0.5f,
				y = width * -0.5f,
				z = height * -0.5f
			};
			if (num == 15)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[15] = new global::UnityEngine.Vector3
			{
				x = length * 0.5f,
				y = width * -0.5f,
				z = height * -0.5f
			};
			array[16] = new global::UnityEngine.Vector3
			{
				x = length * 0.5f,
				y = width * 0.5f,
				z = height * 0.5f
			};
			if (num == 17)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[17] = new global::UnityEngine.Vector3
			{
				x = length * 0.5f,
				y = width * 0.5f,
				z = height * -0.5f
			};
			array[18] = new global::UnityEngine.Vector3
			{
				x = length * 0.5f,
				y = width * -0.5f,
				z = height * -0.5f
			};
			if (num == 19)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[19] = new global::UnityEngine.Vector3
			{
				x = length * 0.5f,
				y = width * -0.5f,
				z = height * 0.5f
			};
			array[20] = new global::UnityEngine.Vector3
			{
				x = length * -0.5f,
				y = width * 0.5f,
				z = height * -0.5f
			};
			if (num == 21)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[21] = new global::UnityEngine.Vector3
			{
				x = length * 0.5f,
				y = width * 0.5f,
				z = height * -0.5f
			};
			array[22] = new global::UnityEngine.Vector3
			{
				x = length * 0.5f,
				y = width * 0.5f,
				z = height * 0.5f
			};
			if (num == 23)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[23] = new global::UnityEngine.Vector3
			{
				x = length * -0.5f,
				y = width * 0.5f,
				z = height * 0.5f
			};
			global::UnityEngine.Vector3 up = global::UnityEngine.Vector3.up;
			global::UnityEngine.Vector3 down = global::UnityEngine.Vector3.down;
			global::UnityEngine.Vector3 forward = global::UnityEngine.Vector3.forward;
			global::UnityEngine.Vector3 back = global::UnityEngine.Vector3.back;
			global::UnityEngine.Vector3 left = global::UnityEngine.Vector3.left;
			global::UnityEngine.Vector3 right = global::UnityEngine.Vector3.right;
			global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[24];
			int num2 = array2.Length;
			array2[0] = down;
			array2[1] = down;
			array2[2] = down;
			array2[3] = down;
			array2[4] = left;
			array2[5] = left;
			array2[6] = left;
			array2[7] = left;
			array2[8] = forward;
			array2[9] = forward;
			array2[10] = forward;
			array2[11] = forward;
			array2[12] = back;
			array2[13] = back;
			array2[14] = back;
			array2[15] = back;
			array2[16] = right;
			array2[17] = right;
			array2[18] = right;
			array2[19] = right;
			array2[20] = up;
			array2[21] = up;
			array2[22] = up;
			array2[23] = up;
			global::UnityEngine.Vector2[] array3 = new global::UnityEngine.Vector2[24];
			int num3 = array3.Length;
			array3[0] = new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			};
			if (num3 == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[1] = new global::UnityEngine.Vector2
			{
				y = 1f
			};
			array3[2] = default;
			if (num3 == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[3] = new global::UnityEngine.Vector2
			{
				x = 1f
			};
			array3[4] = new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			};
			if (num3 == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[5] = new global::UnityEngine.Vector2
			{
				y = 1f
			};
			array3[6] = default;
			if (num3 == 7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[7] = new global::UnityEngine.Vector2
			{
				x = 1f
			};
			array3[8] = new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			};
			if (num3 == 9)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[9] = new global::UnityEngine.Vector2
			{
				y = 1f
			};
			array3[10] = default;
			if (num3 == 11)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[11] = new global::UnityEngine.Vector2
			{
				x = 1f
			};
			array3[12] = new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			};
			if (num3 == 13)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[13] = new global::UnityEngine.Vector2
			{
				y = 1f
			};
			array3[14] = default;
			if (num3 == 15)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[15] = new global::UnityEngine.Vector2
			{
				x = 1f
			};
			array3[16] = new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			};
			if (num3 == 17)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[17] = new global::UnityEngine.Vector2
			{
				y = 1f
			};
			array3[18] = default;
			if (num3 == 19)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[19] = new global::UnityEngine.Vector2
			{
				x = 1f
			};
			array3[20] = new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			};
			if (num3 == 21)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[21] = new global::UnityEngine.Vector2
			{
				y = 1f
			};
			array3[22] = default;
			if (num3 == 23)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[23] = new global::UnityEngine.Vector2
			{
				x = 1f
			};
			int[] triangles = new int[36]
			{
				3, 1, 0, 3, 2, 1, 7, 5, 4, 7,
				6, 5, 11, 9, 8, 11, 10, 9, 15, 13,
				12, 15, 14, 13, 19, 17, 16, 19, 18, 17,
				23, 21, 20, 23, 22, 21
			};
			outputMesh.vertices = array;
			outputMesh.normals = array2;
			outputMesh.uv = array3;
			outputMesh.triangles = triangles;
			outputMesh.RecalculateBounds();
		}

		private void BuildCone(ref global::UnityEngine.Mesh outputMesh, float height, float topRadius, float bottomRadius, int nbSides)
		{
			int num = nbSides & 0x7FFFFFFF;
			outputMesh.Clear();
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[(((((num + 1) & 0x7FFFFFFF) + num) & 0x7FFFFFFF) << 1) + 2];
			int num2 = array.Length;
			if (num2 == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[0] = default;
			int num5;
			long num6;
			if (nbSides >= 1)
			{
				if ((uint)num2 < 2u)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float num3 = 1f;
				long num4 = 1L;
				num5 = 2;
				num6 = 2L;
				float sine = default;
				float cosine = default;
				while (true)
				{
					global::ReSekai.Decompiler.NativeImports.sincosf(num3 / (float)nbSides * ((float)3.141592653589793 * 2f), ref sine, ref cosine);
					array[(nint)num4] = new global::UnityEngine.Vector3
					{
						x = sine * bottomRadius,
						y = cosine * bottomRadius
					};
					num2 = array.Length;
					if (num5 > nbSides)
					{
						break;
					}
					if ((uint)num5 >= (uint)num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num3 = num5;
					num4 = num5;
					num6 = (uint)(num5 + 1);
					num5++;
				}
			}
			else
			{
				num5 = 1;
				num6 = 1L;
			}
			int num7 = ((nbSides & 0x7FFFFFFF) << 1) | 1;
			if ((uint)num5 >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[(nint)num6] = new global::UnityEngine.Vector3
			{
				z = height
			};
			int num8;
			long num9;
			if (num5 + 1 > num7)
			{
				num8 = num5 + 1;
				num9 = (uint)(num5 + 1);
			}
			else
			{
				float sine2 = default;
				float cosine2 = default;
				while (true)
				{
					int num10 = ((nbSides & 0x7FFFFFFF) << 1) | 1;
					if ((uint)(num5 + 1) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::ReSekai.Decompiler.NativeImports.sincosf((float)(0 - nbSides + num5) / (float)nbSides * ((float)3.141592653589793 * 2f), ref sine2, ref cosine2);
					array[num5 + 1] = new global::UnityEngine.Vector3
					{
						x = sine2 * topRadius,
						y = cosine2 * topRadius,
						z = height
					};
					if (num5 + 2 > num10)
					{
						break;
					}
					num5++;
				}
				num8 = num5 + 2;
				num9 = (uint)(num5 + 2);
			}
			int num11 = array.Length;
			if (num8 <= num11 + -4)
			{
				int num12 = 0;
				float sine3 = default;
				float cosine3 = default;
				while (true)
				{
					global::ReSekai.Decompiler.NativeImports.sincosf((float)num12 / (float)nbSides * ((float)3.141592653589793 * 2f), ref sine3, ref cosine3);
					array[(nint)num9] = new global::UnityEngine.Vector3
					{
						x = sine3 * topRadius,
						y = cosine3 * topRadius,
						z = height
					};
					array[num8 + 1] = new global::UnityEngine.Vector3
					{
						x = sine3 * bottomRadius,
						y = cosine3 * bottomRadius
					};
					num11 = array.Length;
					if (num8 + 2 > num11 + -4)
					{
						break;
					}
					num12++;
					num9 = (uint)(num8 + 2);
					num8 += 2;
				}
				num9 = (uint)(num8 + 2);
				num8 += 2;
			}
			int num13 = ((nbSides & 0x7FFFFFFF) << 1) + 3;
			int num14 = ((nbSides & 0x7FFFFFFF) << 1) + 2;
			if ((uint)num14 >= (uint)num11)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)num8 >= (uint)num11)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[(nint)num9] = array[num14];
			int num15 = array.Length;
			if ((uint)num13 >= (uint)num15)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(num8 + 1) >= (uint)num15)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[num8 + 1] = array[num13];
			global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[array.Length];
			int num18;
			long num19;
			if ((uint)nbSides >> 31 << 31 == 0)
			{
				int num16 = 0;
				long num17 = 0L;
				while (true)
				{
					if ((uint)num16 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)num17] = new global::UnityEngine.Vector3
					{
						z = -1f
					};
					if (num16 + 1 > nbSides)
					{
						break;
					}
					num17 = (uint)(num16 + 1);
					num16++;
				}
				num18 = num16 + 1;
				num19 = (uint)(num16 + 1);
			}
			else
			{
				num18 = 0;
				num19 = 0L;
			}
			long num20;
			if (num18 > (((nbSides & 0x7FFFFFFF) << 1) | 1))
			{
				num20 = (uint)num18;
			}
			else
			{
				while (true)
				{
					int num21 = ((nbSides & 0x7FFFFFFF) << 1) | 1;
					if ((uint)num18 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)num19] = new global::UnityEngine.Vector3
					{
						z = 1f
					};
					if (num18 + 1 > num21)
					{
						break;
					}
					num19 = (uint)(num18 + 1);
					num18++;
				}
				num20 = (uint)(num18 + 1);
				num18++;
			}
			if (num18 <= array.Length + -4)
			{
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num22 = 0;
				float sine4 = default;
				float cosine4 = default;
				while (true)
				{
					global::ReSekai.Decompiler.NativeImports.sincosf((float)num22 / (float)nbSides * ((float)3.141592653589793 * 2f), ref sine4, ref cosine4);
					array2[(nint)num20] = new global::UnityEngine.Vector3
					{
						x = sine4,
						y = cosine4
					};
					if ((uint)num18 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[num18 + 1] = new global::UnityEngine.Vector3
					{
						x = sine4,
						y = cosine4
					};
					if (num18 + 2 > array.Length + -4)
					{
						break;
					}
					num22++;
					num20 = (uint)(num18 + 2);
					num18 += 2;
				}
				num20 = (uint)(num18 + 2);
				num18 += 2;
			}
			int num23 = ((nbSides & 0x7FFFFFFF) << 1) + 3;
			int num24 = ((nbSides & 0x7FFFFFFF) << 1) + 2;
			int num25 = array2.Length;
			if ((uint)num24 >= (uint)num25)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)num18 >= (uint)num25)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[(nint)num20] = array2[num24];
			int num26 = array2.Length;
			if ((uint)num23 >= (uint)num26)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(num18 + 1) >= (uint)num26)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[num18 + 1] = array2[num23];
			global::UnityEngine.Vector2[] array3 = new global::UnityEngine.Vector2[array.Length];
			int num27 = array3.Length;
			array3[0] = new global::UnityEngine.Vector2
			{
				x = 0.5f,
				y = 0.5f
			};
			int num30;
			long num31;
			if (nbSides >= 1)
			{
				if ((uint)num27 < 2u)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float num28 = 1f;
				long num29 = 1L;
				num30 = 2;
				num31 = 2L;
				float sine5 = default;
				float cosine5 = default;
				while (true)
				{
					global::ReSekai.Decompiler.NativeImports.sincosf(num28 / (float)nbSides * ((float)3.141592653589793 * 2f), ref sine5, ref cosine5);
					array3[(nint)num29] = new global::UnityEngine.Vector2
					{
						x = cosine5 * 0.5f + 0.5f,
						y = sine5 * 0.5f + 0.5f
					};
					int num32 = array3.Length;
					if (num30 > nbSides)
					{
						break;
					}
					if ((uint)num30 >= (uint)num32)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num28 = num30;
					num29 = num30;
					num31 = (uint)(num30 + 1);
					num30++;
				}
			}
			else
			{
				num31 = 1L;
				num30 = 1;
			}
			int num33 = 1 | ((nbSides & 0x7FFFFFFF) << 1);
			array3[(nint)num31] = new global::UnityEngine.Vector2
			{
				x = 0.5f,
				y = 0.5f
			};
			int num34;
			long num35;
			if (num30 + 1 > num33)
			{
				num34 = num30 + 1;
				num35 = (uint)(num30 + 1);
			}
			else
			{
				int num36 = num30 + 1;
				long num37 = (uint)(num30 + 1);
				float sine6 = default;
				float cosine6 = default;
				while (true)
				{
					int num38 = 1 | ((nbSides & 0x7FFFFFFF) << 1);
					if ((uint)num36 >= (uint)array3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::ReSekai.Decompiler.NativeImports.sincosf((float)num36 / (float)nbSides * ((float)3.141592653589793 * 2f), ref sine6, ref cosine6);
					array3[(nint)num37] = new global::UnityEngine.Vector2
					{
						x = cosine6 * 0.5f + 0.5f,
						y = sine6 * 0.5f + 0.5f
					};
					if (num36 + 1 > num38)
					{
						break;
					}
					num37 = (uint)(num36 + 1);
					num36++;
				}
				num34 = num36 + 1;
				num35 = (uint)(num36 + 1);
			}
			if (num34 <= array3.Length + -4)
			{
				int num39 = 0;
				while (true)
				{
					array3[(nint)num35] = new global::UnityEngine.Vector2
					{
						x = (float)num39 / (float)nbSides,
						y = 1f
					};
					array3[num34 + 1] = new global::UnityEngine.Vector2
					{
						x = (float)num39 / (float)nbSides
					};
					if (num34 + 2 > array3.Length + -4)
					{
						break;
					}
					num35 = (uint)(num34 + 2);
					num39++;
					num34 += 2;
				}
				num35 = (uint)(num34 + 2);
				num34 += 2;
			}
			array3[(nint)num35] = new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			};
			array3[num34 + 1] = new global::UnityEngine.Vector2
			{
				x = 1f
			};
			int[] array4 = new int[3 | ((((nbSides & 0x3FFFFFFF) * 3) & 0x3FFFFFFF) << 2)];
			int num40 = array4.Length;
			if (num40 == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			bool flag = nbSides + -1 > 0;
			int num41 = 2;
			int num42 = 0;
			long num43 = 0L;
			while (true)
			{
				array4[(nint)num43] = 0;
				array4[num42 + 1] = num41 + -1;
				if (!flag)
				{
					break;
				}
				array4[num42 + 2] = num41;
				if ((uint)(num42 + 3) >= (uint)num40)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				ulong num44 = (uint)(num42 + 3);
				int num45 = num42 + 3;
				int num46 = num41 + 1;
				flag = num41 + -1 < nbSides + -1;
				num41 = num46;
				num42 = num45;
				num43 = (long)num44;
			}
			int num47 = (nbSides & 0x7FFFFFFF) << 1;
			array4[num42 + 2] = 1;
			int num56;
			long num57;
			bool flag6;
			if (num41 + -1 < num47)
			{
				bool flag2 = (uint)(num42 + 3) < (uint)num40;
				long num48 = num42 + 3;
				int num49 = num41 + -1;
				long num50 = num48;
				bool flag3 = flag2;
				int num51;
				while (true)
				{
					num51 = (nbSides & 0x7FFFFFFF) << 1;
					if (!flag3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array4[(nint)num50] = num49 + 2;
					array4[num42 + 4] = num49 + 1;
					array4[num42 + 5] = nbSides + 1;
					if (num51 == num49 + 1)
					{
						break;
					}
					bool flag4 = (uint)(num42 + 6) < (uint)num40;
					long num52 = num42 + 6;
					int num53 = num49 + 1;
					num42 += 3;
					num49 = num53;
					num50 = num52;
					flag3 = flag4;
				}
				bool flag5 = (uint)(num42 + 6) < (uint)num40;
				long num54 = num42 + 6;
				int num55 = num42 + 3;
				num56 = num51;
				num42 = num55;
				num57 = num54;
				flag6 = flag5;
			}
			else
			{
				bool flag7 = (uint)(num42 + 3) < (uint)num40;
				long num58 = num42 + 3;
				num56 = num41 + -1;
				num57 = num58;
				flag6 = flag7;
			}
			if (!flag6)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array4[(nint)num57] = nbSides + 2;
			array4[num42 + 4] = num56 + 1;
			array4[num42 + 5] = nbSides + 1;
			if (num56 + 2 <= (nbSides & 0x3FFFFFFF) << 2)
			{
				long num59 = (uint)(num42 + 6);
				int num60 = num56 + 2;
				int num61 = num42 + 6;
				while (true)
				{
					array4[(nint)num59] = num60 + 2;
					array4[num61 + 1] = num60 + 1;
					array4[num61 + 2] = num60;
					array4[num61 + 3] = num60 + 2;
					array4[num61 + 4] = num60 + 3;
					array4[num61 + 5] = num60 + 1;
					if (num60 + 2 > (nbSides & 0x3FFFFFFF) << 2)
					{
						break;
					}
					num59 = (uint)(num61 + 6);
					num60 += 2;
					num61 += 6;
				}
			}
			outputMesh.vertices = array;
			outputMesh.normals = array2;
			outputMesh.uv = array3;
			outputMesh.triangles = array4;
			outputMesh.RecalculateBounds();
		}

		private void BuildPyramid(ref global::UnityEngine.Mesh outputMesh, float width, float height, float depth)
		{
			outputMesh.Clear();
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[16];
			int num = array.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[0] = default;
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Vector3
			{
				x = width * -0.5f,
				y = height * 0.5f,
				z = depth
			};
			array[2] = new global::UnityEngine.Vector3
			{
				x = width * 0.5f,
				y = height * 0.5f,
				z = depth
			};
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = default;
			array[4] = new global::UnityEngine.Vector3
			{
				x = width * 0.5f,
				y = height * 0.5f,
				z = depth
			};
			if (num == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = new global::UnityEngine.Vector3
			{
				x = width * 0.5f,
				y = height * -0.5f,
				z = depth
			};
			if (6u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[6] = default;
			if (num == 7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[7] = new global::UnityEngine.Vector3
			{
				x = width * 0.5f,
				y = height * -0.5f,
				z = depth
			};
			array[8] = new global::UnityEngine.Vector3
			{
				x = width * -0.5f,
				y = height * -0.5f,
				z = depth
			};
			if (num == 9)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[9] = default;
			array[10] = new global::UnityEngine.Vector3
			{
				x = width * -0.5f,
				y = height * -0.5f,
				z = depth
			};
			if (num == 11)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[11] = new global::UnityEngine.Vector3
			{
				x = width * -0.5f,
				y = height * 0.5f,
				z = depth
			};
			array[12] = new global::UnityEngine.Vector3
			{
				x = width * -0.5f,
				y = height * 0.5f,
				z = depth
			};
			if (num == 13)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[13] = new global::UnityEngine.Vector3
			{
				x = width * -0.5f,
				y = height * -0.5f,
				z = depth
			};
			array[14] = new global::UnityEngine.Vector3
			{
				x = width * 0.5f,
				y = height * -0.5f,
				z = depth
			};
			if (num == 15)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[15] = new global::UnityEngine.Vector3
			{
				x = width * 0.5f,
				y = height * 0.5f,
				z = depth
			};
			global::UnityEngine.Vector3[] normals = new global::UnityEngine.Vector3[num];
			global::UnityEngine.Vector2[] uv = new global::UnityEngine.Vector2[array.Length];
			int[] array2 = new int[18];
			int num2 = array2.Length;
			long num3 = 0L;
			int num4 = 0;
			while (true)
			{
				if ((uint)num2 == num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)num3] = num4;
				if (num3 + 1L == 12L)
				{
					break;
				}
				num3++;
				num4++;
			}
			array2[12] = 12;
			array2[13] = 13;
			array2[14] = 14;
			array2[15] = 12;
			array2[16] = 14;
			array2[17] = 15;
			outputMesh.vertices = array;
			outputMesh.normals = normals;
			outputMesh.uv = uv;
			outputMesh.triangles = array2;
			outputMesh.RecalculateBounds();
		}

		private void BuildShapes()
		{
			m_sphereMesh = new global::UnityEngine.Mesh();
			BuildSphere(ref m_sphereMesh, 1f, 24u, 16u);
			m_boxMesh = new global::UnityEngine.Mesh();
			BuildBox(ref m_boxMesh, 1f, 1f, 1f);
			m_coneMesh = new global::UnityEngine.Mesh();
			BuildCone(ref m_coneMesh, 1f, 1f, 0f, 16);
			m_pyramidMesh = new global::UnityEngine.Mesh();
			BuildPyramid(ref m_pyramidMesh, 1f, 1f, 1f);
		}

		private void RebuildResources()
		{
			if (!(m_sphereMesh == null))
			{
				if (m_boxMesh == null)
				{
					BuildShapes();
				}
				else if (m_coneMesh == null)
				{
					BuildShapes();
				}
				else if (m_pyramidMesh == null)
				{
					BuildShapes();
				}
			}
			else
			{
				BuildShapes();
			}
		}

		public global::UnityEngine.Mesh RequestSphereMesh()
		{
			RebuildResources();
			return m_sphereMesh;
		}

		public global::UnityEngine.Mesh RequestBoxMesh()
		{
			RebuildResources();
			return m_boxMesh;
		}

		public global::UnityEngine.Mesh RequestConeMesh()
		{
			RebuildResources();
			return m_coneMesh;
		}

		public global::UnityEngine.Mesh RequestPyramidMesh()
		{
			RebuildResources();
			return m_pyramidMesh;
		}
	}
}
