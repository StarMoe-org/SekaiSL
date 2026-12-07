using System;
using UnityEngine.Rendering.Universal.Internal;

namespace UnityEngine.Rendering.Universal
{
	internal struct PostProcessPasses : global::System.IDisposable
	{
		private global::UnityEngine.Rendering.Universal.Internal.ColorGradingLutPass m_ColorGradingLutPass;

		private PostProcessPass m_PostProcessPass;

		private PostProcessPass m_FinalPostProcessPass;

		internal global::UnityEngine.Rendering.RTHandle m_AfterPostProcessColor;

		internal global::UnityEngine.Rendering.RTHandle m_ColorGradingLut;

		private PostProcessData m_RendererPostProcessData;

		private PostProcessData m_CurrentPostProcessData;

		private global::UnityEngine.Material m_BlitMaterial;

		public global::UnityEngine.Rendering.Universal.Internal.ColorGradingLutPass colorGradingLutPass => m_ColorGradingLutPass;

		public PostProcessPass postProcessPass => m_PostProcessPass;

		public PostProcessPass finalPostProcessPass => m_FinalPostProcessPass;

		public global::UnityEngine.Rendering.RTHandle afterPostProcessColor => m_AfterPostProcessColor;

		public global::UnityEngine.Rendering.RTHandle colorGradingLut => m_ColorGradingLut;

		public bool isCreated => m_CurrentPostProcessData != null;

		public PostProcessPasses(PostProcessData rendererPostProcessData, ref PostProcessParams postProcessParams)
		{
			m_ColorGradingLutPass = null;
			m_PostProcessPass = null;
			m_FinalPostProcessPass = null;
			m_CurrentPostProcessData = null;
			m_AfterPostProcessColor = null;
			m_ColorGradingLut = null;
			m_RendererPostProcessData = rendererPostProcessData;
			m_BlitMaterial = postProcessParams.blitMaterial;
			Recreate(rendererPostProcessData, ref postProcessParams);
		}

		public void Recreate(PostProcessData data, ref PostProcessParams ppParams)
		{
			PostProcessData postProcessData = (m_RendererPostProcessData ? m_RendererPostProcessData : data);
			if (!(postProcessData == m_CurrentPostProcessData))
			{
				if (m_CurrentPostProcessData != null)
				{
					m_ColorGradingLutPass?.Cleanup();
					m_PostProcessPass?.Cleanup();
					m_FinalPostProcessPass?.Cleanup();
					m_ColorGradingLutPass = null;
					m_PostProcessPass = null;
					m_FinalPostProcessPass = null;
					m_CurrentPostProcessData = null;
				}
				if (postProcessData != null)
				{
					m_ColorGradingLutPass = new global::UnityEngine.Rendering.Universal.Internal.ColorGradingLutPass(RenderPassEvent.BeforeRenderingPrePasses, postProcessData);
					m_PostProcessPass = new PostProcessPass(RenderPassEvent.BeforeRenderingPostProcessing, postProcessData, ref ppParams);
					m_FinalPostProcessPass = new PostProcessPass(RenderPassEvent.AfterRenderingPostProcessing, postProcessData, ref ppParams);
					m_CurrentPostProcessData = postProcessData;
				}
			}
		}

		public void Dispose()
		{
			m_ColorGradingLutPass?.Cleanup();
			m_PostProcessPass?.Cleanup();
			m_FinalPostProcessPass?.Cleanup();
			m_AfterPostProcessColor?.Release();
			m_ColorGradingLut?.Release();
		}

		internal void ReleaseRenderTargets()
		{
			m_AfterPostProcessColor?.Release();
			m_PostProcessPass?.Dispose();
			m_FinalPostProcessPass?.Dispose();
			m_ColorGradingLut?.Release();
		}
	}
}
