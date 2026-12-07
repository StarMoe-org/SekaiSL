#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using UnityEngine;

namespace CriWare.CriMana.Detail
{
	public class RendererResourceSofdecPrimeYuvRawData : RendererResource
	{
		private int width;

		private int height;

		private int chromaWidth;

		private int chromaHeight;

		private int alphaWidth;

		private int alphaHeight;

		private bool useUserShader;

		private global::CriWare.CriMana.CodecType codecType;

		private global::UnityEngine.Vector4 movieTextureST = global::UnityEngine.Vector4.zero;

		private global::UnityEngine.Vector4 movieChromaTextureST = global::UnityEngine.Vector4.zero;

		private global::UnityEngine.Vector4 movieAlphaTextureST = global::UnityEngine.Vector4.zero;

		private global::UnityEngine.Texture2D[][] textures = new global::UnityEngine.Texture2D[1][];

		private int currentTextureSet;

		private int drawTextureSet;

		private global::System.IntPtr[] nativePixels;

		private int playerID;

		private bool hasTextureUpdated;

		private bool hasRenderedNewFrame;

		private bool isStoppingForSeek;

		private static int NumTextureSets => 1;

		public RendererResourceSofdecPrimeYuvRawData(int playerId, global::CriWare.CriMana.MovieInfo movieInfo, bool additive, global::UnityEngine.Shader userShader)
		{
			CalculateTextureSize(videoWidth: (int)movieInfo.width, videoHeight: (int)movieInfo.height, type: movieInfo.codecType, w: ref width, h: ref height, isChroma: false);
			CalculateTextureSize(videoWidth: (int)movieInfo.width, videoHeight: (int)movieInfo.height, type: movieInfo.codecType, w: ref chromaWidth, h: ref chromaHeight, isChroma: true);
			CalculateTextureSize(videoWidth: (int)movieInfo.width, videoHeight: (int)movieInfo.height, w: ref alphaWidth, h: ref alphaHeight, type: global::CriWare.CriMana.CodecType.SofdecPrime, isChroma: false);
			base.additive = additive;
			hasAlpha = movieInfo.numAlphaStreams != 0;
			bool flag = (useUserShader = userShader != null);
			codecType = movieInfo.codecType;
			shader = ((!flag) ? global::UnityEngine.Shader.Find("CriMana/SofdecPrimeYuv") : userShader);
			UpdateMovieTextureST(movieInfo.dispWidth, movieInfo.dispHeight);
			bool flag2 = hasAlpha;
			textures[0] = new global::UnityEngine.Texture2D[flag2 ? 4 : 3];
			textures[0][0] = new global::UnityEngine.Texture2D(width, height, global::UnityEngine.TextureFormat.Alpha8, mipChain: false);
			textures[0][0].wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
			textures[0][1] = new global::UnityEngine.Texture2D(chromaWidth, chromaHeight, global::UnityEngine.TextureFormat.Alpha8, mipChain: false);
			textures[0][1].wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
			textures[0][2] = new global::UnityEngine.Texture2D(chromaWidth, chromaHeight, global::UnityEngine.TextureFormat.Alpha8, mipChain: false);
			textures[0][2].wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
			int num;
			if (hasAlpha)
			{
				textures[0][3] = new global::UnityEngine.Texture2D(alphaWidth, alphaHeight, global::UnityEngine.TextureFormat.Alpha8, mipChain: false);
				textures[0][3].wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
				num = (hasAlpha ? 4 : 3);
			}
			else
			{
				num = 3;
			}
			nativePixels = new global::System.IntPtr[num];
			playerID = playerId;
		}

		protected override void OnDisposeManaged()
		{
		}

		protected override void OnDisposeUnmanaged()
		{
			bool flag = RendererResource.CRIWARE5F215F75(playerID, 0, null);
			RendererResource.DisposeTextures(textures[0]);
			textures = null;
		}

		public override bool IsPrepared()
		{
			return hasTextureUpdated;
		}

		public override bool ContinuePreparing()
		{
			return true;
		}

		public override bool IsSuitable(int playerId, global::CriWare.CriMana.MovieInfo movieInfo, bool additive, global::UnityEngine.Shader userShader)
		{
			uint videoWidth = movieInfo.width;
			uint videoHeight = movieInfo.height;
			global::CriWare.CriMana.CodecType type = movieInfo.codecType;
			int w = 0;
			int h = 0;
			CalculateTextureSize(ref w, ref h, (int)videoWidth, (int)videoHeight, type, isChroma: false);
			bool flag = width == w && height >= h;
			global::CriWare.CriMana.CodecType codecType = movieInfo.codecType;
			global::CriWare.CriMana.CodecType codecType2 = this.codecType;
			bool flag2 = hasAlpha;
			uint numAlphaStreams = movieInfo.numAlphaStreams;
			bool flag3 = useUserShader;
			bool flag4 = base.additive;
			bool flag5 = !flag3 || userShader == shader;
			return flag && codecType == codecType2 && flag4 == additive && flag2 == (numAlphaStreams != 0) && flag5;
		}

