using System;
using System.Collections.Generic;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	internal class Texture2DAtlasDynamic
	{
		private RTHandle m_AtlasTexture;

		private bool isAtlasTextureOwner;

		private int m_Width;

		private int m_Height;

		private global::UnityEngine.Experimental.Rendering.GraphicsFormat m_Format;

		private AtlasAllocatorDynamic m_AtlasAllocator;

		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Vector4> m_AllocationCache;

		public RTHandle AtlasTexture => m_AtlasTexture;

		public Texture2DAtlasDynamic(int width, int height, int capacity, global::UnityEngine.Experimental.Rendering.GraphicsFormat format)
		{
			m_Width = width;
			m_Height = height;
			m_Format = format;
			m_AtlasTexture = RTHandles.Alloc(width, height, 1, DepthBits.None, format, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Clamp, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: true, autoGenerateMips: false);
			isAtlasTextureOwner = true;
			m_AtlasAllocator = new AtlasAllocatorDynamic(width, height, capacity);
			m_AllocationCache = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Vector4>(capacity);
		}

		public Texture2DAtlasDynamic(int width, int height, int capacity, RTHandle atlasTexture)
		{
			m_Width = width;
			m_Height = height;
			m_Format = atlasTexture.m_RT.graphicsFormat;
			m_AtlasTexture = atlasTexture;
			isAtlasTextureOwner = false;
			m_AtlasAllocator = new AtlasAllocatorDynamic(width, height, capacity);
			m_AllocationCache = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Vector4>(capacity);
		}

		public void Release()
		{
			ResetAllocator();
			if (isAtlasTextureOwner)
			{
				RTHandles.Release(m_AtlasTexture);
			}
		}

		public void ResetAllocator()
		{
			m_AtlasAllocator.Release();
			m_AllocationCache.Clear();
		}

		public bool AddTexture(CommandBuffer cmd, out global::UnityEngine.Vector4 scaleOffset, global::UnityEngine.Texture texture)
		{
			int instanceID = texture.GetInstanceID();
			if (!m_AllocationCache.TryGetValue(instanceID, out scaleOffset))
			{
				int width = texture.width;
				int height = texture.height;
				if (m_AtlasAllocator.Allocate(out scaleOffset, instanceID, width, height))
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
					if (!(texture is global::UnityEngine.Texture2D))
					{
						throw new global::System.NullReferenceException();
					}
					for (int num = 0; num < texture.mipmapCount; num++)
					{
						cmd.SetRenderTarget(m_AtlasTexture, num);
						Blitter.BlitQuad(cmd, texture, new global::UnityEngine.Vector4
						{
							x = 1f,
							y = 1f
						}, scaleOffset, num, false);
						if (!(texture is global::UnityEngine.Texture2D))
						{
							throw new global::System.NullReferenceException();
						}
					}
					m_AllocationCache.Add(instanceID, scaleOffset);
					return true;
				}
				return false;
			}
			return true;
		}

		public bool IsCached(out global::UnityEngine.Vector4 scaleOffset, int key)
		{
			return m_AllocationCache.TryGetValue(key, out scaleOffset);
		}

		public bool EnsureTextureSlot(out bool isUploadNeeded, out global::UnityEngine.Vector4 scaleOffset, int key, int width, int height)
		{
			isUploadNeeded = false;
			if (!m_AllocationCache.TryGetValue(key, out scaleOffset))
			{
				if (m_AtlasAllocator.Allocate(out scaleOffset, key, width, height))
				{
					isUploadNeeded = true;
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
					m_AllocationCache.Add(key, new global::UnityEngine.Vector4
					{
						x = 1f / (float)width2 * vector.x,
						y = 1f / (float)height2 * vector.y,
						z = 1f / (float)width2 * vector.z,
						w = 1f / (float)height2 * vector.w
					});
					return true;
				}
				return false;
			}
			return true;
		}

		public void ReleaseTextureSlot(int key)
		{
			m_AtlasAllocator.Release(key);
			m_AllocationCache.Remove(key);
		}
	}
}
