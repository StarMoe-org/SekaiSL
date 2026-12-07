using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class SekaiUIBlurPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private SekaiLegacyDrawUIRendererFeature.UIBlurSettings m_UIBlurSettings;

		private static readonly int SamplingDistance = global::UnityEngine.Shader.PropertyToID("_SamplingDistance");

		private static readonly int BlurResolutionParams = global::UnityEngine.Shader.PropertyToID("_BlurResolutionParams");

		private readonly global::UnityEngine.Material m_UIEffectMaterial;

		private global::UnityEngine.Rendering.RTHandle m_Source;

		private global::UnityEngine.Rendering.RTHandle m_Destination;

		public SekaiUIBlurPass(string profilerTag)
		{
			global::UnityEngine.Shader shader = global::UnityEngine.Shader.Find("Hidden/CP/PostEffect/UIEffect");
			if (shader != null)
			{
				m_UIEffectMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(shader);
			}
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler(profilerTag);
		}

		public void Cleanup()
		{
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_UIEffectMaterial);
		}

		public void Setup(global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle dest)
		{
			m_Source = source;
			m_Destination = dest;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
			global::UnityEngine.Rendering.ProfilingSampler sampler = profilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler);
			global::UnityEngine.Rendering.Universal.RenderingData renderingData2 = renderingData;
			try
			{
				ExecuteBlur(commandBuffer, renderingData2);
			}
			finally
			{
				profilingScope.Dispose();
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}

		private void ExecuteBlur(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			cmd.SetGlobalFloat(SamplingDistance, SekaiUIEffectSettings.Blur.BlurSamplingDistance);
			cmd.SetGlobalVector(BlurResolutionParams, new global::UnityEngine.Vector4
			{
				x = 1f / (float)((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).width,
				y = 1f / (float)((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).height
			});
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, m_Source, SekaiUIBuffer.BlurTempHandle, m_UIEffectMaterial, 0);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, SekaiUIBuffer.BlurTempHandle, m_Destination, m_UIEffectMaterial, 1);
		}
	}
}
