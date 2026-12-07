using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ReSekai.Decompiler;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core.Rendering
{
	public class BloomPass : PostEffectPass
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

			public bool IsEqual(Size destSize)
			{
				if (Width == destSize.Width)
				{
					return Height == destSize.Height;
				}
				return false;
			}
		}

		private struct BloomTextureInfo
		{
			public int Width;

			public int Height;

			public global::UnityEngine.Rect TextureMap;

			public global::UnityEngine.Vector2[] vertices;

			public global::UnityEngine.Vector2[] uvs;

			public global::UnityEngine.Vector2[] sheetVertices;

			public global::UnityEngine.Vector2[] sheetUvs;

			public int[] triangles;

			public BloomTextureInfo(int width, int height, global::UnityEngine.Rect texMap)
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
				sheetUvs = new global::UnityEngine.Vector2[vertices.Length];
				global::UnityEngine.Vector2[] array = vertices;
				long num = 4L;
				while (true)
				{
					int num2 = array.Length;
					if (num + -4L >= num2)
					{
						break;
					}
					if ((uint)(num + -4L) >= (uint)num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Vector2[] array2 = sheetUvs;
					if ((uint)(num + -4L) >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Vector2 vector = array[(nint)(num + -4L)];
					array2[(nint)(num + -4L)] = new global::UnityEngine.Vector2
					{
						x = vector.x * 0.5f + 0.5f,
						y = vector.y * 0.5f + 0.5f
					};
					array = vertices;
					num++;
				}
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
				sheetVertices = new global::UnityEngine.Vector2[uvs.Length];
				global::UnityEngine.Vector2[] array3 = uvs;
				long num3 = 4L;
				while (true)
				{
					int num4 = array3.Length;
					if (num3 + -4L >= num4)
					{
						break;
					}
					if ((uint)(num3 + -4L) >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Vector2[] array4 = sheetVertices;
					global::UnityEngine.Vector2 vector2 = array3[(nint)(num3 + -4L)];
					global::UnityEngine.Vector2 one = global::UnityEngine.Vector2.one;
					array4[(nint)(num3 + -4L)] = new global::UnityEngine.Vector2
					{
						x = vector2.x + vector2.x - one.x,
						y = vector2.y + vector2.y - one.y
					};
					array3 = uvs;
					num3++;
				}
				triangles = new int[6];
				int[] array5 = triangles;
				int num5 = array5.Length;
				array5[0] = 0;
				array5[1] = 1;
				array5[2] = 2;
				array5[3] = 0;
				array5[4] = 2;
				array5[5] = 3;
			}
		}

		private static readonly int MipMapOffset = 1;

		private static readonly int DownCount = 6;

		private global::UnityEngine.Mesh textureToSheetMesh;

		private global::UnityEngine.Mesh sheetToTextureMesh;

		private static readonly int margin = 7;

		private global::System.Collections.Generic.List<global::Sekai.Core.Rendering.BloomPass.Size> sizeList = new global::System.Collections.Generic.List<global::Sekai.Core.Rendering.BloomPass.Size>();

		private Size latestRenderSize;

		private bool isChangedSize;

		private global::System.Collections.Generic.List<global::Sekai.Core.Rendering.BloomPass.BloomTextureInfo> bloomTextureInfos = new global::System.Collections.Generic.List<global::Sekai.Core.Rendering.BloomPass.BloomTextureInfo>();

		private global::UnityEngine.Material bloomMaterial;

		private global::UnityEngine.Material bloomMaterialMeshNow1;

		private global::UnityEngine.Material bloomMaterialMeshNow2;

		private float intensity = 0.2f;

		private float scatter = 2f;

		private global::UnityEngine.RenderTexture renderBuffer;

		private void SetupMaterial()
		{
			if (bloomMaterial == null)
			{
				bloomMaterial = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Hidden/SekaiRP/PostEffect/BloomLegacy"));
			}
			if (bloomMaterialMeshNow1 == null)
			{
				bloomMaterialMeshNow1 = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Hidden/SekaiRP/PostEffect/BloomLegacy"));
			}
			if (bloomMaterialMeshNow2 == null)
			{
				bloomMaterialMeshNow2 = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Hidden/SekaiRP/PostEffect/BloomLegacy"));
			}
		}

		private void SetupTexture(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera, global::UnityEngine.Rendering.CommandBuffer commandBuffer, RenderPassData renderPassData)
		{
			int mipMapOffset = MipMapOffset;
			Size size = latestRenderSize;
			int num;
			if ((mipMapOffset + 1) * renderPassData.PostEffectWidth == size.Width)
			{
				isChangedSize = (mipMapOffset + 1) * renderPassData.PostEffectHeight != size.Height;
				if ((mipMapOffset + 1) * renderPassData.PostEffectHeight == size.Height)
				{
					goto IL_04f6;
				}
				sizeList.Clear();
				num = 0;
			}
			else
			{
				isChangedSize = true;
				sizeList.Clear();
				num = 0;
			}
			while (num < DownCount)
			{
				float num2 = global::ReSekai.Decompiler.NativeImports.ldexpf(1f, num + MipMapOffset);
				global::System.Collections.Generic.List<global::Sekai.Core.Rendering.BloomPass.Size> list = sizeList;
				Size item = default;
				long num3;
				if ((float)(renderPassData.PostEffectHeight * (mipMapOffset + 1)) / num2 == float.PositiveInfinity)
				{
					num3 = long.MinValue;
				}
				else
				{
					float num4 = (float)(renderPassData.PostEffectHeight * (mipMapOffset + 1)) / num2;
					num3 = (long)((ulong)(uint)((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0) << 32);
				}
				uint num5 = (uint)(num3 & 0xFFFFFFFFL);
				long num6;
				if (float.PositiveInfinity == (float)(renderPassData.PostEffectWidth * (mipMapOffset + 1)) / num2)
				{
					num6 = 2147483648L;
				}
				else
				{
					float num7 = (float)(renderPassData.PostEffectWidth * (mipMapOffset + 1)) / num2;
					num6 = (uint)((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
				}
				item.Width = (int)num5 | (int)(num6 & 0xFFFFFFFFL);
				long num8;
				if ((float)(renderPassData.PostEffectHeight * (mipMapOffset + 1)) / num2 == float.PositiveInfinity)
				{
					num8 = long.MinValue;
				}
				else
				{
					float num9 = (float)(renderPassData.PostEffectHeight * (mipMapOffset + 1)) / num2;
					num8 = (long)((ulong)(uint)((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0) << 32);
				}
				uint num10 = (uint)((ulong)num8 >> 32);
				long num11;
				if (float.PositiveInfinity == (float)(renderPassData.PostEffectWidth * (mipMapOffset + 1)) / num2)
				{
					num11 = 2147483648L;
				}
				else
				{
					float num12 = (float)(renderPassData.PostEffectWidth * (mipMapOffset + 1)) / num2;
					num11 = (uint)((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
				}
				item.Height = (int)num10 | (int)((ulong)num11 >> 32);
				list.Add(item);
				num++;
			}
			IL_04f6:
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = default;
			renderTextureDescriptor = new global::UnityEngine.RenderTextureDescriptor((mipMapOffset + 1) * renderPassData.PostEffectWidth, (mipMapOffset + 1) * renderPassData.PostEffectHeight, global::UnityEngine.RenderTextureFormat.ARGB32, 0);
			renderTextureDescriptor.useMipMap = true;
			renderTextureDescriptor.autoGenerateMips = true;
			renderBuffer = global::UnityEngine.RenderTexture.GetTemporary(renderTextureDescriptor);
			commandBuffer.Clear();
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers = RenderProperty.Identifiers;
			int num13 = identifiers.Length;
			commandBuffer.SetRenderTarget(identifiers[6]);
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers2 = RenderProperty.Identifiers;
			int num14 = identifiers2.Length;
			commandBuffer.Blit(identifiers2[1], renderBuffer);
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
			scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
			Size size2 = sizeList[0];
			global::System.Collections.Generic.List<global::Sekai.Core.Rendering.BloomPass.Size> list2 = sizeList;
			int num15 = margin;
			Size size3 = list2[0];
			Size size4 = sizeList[1];
			int num16 = margin;
			commandBuffer.Clear();
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = default;
			renderTextureDescriptor2 = new global::UnityEngine.RenderTextureDescriptor(size2.Width + ((num15 & 0x7FFFFFFF) << 1), size4.Height + size3.Height + ((num16 & 0x3FFFFFFF) << 2), global::UnityEngine.RenderTextureFormat.ARGB32, 0);
			commandBuffer.GetTemporaryRT(RenderProperty.BloomBufferId1, renderTextureDescriptor2, global::UnityEngine.FilterMode.Bilinear);
			commandBuffer.GetTemporaryRT(RenderProperty.BloomBufferId2, renderTextureDescriptor2, global::UnityEngine.FilterMode.Bilinear);
			scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
			if (isChangedSize)
			{
				global::System.Collections.Generic.List<global::Sekai.Core.Rendering.BloomPass.BloomTextureInfo> list3 = bloomTextureInfos;
				int count = list3.Count;
				list3.Clear();
				Size size5 = sizeList[0];
				global::System.Collections.Generic.List<global::Sekai.Core.Rendering.BloomPass.Size> list4 = sizeList;
				int num17 = margin;
				Size size6 = list4[0];
				global::System.Collections.Generic.List<global::Sekai.Core.Rendering.BloomPass.Size> list5 = sizeList;
				int num18 = margin;
				Size size7 = list5[0];
				Size size8 = sizeList[0];
				Size size9 = sizeList[0];
				Size size10 = sizeList[0];
				BloomTextureInfo bloomTextureInfo = default;
				bloomTextureInfo = new BloomTextureInfo(size9.Width, size10.Height, new global::UnityEngine.Rect(-1f, -1f, (float)size7.Width / (float)(size2.Width + ((num15 & 0x7FFFFFFF) << 1)) + (float)size7.Width / (float)(size2.Width + ((num15 & 0x7FFFFFFF) << 1)), (float)size8.Height / (float)(size4.Height + size3.Height + ((num16 & 0x3FFFFFFF) << 2)) + (float)size8.Height / (float)(size4.Height + size3.Height + ((num16 & 0x3FFFFFFF) << 2))));
				bloomTextureInfos.Add(bloomTextureInfo);
				Size size11 = sizeList[1];
				Size size12 = sizeList[1];
				BloomTextureInfo bloomTextureInfo2 = bloomTextureInfos[0];
				BloomTextureInfo bloomTextureInfo3 = bloomTextureInfos[0];
				Size size13 = sizeList[1];
				Size size14 = sizeList[1];
				BloomTextureInfo item2 = default;
				item2 = new BloomTextureInfo(size13.Width, size14.Height, new global::UnityEngine.Rect(-1f, 1f / (float)size6.Height * (float)num18 + 1f / (float)size6.Height * (float)num18 + (((global::UnityEngine.Rect)bloomTextureInfo2.TextureMap).y + ((global::UnityEngine.Rect)bloomTextureInfo3.TextureMap).height), (float)size11.Width / (float)(size2.Width + ((num15 & 0x7FFFFFFF) << 1)) + (float)size11.Width / (float)(size2.Width + ((num15 & 0x7FFFFFFF) << 1)), (float)size12.Height / (float)(size4.Height + size3.Height + ((num16 & 0x3FFFFFFF) << 2)) + (float)size12.Height / (float)(size4.Height + size3.Height + ((num16 & 0x3FFFFFFF) << 2))));
				bloomTextureInfos.Add(item2);
				Size size15 = sizeList[2];
				Size size16 = sizeList[2];
				BloomTextureInfo bloomTextureInfo4 = bloomTextureInfos[1];
				BloomTextureInfo bloomTextureInfo5 = bloomTextureInfos[1];
				BloomTextureInfo bloomTextureInfo6 = bloomTextureInfos[0];
				BloomTextureInfo bloomTextureInfo7 = bloomTextureInfos[0];
				Size size17 = sizeList[2];
				Size size18 = sizeList[2];
				BloomTextureInfo item3 = default;
				item3 = new BloomTextureInfo(size17.Width, size18.Height, new global::UnityEngine.Rect(1f / (float)size5.Width * (float)num17 + 1f / (float)size5.Width * (float)num17 + (((global::UnityEngine.Rect)bloomTextureInfo4.TextureMap).x + ((global::UnityEngine.Rect)bloomTextureInfo5.TextureMap).width), 1f / (float)size6.Height * (float)num18 + 1f / (float)size6.Height * (float)num18 + (((global::UnityEngine.Rect)bloomTextureInfo6.TextureMap).y + ((global::UnityEngine.Rect)bloomTextureInfo7.TextureMap).height), (float)size15.Width / (float)(size2.Width + ((num15 & 0x7FFFFFFF) << 1)) + (float)size15.Width / (float)(size2.Width + ((num15 & 0x7FFFFFFF) << 1)), (float)size16.Height / (float)(size4.Height + size3.Height + ((num16 & 0x3FFFFFFF) << 2)) + (float)size16.Height / (float)(size4.Height + size3.Height + ((num16 & 0x3FFFFFFF) << 2))));
				bloomTextureInfos.Add(item3);
				Size size19 = sizeList[3];
				Size size20 = sizeList[3];
				BloomTextureInfo bloomTextureInfo8 = bloomTextureInfos[1];
				BloomTextureInfo bloomTextureInfo9 = bloomTextureInfos[1];
				BloomTextureInfo bloomTextureInfo10 = bloomTextureInfos[2];
				BloomTextureInfo bloomTextureInfo11 = bloomTextureInfos[2];
				Size size21 = sizeList[3];
				Size size22 = sizeList[3];
				BloomTextureInfo item4 = default;
				item4 = new BloomTextureInfo(size21.Width, size22.Height, new global::UnityEngine.Rect(1f / (float)size5.Width * (float)num17 + 1f / (float)size5.Width * (float)num17 + (((global::UnityEngine.Rect)bloomTextureInfo8.TextureMap).x + ((global::UnityEngine.Rect)bloomTextureInfo9.TextureMap).width), 1f / (float)size6.Height * (float)num18 + 1f / (float)size6.Height * (float)num18 + (((global::UnityEngine.Rect)bloomTextureInfo10.TextureMap).y + ((global::UnityEngine.Rect)bloomTextureInfo11.TextureMap).height), (float)size19.Width / (float)(size2.Width + ((num15 & 0x7FFFFFFF) << 1)) + (float)size19.Width / (float)(size2.Width + ((num15 & 0x7FFFFFFF) << 1)), (float)size20.Height / (float)(size4.Height + size3.Height + ((num16 & 0x3FFFFFFF) << 2)) + (float)size20.Height / (float)(size4.Height + size3.Height + ((num16 & 0x3FFFFFFF) << 2))));
				bloomTextureInfos.Add(item4);
				Size size23 = sizeList[4];
				Size size24 = sizeList[4];
				BloomTextureInfo bloomTextureInfo12 = bloomTextureInfos[2];
				BloomTextureInfo bloomTextureInfo13 = bloomTextureInfos[2];
				BloomTextureInfo bloomTextureInfo14 = bloomTextureInfos[0];
				BloomTextureInfo bloomTextureInfo15 = bloomTextureInfos[0];
				Size size25 = sizeList[4];
				Size size26 = sizeList[4];
				BloomTextureInfo item5 = default;
				item5 = new BloomTextureInfo(size25.Width, size26.Height, new global::UnityEngine.Rect(1f / (float)size5.Width * (float)num17 + 1f / (float)size5.Width * (float)num17 + (((global::UnityEngine.Rect)bloomTextureInfo12.TextureMap).x + ((global::UnityEngine.Rect)bloomTextureInfo13.TextureMap).width), 1f / (float)size6.Height * (float)num18 + 1f / (float)size6.Height * (float)num18 + (((global::UnityEngine.Rect)bloomTextureInfo14.TextureMap).y + ((global::UnityEngine.Rect)bloomTextureInfo15.TextureMap).height), (float)size23.Width / (float)(size2.Width + ((num15 & 0x7FFFFFFF) << 1)) + (float)size23.Width / (float)(size2.Width + ((num15 & 0x7FFFFFFF) << 1)), (float)size24.Height / (float)(size4.Height + size3.Height + ((num16 & 0x3FFFFFFF) << 2)) + (float)size24.Height / (float)(size4.Height + size3.Height + ((num16 & 0x3FFFFFFF) << 2))));
				bloomTextureInfos.Add(item5);
				Size size27 = sizeList[5];
				Size size28 = sizeList[5];
				BloomTextureInfo bloomTextureInfo16 = bloomTextureInfos[4];
				BloomTextureInfo bloomTextureInfo17 = bloomTextureInfos[4];
				BloomTextureInfo bloomTextureInfo18 = bloomTextureInfos[0];
				BloomTextureInfo bloomTextureInfo19 = bloomTextureInfos[0];
				Size size29 = sizeList[5];
				Size size30 = sizeList[5];
				BloomTextureInfo item6 = default;
				item6 = new BloomTextureInfo(size29.Width, size30.Height, new global::UnityEngine.Rect(1f / (float)size5.Width * (float)num17 + 1f / (float)size5.Width * (float)num17 + (((global::UnityEngine.Rect)bloomTextureInfo16.TextureMap).x + ((global::UnityEngine.Rect)bloomTextureInfo17.TextureMap).width), 1f / (float)size6.Height * (float)num18 + 1f / (float)size6.Height * (float)num18 + (((global::UnityEngine.Rect)bloomTextureInfo18.TextureMap).y + ((global::UnityEngine.Rect)bloomTextureInfo19.TextureMap).height), (float)size27.Width / (float)(size2.Width + ((num15 & 0x7FFFFFFF) << 1)) + (float)size27.Width / (float)(size2.Width + ((num15 & 0x7FFFFFFF) << 1)), (float)size28.Height / (float)(size4.Height + size3.Height + ((num16 & 0x3FFFFFFF) << 2)) + (float)size28.Height / (float)(size4.Height + size3.Height + ((num16 & 0x3FFFFFFF) << 2))));
				bloomTextureInfos.Add(item6);
			}
			latestRenderSize = new Size
			{
				Width = (mipMapOffset + 1) * renderPassData.PostEffectWidth,
				Height = (mipMapOffset + 1) * renderPassData.PostEffectHeight
			};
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
				x = -1f,
				y = 1f
			});
			list.Add(new global::UnityEngine.Vector3
			{
				x = 1f,
				y = 1f
			});
			list.Add(new global::UnityEngine.Vector3
			{
				x = 1f,
				y = -1f
			});
			list.Add(new global::UnityEngine.Vector3
			{
				x = -1f,
				y = -1f
			});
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
				global::System.Collections.Generic.List<global::Sekai.Core.Rendering.BloomPass.BloomTextureInfo> list5 = bloomTextureInfos;
				long num2 = 0L;
				global::System.Collections.Generic.List<global::Sekai.Core.Rendering.BloomPass.BloomTextureInfo> list6;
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
						x = num + MipMapOffset,
						y = 1f
					});
					list5 = bloomTextureInfos;
					num2++;
				}
				BloomTextureInfo bloomTextureInfo4 = list6[num];
				global::System.Collections.Generic.List<global::Sekai.Core.Rendering.BloomPass.BloomTextureInfo> list7 = bloomTextureInfos;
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
				x = -1f,
				y = 1f
			});
			list.Add(new global::UnityEngine.Vector3
			{
				x = 1f,
				y = 1f
			});
			list.Add(new global::UnityEngine.Vector3
			{
				x = 1f,
				y = -1f
			});
			list.Add(new global::UnityEngine.Vector3
			{
				x = -1f,
				y = -1f
			});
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
				global::System.Collections.Generic.List<global::Sekai.Core.Rendering.BloomPass.BloomTextureInfo> list5 = bloomTextureInfos;
				long num3 = 0L;
				global::System.Collections.Generic.List<global::Sekai.Core.Rendering.BloomPass.BloomTextureInfo> list6;
				while (true)
				{
					int num4 = list5[num].vertices.Length;
					list6 = bloomTextureInfos;
					if (num3 >= num4)
					{
						break;
					}
					BloomTextureInfo bloomTextureInfo = list6[num];
					if ((uint)num3 >= (uint)bloomTextureInfo.sheetVertices.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					float x = bloomTextureInfo.sheetVertices[(nint)num3].x;
					float y = bloomTextureInfo.sheetVertices[(nint)num3].y;
					list.Add(new global::UnityEngine.Vector3
					{
						x = x,
						y = y
					});
					BloomTextureInfo bloomTextureInfo2 = bloomTextureInfos[num];
					if ((uint)num3 >= (uint)bloomTextureInfo2.sheetUvs.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (list2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					list2.Add(bloomTextureInfo2.sheetUvs[(nint)num3]);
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

		public override void Setup()
		{
			SetupMaterial();
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera, RenderPassData renderPassData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get("BloomPass");
			intensity = renderPassData.CameraData.BloomIntensity;
			scatter = renderPassData.CameraData.BloomScatter;
			SetupMaterial();
			SetupTexture(context, null, commandBuffer, renderPassData);
			if (isChangedSize)
			{
				if (textureToSheetMesh != null)
				{
					UnityEngine.Object.DestroyImmediate(textureToSheetMesh);
				}
				if (sheetToTextureMesh != null)
				{
					UnityEngine.Object.DestroyImmediate(sheetToTextureMesh);
				}
				textureToSheetMesh = CreateTextureToSheetMesh();
				sheetToTextureMesh = CreateSheetToTextureMesh();
			}
			DrawBloomSheet(context, camera, commandBuffer);
			DrawBlur(context, null, commandBuffer);
			DrawBloomTexture(context, camera, commandBuffer);
			ReleaseTextures(context, null, commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}

		private void DrawBloomSheet(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera, global::UnityEngine.Rendering.CommandBuffer commandBuffer)
		{
			commandBuffer.Clear();
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(RenderProperty).TypeHandle);
			commandBuffer.SetRenderTarget(RenderProperty.BloomIdentifier1);
			commandBuffer.SetGlobalTexture(RenderProperty.BloomTexProperty, renderBuffer);
			commandBuffer.SetViewProjectionMatrices(global::UnityEngine.Matrix4x4.identity, global::UnityEngine.Matrix4x4.identity);
			commandBuffer.DrawMesh(textureToSheetMesh, global::UnityEngine.Matrix4x4.identity, bloomMaterialMeshNow1, 0, 0);
			commandBuffer.SetViewProjectionMatrices(camera.worldToCameraMatrix, camera.projectionMatrix);
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
		}

		private void DrawBlur(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera, global::UnityEngine.Rendering.CommandBuffer commandBuffer)
		{
			commandBuffer.Clear();
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(RenderProperty).TypeHandle);
			commandBuffer.SetGlobalTexture(RenderProperty.BloomTexProperty, RenderProperty.BloomIdentifier1);
			commandBuffer.Blit(RenderProperty.BloomIdentifier1, RenderProperty.BloomIdentifier2, bloomMaterial, 1);
			commandBuffer.SetGlobalTexture(RenderProperty.BloomTexProperty, RenderProperty.BloomIdentifier2);
			commandBuffer.Blit(RenderProperty.BloomIdentifier2, RenderProperty.BloomIdentifier1, bloomMaterial, 2);
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
		}

		private void DrawBloomTexture(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera, global::UnityEngine.Rendering.CommandBuffer commandBuffer)
		{
			commandBuffer.Clear();
			global::UnityEngine.Rendering.RenderTargetIdentifier[] identifiers = RenderProperty.Identifiers;
			int num = identifiers.Length;
			commandBuffer.SetRenderTarget(identifiers[6]);
			int num2 = 0;
			float num3 = 0f;
			while (num2 < DownCount)
			{
				float num4 = global::ReSekai.Decompiler.NativeImports.powf(scatter, num2);
				num2++;
				num3 += num4 * 0.01f;
			}
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(RenderProperty).TypeHandle);
			commandBuffer.SetGlobalTexture(RenderProperty.BloomTexProperty, RenderProperty.BloomIdentifier1);
			commandBuffer.SetGlobalFloat(RenderProperty.BloomIntensityProperty, intensity);
			commandBuffer.SetGlobalFloat(RenderProperty.BloomScatterProperty, scatter);
			commandBuffer.SetGlobalFloat(RenderProperty.BloomScatterWeightProperty, 1f / num3);
			commandBuffer.SetViewProjectionMatrices(global::UnityEngine.Matrix4x4.identity, global::UnityEngine.Matrix4x4.identity);
			commandBuffer.DrawMesh(sheetToTextureMesh, global::UnityEngine.Matrix4x4.identity, bloomMaterialMeshNow2, 0, 3);
			commandBuffer.SetViewProjectionMatrices(camera.worldToCameraMatrix, camera.projectionMatrix);
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
		}

		private void ReleaseTextures(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera, global::UnityEngine.Rendering.CommandBuffer commandBuffer)
		{
			if (renderBuffer != null)
			{
				global::UnityEngine.RenderTexture.ReleaseTemporary(renderBuffer);
				renderBuffer = null;
			}
			commandBuffer.Clear();
			commandBuffer.ReleaseTemporaryRT(RenderProperty.BloomBufferId1);
			commandBuffer.ReleaseTemporaryRT(RenderProperty.BloomBufferId2);
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
		}

		public override void Dispose()
		{
			if (textureToSheetMesh != null)
			{
				UnityEngine.Object.DestroyImmediate(textureToSheetMesh);
			}
			if (sheetToTextureMesh != null)
			{
				UnityEngine.Object.DestroyImmediate(sheetToTextureMesh);
			}
			if (renderBuffer != null)
			{
				global::UnityEngine.RenderTexture.ReleaseTemporary(renderBuffer);
				renderBuffer = null;
			}
		}
	}
}
