#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using UnityEngine;

namespace CriWare.CriMana.Detail
{
	public class RendererResourceAndroidSofdecPrimeYuvLegacyGles2 : RendererResource
	{
		private int width;

		private int height;

		private int chromaWidth;

		private int chromaHeight;

		private int alphaWidth;

		private int alphaHeight;

		private bool useUserShader;

		private global::CriWare.CriMana.CodecType codecType;

		private int movieWidth;

		private int movieHeight;

		private const global::UnityEngine.TextureFormat format = global::UnityEngine.TextureFormat.Alpha8;

		private const global::UnityEngine.TextureFormat formatUV = global::UnityEngine.TextureFormat.RG16;

		private global::UnityEngine.Vector4 movieTextureST = global::UnityEngine.Vector4.zero;

		private global::UnityEngine.Vector4 movieChromaTextureST = global::UnityEngine.Vector4.zero;

		private global::UnityEngine.Vector4 movieAlphaTextureST;

		private global::UnityEngine.Texture2D[][] textures;

		private global::UnityEngine.RenderTexture[] renderTextures;

		private global::System.IntPtr[][] nativeTextures;

		private int numImages;

		private int numImagesForYUV;

		private int numTextureSets;

		private int currentTextureSet;

		private int drawTextureSet;

		private int playerID;

		private bool isStoppingForSeek;

		public RendererResourceAndroidSofdecPrimeYuvLegacyGles2(int playerId, global::CriWare.CriMana.MovieInfo movieInfo, bool additive, global::UnityEngine.Shader userShader)
		{
			global::UnityEngine.Vector4 zero = global::UnityEngine.Vector4.zero;
			numImages = -1;
			numImagesForYUV = -1;
			numTextureSets = 2;
			movieAlphaTextureST = zero;
			drawTextureSet = -1;
			hasAlpha = movieInfo.numAlphaStreams != 0;
			base.additive = additive;
			useUserShader = userShader != null;
			uint num = movieInfo.width;
			uint num2 = movieInfo.height;
			movieWidth = (int)num;
			movieHeight = (int)num2;
			shader = ((!(userShader != null)) ? global::UnityEngine.Shader.Find("CriMana/AndroidSofdecPrimeYuvLegacy") : userShader);
			textures = new global::UnityEngine.Texture2D[numTextureSets][];
			int num3 = numTextureSets;
			if (num3 >= 1)
			{
				long num4 = 0L;
				int num5 = 0;
				while (true)
				{
					textures[(nint)num4] = new global::UnityEngine.Texture2D[4];
					long num6 = 0L;
					while (true)
					{
						textures[(nint)num4][(nint)num6] = null;
						if (num6 + 1L == 4L)
						{
							break;
						}
						num6++;
					}
					num3 = numTextureSets;
					if (num5 + 1 >= num3)
					{
						break;
					}
					num4 = (uint)(num5 + 1);
					num5++;
				}
			}
			nativeTextures = new global::System.IntPtr[num3][];
			if (numTextureSets >= 1)
			{
				global::System.IntPtr[][] array = nativeTextures;
				long num7 = 0L;
				int num8 = 0;
				while (true)
				{
					array[(nint)num7] = new global::System.IntPtr[4];
					array = nativeTextures;
					long num9 = 0L;
					while (true)
					{
						array[(nint)num7][(nint)num9] = (nint)0;
						if (num9 + 1L == 4L)
						{
							break;
						}
						num9++;
					}
					if (num8 + 1 >= numTextureSets)
					{
						break;
					}
					num7 = (uint)(num8 + 1);
					num8++;
				}
				global::CriWare.CriMana.CodecType codecType = movieInfo.codecType;
				playerID = playerId;
				this.codecType = codecType;
			}
			else
			{
				global::CriWare.CriMana.CodecType codecType = movieInfo.codecType;
				playerID = playerId;
				this.codecType = codecType;
			}
		}

		protected override void OnDisposeManaged()
		{
		}

		protected override void OnDisposeUnmanaged()
		{
			bool flag = RendererResource.CRIWARE5F215F75(playerID, 0, null);
			if (numTextureSets >= 1)
			{
				long num = 0L;
				while (true)
				{
					RendererResource.DisposeTextures(textures[(nint)num]);
					if (num + 1L >= numTextureSets)
					{
						break;
					}
					num++;
				}
				textures = null;
				nativeTextures = null;
			}
			else
			{
				textures = null;
				nativeTextures = null;
			}
		}

		public override bool IsPrepared()
		{
			return true;
		}

		public override bool ContinuePreparing()
		{
			return true;
		}

		public override bool IsSuitable(int playerId, global::CriWare.CriMana.MovieInfo movieInfo, bool additive, global::UnityEngine.Shader userShader)
		{
			bool flag = movieWidth == (int)movieInfo.width && movieHeight == (int)movieInfo.height;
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
			isStoppingForSeek = (uint)drawTextureSet >> 31 == 0;
			return true;
		}

