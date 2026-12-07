using System;
using System.Collections.Generic;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	public class Texture2DAtlas
	{
		private enum BlitType
		{
			Default,
			CubeTo2DOctahedral,
			SingleChannel,
			CubeTo2DOctahedralSingleChannel
		}

		private protected const int kGPUTexInvalid = 0;

		private protected const int kGPUTexValidMip0 = 1;

		private protected const int kGPUTexValidMipAll = 2;

		private protected RTHandle m_AtlasTexture;

		private protected int m_Width;

		private protected int m_Height;

		private protected global::UnityEngine.Experimental.Rendering.GraphicsFormat m_Format;

		private protected bool m_UseMipMaps;

		private bool m_IsAtlasTextureOwner;

		private AtlasAllocator m_AtlasAllocator;

		private global::System.Collections.Generic.Dictionary<int, (global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Vector2Int size)> m_AllocationCache = new global::System.Collections.Generic.Dictionary<int, (global::UnityEngine.Vector4, global::UnityEngine.Vector2Int)>();

		private global::System.Collections.Generic.Dictionary<int, int> m_IsGPUTextureUpToDate = new global::System.Collections.Generic.Dictionary<int, int>();

		private global::System.Collections.Generic.Dictionary<int, int> m_TextureHashes = new global::System.Collections.Generic.Dictionary<int, int>();

		private static readonly global::UnityEngine.Vector4 fullScaleOffset = new global::UnityEngine.Vector4
		{
			x = 1f,
			y = 1f
		};

		private static readonly int s_MaxMipLevelPadding = 10;

		public static int maxMipLevelPadding => s_MaxMipLevelPadding;

		public RTHandle AtlasTexture => m_AtlasTexture;

		public Texture2DAtlas(int width, int height, global::UnityEngine.Experimental.Rendering.GraphicsFormat format, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, bool powerOfTwoPadding = false, string name = "", bool useMipMap = true)
		{
			m_Width = width;
			m_Height = height;
			m_Format = format;
			m_UseMipMaps = useMipMap;
			m_AtlasTexture = RTHandles.Alloc(width, height, 1, DepthBits.None, format, filterMode, global::UnityEngine.TextureWrapMode.Clamp, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap, autoGenerateMips: false, isShadowMap: false, 1, 0f, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, global::UnityEngine.RenderTextureMemoryless.None, global::UnityEngine.VRTextureUsage.None, name);
			m_IsAtlasTextureOwner = true;
			int num;
			int num2;
			if (!useMipMap)
			{
				num = 1;
				num2 = 0;
			}
			else
			{
				num = GetTextureMipmapCount(m_Width, m_Height);
				if (num < 1)
				{
					m_AtlasAllocator = new AtlasAllocator(width, height, powerOfTwoPadding);
					return;
				}
				num2 = 0;
			}
			while (true)
			{
				global::UnityEngine.Graphics.SetRenderTarget(m_AtlasTexture, num2);
				global::UnityEngine.GL.Clear(clearDepth: false, clearColor: true, default);
				if (num == num2 + 1)
				{
					break;
				}
				num2++;
			}
			m_AtlasAllocator = new AtlasAllocator(width, height, powerOfTwoPadding);
		}

		public void Release()
		{
			ResetAllocator();
			if (m_IsAtlasTextureOwner)
			{
				RTHandles.Release(m_AtlasTexture);
			}
		}

		public void ResetAllocator()
		{
			m_AtlasAllocator.Reset();
			m_AllocationCache.Clear();
			m_IsGPUTextureUpToDate.Clear();
		}

		public void ClearTarget(CommandBuffer cmd)
		{
			int num;
			int num2;
			if (m_UseMipMaps)
			{
				num = GetTextureMipmapCount(m_Width, m_Height);
				if (num < 1)
				{
					goto IL_0130;
				}
				num2 = 0;
			}
			else
			{
				num = 1;
				num2 = 0;
			}
			while (true)
			{
				cmd.SetRenderTarget(m_AtlasTexture, num2);
				global::UnityEngine.Texture2D blackTexture = global::UnityEngine.Texture2D.blackTexture;
				global::UnityEngine.Vector4 vector = fullScaleOffset;
				Blitter.BlitQuad(cmd, blackTexture, vector, vector, num2, bilinear: true);
				if (num == num2 + 1)
				{
					break;
				}
				num2++;
			}
			IL_0130:
			m_IsGPUTextureUpToDate.Clear();
		}

		private protected int GetTextureMipmapCount(int width, int height)
		{
			if (m_UseMipMaps)
			{
				double num = global::System.Math.Log((float)((width <= height) ? height : width), 2.0);
				int result;
				if ((float)global::System.Math.Floor((float)num) == float.PositiveInfinity)
				{
					result = -2147483647;
				}
				else
				{
					float num2 = (float)global::System.Math.Floor((float)num);
					result = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0) + 1;
				}
				return result;
			}
			return 1;
		}

		private protected bool Is2D(global::UnityEngine.Texture texture)
		{
			if (texture is not null)
			{
				if (!(texture is global::UnityEngine.RenderTexture))
				{
					return texture is global::UnityEngine.Texture2D;
				}
				global::UnityEngine.RenderTexture renderTexture = texture as global::UnityEngine.RenderTexture;
				if (!(texture is global::UnityEngine.Texture2D))
				{
					if (renderTexture is null)
					{
						return false;
					}
					return renderTexture.dimension == TextureDimension.Tex2D;
				}
				return true;
			}
			return false;
		}

		private protected bool IsSingleChannelBlit(global::UnityEngine.Texture source, global::UnityEngine.Texture destination)
		{
			uint componentCount = global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetComponentCount(source.graphicsFormat);
			uint componentCount2 = global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetComponentCount(destination.graphicsFormat);
			if (componentCount == 1 || componentCount2 == 1)
			{
				if (componentCount == componentCount2)
				{
					FormatSwizzle swizzleA = global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetSwizzleA(source.graphicsFormat);
					FormatSwizzle swizzleB = global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetSwizzleB(source.graphicsFormat);
					FormatSwizzle swizzleG = global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetSwizzleG(source.graphicsFormat);
					FormatSwizzle swizzleR = global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetSwizzleR(source.graphicsFormat);
					FormatSwizzle swizzleA2 = global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetSwizzleA(destination.graphicsFormat);
					if (((65536 << (int)(swizzleB & (FormatSwizzle)7)) | (16777216 << (int)(swizzleA & (FormatSwizzle)7)) | (256 << (int)(swizzleG & (FormatSwizzle)7)) | (1 << (int)(swizzleR & (FormatSwizzle)7))) != ((65536 << (int)(global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetSwizzleB(destination.graphicsFormat) & (FormatSwizzle)7)) | (16777216 << (int)(swizzleA2 & (FormatSwizzle)7)) | (256 << (int)(global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetSwizzleG(destination.graphicsFormat) & (FormatSwizzle)7)) | (1 << (int)(global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetSwizzleR(destination.graphicsFormat) & (FormatSwizzle)7))))
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}

		private void Blit2DTexture(CommandBuffer cmd, global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Texture texture, global::UnityEngine.Vector4 sourceScaleOffset, bool blitMips, BlitType blitType)
		{
			int textureMipmapCount = GetTextureMipmapCount(texture.width, texture.height);
			if (((!blitMips) ? 1 : textureMipmapCount) < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				cmd.SetRenderTarget(m_AtlasTexture, num);
				if ((uint)blitType <= 3u)
				{
					switch (blitType)
					{
					case BlitType.CubeTo2DOctahedralSingleChannel:
						Blitter.BlitCubeToOctahedral2DQuadSingleChannel(cmd, texture, scaleOffset, num);
						break;
					case BlitType.SingleChannel:
						Blitter.BlitQuadSingleChannel(cmd, texture, sourceScaleOffset, scaleOffset, num);
						break;
					case BlitType.CubeTo2DOctahedral:
						Blitter.BlitCubeToOctahedral2DQuad(cmd, texture, scaleOffset, num);
						break;
					default:
						Blitter.BlitQuad(cmd, texture, sourceScaleOffset, scaleOffset, num, bilinear: true);
						break;
					}
				}
				if (((!blitMips) ? 1 : textureMipmapCount) == num + 1)
				{
					break;
				}
				num++;
			}
		}

		private protected void MarkGPUTextureValid(int instanceId, bool mipAreValid = false)
		{
			m_IsGPUTextureUpToDate[instanceId] = ((!mipAreValid) ? 1 : 2);
		}

		private protected void MarkGPUTextureInvalid(int instanceId)
		{
			m_IsGPUTextureUpToDate[instanceId] = 0;
		}

		public virtual void BlitTexture(CommandBuffer cmd, global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Texture texture, global::UnityEngine.Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			if (Is2D(texture))
			{
				Blit2DTexture(cmd, scaleOffset, texture, sourceScaleOffset, blitMips, IsSingleChannelBlit(texture, m_AtlasTexture.m_RT) ? BlitType.SingleChannel : BlitType.Default);
				int num = ((overrideInstanceID == -1) ? texture.GetInstanceID() : overrideInstanceID);
				MarkGPUTextureValid(num, blitMips);
				m_TextureHashes[num] = CoreUtils.GetTextureHash(texture);
			}
		}

		public virtual void BlitOctahedralTexture(CommandBuffer cmd, global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Texture texture, global::UnityEngine.Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			BlitTexture(cmd, scaleOffset, texture, sourceScaleOffset, blitMips, overrideInstanceID);
		}

		public virtual void BlitCubeTexture2D(CommandBuffer cmd, global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Texture texture, bool blitMips = true, int overrideInstanceID = -1)
		{
			if (texture.dimension == TextureDimension.Cube)
			{
				Blit2DTexture(cmd, scaleOffset, texture, new global::UnityEngine.Vector4
				{
					x = 1f,
					y = 1f
				}, blitMips, (!IsSingleChannelBlit(texture, m_AtlasTexture.m_RT)) ? BlitType.CubeTo2DOctahedral : BlitType.CubeTo2DOctahedralSingleChannel);
				int num = ((overrideInstanceID == -1) ? texture.GetInstanceID() : overrideInstanceID);
				MarkGPUTextureValid(num, blitMips);
				m_TextureHashes[num] = CoreUtils.GetTextureHash(texture);
			}
		}

		public virtual bool AllocateTexture(CommandBuffer cmd, ref global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Texture texture, int width, int height, int overrideInstanceID = -1)
		{
			int num = ((overrideInstanceID == -1) ? texture.GetInstanceID() : overrideInstanceID);
			bool flag = AllocateTextureWithoutBlit(num, width, height, ref scaleOffset);
			if (flag)
			{
				bool flag2 = Is2D(texture);
				global::UnityEngine.Vector4 scaleOffset2 = scaleOffset;
				if (flag2)
				{
					BlitTexture(cmd, scaleOffset2, texture, fullScaleOffset);
				}
				else
				{
					BlitCubeTexture2D(cmd, scaleOffset2, texture);
				}
				MarkGPUTextureValid(num, mipAreValid: true);
				m_TextureHashes[num] = CoreUtils.GetTextureHash(texture);
			}
			return flag;
		}

		public bool AllocateTextureWithoutBlit(global::UnityEngine.Texture texture, int width, int height, ref global::UnityEngine.Vector4 scaleOffset)
		{
			return AllocateTextureWithoutBlit(texture.GetInstanceID(), width, height, ref scaleOffset);
		}

		public virtual bool AllocateTextureWithoutBlit(int instanceId, int width, int height, ref global::UnityEngine.Vector4 scaleOffset)
		{
			scaleOffset = global::UnityEngine.Vector4.zero;
			bool flag = m_AtlasAllocator.Allocate(ref scaleOffset, width, height);
			if (flag)
			{
				int width2 = m_Width;
				int height2 = m_Height;
				global::UnityEngine.Vector4 vector = scaleOffset;
				scaleOffset = new global::UnityEngine.Vector4
				{
					x = 1f / (float)width2 * vector.x,
					y = 1f / (float)height2 * vector.y,
					z = 1f / (float)width2 * vector.z,
					w = 1f / (float)height2 * vector.w
				};
				global::System.Collections.Generic.Dictionary<int, (global::UnityEngine.Vector4, global::UnityEngine.Vector2Int)> allocationCache = m_AllocationCache;
				(global::UnityEngine.Vector4, global::UnityEngine.Vector2Int) value = default;
				value = (new global::UnityEngine.Vector4
				{
					x = 1f / (float)width2 * vector.x,
					y = 1f / (float)height2 * vector.y,
					z = 1f / (float)width2 * vector.z,
					w = 1f / (float)height2 * vector.w
				}, new global::UnityEngine.Vector2Int(width, height));
				allocationCache[instanceId] = value;
				MarkGPUTextureInvalid(instanceId);
				m_TextureHashes[instanceId] = -1;
			}
			return flag;
		}

		private protected int GetTextureHash(global::UnityEngine.Texture textureA, global::UnityEngine.Texture textureB)
		{
			return CoreUtils.GetTextureHash(textureA) + CoreUtils.GetTextureHash(textureB) * 23;
		}

		public int GetTextureID(global::UnityEngine.Texture texture)
		{
			return texture.GetInstanceID();
		}

		public int GetTextureID(global::UnityEngine.Texture textureA, global::UnityEngine.Texture textureB)
		{
			return textureA.GetInstanceID() + textureB.GetInstanceID() * 23;
		}

		public bool IsCached(out global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Texture textureA, global::UnityEngine.Texture textureB)
		{
			return IsCached(out scaleOffset, GetTextureID(textureA, textureB));
		}

		public bool IsCached(out global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Texture texture)
		{
			return IsCached(out scaleOffset, texture.GetInstanceID());
		}

		public bool IsCached(out global::UnityEngine.Vector4 scaleOffset, int id)
		{
			scaleOffset = default;
			bool result = m_AllocationCache.TryGetValue(id, out (global::UnityEngine.Vector4, global::UnityEngine.Vector2Int) value);
			(scaleOffset, _) = value;
			return result;
		}

		internal global::UnityEngine.Vector2Int GetCachedTextureSize(int id)
		{
			bool flag = m_AllocationCache.TryGetValue(id, out (global::UnityEngine.Vector4, global::UnityEngine.Vector2Int) value);
			return value.Item2;
		}

		public virtual bool NeedsUpdate(global::UnityEngine.Texture texture, bool needMips = false)
		{
			global::UnityEngine.RenderTexture renderTexture = texture as global::UnityEngine.RenderTexture;
			int instanceID = texture.GetInstanceID();
			int textureHash = CoreUtils.GetTextureHash(texture);
			if (renderTexture != null)
			{
				if (m_IsGPUTextureUpToDate.TryGetValue(instanceID, out var value))
				{
					if (renderTexture.updateCount == value)
					{
						return false;
					}
					m_IsGPUTextureUpToDate[instanceID] = (int)renderTexture.updateCount;
					return true;
				}
				m_IsGPUTextureUpToDate[instanceID] = (int)renderTexture.updateCount;
				return false;
			}
			bool flag = m_TextureHashes.TryGetValue(instanceID, out var value2);
			if (value2 != textureHash && flag)
			{
				m_TextureHashes[instanceID] = textureHash;
				return true;
			}
			if (!m_IsGPUTextureUpToDate.TryGetValue(instanceID, out var value3))
			{
				return false;
			}
			int result;
			switch (value3)
			{
			case 0:
				return true;
			case 1:
				result = (needMips ? 1 : 0);
				break;
			default:
				result = 0;
				break;
			}
			return (byte)result != 0;
		}

		public virtual bool NeedsUpdate(global::UnityEngine.Texture textureA, global::UnityEngine.Texture textureB, bool needMips = false)
		{
			global::UnityEngine.RenderTexture renderTexture = ((textureA is null) ? null : (textureA as global::UnityEngine.RenderTexture));
			global::UnityEngine.RenderTexture renderTexture2 = ((textureB is null) ? null : (textureB as global::UnityEngine.RenderTexture));
			int textureID = GetTextureID(textureA, textureB);
			int textureHash = GetTextureHash(textureA, textureB);
			if (!(renderTexture != null) && !(renderTexture2 != null))
			{
				bool flag = m_TextureHashes.TryGetValue(textureID, out var value);
				if (value == textureHash || !flag)
				{
					if (m_IsGPUTextureUpToDate.TryGetValue(textureID, out var value2))
					{
						int result;
						switch (value2)
						{
						case 0:
							return true;
						case 1:
							result = (needMips ? 1 : 0);
							break;
						default:
							result = 0;
							break;
						}
						return (byte)result != 0;
					}
					return false;
				}
				m_TextureHashes[textureID] = textureID;
				return true;
			}
			if (m_IsGPUTextureUpToDate.TryGetValue(textureID, out var value3))
			{
				global::System.Collections.Generic.Dictionary<int, int> isGPUTextureUpToDate;
				uint value4;
				if (renderTexture != null && renderTexture2 != null && global::System.Math.Min(renderTexture.updateCount, renderTexture2.updateCount) != value3)
				{
					isGPUTextureUpToDate = m_IsGPUTextureUpToDate;
					value4 = global::System.Math.Min(renderTexture.updateCount, renderTexture2.updateCount);
				}
				else
				{
					if (renderTexture != null && renderTexture.updateCount != value3)
					{
						isGPUTextureUpToDate = m_IsGPUTextureUpToDate;
					}
					else
					{
						if (!(renderTexture2 != null))
						{
							return false;
						}
						if (renderTexture2.updateCount == value3)
						{
							return false;
						}
						isGPUTextureUpToDate = m_IsGPUTextureUpToDate;
						renderTexture = renderTexture2;
					}
					value4 = renderTexture.updateCount;
				}
				isGPUTextureUpToDate[textureID] = (int)value4;
				return true;
			}
			m_IsGPUTextureUpToDate[textureID] = textureHash;
			return false;
		}

		public virtual bool AddTexture(CommandBuffer cmd, ref global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Texture texture)
		{
			if (IsCached(out scaleOffset, texture))
			{
				return true;
			}
			return AllocateTexture(cmd, ref scaleOffset, texture, texture.width, texture.height);
		}

		public virtual bool UpdateTexture(CommandBuffer cmd, global::UnityEngine.Texture oldTexture, global::UnityEngine.Texture newTexture, ref global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Vector4 sourceScaleOffset, bool updateIfNeeded = true, bool blitMips = true)
		{
			if (IsCached(out scaleOffset, oldTexture))
			{
				if (updateIfNeeded)
				{
					if (!NeedsUpdate(newTexture))
					{
						return true;
					}
					bool flag = Is2D(newTexture);
					global::UnityEngine.Vector4 scaleOffset2 = scaleOffset;
					if (flag)
					{
						BlitTexture(cmd, scaleOffset2, newTexture, sourceScaleOffset, blitMips);
					}
					else
					{
						BlitCubeTexture2D(cmd, scaleOffset2, newTexture, blitMips);
					}
					MarkGPUTextureValid(newTexture.GetInstanceID(), blitMips);
				}
				return true;
			}
			return AllocateTexture(cmd, ref scaleOffset, newTexture, newTexture.width, newTexture.height);
		}

		public virtual bool UpdateTexture(CommandBuffer cmd, global::UnityEngine.Texture texture, ref global::UnityEngine.Vector4 scaleOffset, bool updateIfNeeded = true, bool blitMips = true)
		{
			return UpdateTexture(cmd, texture, texture, ref scaleOffset, fullScaleOffset, updateIfNeeded, blitMips);
		}

		internal bool EnsureTextureSlot(out bool isUploadNeeded, ref global::UnityEngine.Vector4 scaleBias, int key, int width, int height)
		{
			isUploadNeeded = false;
			if (!m_AllocationCache.TryGetValue(key, out (global::UnityEngine.Vector4, global::UnityEngine.Vector2Int) value))
			{
				if (m_AtlasAllocator.Allocate(ref scaleBias, width, height))
				{
					isUploadNeeded = true;
					int width2 = m_Width;
					int height2 = m_Height;
					global::UnityEngine.Vector4 vector = scaleBias;
					scaleBias = new global::UnityEngine.Vector4
					{
						x = 1f / (float)width2 * vector.x,
						y = 1f / (float)height2 * vector.y,
						z = 1f / (float)width2 * vector.z,
						w = 1f / (float)height2 * vector.w
					};
					global::System.Collections.Generic.Dictionary<int, (global::UnityEngine.Vector4, global::UnityEngine.Vector2Int)> allocationCache = m_AllocationCache;
					(global::UnityEngine.Vector4, global::UnityEngine.Vector2Int) value2 = default;
					value2 = (new global::UnityEngine.Vector4
					{
						x = 1f / (float)width2 * vector.x,
						y = 1f / (float)height2 * vector.y,
						z = 1f / (float)width2 * vector.z,
						w = 1f / (float)height2 * vector.w
					}, new global::UnityEngine.Vector2Int(width, height));
					allocationCache.Add(key, value2);
					return true;
				}
				return false;
			}
			(scaleBias, _) = value;
			return true;
		}
	}
}
