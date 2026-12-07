using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class SekaiDrawUIPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private global::UnityEngine.LayerMask m_LayerMask;

		private global::UnityEngine.Rendering.RenderStateBlock m_RenderStateBlock;

		private global::UnityEngine.Rendering.ShaderTagId m_ShaderTagId;

		private static readonly int s_DrawObjectPassDataPropID = global::UnityEngine.Shader.PropertyToID("_DrawObjectPassData");

		private static readonly int s_ScreenParamsPropID = global::UnityEngine.Shader.PropertyToID("_ScreenParams");

		private global::UnityEngine.Rendering.RTHandle m_ColorTargetHandle;

		private bool m_ClearRenderTarget;

		private global::UnityEngine.Rendering.RenderQueueRange m_RenderQueueRange;

		private global::UnityEngine.Rendering.RTHandle m_DepthTargetHandle;

		private bool m_IsCameraRenderTarget;

		public SekaiDrawUIPass(string profilerTag)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler(profilerTag);
		}

		internal void Setup(global::UnityEngine.LayerMask layerMask, global::UnityEngine.Rendering.StencilState stencilState, int stencilReference, global::UnityEngine.Rendering.RTHandle colorTargetHandle, global::UnityEngine.Rendering.RTHandle depthTargetHandle, bool isCameraRT, global::UnityEngine.Rendering.RenderQueueRange renderQueueRange)
		{
			m_RenderQueueRange = renderQueueRange;
			string tag = SekaiShaderTag.GetTag(SekaiShaderTagType.Default);
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			shaderTagId = new global::UnityEngine.Rendering.ShaderTagId(tag);
			m_LayerMask = layerMask;
			m_ShaderTagId = shaderTagId;
			global::UnityEngine.Rendering.RenderStateBlock renderStateBlock = default;
			m_RenderStateBlock = new global::UnityEngine.Rendering.RenderStateBlock(global::UnityEngine.Rendering.RenderStateMask.Nothing);
			m_ColorTargetHandle = colorTargetHandle;
			m_DepthTargetHandle = depthTargetHandle;
			m_IsCameraRenderTarget = isCameraRT;
			global::UnityEngine.Rendering.StencilState stencilState2 = stencilState;
			if (stencilState2.enabled)
			{
				m_RenderStateBlock.stencilReference = stencilReference;
				m_RenderStateBlock.mask = global::UnityEngine.Rendering.RenderStateMask.Stencil;
				m_RenderStateBlock.stencilState = stencilState2;
			}
		}

		public override void OnCameraSetup(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			base.OnCameraSetup(cmd, ref renderingData);
			ConfigureColorStoreAction(global::UnityEngine.Rendering.RenderBufferStoreAction.Store);
			ConfigureDepthStoreAction(global::UnityEngine.Rendering.RenderBufferStoreAction.DontCare);
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
			base.Configure(cmd, cameraTextureDescriptor);
			ConfigureTarget(m_ColorTargetHandle, m_DepthTargetHandle);
			ConfigureClear(global::UnityEngine.Rendering.ClearFlag.Depth, new global::UnityEngine.Color
			{
				a = 1f
			});
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
			global::UnityEngine.Rendering.ProfilingSampler sampler = profilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler);
			int nameID = s_DrawObjectPassDataPropID;
			try
			{
				commandBuffer.SetGlobalVector(nameID, global::UnityEngine.Vector4.zero);
				bool flag = renderingData.cameraData.IsCameraProjectionMatrixFlipped();
				commandBuffer.SetGlobalVector(global::UnityEngine.Rendering.Universal.ShaderPropertyId.scaleBiasRt, new global::UnityEngine.Vector4
				{
					x = ((!flag) ? 1f : (-1f)),
					y = ((!flag) ? 0f : 1f),
					z = ((!flag) ? 1f : (-1f)),
					w = 1f
				});
				int width = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).width;
				int height = ((global::UnityEngine.RenderTextureDescriptor)renderingData.cameraData.cameraTargetDescriptor).height;
				float num;
				float num2;
				if (m_IsCameraRenderTarget)
				{
					num = width;
					num2 = height;
				}
				else
				{
					float captureResolutionScale = SekaiUIEffectSettings.Blur.CaptureResolutionScale;
					num = captureResolutionScale * (float)width;
					num2 = captureResolutionScale * (float)height;
				}
				commandBuffer.SetGlobalVector(s_ScreenParamsPropID, new global::UnityEngine.Vector4
				{
					x = num,
					y = num2,
					z = 1f / num + 1f,
					w = 1f / num2 + 1f
				});
			}
			finally
			{
				profilingScope.Dispose();
			}
			global::UnityEngine.Rendering.ScriptableRenderContext context2 = context;
			context2.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			global::UnityEngine.Rendering.DrawingSettings drawingSettings = CreateDrawingSettings(m_ShaderTagId, ref renderingData, global::UnityEngine.Rendering.SortingCriteria.CommonTransparent);
			global::UnityEngine.Rendering.RenderQueueRange renderQueueRange = m_RenderQueueRange;
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange2 = null;
			renderQueueRange2 = renderQueueRange;
			int layerMask = m_LayerMask;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			ExecuteRenderUI(filteringSettings: new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange2, layerMask), context: context2, renderingData: ref renderingData, drawingSettings: ref drawingSettings);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}

		private void ExecuteRenderUI(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData, ref global::UnityEngine.Rendering.DrawingSettings drawingSettings, global::UnityEngine.Rendering.FilteringSettings filteringSettings)
		{
			global::UnityEngine.Rendering.CullingResults cullResults = renderingData.cullResults;
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings2 = filteringSettings;
			scriptableRenderContext.DrawRenderers(cullResults, ref drawingSettings, ref filteringSettings2, ref m_RenderStateBlock);
		}

		public void Cleanup()
		{
			m_ColorTargetHandle = null;
			m_DepthTargetHandle = null;
		}
	}
}
