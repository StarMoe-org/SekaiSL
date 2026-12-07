using System;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	public static class Blitter
	{
		private static class BlitShaderIDs
		{
			public static readonly int _BlitTexture = global::UnityEngine.Shader.PropertyToID("_BlitTexture");

			public static readonly int _BlitCubeTexture = global::UnityEngine.Shader.PropertyToID("_BlitCubeTexture");

			public static readonly int _BlitScaleBias = global::UnityEngine.Shader.PropertyToID("_BlitScaleBias");

			public static readonly int _BlitScaleBiasRt = global::UnityEngine.Shader.PropertyToID("_BlitScaleBiasRt");

			public static readonly int _BlitMipLevel = global::UnityEngine.Shader.PropertyToID("_BlitMipLevel");

			public static readonly int _BlitTextureSize = global::UnityEngine.Shader.PropertyToID("_BlitTextureSize");

			public static readonly int _BlitPaddingSize = global::UnityEngine.Shader.PropertyToID("_BlitPaddingSize");

			public static readonly int _BlitDecodeInstructions = global::UnityEngine.Shader.PropertyToID("_BlitDecodeInstructions");

			public static readonly int _InputDepth = global::UnityEngine.Shader.PropertyToID("_InputDepthTexture");
		}

		private static global::UnityEngine.Material s_Blit;

		private static global::UnityEngine.Material s_BlitTexArray;

		private static global::UnityEngine.Material s_BlitTexArraySingleSlice;

		private static global::UnityEngine.Material s_BlitColorAndDepth;

		private static global::UnityEngine.MaterialPropertyBlock s_PropertyBlock = new global::UnityEngine.MaterialPropertyBlock();

		private static global::UnityEngine.Mesh s_TriangleMesh;

		private static global::UnityEngine.Mesh s_QuadMesh;

		private static LocalKeyword s_DecodeHdrKeyword;

		public static void Initialize(global::UnityEngine.Shader blitPS, global::UnityEngine.Shader blitColorAndDepthPS)
		{
			if (!(s_Blit != null))
			{
				s_Blit = CoreUtils.CreateEngineMaterial(blitPS);
				s_BlitColorAndDepth = CoreUtils.CreateEngineMaterial(blitColorAndDepthPS);
				LocalKeyword localKeyword = default;
				s_DecodeHdrKeyword = new LocalKeyword(blitPS, "BLIT_DECODE_HDR");
				if (TextureXR.useTexArray)
				{
					s_Blit.EnableKeyword("DISABLE_TEXTURE2D_X_ARRAY");
					s_BlitTexArray = CoreUtils.CreateEngineMaterial(blitPS);
					s_BlitTexArraySingleSlice = CoreUtils.CreateEngineMaterial(blitPS);
					s_BlitTexArraySingleSlice.EnableKeyword("BLIT_SINGLE_SLICE");
				}
				if (global::UnityEngine.SystemInfo.graphicsShaderLevel <= 29)
				{
					bool usesReversedZBuffer = global::UnityEngine.SystemInfo.usesReversedZBuffer;
					if (!s_TriangleMesh)
					{
						s_TriangleMesh = new global::UnityEngine.Mesh();
						s_TriangleMesh.vertices = GetFullScreenTriangleVertexPosition((!usesReversedZBuffer) ? (-1f) : 1f);
						s_TriangleMesh.uv = GetFullScreenTriangleTexCoord();
						global::UnityEngine.Mesh mesh = s_TriangleMesh;
						int[] array = new int[3];
						int num = array.Length;
						array[1] = 1;
						array[2] = 2;
						mesh.triangles = array;
					}
					if (!s_QuadMesh)
					{
						s_QuadMesh = new global::UnityEngine.Mesh();
						s_QuadMesh.vertices = GetQuadVertexPosition((!usesReversedZBuffer) ? (-1f) : 1f);
						s_QuadMesh.uv = GetQuadTexCoord();
						s_QuadMesh.triangles = new int[6] { 0, 1, 2, 0, 2, 3 };
					}
				}
				return;
			}
			throw new global::System.Exception("Blitter is already initialized. Please only initialize the blitter once or you will leak engine resources. If you need to re-initialize the blitter with different shaders destroy & recreate it.");
			static global::UnityEngine.Vector2[] GetFullScreenTriangleTexCoord()
			{
				global::UnityEngine.Vector2[] array2 = new global::UnityEngine.Vector2[3];
				long num2 = 0L;
				int num3 = 0;
				bool flag = false;
				while (true)
				{
					float y = ((!global::UnityEngine.SystemInfo.graphicsUVStartsAtTop) ? ((float)(int)((flag ? 1u : 0u) << 1)) : (1f - (float)(int)((flag ? 1u : 0u) << 1)));
					array2[(nint)num2] = new global::UnityEngine.Vector2
					{
						x = (num3 & 1) << 1,
						y = y
					};
					if (num2 + 1L == 3L)
					{
						break;
					}
					long num4 = num2 + 1L;
					int num5 = num3 + 1;
					flag = (((ulong)(num2 + 1L) >> 1) & 1L) != 0L;
					num3 = num5;
					num2 = num4;
				}
				return array2;
			}
			static global::UnityEngine.Vector3[] GetFullScreenTriangleVertexPosition(float z)
			{
				global::UnityEngine.Vector3[] array2Local2 = new global::UnityEngine.Vector3[3];
				long num2 = 0L;
				bool flag = false;
				bool flag2 = false;
				while (true)
				{
					array2Local2[(nint)num2] = new global::UnityEngine.Vector3
					{
						x = (float)(int)((flag ? 1u : 0u) << 1) + (float)(int)((flag ? 1u : 0u) << 1) + -1f,
						y = (float)(int)((flag2 ? 1u : 0u) << 1) + (float)(int)((flag2 ? 1u : 0u) << 1) + -1f,
						z = z
					};
					if (num2 + 1L == 3L)
					{
						break;
					}
					long num3Local2 = num2 + 1L;
					bool flag3 = !flag;
					flag2 = (((ulong)(num2 + 1L) >> 1) & 1L) != 0L;
					flag = flag3;
					num2 = num3Local2;
				}
				return array2Local2;
			}
			static global::UnityEngine.Vector2[] GetQuadTexCoord()
			{
				global::UnityEngine.Vector2[] array2Local3 = new global::UnityEngine.Vector2[4];
				long num2 = 0L;
				bool flag = false;
				bool flag2 = false;
				while (true)
				{
					bool graphicsUVStartsAtTop = global::UnityEngine.SystemInfo.graphicsUVStartsAtTop;
					array2Local3[(nint)num2] = new global::UnityEngine.Vector2
					{
						x = (uint)(((ulong)num2 >> 1) & 0x7FFFFFFFL),
						y = ((!graphicsUVStartsAtTop) ? ((float)(((flag != flag2) ? 1u : 0u) & 1u)) : (1f - (float)(((flag != flag2) ? 1u : 0u) & 1u)))
					};
					if (num2 + 1L == 4L)
					{
						break;
					}
					long num3Local3 = num2 + 1L;
					bool flag3 = !flag;
					flag2 = (((ulong)(num2 + 1L) >> 1) & 1L) != 0L;
					flag = flag3;
					num2 = num3Local3;
				}
				return array2Local3;
			}
			static global::UnityEngine.Vector3[] GetQuadVertexPosition(float z)
			{
				global::UnityEngine.Vector3[] array2Local4 = new global::UnityEngine.Vector3[4];
				long num2 = 0L;
				bool flag = true;
				bool flag2 = false;
				while (true)
				{
					array2Local4[(nint)num2] = new global::UnityEngine.Vector3
					{
						x = (uint)(((ulong)num2 >> 1) & 0x7FFFFFFFL),
						y = (((flag != flag2) ? 1u : 0u) & 1u),
						z = z
					};
					if (num2 + 1L == 4L)
					{
						break;
					}
					long num3Local4 = num2 + 1L;
					bool flag3 = !flag;
					flag2 = (((ulong)(num2 + 1L) >> 1) & 1L) != 0L;
					flag = flag3;
					num2 = num3Local4;
				}
				return array2Local4;
			}
		}

		public static void Cleanup()
		{
			CoreUtils.Destroy(s_Blit);
			s_Blit = null;
			CoreUtils.Destroy(s_BlitColorAndDepth);
			s_BlitColorAndDepth = null;
			CoreUtils.Destroy(s_BlitTexArray);
			s_BlitTexArray = null;
			CoreUtils.Destroy(s_BlitTexArraySingleSlice);
			s_BlitTexArraySingleSlice = null;
			CoreUtils.Destroy(s_TriangleMesh);
			s_TriangleMesh = null;
			CoreUtils.Destroy(s_QuadMesh);
			s_QuadMesh = null;
		}

		public static global::UnityEngine.Material GetBlitMaterial(TextureDimension dimension, bool singleSlice = false)
		{
			if (dimension == TextureDimension.Tex2DArray)
			{
				if (singleSlice)
				{
					return s_BlitTexArraySingleSlice;
				}
				return s_BlitTexArray;
			}
			return s_Blit;
		}

		private static void DrawTriangle(CommandBuffer cmd, global::UnityEngine.Material material, int shaderPass)
		{
			if (global::UnityEngine.SystemInfo.graphicsShaderLevel > 29)
			{
				global::UnityEngine.Matrix4x4 identity = global::UnityEngine.Matrix4x4.identity;
				if (cmd == null)
				{
					throw new global::System.NullReferenceException();
				}
				cmd.DrawProcedural(identity, material, shaderPass, global::UnityEngine.MeshTopology.Triangles, 3, 1, s_PropertyBlock);
				return;
			}
			global::UnityEngine.Mesh mesh = s_TriangleMesh;
			global::UnityEngine.Matrix4x4 identity2 = global::UnityEngine.Matrix4x4.identity;
			if (cmd == null)
			{
				throw new global::System.NullReferenceException();
			}
			cmd.DrawMesh(mesh, identity2, material, 0, shaderPass, s_PropertyBlock);
		}

		internal static void DrawQuad(CommandBuffer cmd, global::UnityEngine.Material material, int shaderPass)
		{
			if (global::UnityEngine.SystemInfo.graphicsShaderLevel > 29)
			{
				global::UnityEngine.Matrix4x4 identity = global::UnityEngine.Matrix4x4.identity;
				if (cmd == null)
				{
					throw new global::System.NullReferenceException();
				}
				cmd.DrawProcedural(identity, material, shaderPass, global::UnityEngine.MeshTopology.Quads, 4, 1, s_PropertyBlock);
				return;
			}
			global::UnityEngine.Mesh mesh = s_QuadMesh;
			global::UnityEngine.Matrix4x4 identity2 = global::UnityEngine.Matrix4x4.identity;
			if (cmd == null)
			{
				throw new global::System.NullReferenceException();
			}
			cmd.DrawMesh(mesh, identity2, material, 0, shaderPass, s_PropertyBlock);
		}

		public static void BlitTexture(CommandBuffer cmd, RTHandle source, global::UnityEngine.Vector4 scaleBias, float mipLevel, bool bilinear)
		{
			s_PropertyBlock.SetFloat(BlitShaderIDs._BlitMipLevel, mipLevel);
			BlitTexture(cmd, source, scaleBias, GetBlitMaterial(TextureXR.dimension), bilinear ? 1 : 0);
		}

		public static void BlitTexture2D(CommandBuffer cmd, RTHandle source, global::UnityEngine.Vector4 scaleBias, float mipLevel, bool bilinear)
		{
			s_PropertyBlock.SetFloat(BlitShaderIDs._BlitMipLevel, mipLevel);
			BlitTexture(cmd, source, scaleBias, GetBlitMaterial(TextureDimension.Tex2D), bilinear ? 1 : 0);
		}

		public static void BlitColorAndDepth(CommandBuffer cmd, global::UnityEngine.Texture sourceColor, global::UnityEngine.RenderTexture sourceDepth, global::UnityEngine.Vector4 scaleBias, float mipLevel, bool blitDepth)
		{
			s_PropertyBlock.SetFloat(BlitShaderIDs._BlitMipLevel, mipLevel);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBias, scaleBias);
			s_PropertyBlock.SetTexture(BlitShaderIDs._BlitTexture, sourceColor);
			if (blitDepth)
			{
				s_PropertyBlock.SetTexture(BlitShaderIDs._InputDepth, sourceDepth, RenderTextureSubElement.Depth);
			}
			DrawTriangle(cmd, s_BlitColorAndDepth, blitDepth ? 1 : 0);
		}

		public static void BlitTexture(CommandBuffer cmd, RTHandle source, global::UnityEngine.Vector4 scaleBias, global::UnityEngine.Material material, int pass)
		{
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBias, scaleBias);
			s_PropertyBlock.SetTexture(BlitShaderIDs._BlitTexture, source);
			DrawTriangle(cmd, material, pass);
		}

		public static void BlitTexture(CommandBuffer cmd, RenderTargetIdentifier source, global::UnityEngine.Vector4 scaleBias, global::UnityEngine.Material material, int pass)
		{
			s_PropertyBlock.Clear();
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBias, scaleBias);
			cmd.SetGlobalTexture(BlitShaderIDs._BlitTexture, source);
			DrawTriangle(cmd, material, pass);
		}

		public static void BlitTexture(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, global::UnityEngine.Material material, int pass)
		{
			s_PropertyBlock.Clear();
			global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = s_PropertyBlock;
			int blitScaleBias = BlitShaderIDs._BlitScaleBias;
			float x = global::UnityEngine.Vector2.one.x;
			float y = global::UnityEngine.Vector2.one.y;
			materialPropertyBlock.SetVector(blitScaleBias, new global::UnityEngine.Vector4
			{
				x = x,
				y = y
			});
			cmd.SetGlobalTexture(BlitShaderIDs._BlitTexture, source);
			cmd.SetRenderTarget(destination);
			DrawTriangle(cmd, material, pass);
		}

		public static void BlitTexture(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, global::UnityEngine.Material material, int pass)
		{
			s_PropertyBlock.Clear();
			global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = s_PropertyBlock;
			int blitScaleBias = BlitShaderIDs._BlitScaleBias;
			float x = global::UnityEngine.Vector2.one.x;
			float y = global::UnityEngine.Vector2.one.y;
			materialPropertyBlock.SetVector(blitScaleBias, new global::UnityEngine.Vector4
			{
				x = x,
				y = y
			});
			cmd.SetGlobalTexture(BlitShaderIDs._BlitTexture, source);
			cmd.SetRenderTarget(destination, loadAction, storeAction);
			DrawTriangle(cmd, material, pass);
		}

		public static void BlitTexture(CommandBuffer cmd, global::UnityEngine.Vector4 scaleBias, global::UnityEngine.Material material, int pass)
		{
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBias, scaleBias);
			DrawTriangle(cmd, material, pass);
		}

		public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, float mipLevel = 0f, bool bilinear = false)
		{
			float y;
			float x2;
			if (source.useScaling)
			{
				RTHandleProperties rtHandleProperties = source.rtHandleProperties;
				RTHandleProperties rtHandleProperties2 = source.rtHandleProperties;
				float x = rtHandleProperties.rtHandleScale.x;
				y = rtHandleProperties2.rtHandleScale.y;
				x2 = x;
			}
			else
			{
				x2 = global::UnityEngine.Vector2.one.x;
				y = global::UnityEngine.Vector2.one.y;
			}
			CoreUtils.SetRenderTarget(cmd, destination);
			BlitTexture(cmd, source, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y
			}, mipLevel, bilinear);
		}

		public static void BlitCameraTexture2D(CommandBuffer cmd, RTHandle source, RTHandle destination, float mipLevel = 0f, bool bilinear = false)
		{
			float y;
			float x2;
			if (source.useScaling)
			{
				RTHandleProperties rtHandleProperties = source.rtHandleProperties;
				RTHandleProperties rtHandleProperties2 = source.rtHandleProperties;
				float x = rtHandleProperties.rtHandleScale.x;
				y = rtHandleProperties2.rtHandleScale.y;
				x2 = x;
			}
			else
			{
				x2 = global::UnityEngine.Vector2.one.x;
				y = global::UnityEngine.Vector2.one.y;
			}
			CoreUtils.SetRenderTarget(cmd, destination);
			BlitTexture2D(cmd, source, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y
			}, mipLevel, bilinear);
		}

		public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, global::UnityEngine.Material material, int pass)
		{
			float y;
			float x2;
			if (source.useScaling)
			{
				RTHandleProperties rtHandleProperties = source.rtHandleProperties;
				RTHandleProperties rtHandleProperties2 = source.rtHandleProperties;
				float x = rtHandleProperties.rtHandleScale.x;
				y = rtHandleProperties2.rtHandleScale.y;
				x2 = x;
			}
			else
			{
				x2 = global::UnityEngine.Vector2.one.x;
				y = global::UnityEngine.Vector2.one.y;
			}
			CoreUtils.SetRenderTarget(cmd, destination);
			BlitTexture(cmd, source, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y
			}, material, pass);
		}

		public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, global::UnityEngine.Material material, int pass)
		{
			float y;
			float x2;
			if (source.useScaling)
			{
				RTHandleProperties rtHandleProperties = source.rtHandleProperties;
				RTHandleProperties rtHandleProperties2 = source.rtHandleProperties;
				float x = rtHandleProperties.rtHandleScale.x;
				y = rtHandleProperties2.rtHandleScale.y;
				x2 = x;
			}
			else
			{
				x2 = global::UnityEngine.Vector2.one.x;
				y = global::UnityEngine.Vector2.one.y;
			}
			CoreUtils.SetRenderTarget(cmd, destination, loadAction, storeAction, ClearFlag.None, default);
			BlitTexture(cmd, source, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y
			}, material, pass);
		}

		public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, global::UnityEngine.Vector4 scaleBias, float mipLevel = 0f, bool bilinear = false)
		{
			CoreUtils.SetRenderTarget(cmd, destination);
			BlitTexture(cmd, source, scaleBias, mipLevel, bilinear);
		}

		public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, global::UnityEngine.Rect destViewport, float mipLevel = 0f, bool bilinear = false)
		{
			float y;
			float x2;
			if (source.useScaling)
			{
				RTHandleProperties rtHandleProperties = source.rtHandleProperties;
				RTHandleProperties rtHandleProperties2 = source.rtHandleProperties;
				float x = rtHandleProperties.rtHandleScale.x;
				y = rtHandleProperties2.rtHandleScale.y;
				x2 = x;
			}
			else
			{
				x2 = global::UnityEngine.Vector2.one.x;
				y = global::UnityEngine.Vector2.one.y;
			}
			CoreUtils.SetRenderTarget(cmd, destination);
			cmd.SetViewport(destViewport);
			BlitTexture(cmd, source, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y
			}, mipLevel, bilinear);
		}

		public static void BlitQuad(CommandBuffer cmd, global::UnityEngine.Texture source, global::UnityEngine.Vector4 scaleBiasTex, global::UnityEngine.Vector4 scaleBiasRT, int mipLevelTex, bool bilinear)
		{
			s_PropertyBlock.SetTexture(BlitShaderIDs._BlitTexture, source);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBias, scaleBiasTex);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBiasRt, scaleBiasRT);
			s_PropertyBlock.SetFloat(BlitShaderIDs._BlitMipLevel, mipLevelTex);
			DrawQuad(cmd, GetBlitMaterial(source.dimension), bilinear ? 3 : 2);
		}

		public static void BlitQuadWithPadding(CommandBuffer cmd, global::UnityEngine.Texture source, global::UnityEngine.Vector2 textureSize, global::UnityEngine.Vector4 scaleBiasTex, global::UnityEngine.Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels)
		{
			s_PropertyBlock.SetTexture(BlitShaderIDs._BlitTexture, source);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBias, scaleBiasTex);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBiasRt, scaleBiasRT);
			s_PropertyBlock.SetFloat(BlitShaderIDs._BlitMipLevel, mipLevelTex);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitTextureSize, new global::UnityEngine.Vector4
			{
				x = textureSize.x,
				y = textureSize.y
			});
			s_PropertyBlock.SetInt(BlitShaderIDs._BlitPaddingSize, paddingInPixels);
			global::UnityEngine.TextureWrapMode wrapMode = source.wrapMode;
			global::UnityEngine.Material blitMaterial = GetBlitMaterial(source.dimension);
			int num = ((wrapMode == global::UnityEngine.TextureWrapMode.Repeat) ? 6 : 4);
			DrawQuad(cmd, blitMaterial, bilinear ? (num + 1) : num);
		}

		public static void BlitQuadWithPaddingMultiply(CommandBuffer cmd, global::UnityEngine.Texture source, global::UnityEngine.Vector2 textureSize, global::UnityEngine.Vector4 scaleBiasTex, global::UnityEngine.Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels)
		{
			s_PropertyBlock.SetTexture(BlitShaderIDs._BlitTexture, source);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBias, scaleBiasTex);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBiasRt, scaleBiasRT);
			s_PropertyBlock.SetFloat(BlitShaderIDs._BlitMipLevel, mipLevelTex);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitTextureSize, new global::UnityEngine.Vector4
			{
				x = textureSize.x,
				y = textureSize.y
			});
			s_PropertyBlock.SetInt(BlitShaderIDs._BlitPaddingSize, paddingInPixels);
			global::UnityEngine.TextureWrapMode wrapMode = source.wrapMode;
			global::UnityEngine.Material blitMaterial = GetBlitMaterial(source.dimension);
			int num = ((wrapMode == global::UnityEngine.TextureWrapMode.Repeat) ? 11 : 9);
			DrawQuad(cmd, blitMaterial, bilinear ? (num + 1) : num);
		}

		public static void BlitOctahedralWithPadding(CommandBuffer cmd, global::UnityEngine.Texture source, global::UnityEngine.Vector2 textureSize, global::UnityEngine.Vector4 scaleBiasTex, global::UnityEngine.Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels)
		{
			s_PropertyBlock.SetTexture(BlitShaderIDs._BlitTexture, source);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBias, scaleBiasTex);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBiasRt, scaleBiasRT);
			s_PropertyBlock.SetFloat(BlitShaderIDs._BlitMipLevel, mipLevelTex);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitTextureSize, new global::UnityEngine.Vector4
			{
				x = textureSize.x,
				y = textureSize.y
			});
			s_PropertyBlock.SetInt(BlitShaderIDs._BlitPaddingSize, paddingInPixels);
			DrawQuad(cmd, GetBlitMaterial(source.dimension), 8);
		}

		public static void BlitOctahedralWithPaddingMultiply(CommandBuffer cmd, global::UnityEngine.Texture source, global::UnityEngine.Vector2 textureSize, global::UnityEngine.Vector4 scaleBiasTex, global::UnityEngine.Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels)
		{
			s_PropertyBlock.SetTexture(BlitShaderIDs._BlitTexture, source);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBias, scaleBiasTex);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBiasRt, scaleBiasRT);
			s_PropertyBlock.SetFloat(BlitShaderIDs._BlitMipLevel, mipLevelTex);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitTextureSize, new global::UnityEngine.Vector4
			{
				x = textureSize.x,
				y = textureSize.y
			});
			s_PropertyBlock.SetInt(BlitShaderIDs._BlitPaddingSize, paddingInPixels);
			DrawQuad(cmd, GetBlitMaterial(source.dimension), 13);
		}

		public static void BlitCubeToOctahedral2DQuad(CommandBuffer cmd, global::UnityEngine.Texture source, global::UnityEngine.Vector4 scaleBiasRT, int mipLevelTex)
		{
			s_PropertyBlock.SetTexture(BlitShaderIDs._BlitCubeTexture, source);
			s_PropertyBlock.SetFloat(BlitShaderIDs._BlitMipLevel, mipLevelTex);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBias, new global::UnityEngine.Vector4
			{
				x = 1f,
				y = 1f
			});
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBiasRt, scaleBiasRT);
			DrawQuad(cmd, GetBlitMaterial(source.dimension), 14);
		}

		public static void BlitCubeToOctahedral2DQuadWithPadding(CommandBuffer cmd, global::UnityEngine.Texture source, global::UnityEngine.Vector2 textureSize, global::UnityEngine.Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels, global::UnityEngine.Vector4? decodeInstructions = null)
		{
			global::UnityEngine.Material blitMaterial = GetBlitMaterial(source.dimension);
			s_PropertyBlock.SetTexture(BlitShaderIDs._BlitCubeTexture, source);
			s_PropertyBlock.SetFloat(BlitShaderIDs._BlitMipLevel, mipLevelTex);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBias, new global::UnityEngine.Vector4
			{
				x = 1f,
				y = 1f
			});
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBiasRt, scaleBiasRT);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitTextureSize, new global::UnityEngine.Vector4
			{
				x = textureSize.x,
				y = textureSize.y
			});
			s_PropertyBlock.SetInt(BlitShaderIDs._BlitPaddingSize, paddingInPixels);
			cmd.SetKeyword(blitMaterial, in s_DecodeHdrKeyword, decodeInstructions.HasValue);
			if (decodeInstructions.HasValue)
			{
				s_PropertyBlock.SetVector(BlitShaderIDs._BlitDecodeInstructions, ((global::UnityEngine.Vector4?)decodeInstructions).Value);
			}
			DrawQuad(cmd, blitMaterial, bilinear ? 22 : 21);
			cmd.SetKeyword(blitMaterial, in s_DecodeHdrKeyword, value: false);
		}

		public static void BlitCubeToOctahedral2DQuadSingleChannel(CommandBuffer cmd, global::UnityEngine.Texture source, global::UnityEngine.Vector4 scaleBiasRT, int mipLevelTex)
		{
			int shaderPass;
			if (global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetComponentCount(source.graphicsFormat) == 1)
			{
				bool flag = global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.IsAlphaOnlyFormat(source.graphicsFormat);
				shaderPass = ((global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetSwizzleR(source.graphicsFormat) == FormatSwizzle.FormatSwizzleR) ? 17 : (flag ? 16 : 15));
			}
			else
			{
				shaderPass = 15;
			}
			s_PropertyBlock.SetTexture(BlitShaderIDs._BlitCubeTexture, source);
			s_PropertyBlock.SetFloat(BlitShaderIDs._BlitMipLevel, mipLevelTex);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBias, new global::UnityEngine.Vector4
			{
				x = 1f,
				y = 1f
			});
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBiasRt, scaleBiasRT);
			DrawQuad(cmd, GetBlitMaterial(source.dimension), shaderPass);
		}

		public static void BlitQuadSingleChannel(CommandBuffer cmd, global::UnityEngine.Texture source, global::UnityEngine.Vector4 scaleBiasTex, global::UnityEngine.Vector4 scaleBiasRT, int mipLevelTex)
		{
			int shaderPass;
			if (global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetComponentCount(source.graphicsFormat) == 1)
			{
				bool flag = global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.IsAlphaOnlyFormat(source.graphicsFormat);
				shaderPass = ((global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetSwizzleR(source.graphicsFormat) == FormatSwizzle.FormatSwizzleR) ? 20 : (flag ? 19 : 18));
			}
			else
			{
				shaderPass = 18;
			}
			s_PropertyBlock.SetTexture(BlitShaderIDs._BlitTexture, source);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBias, scaleBiasTex);
			s_PropertyBlock.SetVector(BlitShaderIDs._BlitScaleBiasRt, scaleBiasRT);
			s_PropertyBlock.SetFloat(BlitShaderIDs._BlitMipLevel, mipLevelTex);
			DrawQuad(cmd, GetBlitMaterial(source.dimension), shaderPass);
		}
	}
}