		public override bool OnPlayerStopForSeek()
		{
			bool flag = hasTextureUpdated;
			hasTextureUpdated = false;
			isStoppingForSeek = flag;
			hasRenderedNewFrame = false;
			return true;
		}

		public override bool HasRenderedNewFrame()
		{
			return hasRenderedNewFrame;
		}

		public override void AttachToPlayer(int playerId)
		{
			bool flag = RendererResource.CRIWAREDEF25F94(playerID, 0, new global::System.IntPtr[1]);
			hasTextureUpdated = false;
			hasRenderedNewFrame = false;
		}

		public override bool UpdateFrame(int playerId, global::CriWare.CriMana.FrameInfo frameInfo, ref bool frameDrop)
		{
			bool flag = RendererResource.CRIWARE9F502893(playerId, 0, null, frameInfo, ref frameDrop);
			if (flag)
			{
				if (frameDrop)
				{
					return flag;
				}
				UpdateMovieTextureST(frameInfo.dispWidth, frameInfo.dispHeight);
				int num = currentTextureSet;
				currentTextureSet = 0;
				drawTextureSet = num;
			}
			return flag;
		}

		public override bool UpdateMaterial(global::UnityEngine.Material material)
		{
			if (currentMaterial != material)
			{
				currentMaterial = material;
				SetupStaticMaterialProperties();
			}
			if (material == null)
			{
				return false;
			}
			material.SetTexture("_TextureY", textures[drawTextureSet][0]);
			material.SetTexture("_TextureU", textures[drawTextureSet][1]);
			material.SetTexture("_TextureV", textures[drawTextureSet][2]);
			material.SetVector("_MovieTexture_ST", movieTextureST);
			material.SetVector("_MovieChromaTexture_ST", movieChromaTextureST);
			if (hasAlpha)
			{
				material.SetTexture("_TextureA", textures[drawTextureSet][3]);
				material.SetVector("_MovieAlphaTexture_ST", movieAlphaTextureST);
			}
			if (hasRenderedNewFrame = hasTextureUpdated)
			{
				return true;
			}
			return isStoppingForSeek;
		}

		private void UpdateMovieTextureST(uint dispWidth, uint dispHeight)
		{
			int num = width;
			float x = ((dispWidth != num) ? ((float)(dispWidth + uint.MaxValue) / (float)num) : 1f);
			int num2 = height;
			float num3 = ((dispHeight != num2) ? ((float)(dispHeight + uint.MaxValue) / (float)num2) : 1f);
			int num4 = chromaWidth;
			movieTextureST = new global::UnityEngine.Vector4
			{
				x = x,
				y = -num3,
				w = num3
			};
			float x2 = ((dispWidth != (((long)((ulong)(uint)(num4 & 0x7FFFFFFF) << 33) >> 33) & 0x7FFFFFFFFFFFFFFFL) << 1) ? ((float)((dispWidth >> 1) + uint.MaxValue) / (float)((num4 & 0x7FFFFFFF) << 1) + (float)((dispWidth >> 1) + uint.MaxValue) / (float)((num4 & 0x7FFFFFFF) << 1)) : 1f);
			int num5 = chromaHeight;
			float num6 = ((dispHeight != (((long)((ulong)(uint)(num5 & 0x7FFFFFFF) << 33) >> 33) & 0x7FFFFFFFFFFFFFFFL) << 1) ? ((float)((dispHeight >> 1) + uint.MaxValue) / (float)((num5 & 0x7FFFFFFF) << 1) + (float)((dispHeight >> 1) + uint.MaxValue) / (float)((num5 & 0x7FFFFFFF) << 1)) : 1f);
			bool flag = hasAlpha;
			movieChromaTextureST = new global::UnityEngine.Vector4
			{
				x = x2,
				y = -num6,
				w = num6
			};
			if (flag)
			{
				int num7 = alphaWidth;
				float x3 = ((dispWidth != num7) ? ((float)(dispWidth + uint.MaxValue) / (float)num7) : 1f);
				int num8 = alphaHeight;
				float num9 = ((dispHeight != num8) ? ((float)(dispHeight + uint.MaxValue) / (float)num8) : 1f);
				movieAlphaTextureST = new global::UnityEngine.Vector4
				{
					x = x3,
					y = -num9,
					w = num9
				};
			}
		}

