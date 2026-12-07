using System;
using System.Diagnostics;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	[global::System.Diagnostics.DebuggerDisplayAttribute("TextureResource ({desc.name})")]
	internal class TextureResource : RenderGraphResource<TextureDesc, global::UnityEngine.Rendering.RTHandle>
	{
		private static int m_TextureCreationIndex;

		public override string GetName()
		{
			if (imported)
			{
				if (shared)
				{
					return desc.name;
				}
				global::UnityEngine.Rendering.RTHandle rTHandle = graphicsResource;
				return (rTHandle != null) ? rTHandle.m_Name : "null resource";
			}
			return desc.name;
		}

		public override void CreatePooledGraphicsResource()
		{
			int hashCode = desc.GetHashCode();
			if (graphicsResource == null)
			{
				TexturePool texturePool = m_Pool as TexturePool;
				if (!texturePool.TryGetResource(hashCode, out graphicsResource))
				{
					CreateGraphicsResource(desc.name);
				}
				cachedHash = hashCode;
				texturePool.RegisterFrameAllocation(hashCode, graphicsResource);
				graphicsResource.m_Name = desc.name;
				return;
			}
			throw new global::System.InvalidOperationException($"TextureResource: Trying to create an already created resource ({GetName()}). Resource was probably declared for writing more than once in the same pass.");
		}

		public override void ReleasePooledGraphicsResource(int frameIndex)
		{
			global::UnityEngine.Rendering.RTHandle rTHandle = graphicsResource;
			if (rTHandle != null)
			{
				IRenderGraphResourcePool pool = m_Pool;
				if (pool != null)
				{
					if (!(pool is TexturePool))
					{
						Reset(null);
						return;
					}
					TexturePool texturePool = pool as TexturePool;
					texturePool.ReleaseResource(cachedHash, rTHandle, frameIndex);
					texturePool.UnregisterFrameAllocation(cachedHash, graphicsResource);
				}
				Reset(null);
				return;
			}
			throw new global::System.InvalidOperationException("TextureResource: Tried to release a resource (" + GetName() + ") that was never created. Check that there is at least one pass writing to it first.");
		}

		public override void CreateGraphicsResource(string name = "")
		{
			string name2;
			if (!(name == ""))
			{
				name2 = name;
			}
			else
			{
				int textureCreationIndex = m_TextureCreationIndex;
				m_TextureCreationIndex = textureCreationIndex + 1;
				name2 = $"RenderGraphTexture_{textureCreationIndex}";
			}
			switch (desc.sizeMode)
			{
			case TextureSizeMode.Explicit:
				graphicsResource = global::UnityEngine.Rendering.RTHandles.Alloc(desc.width, desc.height, desc.slices, desc.depthBufferBits, desc.colorFormat, desc.filterMode, desc.wrapMode, desc.dimension, desc.enableRandomWrite, desc.useMipMap, desc.autoGenerateMips, desc.isShadowMap, desc.anisoLevel, desc.mipMapBias, desc.msaaSamples, desc.bindTextureMS, desc.useDynamicScale, desc.memoryless, desc.vrUsage, name2);
				break;
			case TextureSizeMode.Scale:
				graphicsResource = global::UnityEngine.Rendering.RTHandles.Alloc(desc.scale, desc.slices, desc.depthBufferBits, desc.colorFormat, desc.filterMode, desc.wrapMode, desc.dimension, desc.enableRandomWrite, desc.useMipMap, desc.autoGenerateMips, desc.isShadowMap, desc.anisoLevel, desc.mipMapBias, desc.msaaSamples, desc.bindTextureMS, desc.useDynamicScale, desc.memoryless, desc.vrUsage, name2);
				break;
			case TextureSizeMode.Functor:
				graphicsResource = global::UnityEngine.Rendering.RTHandles.Alloc(desc.func, desc.slices, desc.depthBufferBits, desc.colorFormat, desc.filterMode, desc.wrapMode, desc.dimension, desc.enableRandomWrite, desc.useMipMap, desc.autoGenerateMips, desc.isShadowMap, desc.anisoLevel, desc.mipMapBias, desc.msaaSamples, desc.bindTextureMS, desc.useDynamicScale, desc.memoryless, desc.vrUsage, name2);
				break;
			}
		}

		public override void ReleaseGraphicsResource()
		{
			graphicsResource?.Release();
			base.ReleaseGraphicsResource();
		}

		public override void LogCreation(RenderGraphLogger logger)
		{
			logger.LogLine(string.Format("Created Texture: {0} (Cleared: {1})", desc.name, desc.clearBuffer));
		}

		public override void LogRelease(RenderGraphLogger logger)
		{
			logger.LogLine("Released Texture: " + desc.name);
		}
	}
}
