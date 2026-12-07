using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	public class PowerOfTwoTextureAtlas : Texture2DAtlas
	{
		private enum BlitType
		{
			Padding,
			PaddingMultiply,
			OctahedralPadding,
			OctahedralPaddingMultiply
		}

		private readonly int m_MipPadding;

		private const float k_MipmapFactorApprox = 1.33f;

		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Vector2Int> m_RequestedTextures = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Vector2Int>();

		public int mipPadding => m_MipPadding;

		public PowerOfTwoTextureAtlas(int size, int mipPadding, global::UnityEngine.Experimental.Rendering.GraphicsFormat format, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, string name = "", bool useMipMap = true)
			: base(size, size, format, filterMode, powerOfTwoPadding: true, name, useMipMap)
		{
			m_MipPadding = mipPadding;
		}

		private int GetTexturePadding()
		{
			float num = global::ReSekai.Decompiler.NativeImports.ldexpf(1f, m_MipPadding);
			int result;
			if (num == float.PositiveInfinity)
			{
				result = 0;
			}
			else
			{
				float num2 = num;
				result = (((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0) & 0x7FFFFFFF) << 1;
			}
			return result;
		}

		public global::UnityEngine.Vector4 GetPayloadScaleOffset(global::UnityEngine.Texture texture, in global::UnityEngine.Vector4 scaleOffset)
		{
			float num = global::ReSekai.Decompiler.NativeImports.ldexpf(1f, m_MipPadding);
			global::UnityEngine.Vector2 one = global::UnityEngine.Vector2.one;
			global::UnityEngine.Vector2 powerOfTwoTextureSize = GetPowerOfTwoTextureSize(texture);
			float x = scaleOffset.x;
			float y = scaleOffset.y;
			float z = scaleOffset.z;
			float w = scaleOffset.w;
			global::UnityEngine.Vector4 result = default;
			float x2 = one.x;
			float num2;
			if (num == float.PositiveInfinity)
			{
				num2 = 0f;
			}
			else
			{
				float num3 = num;
				num2 = (((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) & 0x7FFFFFFF) << 1;
			}
			result.x = x / ((x2 * num2 + powerOfTwoTextureSize.x) / powerOfTwoTextureSize.x);
			float y2 = one.y;
			float num4;
			if (num == float.PositiveInfinity)
			{
				num4 = 0f;
			}
			else
			{
				float num5 = num;
				num4 = (((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0) & 0x7FFFFFFF) << 1;
			}
			result.y = y / ((y2 * num4 + powerOfTwoTextureSize.y) / powerOfTwoTextureSize.y);
			float x3 = one.x;
			float num6;
			if (num == float.PositiveInfinity)
			{
				num6 = 0f;
			}
			else
			{
				float num7 = num;
				num6 = (((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0) & 0x7FFFFFFF) << 1;
			}
			float num8 = x3 * num6 * 0.5f;
			float x4 = one.x;
			float num9;
			if (num == float.PositiveInfinity)
			{
				num9 = 0f;
			}
			else
			{
				float num10 = num;
				num9 = (((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0) & 0x7FFFFFFF) << 1;
			}
			result.z = z + x * (num8 / (x4 * num9 + powerOfTwoTextureSize.x));
			float y3 = one.y;
			float num11;
			if (num == float.PositiveInfinity)
			{
				num11 = 0f;
			}
			else
			{
				float num12 = num;
				num11 = (((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0) & 0x7FFFFFFF) << 1;
			}
			float num13 = y3 * num11 * 0.5f;
			float y4 = one.y;
			float num14;
			if (num == float.PositiveInfinity)
			{
				num14 = 0f;
			}
			else
			{
				float num15 = num;
				num14 = (((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0) & 0x7FFFFFFF) << 1;
			}
			result.w = w + y * (num13 / (y4 * num14 + powerOfTwoTextureSize.y));
			return result;
		}

		public static global::UnityEngine.Vector4 GetPayloadScaleOffset(in global::UnityEngine.Vector2 textureSize, in global::UnityEngine.Vector2 paddingSize, in global::UnityEngine.Vector4 scaleOffset)
		{
			global::UnityEngine.Vector2 vector = textureSize;
			global::UnityEngine.Vector2 vector2 = paddingSize;
			float x = scaleOffset.x;
			float y = scaleOffset.y;
			float z = scaleOffset.z;
			float w = scaleOffset.w;
			return new global::UnityEngine.Vector4
			{
				x = x / ((vector.x + vector2.x) / vector.x),
				y = y / ((vector.y + vector2.y) / vector.y),
				z = z + x * (vector2.x * 0.5f / (vector.x + vector2.x)),
				w = w + y * (vector2.y * 0.5f / (vector.y + vector2.y))
			};
		}

		private void Blit2DTexture(CommandBuffer cmd, global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Texture texture, global::UnityEngine.Vector4 sourceScaleOffset, bool blitMips, BlitType blitType)
		{
			int textureMipmapCount = GetTextureMipmapCount(texture.width, texture.height);
			float num = global::ReSekai.Decompiler.NativeImports.ldexpf(1f, m_MipPadding);
			global::UnityEngine.Vector2 powerOfTwoTextureSize = GetPowerOfTwoTextureSize(texture);
			global::UnityEngine.FilterMode filterMode = texture.filterMode;
			ProfilingSampler sampler = ProfilingSampler.Get(CoreProfileId.BlitTextureInPotAtlas);
			ProfilingScope profilingScope = default;
			profilingScope = new ProfilingScope(cmd, sampler);
			if (((!blitMips) ? 1 : textureMipmapCount) >= 1)
			{
				int num2 = 0;
				try
				{
					while (true)
					{
						cmd.SetRenderTarget(m_AtlasTexture?.m_NameID ?? default(RenderTargetIdentifier), num2);
						if ((uint)blitType <= 3u)
						{
							switch (blitType)
							{
							case BlitType.OctahedralPaddingMultiply:
							{
								int mipLevelTex2 = num2;
								int paddingInPixels2;
								if (num == float.PositiveInfinity)
								{
									paddingInPixels2 = 0;
								}
								else
								{
									float num4 = num;
									paddingInPixels2 = (((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0) & 0x7FFFFFFF) << 1;
								}
								Blitter.BlitOctahedralWithPaddingMultiply(cmd, texture, powerOfTwoTextureSize, sourceScaleOffset, scaleOffset, mipLevelTex2, bilinear: false, paddingInPixels2);
								break;
							}
							case BlitType.OctahedralPadding:
							{
								int mipLevelTex4 = num2;
								int paddingInPixels4;
								if (num == float.PositiveInfinity)
								{
									paddingInPixels4 = 0;
								}
								else
								{
									float num6 = num;
									paddingInPixels4 = (((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0) & 0x7FFFFFFF) << 1;
								}
								Blitter.BlitOctahedralWithPadding(cmd, texture, powerOfTwoTextureSize, sourceScaleOffset, scaleOffset, mipLevelTex4, bilinear: false, paddingInPixels4);
								break;
							}
							case BlitType.PaddingMultiply:
							{
								int mipLevelTex3 = num2;
								bool bilinear2 = filterMode != global::UnityEngine.FilterMode.Point;
								int paddingInPixels3;
								if (num == float.PositiveInfinity)
								{
									paddingInPixels3 = 0;
								}
								else
								{
									float num5 = num;
									paddingInPixels3 = (((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0) & 0x7FFFFFFF) << 1;
								}
								Blitter.BlitQuadWithPaddingMultiply(cmd, texture, powerOfTwoTextureSize, sourceScaleOffset, scaleOffset, mipLevelTex3, bilinear2, paddingInPixels3);
								break;
							}
							default:
							{
								int mipLevelTex = num2;
								bool bilinear = filterMode != global::UnityEngine.FilterMode.Point;
								int paddingInPixels;
								if (num == float.PositiveInfinity)
								{
									paddingInPixels = 0;
								}
								else
								{
									float num3 = num;
									paddingInPixels = (((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) & 0x7FFFFFFF) << 1;
								}
								Blitter.BlitQuadWithPadding(cmd, texture, powerOfTwoTextureSize, sourceScaleOffset, scaleOffset, mipLevelTex, bilinear, paddingInPixels);
								break;
							}
							}
						}
						if (((!blitMips) ? 1 : textureMipmapCount) == num2 + 1)
						{
							break;
						}
						num2++;
					}
					return;
				}
				finally
				{
					profilingScope.Dispose();
				}
			}
			profilingScope.Dispose();
		}

		public override void BlitTexture(CommandBuffer cmd, global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Texture texture, global::UnityEngine.Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			if (Is2D(texture))
			{
				Blit2DTexture(cmd, scaleOffset, texture, sourceScaleOffset, blitMips, BlitType.Padding);
				MarkGPUTextureValid((overrideInstanceID == -1) ? texture.GetInstanceID() : overrideInstanceID, blitMips);
			}
		}

		public void BlitTextureMultiply(CommandBuffer cmd, global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Texture texture, global::UnityEngine.Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			if (Is2D(texture))
			{
				Blit2DTexture(cmd, scaleOffset, texture, sourceScaleOffset, blitMips, BlitType.PaddingMultiply);
				MarkGPUTextureValid((overrideInstanceID == -1) ? texture.GetInstanceID() : overrideInstanceID, blitMips);
			}
		}

		public override void BlitOctahedralTexture(CommandBuffer cmd, global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Texture texture, global::UnityEngine.Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			if (Is2D(texture))
			{
				Blit2DTexture(cmd, scaleOffset, texture, sourceScaleOffset, blitMips, BlitType.OctahedralPadding);
				MarkGPUTextureValid((overrideInstanceID == -1) ? texture.GetInstanceID() : overrideInstanceID, blitMips);
			}
		}

		public void BlitOctahedralTextureMultiply(CommandBuffer cmd, global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Texture texture, global::UnityEngine.Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			if (Is2D(texture))
			{
				Blit2DTexture(cmd, scaleOffset, texture, sourceScaleOffset, blitMips, BlitType.OctahedralPaddingMultiply);
				MarkGPUTextureValid((overrideInstanceID == -1) ? texture.GetInstanceID() : overrideInstanceID, blitMips);
			}
		}

		private void TextureSizeToPowerOfTwo(global::UnityEngine.Texture texture, ref int width, ref int height)
		{
			width = global::UnityEngine.Mathf.NextPowerOfTwo(width);
			height = global::UnityEngine.Mathf.NextPowerOfTwo(height);
		}

		private global::UnityEngine.Vector2 GetPowerOfTwoTextureSize(global::UnityEngine.Texture texture)
		{
			int width = texture.width;
			int height = texture.height;
			int num = global::UnityEngine.Mathf.NextPowerOfTwo(width);
			int num2 = global::UnityEngine.Mathf.NextPowerOfTwo(height);
			return new global::UnityEngine.Vector2
			{
				x = num,
				y = num2
			};
		}

		public override bool AllocateTexture(CommandBuffer cmd, ref global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Texture texture, int width, int height, int overrideInstanceID = -1)
		{
			if (height == width)
			{
				return base.AllocateTexture(height: global::UnityEngine.Mathf.NextPowerOfTwo(height), cmd: cmd, scaleOffset: ref scaleOffset, texture: texture, width: global::UnityEngine.Mathf.NextPowerOfTwo(height));
			}
			global::UnityEngine.Debug.LogError("Can't place " + texture?.ToString() + " in the atlas " + m_AtlasTexture.m_Name + ": Only squared texture are allowed in this atlas.");
			return false;
		}

		public void ResetRequestedTexture()
		{
			m_RequestedTextures.Clear();
		}

		public bool ReserveSpace(global::UnityEngine.Texture texture)
		{
			return ReserveSpace(width: texture.width, height: texture.height, id: GetTextureID(texture));
		}

		public bool ReserveSpace(global::UnityEngine.Texture texture, int width, int height)
		{
			return ReserveSpace(GetTextureID(texture), width, height);
		}

		public bool ReserveSpace(global::UnityEngine.Texture textureA, global::UnityEngine.Texture textureB, int width, int height)
		{
			return ReserveSpace(GetTextureID(textureA, textureB), width, height);
		}

		private bool ReserveSpace(int id, int width, int height)
		{
			m_RequestedTextures[id] = new global::UnityEngine.Vector2Int(width, height);
			global::UnityEngine.Vector2Int cachedTextureSize = GetCachedTextureSize(id);
			if (!IsCached(out var _, id) || cachedTextureSize.x != width || cachedTextureSize.y != height)
			{
				global::UnityEngine.Vector4 scaleOffset2 = global::UnityEngine.Vector4.zero;
				if (AllocateTextureWithoutBlit(id, width, height, ref scaleOffset2))
				{
					return true;
				}
				return false;
			}
			return true;
		}

		public bool RelayoutEntries()
		{
			global::System.Collections.Generic.List<(int, global::UnityEngine.Vector2Int)> list = new global::System.Collections.Generic.List<(int, global::UnityEngine.Vector2Int)>();
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::UnityEngine.Vector2Int> requestedTexture in m_RequestedTextures)
			{
				(int, global::UnityEngine.Vector2Int) tuple = default;
				list.Add((requestedTexture.Key, requestedTexture.Value));
			}
			ResetAllocator();
			list.Sort(((int instanceId, global::UnityEngine.Vector2Int size) c1, (int instanceId, global::UnityEngine.Vector2Int size) c2) => ((float)global::System.Math.Sqrt((float)(((global::UnityEngine.Vector2Int)c2.size).y * ((global::UnityEngine.Vector2Int)c2.size).y + ((global::UnityEngine.Vector2Int)c2.size).x * ((global::UnityEngine.Vector2Int)c2.size).x))).CompareTo((float)global::System.Math.Sqrt((float)(((global::UnityEngine.Vector2Int)c1.size).y * ((global::UnityEngine.Vector2Int)c1.size).y + ((global::UnityEngine.Vector2Int)c1.size).x * ((global::UnityEngine.Vector2Int)c1.size).x))));
			global::UnityEngine.Vector4 scaleOffset = global::UnityEngine.Vector4.zero;
			global::System.Collections.Generic.List<(int, global::UnityEngine.Vector2Int)>.Enumerator enumerator2 = list.GetEnumerator();
			bool flag = true;
			try
			{
				while (enumerator2.MoveNext())
				{
					(int, global::UnityEngine.Vector2Int) current2 = enumerator2.Current;
					bool flag2 = AllocateTextureWithoutBlit(current2.Item1, ((global::UnityEngine.Vector2Int)current2.Item2).x, ((global::UnityEngine.Vector2Int)current2.Item2).y, ref scaleOffset);
					flag = flag && flag2;
				}
				return flag;
			}
			finally
			{
				enumerator2.Dispose();
			}
		}

		public static long GetApproxCacheSizeInByte(int nbElement, int resolution, bool hasMipmap, global::UnityEngine.Experimental.Rendering.GraphicsFormat format)
		{
			uint blockSize = global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetBlockSize(format);
			long result;
			if ((double)(resolution * nbElement * resolution) * (double)(((!hasMipmap) ? 1f : 1.33f) * (float)blockSize) == double.PositiveInfinity)
			{
				result = long.MinValue;
			}
			else
			{
				double num = (double)(resolution * nbElement * resolution) * (double)(((!hasMipmap) ? 1f : 1.33f) * (float)blockSize);
				result = ((num != num) ? 0L : ((!(num < 9.223372036854776E+18)) ? long.MaxValue : ((num > -9.223372036854776E+18) ? ((long)num) : long.MinValue)));
			}
			return result;
		}

		public static int GetMaxCacheSizeForWeightInByte(int weight, bool hasMipmap, global::UnityEngine.Experimental.Rendering.GraphicsFormat format)
		{
			uint blockSize = global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetBlockSize(format);
			int size;
			if ((float)global::System.Math.Sqrt((float)weight / (((!hasMipmap) ? 1f : 1.33f) * (float)blockSize)) == float.PositiveInfinity)
			{
				size = int.MinValue;
			}
			else
			{
				float num = (float)global::System.Math.Sqrt((float)weight / (((!hasMipmap) ? 1f : 1.33f) * (float)blockSize));
				size = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			return CoreUtils.PreviousPowerOfTwo(size);
		}
	}
}