		public override void UpdateTextures()
		{
			bool flag = hasAlpha;
			global::System.IntPtr[] array = nativePixels;
			array[0] = (nint)0;
			bool flag2 = hasTextureUpdated;
			bool flag3 = RendererResource.CRIWARE1A1436DD(playerID, flag ? 4 : 3, array);
			hasTextureUpdated = flag3 | flag2;
			if (!(flag3 | flag2) || !(nativePixels[0] != (nint)0))
			{
				return;
			}
			global::UnityEngine.Texture2D[] array2 = textures[currentTextureSet];
			if (array2.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::System.IntPtr[] array3 = nativePixels;
			if (array3.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Texture2D texture2D = array2[0];
			if (texture2D is null)
			{
				throw new global::System.NullReferenceException();
			}
			texture2D.LoadRawTextureData(array3[0], width * height);
			global::UnityEngine.Texture2D[] array4 = textures[currentTextureSet];
			if (1u >= (uint)array4.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::System.IntPtr[] array5 = nativePixels;
			if (1u >= (uint)array5.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Texture2D texture2D2 = array4[1];
			if (texture2D2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			texture2D2.LoadRawTextureData(array5[1], chromaWidth * chromaHeight);
			global::UnityEngine.Texture2D[] array6 = textures[currentTextureSet];
			if (2u >= (uint)array6.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::System.IntPtr[] array7 = nativePixels;
			if (2u >= (uint)array7.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Texture2D texture2D3 = array6[2];
			if (texture2D3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			texture2D3.LoadRawTextureData(array7[2], chromaWidth * chromaHeight);
			textures[currentTextureSet][0].Apply();
			textures[currentTextureSet][1].Apply();
			textures[currentTextureSet][2].Apply();
			if (hasAlpha)
			{
				global::UnityEngine.Texture2D[] array8 = textures[currentTextureSet];
				if (3u >= (uint)array8.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.IntPtr[] array9 = nativePixels;
				if (3u >= (uint)array9.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Texture2D texture2D4 = array8[3];
				if (texture2D4 is null)
				{
					throw new global::System.NullReferenceException();
				}
				texture2D4.LoadRawTextureData(array9[3], alphaWidth * alphaHeight);
				textures[currentTextureSet][3].Apply();
			}
			isStoppingForSeek = false;
		}

		private static void CalculateTextureSize(ref int w, ref int h, int videoWidth, int videoHeight, global::CriWare.CriMana.CodecType type, bool isChroma)
		{
			switch (type)
			{
			case global::CriWare.CriMana.CodecType.SofdecPrime:
			{
				uint primeBufferAlignmentSize = global::CriWare.CriManaPlugin.GetPrimeBufferAlignmentSize();
				if (isChroma)
				{
					int num8 = (int)((uint)(videoHeight + 7) >> 3 << 3);
					int num9 = (int)((uint)(videoWidth + 15) >> 4 << 4);
					w = ((int)primeBufferAlignmentSize + ((int)((uint)((num9 < 0) ? (num9 + 1) : num9) >> 1 << 1) >> 1) + -1) & (int)(0 - primeBufferAlignmentSize);
					h = (int)((uint)((num8 >= 0) ? num8 : (1 | num8)) >> 1 << 1) >> 1;
				}
				else
				{
					int num10 = (int)((uint)(videoHeight + 7) >> 3 << 3);
					w = ((int)(primeBufferAlignmentSize + ((uint)(videoWidth + 15) >> 4 << 4)) + -1) & (int)(0 - primeBufferAlignmentSize);
					h = num10;
				}
				break;
			}
			case global::CriWare.CriMana.CodecType.H264:
				if (isChroma)
				{
					int num2 = (int)((uint)((videoWidth < 0) ? (videoWidth + 1) : videoWidth) >> 1 << 1) >> 1;
					int num6 = (int)((uint)(videoHeight + 1) >> 1 << 1);
					int num7 = 1 | num6;
					w = (int)((uint)(num2 + 7) >> 3 << 3);
					h = (int)((uint)((num6 >= 0) ? num6 : num7) >> 1 << 1) >> 1;
				}
				else
				{
					w = videoWidth;
					h = videoHeight;
				}
				break;
			case global::CriWare.CriMana.CodecType.VP9:
				if (isChroma)
				{
					int num = (int)((uint)(videoWidth + 1) >> 1 << 1);
					int num2 = (int)((uint)((num < 0) ? (num + 1) : num) >> 1 << 1) >> 1;
					int num3 = (int)((uint)(videoHeight + 1) >> 1 << 1);
					int num4 = 1 | num3;
					w = (int)((uint)(num2 + 7) >> 3 << 3);
					h = (int)((uint)((num3 >= 0) ? num3 : num4) >> 1 << 1) >> 1;
				}
				else
				{
					int num5 = (int)((uint)(videoHeight + 1) >> 1 << 1);
					w = (int)(((uint)(videoWidth + 1) >> 1 << 1) + 7 >> 3 << 3);
					h = num5;
				}
				break;
			}
		}
	}
}

#endif
