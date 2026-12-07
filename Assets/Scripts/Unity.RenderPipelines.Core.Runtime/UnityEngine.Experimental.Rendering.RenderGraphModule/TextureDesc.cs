using System.Runtime.CompilerServices;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	public struct TextureDesc
	{
		public TextureSizeMode sizeMode;

		public int width;

		public int height;

		public int slices;

		public global::UnityEngine.Vector2 scale;

		public global::UnityEngine.Rendering.ScaleFunc func;

		public global::UnityEngine.Rendering.DepthBits depthBufferBits;

		public global::UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat;

		public global::UnityEngine.FilterMode filterMode;

		public global::UnityEngine.TextureWrapMode wrapMode;

		public global::UnityEngine.Rendering.TextureDimension dimension;

		public bool enableRandomWrite;

		public bool useMipMap;

		public bool autoGenerateMips;

		public bool isShadowMap;

		public int anisoLevel;

		public float mipMapBias;

		public global::UnityEngine.Rendering.MSAASamples msaaSamples;

		public bool bindTextureMS;

		public bool useDynamicScale;

		public global::UnityEngine.RenderTextureMemoryless memoryless;

		public global::UnityEngine.VRTextureUsage vrUsage;

		public string name;

		public FastMemoryDesc fastMemoryDesc;

		public bool fallBackToBlackTexture;

		public bool disableFallBackToImportedTexture;

		public bool clearBuffer;

		public global::UnityEngine.Color clearColor;

		private void InitDefaultValues(bool dynamicResolution, bool xrReady)
		{
			useDynamicScale = dynamicResolution;
			vrUsage = global::UnityEngine.VRTextureUsage.None;
			global::UnityEngine.Rendering.TextureDimension textureDimension;
			if (xrReady)
			{
				slices = global::UnityEngine.Rendering.TextureXR.slices;
				textureDimension = global::UnityEngine.Rendering.TextureXR.dimension;
			}
			else
			{
				slices = 1;
				textureDimension = global::UnityEngine.Rendering.TextureDimension.Tex2D;
			}
			dimension = textureDimension;
		}

		public TextureDesc(int width, int height, bool dynamicResolution = false, bool xrReady = false)
		{
			this = default;
			sizeMode = TextureSizeMode.Explicit;
			this.width = 0;
			this.height = 0;
			slices = 0;
			this.width = width;
			this.height = height;
			clearColor.b = 0f;
			clearColor.a = 0f;
			name = null;
			fastMemoryDesc.inFastMemory = false;
			fastMemoryDesc.flags = global::UnityEngine.Rendering.FastMemoryFlags.None;
			fastMemoryDesc.residencyFraction = 0f;
			fallBackToBlackTexture = false;
			disableFallBackToImportedTexture = false;
			clearBuffer = false;
			clearColor.r = 0f;
			clearColor.g = 0f;
			dimension = global::UnityEngine.Rendering.TextureDimension.None;
			enableRandomWrite = false;
			useMipMap = false;
			autoGenerateMips = false;
			isShadowMap = false;
			anisoLevel = 0;
			mipMapBias = 0f;
			msaaSamples = (global::UnityEngine.Rendering.MSAASamples)0;
			bindTextureMS = false;
			useDynamicScale = false;
			memoryless = global::UnityEngine.RenderTextureMemoryless.None;
			vrUsage = global::UnityEngine.VRTextureUsage.None;
			scale.x = 0f;
			scale.y = 0f;
			func = null;
			depthBufferBits = global::UnityEngine.Rendering.DepthBits.None;
			colorFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
			filterMode = global::UnityEngine.FilterMode.Point;
			wrapMode = global::UnityEngine.TextureWrapMode.Repeat;
			msaaSamples = global::UnityEngine.Rendering.MSAASamples.None;
			InitDefaultValues(dynamicResolution, xrReady);
		}

		public TextureDesc(global::UnityEngine.Vector2 scale, bool dynamicResolution = false, bool xrReady = false)
		{
			this = default;
			enableRandomWrite = false;
			useMipMap = false;
			autoGenerateMips = false;
			isShadowMap = false;
			anisoLevel = 0;
			mipMapBias = 0f;
			msaaSamples = (global::UnityEngine.Rendering.MSAASamples)0;
			sizeMode = TextureSizeMode.Scale;
			msaaSamples = global::UnityEngine.Rendering.MSAASamples.None;
			clearColor.a = 0f;
			width = 0;
			height = 0;
			slices = 0;
			this.scale.x = 0f;
			this.scale.y = 0f;
			func = null;
			depthBufferBits = global::UnityEngine.Rendering.DepthBits.None;
			colorFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
			filterMode = global::UnityEngine.FilterMode.Point;
			wrapMode = global::UnityEngine.TextureWrapMode.Repeat;
			dimension = global::UnityEngine.Rendering.TextureDimension.None;
			fallBackToBlackTexture = false;
			disableFallBackToImportedTexture = false;
			clearBuffer = false;
			clearColor.r = 0f;
			clearColor.g = 0f;
			clearColor.b = 0f;
			name = null;
			fastMemoryDesc.inFastMemory = false;
			fastMemoryDesc.flags = global::UnityEngine.Rendering.FastMemoryFlags.None;
			fastMemoryDesc.residencyFraction = 0f;
			bindTextureMS = false;
			useDynamicScale = false;
			memoryless = global::UnityEngine.RenderTextureMemoryless.None;
			vrUsage = global::UnityEngine.VRTextureUsage.None;
			this.scale = scale;
			dimension = global::UnityEngine.Rendering.TextureDimension.Tex2D;
			InitDefaultValues(dynamicResolution, xrReady);
		}

		public TextureDesc(global::UnityEngine.Rendering.ScaleFunc func, bool dynamicResolution = false, bool xrReady = false)
		{
			this = default;
			this.sizeMode = TextureSizeMode.Functor;
			this.func = func;
			msaaSamples = global::UnityEngine.Rendering.MSAASamples.None;
			dimension = global::UnityEngine.Rendering.TextureDimension.Tex2D;
			InitDefaultValues(dynamicResolution, xrReady);
		}

		public TextureDesc(TextureDesc input)
		{
			this = input;
		}

		public override int GetHashCode()
		{
			global::UnityEngine.Rendering.HashFNV1A32 hashFNV1A = global::UnityEngine.Rendering.HashFNV1A32.Create();
			TextureSizeMode textureSizeMode = sizeMode;
			int num;
			switch (textureSizeMode)
			{
			default:
				num = hashFNV1A.value;
				if (textureSizeMode == TextureSizeMode.Explicit)
				{
					num = (height ^ ((num ^ width) * 16777619)) * 16777619;
				}
				break;
			case TextureSizeMode.Scale:
			{
				global::UnityEngine.Vector2 vector = scale;
				int hashCode2 = ((float)vector.x).GetHashCode();
				int hashCode3 = ((float)vector.y).GetHashCode();
				num = (hashCode2 ^ hashFNV1A.value ^ ((hashCode3 & 0x3FFFFFFF) << 2)) * 16777619;
				break;
			}
			case TextureSizeMode.Functor:
			{
				global::UnityEngine.Rendering.ScaleFunc scaleFunc = func;
				num = hashFNV1A.value;
				if (scaleFunc != null)
				{
					int hashCode = scaleFunc.Method.GetHashCode();
					object target = scaleFunc.Target;
					int num2 = ((target != null) ? global::System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(target) : 0);
					num = (hashCode ^ hashFNV1A.value ^ num2) * 16777619;
				}
				break;
			}
			}
			int hashCode4 = ((float)mipMapBias).GetHashCode();
			int num3 = slices;
			bool flag = enableRandomWrite;
			bool flag2 = useMipMap;
			global::UnityEngine.Rendering.DepthBits depthBits = depthBufferBits;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat = colorFormat;
			bool flag3 = autoGenerateMips;
			bool flag4 = isShadowMap;
			bool flag5 = bindTextureMS;
			bool flag6 = useDynamicScale;
			global::UnityEngine.FilterMode filterMode = this.filterMode;
			global::UnityEngine.TextureWrapMode textureWrapMode = wrapMode;
			bool inFastMemory = fastMemoryDesc.inFastMemory;
			return (((((((((((((((((((((((((((((((((num3 ^ ((hashCode4 ^ num) * 16777619)) * 16777619) ^ (int)depthBits) * 16777619) ^ (int)graphicsFormat) * 16777619) ^ (int)filterMode) * 16777619) ^ (int)textureWrapMode) * 16777619) ^ (int)dimension) * 16777619) ^ (int)memoryless) * 16777619) ^ (int)vrUsage) * 16777619) ^ anisoLevel) * 16777619) ^ ((flag ? 1 : 0) & 1)) * 16777619) ^ ((flag2 ? 1 : 0) & 1)) * 16777619) ^ ((flag3 ? 1 : 0) & 1)) * 16777619) ^ ((flag4 ? 1 : 0) & 1)) * 16777619) ^ ((flag5 ? 1 : 0) & 1)) * 16777619) ^ ((flag6 ? 1 : 0) & 1)) * 16777619) ^ (int)msaaSamples) * 16777619) ^ ((inFastMemory ? 1 : 0) & 1)) * 16777619;
		}
	}
}
