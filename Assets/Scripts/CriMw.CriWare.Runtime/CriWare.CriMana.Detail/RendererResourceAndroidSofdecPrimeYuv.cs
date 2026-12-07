#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using UnityEngine;

namespace CriWare.CriMana.Detail
{
	public class RendererResourceAndroidSofdecPrimeYuv : RendererResource
	{
		private int width;

		private int height;

		private int chromaWidth;

		private int chromaHeight;

		private int alphaWidth;

		private int alphaHeight;

		private bool useUserShader;

		private global::CriWare.CriMana.CodecType codecType;

		private const global::UnityEngine.TextureFormat format = global::UnityEngine.TextureFormat.R8;

		private const global::UnityEngine.TextureFormat formatUV = global::UnityEngine.TextureFormat.RG16;

		private global::UnityEngine.Vector4 movieTextureST = global::UnityEngine.Vector4.zero;

		private global::UnityEngine.Vector4 movieChromaTextureST = global::UnityEngine.Vector4.zero;

		private global::UnityEngine.Vector4 movieAlphaTextureST;

		private global::UnityEngine.Texture2D[] textures;

		private int numImages;

		private int numImagesForYUV;

		private global::System.IntPtr[] nativePtrs;

		private global::UnityEngine.RenderTexture[] renderTextures;

		private int playerID;

		private bool areTexturesUpdated;

		private bool isFrameUpdated;

		private bool isStoppingForSeek;

		private bool isStartTriggered;

		public RendererResourceAndroidSofdecPrimeYuv(int playerId, global::CriWare.CriMana.MovieInfo movieInfo, bool additive, global::UnityEngine.Shader userShader)
		{
			global::UnityEngine.Vector4 zero = global::UnityEngine.Vector4.zero;
			numImages = -1;
			numImagesForYUV = -1;
			movieAlphaTextureST = zero;
			nativePtrs = new global::System.IntPtr[4];
			isStartTriggered = true;
			CalculateTextureSize(videoWidth: (int)movieInfo.width, videoHeight: (int)movieInfo.height, type: movieInfo.codecType, w: ref width, h: ref height, isChroma: false);
			CalculateTextureSize(videoWidth: (int)movieInfo.width, videoHeight: (int)movieInfo.height, type: movieInfo.codecType, w: ref chromaWidth, h: ref chromaHeight, isChroma: true);
			base.additive = additive;
			hasAlpha = movieInfo.numAlphaStreams != 0;
			useUserShader = userShader != null;
			codecType = movieInfo.codecType;
			shader = ((!(userShader != null)) ? global::UnityEngine.Shader.Find("CriMana/AndroidSofdecPrimeYuv") : userShader);
			if (hasAlpha)
			{
				CalculateTextureSize(videoWidth: (int)movieInfo.width, videoHeight: (int)movieInfo.height, type: movieInfo.alphaCodecType, w: ref alphaWidth, h: ref alphaHeight, isChroma: false);
			}
			UpdateMovieTextureST(movieInfo.dispWidth, movieInfo.dispHeight);
			nativePtrs = new global::System.IntPtr[4];
			playerID = playerId;
		}

		protected override void OnDisposeManaged()
		{
		}

		protected override void OnDisposeUnmanaged()
		{
			RendererResource.DisposeTextures(textures);
			RendererResource.DisposeTextures(renderTextures);
			textures = null;
			renderTextures = null;
		}