		public override void AttachToPlayer(int playerId)
		{
			bool flag = RendererResource.CRIWAREDEF25F94(playerID, 0, new global::System.IntPtr[1]);
			drawTextureSet = -1;
		}

		public override bool UpdateFrame(int playerId, global::CriWare.CriMana.FrameInfo frameInfo, ref bool frameDrop)
		{
			bool flag = RendererResource.CRIWARE9F502893(playerId, 0, null, frameInfo, ref frameDrop);
			if (flag)
			{
				if (!frameDrop)
				{
					int num = numTextureSets;
					int num2 = currentTextureSet;
					isStoppingForSeek = false;
					int num3 = num2 + 1;
					int num4 = num2 + 1;
					int num5 = num;
					int num6 = num4;
					currentTextureSet = num3 - num5 switch
					{
						0 => 0, 
						-1 => -num6, 
						_ => num6 / num5, 
					} * num;
					drawTextureSet = num2;
				}
				if (!(textures[0][0] == null))
				{
					return flag;
				}
				bool flag2 = hasAlpha;
				uint num7 = frameInfo.numImages;
				global::CriWare.CriMana.CodecType type = codecType;
				numImages = (int)num7;
				numImagesForYUV = (int)num7 - (flag2 ? 1 : 0);
				CalculateTextureSize(videoWidth: (int)frameInfo.width, videoHeight: (int)frameInfo.height, w: ref width, h: ref height, type: type, isChroma: false);
				CalculateTextureSize(videoWidth: (int)frameInfo.width, videoHeight: (int)frameInfo.height, type: codecType, w: ref chromaWidth, h: ref chromaHeight, isChroma: true);
				if (hasAlpha)
				{
					uint num8 = frameInfo.width;
					uint num9 = frameInfo.height;
					alphaWidth = (int)(((num8 + 7 >> 3 << 3) + 15 >> 4 << 4) + 31 >> 5 << 5);
					alphaHeight = (int)(num9 + 7 >> 3 << 3);
				}
				UpdateMovieTextureST(frameInfo.dispWidth, frameInfo.dispHeight);
				if (numTextureSets < 1)
				{
					return flag;
				}
				long num10 = 0L;
				int num11 = 0;
				while (true)
				{
					global::UnityEngine.Texture2D[][] array = textures;
					int num12 = width;
					array[(nint)num10][0] = new global::UnityEngine.Texture2D(num12, height, global::UnityEngine.TextureFormat.Alpha8, mipChain: false, linear: true);
					textures[(nint)num10][0].wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
					global::UnityEngine.Texture2D[][] array2 = textures;
					int num13 = numImagesForYUV;
					int num14 = chromaWidth;
					int num15 = chromaHeight;
					global::UnityEngine.Texture2D[] array3 = array2[(nint)num10];
					global::UnityEngine.Texture2D texture2D;
					if (num13 == 3)
					{
						array3[1] = new global::UnityEngine.Texture2D(num14, num15, global::UnityEngine.TextureFormat.Alpha8, mipChain: false, linear: true);
						textures[(nint)num10][1].wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
						global::UnityEngine.Texture2D[][] array4 = textures;
						int num16 = chromaWidth;
						int num17 = chromaHeight;
						array4[(nint)num10][2] = new global::UnityEngine.Texture2D(num16, num17, global::UnityEngine.TextureFormat.Alpha8, mipChain: false, linear: true);
						texture2D = textures[(nint)num10][2];
					}
					else
					{
						array3[1] = new global::UnityEngine.Texture2D(num14, num15, global::UnityEngine.TextureFormat.RG16, mipChain: false, linear: true);
						texture2D = textures[(nint)num10][1];
					}
					texture2D.wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
					if (numImagesForYUV >= 1)
					{
						int num18 = 4;
						long num19 = 4L;
						while (true)
						{
							global::System.IntPtr[][] array5 = nativeTextures;
							if ((uint)num11 >= (uint)array5.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.Texture2D[] array6 = textures[(nint)num10];
							if ((uint)(num18 + -4) >= (uint)array6.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.Texture2D texture2D2 = array6[(nint)(num19 + -4L)];
							if (texture2D2 is null)
							{
								throw new global::System.NullReferenceException();
							}
							global::System.IntPtr[] array7 = array5[(nint)num10];
							global::System.IntPtr nativeTexturePtr = texture2D2.GetNativeTexturePtr();
							if ((uint)(num18 + -4) >= (uint)array7.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array7[(nint)(num19 + -4L)] = nativeTexturePtr;
							if (num18 + -3 >= numImagesForYUV)
							{
								break;
							}
							num18++;
							num19++;
						}
					}
					if (hasAlpha)
					{
						global::UnityEngine.Texture2D[][] array8 = textures;
						int num20 = numImages;
						int num21 = alphaWidth;
						int num22 = alphaHeight;
						array8[(nint)num10][num20 + -1] = new global::UnityEngine.Texture2D(num21, num22, global::UnityEngine.TextureFormat.Alpha8, mipChain: false, linear: true);
						textures[(nint)num10][numImages + -1].wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
						global::System.IntPtr[][] array9 = nativeTextures;
						if ((uint)num11 >= (uint)array9.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Texture2D[] array10 = textures[(nint)num10];
						int num23 = numImages;
						global::UnityEngine.Texture2D texture2D3 = array10[num23 + -1];
						if (texture2D3 is null)
						{
							throw new global::System.NullReferenceException();
						}
						array9[(nint)num10][num23 + -1] = texture2D3.GetNativeTexturePtr();
					}
					if (num11 + 1 >= numTextureSets)
					{
						break;
					}
					num10 = (uint)(num11 + 1);
					num11++;
				}
				return flag;
			}
			return flag;
		}

		public override bool UpdateMaterial(global::UnityEngine.Material material)
		{
			if (!isStoppingForSeek)
			{
				if ((uint)drawTextureSet >> 31 << 31 == 0)
				{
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
					material.SetTexture("_TextureY", textures[drawTextureSet][0]);
					global::UnityEngine.Texture2D[] array = textures[drawTextureSet];
					int num = numImagesForYUV;
					global::UnityEngine.Texture2D value = array[1];
					string name;
					if (num == 3)
					{
						material.SetTexture("_TextureU", value);
						value = textures[drawTextureSet][2];
						name = "_TextureV";
					}
					else
					{
						name = "_TextureUV";
					}
					material.SetTexture(name, value);
					if (!hasAlpha)
					{
						return true;
					}
					material.SetVector("_MovieAlphaTexture_ST", movieAlphaTextureST);
					material.SetTexture("_TextureA", textures[drawTextureSet][numImages + -1]);
					return true;
				}
				return false;
			}
			return true;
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
			int num = drawTextureSet;
			if ((uint)num >> 31 << 31 == 0)
			{
				RendererResource.CRIWARE1A1436DD(playerID, numImages, nativeTextures[num]);
			}
		}

		private static void CalculateTextureSize(ref int w, ref int h, int videoWidth, int videoHeight, global::CriWare.CriMana.CodecType type, bool isChroma)
		{
			switch (type)
			{
			case global::CriWare.CriMana.CodecType.SofdecPrime:
				if (isChroma)
				{
					int num8 = (int)((uint)(videoHeight + 7) >> 3 << 3);
					int num9 = (int)(((uint)(videoWidth + 7) >> 3 << 3) + 15 >> 4 << 4);
					w = (int)((uint)(((int)((uint)((num9 < 0) ? (num9 + 1) : num9) >> 1 << 1) >> 1) + 31) >> 5 << 5);
					h = (int)((uint)((num8 >= 0) ? num8 : (1 | num8)) >> 1 << 1) >> 1;
				}
				else
				{
					int num10 = (int)((((uint)(videoWidth + 7) >> 3 << 3) + 15 >> 4 << 4) + 31 >> 5 << 5);
					int num11 = (int)((uint)(videoHeight + 7) >> 3 << 3);
					w = num10;
					h = num11;
				}
				break;
			case global::CriWare.CriMana.CodecType.H264:
				if (isChroma)
				{
					int num12 = (int)((uint)(videoHeight + 1) >> 1 << 1);
					int num13 = 1 | num12;
					int num14 = (int)((uint)(videoWidth + 1) >> 1 << 1);
					w = (int)((uint)(((int)((uint)((num14 >= 0) ? num14 : (1 | num14)) >> 1 << 1) >> 1) + 7) >> 3 << 3);
					h = (int)(((ulong)(uint)(((int)((uint)((num12 >= 0) ? num12 : num13) >> 1 << 1) >> 1) + 7) >> 3) & 0x1FFFFFFFL) << 3;
				}
				else
				{
					int num10 = (int)((uint)(videoWidth + 7) >> 3 << 3);
					int num15 = (int)((uint)(videoHeight + 7) >> 3 << 3);
					w = num10;
					h = num15;
				}
				break;
			case global::CriWare.CriMana.CodecType.VP9:
			{
				int num5;
				int num6;
				if (isChroma)
				{
					int num = (int)((uint)(videoHeight + 1) >> 1 << 1);
					int num2 = 1 | num;
					int num3 = (int)((uint)(videoWidth + 1) >> 1 << 1);
					uint num4 = (uint)(((int)((uint)((num3 < 0) ? (num3 + 1) : num3) >> 1 << 1) >> 1) + 7) >> 3 << 3;
					num5 = (int)((uint)((num >= 0) ? num : num2) >> 1 << 1) >> 1;
					num6 = (int)num4;
				}
				else
				{
					int num7 = (int)((uint)(videoHeight + 1) >> 1 << 1);
					num6 = (int)(((uint)(videoWidth + 1) >> 1 << 1) + 7 >> 3 << 3);
					num5 = num7;
				}
				w = num6;
				h = (int)(((ulong)(uint)(num5 + 7) >> 3) & 0x1FFFFFFFL) << 3;
				break;
			}
			}
		}
	}
}

#endif
