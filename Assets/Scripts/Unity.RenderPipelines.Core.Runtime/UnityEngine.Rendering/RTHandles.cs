using System;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	public static class RTHandles
	{
		private static RTHandleSystem s_DefaultInstance = new RTHandleSystem();

		public static int maxWidth => s_DefaultInstance.GetMaxWidth();

		public static int maxHeight => s_DefaultInstance.GetMaxHeight();

		public static RTHandleProperties rtHandleProperties => s_DefaultInstance.rtHandleProperties;

		public static RTHandle Alloc(int width, int height, int slices = 1, DepthBits depthBufferBits = DepthBits.None, global::UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode wrapMode = global::UnityEngine.TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, global::UnityEngine.RenderTextureMemoryless memoryless = global::UnityEngine.RenderTextureMemoryless.None, global::UnityEngine.VRTextureUsage vrUsage = global::UnityEngine.VRTextureUsage.None, string name = "")
		{
			return s_DefaultInstance.Alloc(width, height, wrapMode, wrapMode, wrapMode, slices, depthBufferBits, colorFormat, filterMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
		}

		public static RTHandle Alloc(int width, int height, global::UnityEngine.TextureWrapMode wrapModeU, global::UnityEngine.TextureWrapMode wrapModeV, global::UnityEngine.TextureWrapMode wrapModeW = global::UnityEngine.TextureWrapMode.Repeat, int slices = 1, DepthBits depthBufferBits = DepthBits.None, global::UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, global::UnityEngine.RenderTextureMemoryless memoryless = global::UnityEngine.RenderTextureMemoryless.None, global::UnityEngine.VRTextureUsage vrUsage = global::UnityEngine.VRTextureUsage.None, string name = "")
		{
			return s_DefaultInstance.Alloc(width, height, wrapModeU, wrapModeV, wrapModeW, slices, depthBufferBits, colorFormat, filterMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
		}

		public static RTHandle Alloc(in global::UnityEngine.RenderTextureDescriptor descriptor, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode wrapMode = global::UnityEngine.TextureWrapMode.Repeat, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			int width = descriptor.width;
			int height = descriptor.height;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
			int volumeDepth = descriptor.volumeDepth;
			RTHandleSystem rTHandleSystem = s_DefaultInstance;
			int depthBufferBits = renderTextureDescriptor.depthBufferBits;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat = descriptor.graphicsFormat;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = descriptor;
			TextureDimension dimension = descriptor.dimension;
			bool enableRandomWrite = renderTextureDescriptor2.enableRandomWrite;
			bool useMipMap = descriptor.useMipMap;
			bool autoGenerateMips = descriptor.autoGenerateMips;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = descriptor;
			return rTHandleSystem.Alloc(msaaSamples: (MSAASamples)descriptor.msaaSamples, bindTextureMS: renderTextureDescriptor3.bindMS, useDynamicScale: descriptor.useDynamicScale, vrUsage: descriptor.vrUsage, width: width, height: height, wrapModeU: wrapMode, wrapModeV: wrapMode, wrapModeW: wrapMode, slices: volumeDepth, depthBufferBits: (DepthBits)depthBufferBits, colorFormat: graphicsFormat, filterMode: filterMode, dimension: dimension, enableRandomWrite: enableRandomWrite, useMipMap: useMipMap, autoGenerateMips: autoGenerateMips, isShadowMap: isShadowMap, anisoLevel: anisoLevel, mipMapBias: mipMapBias, memoryless: descriptor.memoryless, name: name);
		}

		public static RTHandle Alloc(global::UnityEngine.Vector2 scaleFactor, int slices = 1, DepthBits depthBufferBits = DepthBits.None, global::UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode wrapMode = global::UnityEngine.TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, global::UnityEngine.RenderTextureMemoryless memoryless = global::UnityEngine.RenderTextureMemoryless.None, global::UnityEngine.VRTextureUsage vrUsage = global::UnityEngine.VRTextureUsage.None, string name = "")
		{
			return s_DefaultInstance.Alloc(scaleFactor, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
		}

		public static RTHandle Alloc(global::UnityEngine.Vector2 scaleFactor, in global::UnityEngine.RenderTextureDescriptor descriptor, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode wrapMode = global::UnityEngine.TextureWrapMode.Repeat, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			int volumeDepth = descriptor.volumeDepth;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
			RTHandleSystem rTHandleSystem = s_DefaultInstance;
			int depthBufferBits = renderTextureDescriptor.depthBufferBits;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat = descriptor.graphicsFormat;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = descriptor;
			TextureDimension dimension = descriptor.dimension;
			bool enableRandomWrite = renderTextureDescriptor2.enableRandomWrite;
			bool useMipMap = descriptor.useMipMap;
			bool autoGenerateMips = descriptor.autoGenerateMips;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = descriptor;
			return rTHandleSystem.Alloc(msaaSamples: (MSAASamples)descriptor.msaaSamples, bindTextureMS: renderTextureDescriptor3.bindMS, useDynamicScale: descriptor.useDynamicScale, vrUsage: descriptor.vrUsage, scaleFactor: scaleFactor, slices: volumeDepth, depthBufferBits: (DepthBits)depthBufferBits, colorFormat: graphicsFormat, filterMode: filterMode, wrapMode: wrapMode, dimension: dimension, enableRandomWrite: enableRandomWrite, useMipMap: useMipMap, autoGenerateMips: autoGenerateMips, isShadowMap: isShadowMap, anisoLevel: anisoLevel, mipMapBias: mipMapBias, memoryless: descriptor.memoryless, name: name);
		}

		public static RTHandle Alloc(ScaleFunc scaleFunc, int slices = 1, DepthBits depthBufferBits = DepthBits.None, global::UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode wrapMode = global::UnityEngine.TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, global::UnityEngine.RenderTextureMemoryless memoryless = global::UnityEngine.RenderTextureMemoryless.None, global::UnityEngine.VRTextureUsage vrUsage = global::UnityEngine.VRTextureUsage.None, string name = "")
		{
			return s_DefaultInstance.Alloc(scaleFunc, slices, depthBufferBits, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, vrUsage, name);
		}

		public static RTHandle Alloc(ScaleFunc scaleFunc, in global::UnityEngine.RenderTextureDescriptor descriptor, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode wrapMode = global::UnityEngine.TextureWrapMode.Repeat, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			int volumeDepth = descriptor.volumeDepth;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = descriptor;
			RTHandleSystem rTHandleSystem = s_DefaultInstance;
			int depthBufferBits = renderTextureDescriptor.depthBufferBits;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat = descriptor.graphicsFormat;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = descriptor;
			TextureDimension dimension = descriptor.dimension;
			bool enableRandomWrite = renderTextureDescriptor2.enableRandomWrite;
			bool useMipMap = descriptor.useMipMap;
			bool autoGenerateMips = descriptor.autoGenerateMips;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = descriptor;
			return rTHandleSystem.Alloc(msaaSamples: (MSAASamples)descriptor.msaaSamples, bindTextureMS: renderTextureDescriptor3.bindMS, useDynamicScale: descriptor.useDynamicScale, vrUsage: descriptor.vrUsage, scaleFunc: scaleFunc, slices: volumeDepth, depthBufferBits: (DepthBits)depthBufferBits, colorFormat: graphicsFormat, filterMode: filterMode, wrapMode: wrapMode, dimension: dimension, enableRandomWrite: enableRandomWrite, useMipMap: useMipMap, autoGenerateMips: autoGenerateMips, isShadowMap: isShadowMap, anisoLevel: anisoLevel, mipMapBias: mipMapBias, memoryless: descriptor.memoryless, name: name);
		}

		public static RTHandle Alloc(global::UnityEngine.Texture tex)
		{
			return s_DefaultInstance.Alloc(tex);
		}

		public static RTHandle Alloc(global::UnityEngine.RenderTexture tex)
		{
			return s_DefaultInstance.Alloc(tex);
		}

		public static RTHandle Alloc(RenderTargetIdentifier tex)
		{
			RTHandleSystem rTHandleSystem = s_DefaultInstance;
			if (rTHandleSystem == null)
			{
				throw new global::System.NullReferenceException();
			}
			return rTHandleSystem.Alloc(tex);
		}

		public static RTHandle Alloc(RenderTargetIdentifier tex, string name)
		{
			RTHandleSystem rTHandleSystem = s_DefaultInstance;
			if (rTHandleSystem == null)
			{
				throw new global::System.NullReferenceException();
			}
			return rTHandleSystem.Alloc(tex, name);
		}

		private static RTHandle Alloc(RTHandle tex)
		{
			global::UnityEngine.Debug.LogError("Allocation a RTHandle from another one is forbidden.");
			return null;
		}

		public static void Initialize(int width, int height)
		{
			s_DefaultInstance.Initialize(width, height);
		}

		[global::System.ObsoleteAttribute("useLegacyDynamicResControl is deprecated. Please use SetHardwareDynamicResolutionState() instead.")]
		public static void Initialize(int width, int height, bool useLegacyDynamicResControl = false)
		{
			s_DefaultInstance.Initialize(width, height, useLegacyDynamicResControl);
		}

		public static void Release(RTHandle rth)
		{
			if (s_DefaultInstance == null)
			{
				throw new global::System.NullReferenceException();
			}
			rth?.Release();
		}

		public static void SetHardwareDynamicResolutionState(bool hwDynamicResRequested)
		{
			s_DefaultInstance.SetHardwareDynamicResolutionState(hwDynamicResRequested);
		}

		public static void SetReferenceSize(int width, int height)
		{
			s_DefaultInstance.SetReferenceSize(width, height, reset: false);
		}

		public static void ResetReferenceSize(int width, int height)
		{
			s_DefaultInstance.ResetReferenceSize(width, height);
		}

		public static global::UnityEngine.Vector2 CalculateRatioAgainstMaxSize(int width, int height)
		{
			return s_DefaultInstance.CalculateRatioAgainstMaxSize(new global::UnityEngine.Vector2Int(width, height));
		}
	}
}