		public override bool IsPrepared()
		{
			if (areTexturesUpdated)
			{
				return isFrameUpdated;
			}
			return false;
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
			bool flag = width == w && height == h;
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
			global::UnityEngine.RenderTexture[] array = renderTextures;
			isStoppingForSeek = true;
			isStartTriggered = false;
			if (array == null)
			{
				global::UnityEngine.Texture2D[] array2 = textures;
				if (array2 == null)
				{
					return true;
				}
				if (array2[0] == null)
				{
					return true;
				}
				renderTextures = new global::UnityEngine.RenderTexture[hasAlpha ? 4 : 3];
				global::UnityEngine.RenderTexture[] array3 = renderTextures;
				int num = 0;
				long num2 = 0L;
				while (num < array3.Length)
				{
					global::UnityEngine.Texture2D[] array4 = textures;
					if ((uint)num >= (uint)array4.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Texture2D texture2D = array4[(nint)num2];
					global::UnityEngine.RenderTexture renderTexture = new global::UnityEngine.RenderTexture(texture2D.width, texture2D.height, 0, global::UnityEngine.RenderTextureFormat.R8);
					bool flag = renderTexture.Create();
					global::UnityEngine.Graphics.Blit(texture2D, renderTexture);
					global::UnityEngine.RenderTexture[] array5 = renderTextures;
					object obj = renderTexture;
					if (((!array5.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) != null)
					{
						if ((uint)num >= (uint)array5.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array5[(nint)num2] = renderTexture;
						array3 = renderTextures;
						num++;
						num2++;
						continue;
					}
					throw new global::System.ArrayTypeMismatchException();
				}
				forceUpdateMaterialTextures(array3);
				RendererResource.DisposeTextures(textures);
			}
			return true;
		}

		public override void OnPlayerStart()
		{
			isStartTriggered = true;
		}

		private void forceUpdateMaterialTextures(global::UnityEngine.Texture[] newTextures)
		{
			if (!(currentMaterial != null))
			{
				return;
			}
			currentMaterial.SetTexture("_TextureY", newTextures[0]);
			if (1u >= (uint)newTextures.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Material material = currentMaterial;
			if (material is null)
			{
				throw new global::System.NullReferenceException();
			}
			material.SetTexture("_TextureU", newTextures[1]);
			if (2u >= (uint)newTextures.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Material material2 = currentMaterial;
			if (material2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			material2.SetTexture("_TextureV", newTextures[2]);
			if (hasAlpha)
			{
				if (3u >= (uint)newTextures.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Material material3 = currentMaterial;
				if (material3 is null)
				{
					throw new global::System.NullReferenceException();
				}
				material3.SetTexture("_TextureA", newTextures[3]);
			}
		}

		public override void AttachToPlayer(int playerId)
		{
			RendererResource.DisposeTextures(textures);
			areTexturesUpdated = false;
			isFrameUpdated = false;
		}

		public override bool UpdateFrame(int playerId, global::CriWare.CriMana.FrameInfo frameInfo, ref bool frameDrop)
		{
			bool flag = RendererResource.CRIWARE9F502893(playerId, 4, null, frameInfo, ref frameDrop);
			if (flag && !frameDrop)
			{
				UpdateMovieTextureST(frameInfo.dispWidth, frameInfo.dispHeight);
			}
			bool flag2 = isFrameUpdated;
			isFrameUpdated = flag2 | flag;
			if (flag2 | flag)
			{
				bool flag3 = hasAlpha;
				numImagesForYUV = (numImages = (int)frameInfo.numImages) - (flag3 ? 1 : 0);
			}
			return flag;
		}

		public override bool UpdateMaterial(global::UnityEngine.Material material)
		{
			if (areTexturesUpdated)
			{
				global::UnityEngine.Texture2D[] array = textures;
				if (array != null)
				{
					if (!(array[0] != null))
					{
						return true;
					}
					if (currentMaterial != material)
					{
						currentMaterial = material;
						SetupStaticMaterialProperties();
						if (material == null)
						{
							return false;
						}
						if (numImagesForYUV == 3)
						{
							material.DisableKeyword("CRI_UV_FORMAT");
						}
						else
						{
							material.EnableKeyword("CRI_UV_FORMAT");
						}
					}
					material.SetVector("_MovieTexture_ST", movieTextureST);
					material.SetVector("_MovieChromaTexture_ST", movieChromaTextureST);
					if (isStoppingForSeek)
					{
						return true;
					}
					material.SetTexture("_TextureY", textures[0]);
					global::UnityEngine.Texture2D[] array2 = textures;
					int num = numImagesForYUV;
					global::UnityEngine.Texture2D value = array2[1];
					string name;
					if (num == 3)
					{
						material.SetTexture("_TextureU", value);
						value = textures[2];
						name = "_TextureV";
					}
					else
					{
						name = "_TextureUV";
					}
					material.SetTexture(name, value);
					if (hasAlpha)
					{
						material.SetVector("_MovieAlphaTexture_ST", movieAlphaTextureST);
						material.SetTexture("_TextureA", textures[numImages + -1]);
					}
					RendererResource.DisposeTextures(renderTextures);
					renderTextures = null;
					return true;
				}
				return true;
			}
			return renderTextures != null;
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
			global::System.IntPtr[] array = nativePtrs;
			array[0] = (nint)0;
			bool flag = RendererResource.CRIWARE1A1436DD(playerID, numImages, array);
			areTexturesUpdated = areTexturesUpdated | flag;
			if (!flag || !(nativePtrs[0] != (nint)0) || !isStartTriggered)
			{
				return;
			}
			global::UnityEngine.Texture2D[] array2 = textures;
			if (array2 != null && !(array2[0] == null))
			{
				if (numImages < 1)
				{
					isStoppingForSeek = false;
					return;
				}
				int num = 4;
				long num2 = 4L;
				while (true)
				{
					global::UnityEngine.Texture2D[] array3 = textures;
					if ((uint)(num + -4) >= (uint)array3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.IntPtr[] array4 = nativePtrs;
					if ((uint)(num + -4) >= (uint)array4.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Texture2D texture2D = array3[(nint)(num2 + -4L)];
					if (texture2D is null)
					{
						throw new global::System.NullReferenceException();
					}
					texture2D.UpdateExternalTexture(array4[(nint)(num2 + -4L)]);
					if (num + -3 >= numImages)
					{
						break;
					}
					num++;
					num2++;
				}
				isStoppingForSeek = false;
				return;
			}
			textures = new global::UnityEngine.Texture2D[numImages];
			global::System.IntPtr[] array5 = nativePtrs;
			int num3 = width;
			int num4 = height;
			global::System.IntPtr nativeTex = array5[0];
			textures[0] = global::UnityEngine.Texture2D.CreateExternalTexture(num3, num4, global::UnityEngine.TextureFormat.R8, mipChain: false, linear: false, nativeTex);
			textures[0].wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
			global::System.IntPtr[] array6 = nativePtrs;
			int num5 = numImagesForYUV;
			global::UnityEngine.Texture2D[] array7 = textures;
			int num6 = chromaWidth;
			int num7 = chromaHeight;
			global::System.IntPtr nativeTex2 = array6[1];
			global::UnityEngine.Texture2D texture2D2;
			if (num5 == 3)
			{
				array7[1] = global::UnityEngine.Texture2D.CreateExternalTexture(num6, num7, global::UnityEngine.TextureFormat.R8, mipChain: false, linear: false, nativeTex2);
				textures[1].wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
				global::System.IntPtr[] array8 = nativePtrs;
				int num8 = chromaWidth;
				int num9 = chromaHeight;
				global::System.IntPtr nativeTex3 = array8[2];
				textures[2] = global::UnityEngine.Texture2D.CreateExternalTexture(num8, num9, global::UnityEngine.TextureFormat.R8, mipChain: false, linear: false, nativeTex3);
				texture2D2 = textures[2];
			}
			else
			{
				array7[1] = global::UnityEngine.Texture2D.CreateExternalTexture(num6, num7, global::UnityEngine.TextureFormat.RG16, mipChain: false, linear: false, nativeTex2);
				texture2D2 = textures[1];
			}
			texture2D2.wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
			if (!hasAlpha)
			{
				isStoppingForSeek = false;
				return;
			}
			global::System.IntPtr[] array9 = nativePtrs;
			int num10 = numImages;
			int num11 = alphaWidth;
			int num12 = alphaHeight;
			global::System.IntPtr nativeTex4 = array9[num10 + -1];
			textures[num10 + -1] = global::UnityEngine.Texture2D.CreateExternalTexture(num11, num12, global::UnityEngine.TextureFormat.R8, mipChain: false, linear: false, nativeTex4);
			textures[numImages + -1].wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
			isStoppingForSeek = false;
		}

		private static void CalculateTextureSize(ref int w, ref int h, int videoWidth, int videoHeight, global::CriWare.CriMana.CodecType type, bool isChroma)
		{
			switch (type)
			{
			case global::CriWare.CriMana.CodecType.SofdecPrime:
				if (isChroma)
				{
					int num19 = (int)((uint)(videoHeight + 7) >> 3);
					long num20 = (long)((ulong)(uint)num19 << 3);
					long num21 = 1L | num20;
					int num22 = num19 << 3;
					int num23 = (int)(((uint)(videoWidth + 7) >> 3 << 3) + 15 >> 4 << 4);
					int num24 = num23 + 1;
					uint num25 = (uint)(((int)((uint)((num23 < 0) ? num24 : num23) >> 1 << 1) >> 1) + 31) >> 5 << 5;
					long num6 = ((num22 >= 0) ? num20 : num21);
					int num7 = (int)num25;
					int num26 = (int)(((ulong)num6 >> 1) & 0x7FFFFFFFL) << 1 >> 1;
					w = num7;
					h = num26;
				}
				else
				{
					int num27 = (int)((uint)(videoHeight + 7) >> 3 << 3);
					w = (int)((((uint)(videoWidth + 7) >> 3 << 3) + 15 >> 4 << 4) + 31 >> 5 << 5);
					h = num27;
				}
				break;
			case global::CriWare.CriMana.CodecType.H264:
				if (isChroma)
				{
					int num10 = (int)((uint)(videoHeight + 7) >> 3);
					long num11 = (long)((ulong)(uint)num10 << 3);
					long num12 = (long)(((ulong)(uint)num10 << 3) | 1L);
					int num13 = (int)((uint)(videoHeight + 7) >> 3 << 3);
					int num14 = (int)(((uint)(videoWidth + 7) >> 3 << 3) + 15 >> 4 << 4);
					int num15 = num14 + 1;
					uint num16 = (uint)(((int)((uint)((num14 < 0) ? num15 : num14) >> 1 << 1) >> 1) + 15) >> 4 << 4;
					long num6 = ((num13 >= 0) ? num11 : num12);
					int num7 = (int)num16;
					int num17 = (int)(((ulong)num6 >> 1) & 0x7FFFFFFFL) << 1 >> 1;
					w = num7;
					h = num17;
				}
				else
				{
					int num18 = (int)((uint)(videoHeight + 7) >> 3 << 3);
					w = (int)(((uint)(videoWidth + 7) >> 3 << 3) + 15 >> 4 << 4);
					h = num18;
				}
				break;
			case global::CriWare.CriMana.CodecType.VP9:
				if (isChroma)
				{
					int num = (int)((uint)(videoHeight + 1) >> 1);
					long num2 = (long)((ulong)(uint)num << 1);
					int num3 = num << 1;
					int num4 = (int)((uint)(videoWidth + 1) >> 1 << 1);
					uint num5 = (uint)(((int)((uint)((num4 < 0) ? (num4 + 1) : num4) >> 1 << 1) >> 1) + 7) >> 3 << 3;
					long num6 = ((num3 >= 0) ? num2 : (1L | num2));
					int num7 = (int)num5;
					int num8 = (int)(((ulong)num6 >> 1) & 0x7FFFFFFFL) << 1 >> 1;
					w = num7;
					h = num8;
				}
				else
				{
					int num9 = (int)((uint)(videoHeight + 1) >> 1 << 1);
					w = (int)(((uint)(videoWidth + 1) >> 1 << 1) + 7 >> 3 << 3);
					h = num9;
				}
				break;
			}
		}
	}
}

#endif
