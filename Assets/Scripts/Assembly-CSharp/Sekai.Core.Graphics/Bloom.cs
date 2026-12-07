using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using UnityEngine;

namespace Sekai.Core.Graphics
{
	public class Bloom
	{
		private struct Size
		{
			public int Width;

			public int Height;

			public Size(int width, int height)
			{
				this.Width = width;
				this.Height = height;
			}
		}

		private struct BloomTextureInfo
		{
			public int Width;

			public int Height;

			public global::UnityEngine.Rect TextureMap;

			public global::UnityEngine.Vector2[] vertices;

			public global::UnityEngine.Vector2[] uvs;

			public int[] triangles;

			public global::UnityEngine.Vector2[] marginVertices;

			public global::UnityEngine.Vector2[] marginUvs;

			public int[] marginTriangles;

			public BloomTextureInfo(int width, int height, global::UnityEngine.Rect texMap, float marginTexelX, float marginTexelY)
			{
				Width = width;
				Height = height;
				TextureMap = texMap;
				vertices = new global::UnityEngine.Vector2[4];
				vertices[0] = new global::UnityEngine.Vector2
				{
					x = texMap.x,
					y = texMap.y + texMap.height
				};
				vertices[1] = new global::UnityEngine.Vector2
				{
					x = texMap.x + texMap.width,
					y = texMap.y + texMap.height
				};
				vertices[2] = new global::UnityEngine.Vector2
				{
					x = texMap.x + texMap.width,
					y = texMap.y
				};
				vertices[3] = new global::UnityEngine.Vector2
				{
					x = texMap.x,
					y = texMap.y
				};
				uvs = new global::UnityEngine.Vector2[4];
				uvs[0] = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				uvs[1] = new global::UnityEngine.Vector2
				{
					x = 1f,
					y = 1f
				};
				uvs[2] = new global::UnityEngine.Vector2
				{
					x = 1f
				};
				uvs[3] = default;
				triangles = new int[6];
				int[] array = triangles;
				int num = array.Length;
				array[0] = 0;
				array[1] = 1;
				array[2] = 2;
				array[3] = 0;
				array[4] = 2;
				array[5] = 3;
				marginVertices = new global::UnityEngine.Vector2[32];
				marginUvs = new global::UnityEngine.Vector2[32];
				marginTriangles = new int[48];
				global::UnityEngine.Vector2[] array2 = vertices;
				if (array2.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array3 = marginVertices;
				if (array3.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = array2[0].x;
				float y = array2[0].y;
				array3[0] = new global::UnityEngine.Vector2
				{
					x = x - marginTexelX,
					y = y + marginTexelY
				};
				global::UnityEngine.Vector2[] array4 = vertices;
				if (array4.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array5 = marginVertices;
				if (1u >= (uint)array5.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x2 = array4[0].x;
				float y2 = array4[0].y;
				array5[1] = new global::UnityEngine.Vector2
				{
					x = x2,
					y = y2 + marginTexelY
				};
				global::UnityEngine.Vector2[] array6 = vertices;
				if (array6.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array7 = marginVertices;
				if (2u >= (uint)array7.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array7[2] = array6[0];
				global::UnityEngine.Vector2[] array8 = vertices;
				if (array8.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array9 = marginVertices;
				if (3u >= (uint)array9.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x3 = array8[0].x;
				float y3 = array8[0].y;
				array9[3] = new global::UnityEngine.Vector2
				{
					x = x3 - marginTexelX,
					y = y3
				};
				marginUvs[0] = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				marginUvs[1] = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				marginUvs[2] = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				marginUvs[3] = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				global::UnityEngine.Vector2[] array10 = vertices;
				if (array10.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array11 = marginVertices;
				if (4u >= (uint)array11.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x4 = array10[0].x;
				float y4 = array10[0].y;
				array11[4] = new global::UnityEngine.Vector2
				{
					x = x4,
					y = y4 + marginTexelY
				};
				global::UnityEngine.Vector2[] array12 = vertices;
				if (1u >= (uint)array12.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array13 = marginVertices;
				if (5u >= (uint)array13.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x5 = array12[1].x;
				float y5 = array12[1].y;
				array13[5] = new global::UnityEngine.Vector2
				{
					x = x5,
					y = y5 + marginTexelY
				};
				global::UnityEngine.Vector2[] array14 = vertices;
				if (1u >= (uint)array14.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array15 = marginVertices;
				if (6u >= (uint)array15.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array15[6] = array14[1];
				global::UnityEngine.Vector2[] array16 = vertices;
				if (array16.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array17 = marginVertices;
				if (7u >= (uint)array17.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array17[7] = array16[0];
				marginUvs[4] = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				marginUvs[5] = new global::UnityEngine.Vector2
				{
					x = 1f,
					y = 1f
				};
				marginUvs[6] = new global::UnityEngine.Vector2
				{
					x = 1f,
					y = 1f
				};
				marginUvs[7] = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				global::UnityEngine.Vector2[] array18 = vertices;
				if (1u >= (uint)array18.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array19 = marginVertices;
				if (8u >= (uint)array19.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x6 = array18[1].x;
				float y6 = array18[1].y;
				array19[8] = new global::UnityEngine.Vector2
				{
					x = x6,
					y = y6 + marginTexelY
				};
				global::UnityEngine.Vector2[] array20 = vertices;
				if (1u >= (uint)array20.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array21 = marginVertices;
				if (9u >= (uint)array21.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2 vector = array20[1];
				array21[9] = new global::UnityEngine.Vector2
				{
					x = vector.x + marginTexelX,
					y = vector.y + marginTexelY
				};
				global::UnityEngine.Vector2[] array22 = vertices;
				if (1u >= (uint)array22.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array23 = marginVertices;
				if (10u >= (uint)array23.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x7 = array22[1].x;
				float y7 = array22[1].y;
				array23[10] = new global::UnityEngine.Vector2
				{
					x = x7 + marginTexelX,
					y = y7
				};
				global::UnityEngine.Vector2[] array24 = vertices;
				if (1u >= (uint)array24.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array25 = marginVertices;
				if (11u >= (uint)array25.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array25[11] = array24[1];
				marginUvs[8] = new global::UnityEngine.Vector2
				{
					x = 1f,
					y = 1f
				};
				marginUvs[9] = new global::UnityEngine.Vector2
				{
					x = 1f,
					y = 1f
				};
				marginUvs[10] = new global::UnityEngine.Vector2
				{
					x = 1f,
					y = 1f
				};
				marginUvs[11] = new global::UnityEngine.Vector2
				{
					x = 1f,
					y = 1f
				};
				global::UnityEngine.Vector2[] array26 = vertices;
				if (array26.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array27 = marginVertices;
				if (12u >= (uint)array27.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x8 = array26[0].x;
				float y8 = array26[0].y;
				array27[12] = new global::UnityEngine.Vector2
				{
					x = x8 - marginTexelX,
					y = y8
				};
				global::UnityEngine.Vector2[] array28 = vertices;
				if (array28.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array29 = marginVertices;
				if (13u >= (uint)array29.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array29[13] = array28[0];
				global::UnityEngine.Vector2[] array30 = vertices;
				if (3u >= (uint)array30.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array31 = marginVertices;
				if (14u >= (uint)array31.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array31[14] = array30[3];
				global::UnityEngine.Vector2[] array32 = vertices;
				if (3u >= (uint)array32.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array33 = marginVertices;
				if (15u >= (uint)array33.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x9 = array32[3].x;
				float y9 = array32[3].y;
				array33[15] = new global::UnityEngine.Vector2
				{
					x = x9 - marginTexelX,
					y = y9
				};
				marginUvs[12] = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				marginUvs[13] = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				marginUvs[14] = default;
				marginUvs[15] = default;
				global::UnityEngine.Vector2[] array34 = vertices;
				if (1u >= (uint)array34.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array35 = marginVertices;
				if (16u >= (uint)array35.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array35[16] = array34[1];
				global::UnityEngine.Vector2[] array36 = vertices;
				if (1u >= (uint)array36.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array37 = marginVertices;
				if (17u >= (uint)array37.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x10 = array36[1].x;
				float y10 = array36[1].y;
				array37[17] = new global::UnityEngine.Vector2
				{
					x = x10 + marginTexelX,
					y = y10
				};
				global::UnityEngine.Vector2[] array38 = vertices;
				if (2u >= (uint)array38.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array39 = marginVertices;
				if (18u >= (uint)array39.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x11 = array38[2].x;
				float y11 = array38[2].y;
				array39[18] = new global::UnityEngine.Vector2
				{
					x = x11 + marginTexelX,
					y = y11
				};
				global::UnityEngine.Vector2[] array40 = vertices;
				if (2u >= (uint)array40.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array41 = marginVertices;
				if (19u >= (uint)array41.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array41[19] = array40[2];
				marginUvs[16] = new global::UnityEngine.Vector2
				{
					x = 1f,
					y = 1f
				};
				marginUvs[17] = new global::UnityEngine.Vector2
				{
					x = 1f,
					y = 1f
				};
				marginUvs[18] = new global::UnityEngine.Vector2
				{
					x = 1f
				};
				marginUvs[19] = new global::UnityEngine.Vector2
				{
					x = 1f
				};
				global::UnityEngine.Vector2[] array42 = vertices;
				if (3u >= (uint)array42.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array43 = marginVertices;
				if (20u >= (uint)array43.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x12 = array42[3].x;
				float y12 = array42[3].y;
				array43[20] = new global::UnityEngine.Vector2
				{
					x = x12 - marginTexelX,
					y = y12
				};
				global::UnityEngine.Vector2[] array44 = vertices;
				if (3u >= (uint)array44.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array45 = marginVertices;
				if (21u >= (uint)array45.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array45[21] = array44[3];
				global::UnityEngine.Vector2[] array46 = vertices;
				if (3u >= (uint)array46.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array47 = marginVertices;
				if (22u >= (uint)array47.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x13 = array46[3].x;
				float y13 = array46[3].y;
				array47[22] = new global::UnityEngine.Vector2
				{
					x = x13,
					y = y13 - marginTexelY
				};
				global::UnityEngine.Vector2[] array48 = vertices;
				if (3u >= (uint)array48.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array49 = marginVertices;
				if (23u >= (uint)array49.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2 vector2 = array48[3];
				array49[23] = new global::UnityEngine.Vector2
				{
					x = vector2.x - marginTexelX,
					y = vector2.y - marginTexelY
				};
				marginUvs[20] = default;
				marginUvs[21] = default;
				marginUvs[22] = default;
				marginUvs[23] = default;
				global::UnityEngine.Vector2[] array50 = vertices;
				if (3u >= (uint)array50.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array51 = marginVertices;
				if (24u >= (uint)array51.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array51[24] = array50[3];
				global::UnityEngine.Vector2[] array52 = vertices;
				if (2u >= (uint)array52.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array53 = marginVertices;
				if (25u >= (uint)array53.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array53[25] = array52[2];
				global::UnityEngine.Vector2[] array54 = vertices;
				if (2u >= (uint)array54.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array55 = marginVertices;
				if (26u >= (uint)array55.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x14 = array54[2].x;
				float y14 = array54[2].y;
				array55[26] = new global::UnityEngine.Vector2
				{
					x = x14,
					y = y14 - marginTexelY
				};
				global::UnityEngine.Vector2[] array56 = vertices;
				if (3u >= (uint)array56.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array57 = marginVertices;
				if (27u >= (uint)array57.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x15 = array56[3].x;
				float y15 = array56[3].y;
				array57[27] = new global::UnityEngine.Vector2
				{
					x = x15,
					y = y15 - marginTexelY
				};
				marginUvs[24] = default;
				marginUvs[25] = new global::UnityEngine.Vector2
				{
					x = 1f
				};
				marginUvs[26] = new global::UnityEngine.Vector2
				{
					x = 1f
				};
				marginUvs[27] = default;
				global::UnityEngine.Vector2[] array58 = vertices;
				if (2u >= (uint)array58.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array59 = marginVertices;
				if (28u >= (uint)array59.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array59[28] = array58[2];
				global::UnityEngine.Vector2[] array60 = vertices;
				if (2u >= (uint)array60.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array61 = marginVertices;
				if (29u >= (uint)array61.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x16 = array60[2].x;
				float y16 = array60[2].y;
				array61[29] = new global::UnityEngine.Vector2
				{
					x = x16 + marginTexelX,
					y = y16
				};
				global::UnityEngine.Vector2[] array62 = vertices;
				if (2u >= (uint)array62.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array63 = marginVertices;
				if (30u >= (uint)array63.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x17 = array62[2].x;
				float y17 = array62[2].y;
				array63[30] = new global::UnityEngine.Vector2
				{
					x = x17 + marginTexelX,
					y = y17 - marginTexelY
				};
				global::UnityEngine.Vector2[] array64 = vertices;
				if (2u >= (uint)array64.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array65 = marginVertices;
				if (31u >= (uint)array65.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x18 = array64[2].x;
				float y18 = array64[2].y;
				array65[31] = new global::UnityEngine.Vector2
				{
					x = x18,
					y = y18 - marginTexelY
				};
				marginUvs[28] = new global::UnityEngine.Vector2
				{
					x = 1f
				};
				marginUvs[29] = new global::UnityEngine.Vector2
				{
					x = 1f
				};
				marginUvs[30] = new global::UnityEngine.Vector2
				{
					x = 1f
				};
				marginUvs[31] = new global::UnityEngine.Vector2
				{
					x = 1f
				};
				int[] array66 = triangles;
				int num2 = array66.Length;
				int num3 = 0;
				long num4 = 0L;
				int num5 = 0;
				while (true)
				{
					if ((long)((ulong)(uint)num2 << 32) >= 1L)
					{
						int[] array67 = marginTriangles;
						long num6 = 0L;
						int num7 = 0;
						while (true)
						{
							if ((uint)num6 >= (uint)num2)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)(num3 + num7) >= (uint)array67.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array67[num3 + num7] = array66[(nint)num6] + ((int)(num4 & 0x3FFFFFFFL) << 2);
							if (num6 + 1L >= num2)
							{
								break;
							}
							num6++;
							num7++;
						}
					}
					if (num5 + 1 == 8)
					{
						break;
					}
					num3 += num2;
					num4 = (uint)(num5 + 1);
					num5++;
				}
			}
		}

		private static readonly int DownCount = 7;

		public float Intensity = 0.1f;

		public float scatter = 2f;

		public global::UnityEngine.RenderTexture brightnessBlurBuffer;

		private global::UnityEngine.Mesh textureToSheetMesh;

		private global::UnityEngine.Mesh sheetToTextureMesh;

		private static readonly int margin = 7;

		private global::System.Collections.Generic.List<global::Sekai.Core.Graphics.Bloom.Size> sizeList = new global::System.Collections.Generic.List<global::Sekai.Core.Graphics.Bloom.Size>();

		private global::System.Collections.Generic.List<global::Sekai.Core.Graphics.Bloom.BloomTextureInfo> bloomTextureInfos = new global::System.Collections.Generic.List<global::Sekai.Core.Graphics.Bloom.BloomTextureInfo>();

		private global::UnityEngine.Material bloomMaterial;

		private global::UnityEngine.Material bloomMaterialMeshNow1;

		private global::UnityEngine.Material bloomMaterialMeshNow2;

		private void SetupMaterial()
		{
			if (bloomMaterial == null)
			{
				bloomMaterial = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Hidden/CP/PostEffect/Bloom"));
			}
			if (bloomMaterialMeshNow1 == null)
			{
				bloomMaterialMeshNow1 = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Hidden/CP/PostEffect/Bloom"));
			}
			if (bloomMaterialMeshNow2 == null)
			{
				bloomMaterialMeshNow2 = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Hidden/CP/PostEffect/Bloom"));
			}
		}

		private void SetupTexture(int width, int height)
		{
			sizeList.Clear();
			for (int num = 0; num < DownCount; num++)
			{
				float num2 = global::ReSekai.Decompiler.NativeImports.ldexpf(1f, num);
				global::System.Collections.Generic.List<global::Sekai.Core.Graphics.Bloom.Size> list = sizeList;
				Size item = default;
				long num3;
				if ((float)height / num2 == float.PositiveInfinity)
				{
					num3 = long.MinValue;
				}
				else
				{
					float num4 = (float)height / num2;
					num3 = (long)((ulong)(uint)((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0) << 32);
				}
				uint num5 = (uint)(num3 & 0xFFFFFFFFL);
				long num6;
				if (float.PositiveInfinity == (float)width / num2)
				{
					num6 = 2147483648L;
				}
				else
				{
					float num7 = (float)width / num2;
					num6 = (uint)((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
				}
				item.Width = (int)num5 | (int)(num6 & 0xFFFFFFFFL);
				long num8;
				if ((float)height / num2 == float.PositiveInfinity)
				{
					num8 = long.MinValue;
				}
				else
				{
					float num9 = (float)height / num2;
					num8 = (long)((ulong)(uint)((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0) << 32);
				}
				uint num10 = (uint)((ulong)num8 >> 32);
				long num11;
				if (float.PositiveInfinity == (float)width / num2)
				{
					num11 = 2147483648L;
				}
				else
				{
					float num12 = (float)width / num2;
					num11 = (uint)((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
				}
				item.Height = (int)num10 | (int)((ulong)num11 >> 32);
				list.Add(item);
			}
			Size size = sizeList[0];
			global::System.Collections.Generic.List<global::Sekai.Core.Graphics.Bloom.Size> list2 = sizeList;
			int num13 = margin;
			Size size2 = list2[0];
			Size size3 = sizeList[1];
			int num14 = margin;
			brightnessBlurBuffer = new global::UnityEngine.RenderTexture(size.Width + ((num13 & 0x7FFFFFFF) << 1), size3.Height + size2.Height + ((num14 & 0x3FFFFFFF) << 2), 0, global::UnityEngine.RenderTextureFormat.ARGB32);
			global::System.Collections.Generic.List<global::Sekai.Core.Graphics.Bloom.BloomTextureInfo> list3 = bloomTextureInfos;
			int count = list3.Count;
			list3.Clear();
			global::UnityEngine.Vector2 texelSize = brightnessBlurBuffer.texelSize;
			global::System.Collections.Generic.List<global::Sekai.Core.Graphics.Bloom.Size> list4 = sizeList;
			int num15 = margin;
			Size size4 = list4[0];
			int width2 = brightnessBlurBuffer.width;
			Size size5 = sizeList[0];
			int height2 = brightnessBlurBuffer.height;
			Size size6 = sizeList[0];
			Size size7 = sizeList[0];
			BloomTextureInfo bloomTextureInfo = default;
			bloomTextureInfo = new BloomTextureInfo(size6.Width, size7.Height, new global::UnityEngine.Rect(texelSize.x * (float)num15, texelSize.y * (float)num15, (float)size4.Width / (float)width2, (float)size5.Height / (float)height2), texelSize.x * (float)num15, texelSize.y * (float)num15);
			bloomTextureInfos.Add(bloomTextureInfo);
			Size size8 = sizeList[1];
			int width3 = brightnessBlurBuffer.width;
			Size size9 = sizeList[1];
			int height3 = brightnessBlurBuffer.height;
			BloomTextureInfo bloomTextureInfo2 = bloomTextureInfos[0];
			BloomTextureInfo bloomTextureInfo3 = bloomTextureInfos[0];
			Size size10 = sizeList[1];
			Size size11 = sizeList[1];
			BloomTextureInfo item2 = default;
			item2 = new BloomTextureInfo(size10.Width, size11.Height, new global::UnityEngine.Rect(texelSize.x * (float)num15, texelSize.y * (float)num15 + texelSize.y * (float)num15 + (((global::UnityEngine.Rect)bloomTextureInfo2.TextureMap).y + ((global::UnityEngine.Rect)bloomTextureInfo3.TextureMap).height), (float)size8.Width / (float)width3, (float)size9.Height / (float)height3), texelSize.x * (float)num15, texelSize.y * (float)num15);
			bloomTextureInfos.Add(item2);
			Size size12 = sizeList[2];
			int width4 = brightnessBlurBuffer.width;
			Size size13 = sizeList[2];
			int height4 = brightnessBlurBuffer.height;
			BloomTextureInfo bloomTextureInfo4 = bloomTextureInfos[1];
			BloomTextureInfo bloomTextureInfo5 = bloomTextureInfos[1];
			BloomTextureInfo bloomTextureInfo6 = bloomTextureInfos[0];
			BloomTextureInfo bloomTextureInfo7 = bloomTextureInfos[0];
			Size size14 = sizeList[2];
			Size size15 = sizeList[2];
			BloomTextureInfo item3 = default;
			item3 = new BloomTextureInfo(size14.Width, size15.Height, new global::UnityEngine.Rect(texelSize.x * (float)num15 + texelSize.x * (float)num15 + (((global::UnityEngine.Rect)bloomTextureInfo4.TextureMap).x + ((global::UnityEngine.Rect)bloomTextureInfo5.TextureMap).width), texelSize.y * (float)num15 + texelSize.y * (float)num15 + (((global::UnityEngine.Rect)bloomTextureInfo6.TextureMap).y + ((global::UnityEngine.Rect)bloomTextureInfo7.TextureMap).height), (float)size12.Width / (float)width4, (float)size13.Height / (float)height4), texelSize.x * (float)num15, texelSize.y * (float)num15);
			bloomTextureInfos.Add(item3);
			Size size16 = sizeList[3];
			int width5 = brightnessBlurBuffer.width;
			Size size17 = sizeList[3];
			int height5 = brightnessBlurBuffer.height;
			BloomTextureInfo bloomTextureInfo8 = bloomTextureInfos[1];
			BloomTextureInfo bloomTextureInfo9 = bloomTextureInfos[1];
			BloomTextureInfo bloomTextureInfo10 = bloomTextureInfos[2];
			BloomTextureInfo bloomTextureInfo11 = bloomTextureInfos[2];
			Size size18 = sizeList[3];
			Size size19 = sizeList[3];
			BloomTextureInfo item4 = default;
			item4 = new BloomTextureInfo(size18.Width, size19.Height, new global::UnityEngine.Rect(texelSize.x * (float)num15 + texelSize.x * (float)num15 + (((global::UnityEngine.Rect)bloomTextureInfo8.TextureMap).x + ((global::UnityEngine.Rect)bloomTextureInfo9.TextureMap).width), texelSize.y * (float)num15 + texelSize.y * (float)num15 + (((global::UnityEngine.Rect)bloomTextureInfo10.TextureMap).y + ((global::UnityEngine.Rect)bloomTextureInfo11.TextureMap).height), (float)size16.Width / (float)width5, (float)size17.Height / (float)height5), texelSize.x * (float)num15, texelSize.y * (float)num15);
			bloomTextureInfos.Add(item4);
			Size size20 = sizeList[4];
			int width6 = brightnessBlurBuffer.width;
			Size size21 = sizeList[4];
			int height6 = brightnessBlurBuffer.height;
			BloomTextureInfo bloomTextureInfo12 = bloomTextureInfos[2];
			BloomTextureInfo bloomTextureInfo13 = bloomTextureInfos[2];
			BloomTextureInfo bloomTextureInfo14 = bloomTextureInfos[0];
			BloomTextureInfo bloomTextureInfo15 = bloomTextureInfos[0];
			Size size22 = sizeList[4];
			Size size23 = sizeList[4];
			BloomTextureInfo item5 = default;
			item5 = new BloomTextureInfo(size22.Width, size23.Height, new global::UnityEngine.Rect(texelSize.x * (float)num15 + texelSize.x * (float)num15 + (((global::UnityEngine.Rect)bloomTextureInfo12.TextureMap).x + ((global::UnityEngine.Rect)bloomTextureInfo13.TextureMap).width), texelSize.y * (float)num15 + texelSize.y * (float)num15 + (((global::UnityEngine.Rect)bloomTextureInfo14.TextureMap).y + ((global::UnityEngine.Rect)bloomTextureInfo15.TextureMap).height), (float)size20.Width / (float)width6, (float)size21.Height / (float)height6), texelSize.x * (float)num15, texelSize.y * (float)num15);
			bloomTextureInfos.Add(item5);
			Size size24 = sizeList[5];
			int width7 = brightnessBlurBuffer.width;
			Size size25 = sizeList[5];
			int height7 = brightnessBlurBuffer.height;
			BloomTextureInfo bloomTextureInfo16 = bloomTextureInfos[4];
			BloomTextureInfo bloomTextureInfo17 = bloomTextureInfos[4];
			BloomTextureInfo bloomTextureInfo18 = bloomTextureInfos[0];
			BloomTextureInfo bloomTextureInfo19 = bloomTextureInfos[0];
			Size size26 = sizeList[5];
			Size size27 = sizeList[5];
			BloomTextureInfo item6 = default;
			item6 = new BloomTextureInfo(size26.Width, size27.Height, new global::UnityEngine.Rect(texelSize.x * (float)num15 + texelSize.x * (float)num15 + (((global::UnityEngine.Rect)bloomTextureInfo16.TextureMap).x + ((global::UnityEngine.Rect)bloomTextureInfo17.TextureMap).width), texelSize.y * (float)num15 + texelSize.y * (float)num15 + (((global::UnityEngine.Rect)bloomTextureInfo18.TextureMap).y + ((global::UnityEngine.Rect)bloomTextureInfo19.TextureMap).height), (float)size24.Width / (float)width7, (float)size25.Height / (float)height7), texelSize.x * (float)num15, texelSize.y * (float)num15);
			bloomTextureInfos.Add(item6);
			Size size28 = sizeList[6];
			int width8 = brightnessBlurBuffer.width;
			Size size29 = sizeList[6];
			int height8 = brightnessBlurBuffer.height;
			BloomTextureInfo bloomTextureInfo20 = bloomTextureInfos[4];
			BloomTextureInfo bloomTextureInfo21 = bloomTextureInfos[4];
			BloomTextureInfo bloomTextureInfo22 = bloomTextureInfos[5];
			BloomTextureInfo bloomTextureInfo23 = bloomTextureInfos[5];
			Size size30 = sizeList[6];
			Size size31 = sizeList[6];
			BloomTextureInfo item7 = default;
			item7 = new BloomTextureInfo(size30.Width, size31.Height, new global::UnityEngine.Rect(texelSize.x * (float)num15 + texelSize.x * (float)num15 + (((global::UnityEngine.Rect)bloomTextureInfo20.TextureMap).x + ((global::UnityEngine.Rect)bloomTextureInfo21.TextureMap).width), texelSize.y * (float)num15 + texelSize.y * (float)num15 + (((global::UnityEngine.Rect)bloomTextureInfo22.TextureMap).y + ((global::UnityEngine.Rect)bloomTextureInfo23.TextureMap).height), (float)size28.Width / (float)width8, (float)size29.Height / (float)height8), texelSize.x * (float)num15, texelSize.y * (float)num15);
			bloomTextureInfos.Add(item7);
		}

		private global::UnityEngine.Mesh CreateTextureToSheetMesh()
		{
			global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector2> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Vector2>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector2> list3 = new global::System.Collections.Generic.List<global::UnityEngine.Vector2>();
			global::System.Collections.Generic.List<int> list4 = new global::System.Collections.Generic.List<int>();
			list.Add(new global::UnityEngine.Vector3
			{
				y = 1f
			});
			list.Add(new global::UnityEngine.Vector3
			{
				x = 1f,
				y = 1f
			});
			list.Add(new global::UnityEngine.Vector3
			{
				x = 1f
			});
			list.Add(default);
			list2.Add(new global::UnityEngine.Vector2
			{
				y = 1f
			});
			list2.Add(new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			});
			list2.Add(new global::UnityEngine.Vector2
			{
				x = 1f
			});
			list2.Add(default);
			list3.Add(default);
			list3.Add(default);
			list3.Add(default);
			list3.Add(default);
			list4.Add(0);
			list4.Add(1);
			list4.Add(2);
			list4.Add(0);
			list4.Add(2);
			list4.Add(3);
			for (int num = 0; num < DownCount; num++)
			{
				global::System.Collections.Generic.List<global::Sekai.Core.Graphics.Bloom.BloomTextureInfo> list5 = bloomTextureInfos;
				long num2 = 0L;
				global::System.Collections.Generic.List<global::Sekai.Core.Graphics.Bloom.BloomTextureInfo> list6;
				while (true)
				{
					BloomTextureInfo bloomTextureInfo = list5[num];
					list6 = bloomTextureInfos;
					if (num2 >= bloomTextureInfo.vertices.Length)
					{
						break;
					}
					BloomTextureInfo bloomTextureInfo2 = list6[num];
					if ((uint)num2 >= (uint)bloomTextureInfo2.vertices.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					float x = bloomTextureInfo2.vertices[(nint)num2].x;
					float y = bloomTextureInfo2.vertices[(nint)num2].y;
					list.Add(new global::UnityEngine.Vector3
					{
						x = x,
						y = y
					});
					BloomTextureInfo bloomTextureInfo3 = bloomTextureInfos[num];
					if ((uint)num2 >= (uint)bloomTextureInfo3.uvs.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (list2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					list2.Add(bloomTextureInfo3.uvs[(nint)num2]);
					list3.Add(new global::UnityEngine.Vector2
					{
						x = num,
						y = 1f
					});
					list5 = bloomTextureInfos;
					num2++;
				}
				BloomTextureInfo bloomTextureInfo4 = list6[num];
				global::System.Collections.Generic.List<global::Sekai.Core.Graphics.Bloom.BloomTextureInfo> list7 = bloomTextureInfos;
				int num3 = bloomTextureInfo4.vertices.Length;
				for (long num4 = 0L; num4 < list7[num].triangles.Length; num4++)
				{
					BloomTextureInfo bloomTextureInfo5 = bloomTextureInfos[num];
					if ((uint)num4 >= (uint)bloomTextureInfo5.triangles.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (list4 == null)
					{
						throw new global::System.NullReferenceException();
					}
					list4.Add(bloomTextureInfo5.triangles[(nint)num4] + num * num3);
					list7 = bloomTextureInfos;
				}
			}
			mesh.vertices = list.ToArray();
			mesh.uv = list2.ToArray();
			mesh.uv2 = list3.ToArray();
			mesh.triangles = list4.ToArray();
			return mesh;
		}

		private global::UnityEngine.Mesh CreateSheetToTextureMesh()
		{
			global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector2> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Vector2>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector2> list3 = new global::System.Collections.Generic.List<global::UnityEngine.Vector2>();
			global::System.Collections.Generic.List<int> list4 = new global::System.Collections.Generic.List<int>();
			list.Add(new global::UnityEngine.Vector3
			{
				y = 1f
			});
			list.Add(new global::UnityEngine.Vector3
			{
				x = 1f,
				y = 1f
			});
			list.Add(new global::UnityEngine.Vector3
			{
				x = 1f
			});
			list.Add(default);
			list2.Add(new global::UnityEngine.Vector2
			{
				y = 1f
			});
			list2.Add(new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			});
			list2.Add(new global::UnityEngine.Vector2
			{
				x = 1f
			});
			list2.Add(default);
			list3.Add(new global::UnityEngine.Vector2
			{
				y = 1f
			});
			list3.Add(new global::UnityEngine.Vector2
			{
				y = 1f
			});
			list3.Add(new global::UnityEngine.Vector2
			{
				y = 1f
			});
			list3.Add(new global::UnityEngine.Vector2
			{
				y = 1f
			});
			list4.Add(0);
			list4.Add(1);
			list4.Add(2);
			list4.Add(0);
			list4.Add(2);
			list4.Add(3);
			int num = 0;
			long num2 = 0L;
			while (num < DownCount)
			{
				global::System.Collections.Generic.List<global::Sekai.Core.Graphics.Bloom.BloomTextureInfo> list5 = bloomTextureInfos;
				long num3 = 0L;
				global::System.Collections.Generic.List<global::Sekai.Core.Graphics.Bloom.BloomTextureInfo> list6;
				while (true)
				{
					int num4 = list5[num].vertices.Length;
					list6 = bloomTextureInfos;
					if (num3 >= num4)
					{
						break;
					}
					BloomTextureInfo bloomTextureInfo = list6[num];
					if ((uint)num3 >= (uint)bloomTextureInfo.uvs.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					float x = bloomTextureInfo.uvs[(nint)num3].x;
					float y = bloomTextureInfo.uvs[(nint)num3].y;
					list.Add(new global::UnityEngine.Vector3
					{
						x = x,
						y = y
					});
					BloomTextureInfo bloomTextureInfo2 = bloomTextureInfos[num];
					if ((uint)num3 >= (uint)bloomTextureInfo2.vertices.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (list2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					list2.Add(bloomTextureInfo2.vertices[(nint)num3]);
					list3.Add(new global::UnityEngine.Vector2
					{
						x = num
					});
					list5 = bloomTextureInfos;
					num3++;
				}
				for (long num5 = 0L; num5 < list6[num].triangles.Length; num5++)
				{
					BloomTextureInfo bloomTextureInfo3 = bloomTextureInfos[num];
					if ((uint)num5 >= (uint)bloomTextureInfo3.triangles.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (list4 == null)
					{
						throw new global::System.NullReferenceException();
					}
					list4.Add(bloomTextureInfo3.triangles[(nint)num5] + ((int)(num2 & 0x3FFFFFFFL) << 2));
					list6 = bloomTextureInfos;
				}
				num2 = (uint)(num + 1);
				num++;
			}
			mesh.vertices = list.ToArray();
			mesh.uv = list2.ToArray();
			mesh.uv2 = list3.ToArray();
			mesh.triangles = list4.ToArray();
			return mesh;
		}

		public void Setup(int width, int height)
		{
			Dispose();
			SetupMaterial();
			SetupTexture(width, height);
			textureToSheetMesh = CreateTextureToSheetMesh();
			sheetToTextureMesh = CreateSheetToTextureMesh();
		}

		public void Execute(global::UnityEngine.RenderTexture source, global::UnityEngine.RenderTexture target)
		{
			global::UnityEngine.RenderTexture temporary = global::UnityEngine.RenderTexture.GetTemporary(brightnessBlurBuffer.width, brightnessBlurBuffer.height, 0, global::UnityEngine.RenderTextureFormat.ARGB32);
			DrawBloomSheet(source, temporary);
			bloomMaterial.SetTexture(global::Sekai.ShaderPropertyID.MAIN_TEX_ID, temporary);
			UnityEngine.Graphics.Blit(temporary, brightnessBlurBuffer, bloomMaterial, 1);
			global::UnityEngine.RenderTexture.ReleaseTemporary(temporary);
			DrawBloomTexture(brightnessBlurBuffer, target);
		}

		private void DrawBloomSheet(global::UnityEngine.RenderTexture source, global::UnityEngine.RenderTexture dest)
		{
			UnityEngine.Graphics.SetRenderTarget(dest);
			global::UnityEngine.GL.LoadOrtho();
			bool flag = bloomMaterialMeshNow1.SetPass(0);
			bloomMaterialMeshNow1.SetTexture(global::Sekai.ShaderPropertyID.MAIN_TEX_ID, source);
			UnityEngine.Graphics.DrawMeshNow(textureToSheetMesh, global::UnityEngine.Matrix4x4.identity);
		}

		private void DrawBloomTexture(global::UnityEngine.RenderTexture source, global::UnityEngine.RenderTexture dest)
		{
			UnityEngine.Graphics.SetRenderTarget(dest);
			global::UnityEngine.GL.LoadOrtho();
			int num = 0;
			float num2 = 0f;
			while (num < DownCount)
			{
				float num3 = global::ReSekai.Decompiler.NativeImports.powf(scatter, num);
				num++;
				num2 += num3 * 0.01f;
			}
			bool flag = bloomMaterialMeshNow2.SetPass(2);
			bloomMaterialMeshNow2.SetTexture(global::Sekai.ShaderPropertyID.MAIN_TEX_ID, source);
			bloomMaterialMeshNow2.SetFloat(global::Sekai.ShaderPropertyID.INTENSITY_ID, Intensity);
			bloomMaterialMeshNow2.SetFloat(global::Sekai.ShaderPropertyID.SCATTER_ID, scatter);
			bloomMaterialMeshNow2.SetFloat(global::Sekai.ShaderPropertyID.SCATTER_WEIGHT_ID, 1f / num2);
			UnityEngine.Graphics.DrawMeshNow(sheetToTextureMesh, global::UnityEngine.Vector3.zero, global::UnityEngine.Quaternion.identity);
		}

		public void Dispose()
		{
			if (brightnessBlurBuffer != null)
			{
				brightnessBlurBuffer.Release();
				brightnessBlurBuffer = null;
			}
			if (bloomMaterial != null)
			{
				UnityEngine.Object.DestroyImmediate(bloomMaterial);
			}
			if (bloomMaterialMeshNow1 != null)
			{
				UnityEngine.Object.DestroyImmediate(bloomMaterialMeshNow1);
			}
			if (bloomMaterialMeshNow2 != null)
			{
				UnityEngine.Object.DestroyImmediate(bloomMaterialMeshNow2);
			}
			if (textureToSheetMesh != null)
			{
				UnityEngine.Object.DestroyImmediate(textureToSheetMesh);
			}
			if (sheetToTextureMesh != null)
			{
				UnityEngine.Object.DestroyImmediate(sheetToTextureMesh);
			}
		}
	}
}
