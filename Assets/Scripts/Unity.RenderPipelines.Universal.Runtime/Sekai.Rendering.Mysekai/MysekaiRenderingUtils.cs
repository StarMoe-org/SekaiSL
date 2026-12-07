using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Mysekai
{
	public static class MysekaiRenderingUtils
	{
		public static bool RTHandleNeedsReAlloc(global::UnityEngine.Rendering.RTHandle handle, in global::UnityEngine.RenderTextureDescriptor descriptor, global::UnityEngine.FilterMode filterMode, global::UnityEngine.TextureWrapMode wrapMode, bool isShadowMap, int anisoLevel, float mipMapBias, string name, bool scaled)
		{
			if (handle != null && !(handle.rt == null) && !handle.useScaling != scaled && (scaled || (handle.rt.width == descriptor.width && handle.rt.height == descriptor.height)) && handle.rt.descriptor.depthBufferBits == descriptor.depthBufferBits && (handle.rt.descriptor.depthBufferBits != 0 || isShadowMap || handle.rt.descriptor.graphicsFormat == descriptor.graphicsFormat))
			{
				global::UnityEngine.RenderTextureDescriptor descriptor2 = handle.rt.descriptor;
				global::UnityEngine.Rendering.TextureDimension dimension = descriptor.dimension;
				if (descriptor2.dimension == dimension && handle.rt.descriptor.enableRandomWrite == descriptor.enableRandomWrite && handle.rt.descriptor.useMipMap == descriptor.useMipMap && handle.rt.descriptor.autoGenerateMips == descriptor.autoGenerateMips)
				{
					global::UnityEngine.RenderTextureDescriptor descriptor3 = handle.rt.descriptor;
					int msaaSamples = descriptor.msaaSamples;
					if (descriptor3.msaaSamples == msaaSamples && handle.rt.descriptor.bindMS == descriptor.bindMS && handle.rt.descriptor.useDynamicScale == descriptor.useDynamicScale)
					{
						global::UnityEngine.RenderTextureDescriptor descriptor4 = handle.rt.descriptor;
						global::UnityEngine.RenderTextureMemoryless memoryless = descriptor.memoryless;
						if (descriptor4.memoryless == memoryless && handle.rt.filterMode == filterMode && handle.rt.wrapMode == wrapMode && handle.rt.anisoLevel == anisoLevel && handle.rt.mipMapBias == mipMapBias)
						{
							return handle.name != name;
						}
					}
				}
			}
			return true;
		}

		public static void ReAllocateIfNeeded(ref global::UnityEngine.Rendering.RTHandle handle, global::UnityEngine.RenderTextureDescriptor desc, global::UnityEngine.FilterMode bilinear, global::UnityEngine.TextureWrapMode clamp, string name)
		{
			if (RTHandleNeedsReAlloc(handle, (global::UnityEngine.RenderTextureDescriptor)desc, bilinear, clamp, isShadowMap: false, 1, 0f, name, scaled: false))
			{
				handle = global::UnityEngine.Rendering.RTHandles.Alloc(desc.width, desc.height);
			}
		}
	}
}
