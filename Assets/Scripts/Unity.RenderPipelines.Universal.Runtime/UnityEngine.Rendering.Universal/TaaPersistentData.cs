using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	internal sealed class TaaPersistentData
	{
		private static global::UnityEngine.Experimental.Rendering.GraphicsFormat[] formatList = new global::UnityEngine.Experimental.Rendering.GraphicsFormat[4]
		{
			global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat,
			global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32,
			global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm,
			global::UnityEngine.Experimental.Rendering.GraphicsFormat.B8G8R8A8_UNorm
		};

		private global::UnityEngine.RenderTextureDescriptor m_RtDesc;

		private global::UnityEngine.Rendering.RTHandle m_AccumulationTexture;

		private global::UnityEngine.Rendering.RTHandle m_AccumulationTexture2;

		internal int m_LastAccumUpdateFrameIndex;

		internal int m_LastAccumUpdateFrameIndex2;

		public global::UnityEngine.RenderTextureDescriptor rtd => m_RtDesc;

		public global::UnityEngine.Rendering.RTHandle accumulationTexture(int index)
		{
			return (index != 0) ? m_AccumulationTexture2 : m_AccumulationTexture;
		}

		public int GetLastAccumFrameIndex(int index)
		{
			return (index != 0) ? m_LastAccumUpdateFrameIndex2 : m_LastAccumUpdateFrameIndex;
		}

		public void SetLastAccumFrameIndex(int index, int value)
		{
			if (index != 0)
			{
				m_LastAccumUpdateFrameIndex2 = value;
			}
			else
			{
				m_LastAccumUpdateFrameIndex = value;
			}
		}

		public void Init(int sizeX, int sizeY, int volumeDepth, global::UnityEngine.Experimental.Rendering.GraphicsFormat format, global::UnityEngine.VRTextureUsage vrUsage, global::UnityEngine.Rendering.TextureDimension texDim)
		{
			if (((global::UnityEngine.RenderTextureDescriptor)m_RtDesc).width == sizeX && ((global::UnityEngine.RenderTextureDescriptor)m_RtDesc).height == sizeY && ((global::UnityEngine.RenderTextureDescriptor)m_RtDesc).volumeDepth == volumeDepth)
			{
				if (sizeY < 1 || sizeX < 1 || m_AccumulationTexture != null)
				{
					return;
				}
			}
			else if (sizeX < 1 || sizeY < 1)
			{
				return;
			}
			global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat = CheckFormat(format, global::UnityEngine.Experimental.Rendering.FormatUsage.Render);
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = new global::UnityEngine.RenderTextureDescriptor
			{
				width = sizeX,
				height = sizeY,
				msaaSamples = 1,
				volumeDepth = volumeDepth
			};
			renderTextureDescriptor.graphicsFormat = graphicsFormat;
			renderTextureDescriptor.sRGB = false;
			renderTextureDescriptor.depthBufferBits = 0;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.dimension = texDim;
			renderTextureDescriptor2.vrUsage = vrUsage;
			renderTextureDescriptor2.memoryless = global::UnityEngine.RenderTextureMemoryless.None;
			global::UnityEngine.RenderTextureDescriptor rtDesc = renderTextureDescriptor2;
			rtDesc.useMipMap = false;
			rtDesc.autoGenerateMips = false;
			rtDesc.enableRandomWrite = false;
			rtDesc.bindMS = false;
			rtDesc.useDynamicScale = false;
			m_RtDesc = rtDesc;
			DeallocateTargets();
			static global::UnityEngine.Experimental.Rendering.GraphicsFormat CheckFormat(global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat2, global::UnityEngine.Experimental.Rendering.FormatUsage usage)
			{
				if (global::UnityEngine.SystemInfo.IsFormatSupported(graphicsFormat2, usage))
				{
					return graphicsFormat2;
				}
				return FindFormat(usage);
			}
			static global::UnityEngine.Experimental.Rendering.GraphicsFormat FindFormat(global::UnityEngine.Experimental.Rendering.FormatUsage usage)
			{
				for (long num = 0L; num < formatList.Length; num++)
				{
					if (global::UnityEngine.SystemInfo.IsFormatSupported(formatList[(nint)num], usage))
					{
						return formatList[(nint)num];
					}
				}
				return global::UnityEngine.Experimental.Rendering.GraphicsFormat.B8G8R8A8_UNorm;
			}
		}

		public bool AllocateTargets(bool xrMultipassEnabled = false)
		{
			global::UnityEngine.Rendering.RTHandle rTHandle = m_AccumulationTexture;
			if (rTHandle != null)
			{
				if (!xrMultipassEnabled)
				{
					return rTHandle == null;
				}
			}
			else
			{
				m_AccumulationTexture = global::UnityEngine.Rendering.RTHandles.Alloc(in m_RtDesc, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_TaaAccumulationTex");
				if (!xrMultipassEnabled)
				{
					return rTHandle == null;
				}
			}
			if (m_AccumulationTexture2 != null)
			{
				return rTHandle == null;
			}
			m_AccumulationTexture2 = global::UnityEngine.Rendering.RTHandles.Alloc(in m_RtDesc, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_TaaAccumulationTex2");
			return true;
		}

		public void DeallocateTargets()
		{
			m_AccumulationTexture?.Release();
			m_AccumulationTexture2?.Release();
			m_AccumulationTexture = null;
			m_AccumulationTexture2 = null;
			m_LastAccumUpdateFrameIndex = -1;
			m_LastAccumUpdateFrameIndex2 = -1;
		}
	}
}
