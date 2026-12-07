using System;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal.Internal
{
	public class DepthOnlyPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		internal class PassData
		{
			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraDepthTexture;

			internal global::UnityEngine.Rendering.Universal.RenderingData renderingData;

			internal global::UnityEngine.Rendering.ShaderTagId shaderTagId;

			internal global::UnityEngine.Rendering.FilteringSettings filteringSettings;
		}

		private static readonly global::UnityEngine.Rendering.ShaderTagId k_ShaderTagId;

		private global::UnityEngine.Experimental.Rendering.GraphicsFormat depthStencilFormat;

		private PassData m_PassData;

		private global::UnityEngine.Rendering.FilteringSettings m_FilteringSettings;

		private global::UnityEngine.Rendering.RTHandle destination { get; set; }

		internal global::UnityEngine.Rendering.ShaderTagId shaderTagId { get; set; } = k_ShaderTagId;

		public DepthOnlyPass(global::UnityEngine.Rendering.Universal.RenderPassEvent evt, global::UnityEngine.Rendering.RenderQueueRange renderQueueRange, global::UnityEngine.LayerMask layerMask)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("DepthOnlyPass");
			m_PassData = new PassData();
			global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange2 = null;
			renderQueueRange2 = renderQueueRange;
			int layerMask2 = layerMask;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
			filteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange2, layerMask2);
			renderPassEvent = evt;
			useNativeRenderPass = false;
			m_FilteringSettings = filteringSettings;
			shaderTagId = k_ShaderTagId;
		}

		public void Setup(global::UnityEngine.RenderTextureDescriptor baseDescriptor, global::UnityEngine.Rendering.RTHandle depthAttachmentHandle)
		{
			destination = depthAttachmentHandle;
			depthStencilFormat = baseDescriptor.depthStencilFormat;
		}

		public override void OnCameraSetup(global::UnityEngine.Rendering.CommandBuffer cmd, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer = renderingData.cameraData.renderer;
			global::UnityEngine.Rendering.ClearFlag clearFlag;
			if (renderer.useDepthPriming)
			{
				if (renderingData.cameraData.renderType != global::UnityEngine.Rendering.Universal.CameraRenderType.Base)
				{
					if (renderingData.cameraData.clearDepth)
					{
						ConfigureTarget(renderer.cameraDepthTargetHandle);
						clearFlag = global::UnityEngine.Rendering.ClearFlag.Depth;
					}
					else
					{
						global::UnityEngine.Rendering.RTHandle rTHandle = destination;
						useNativeRenderPass = true;
						ConfigureTarget(rTHandle);
						clearFlag = global::UnityEngine.Rendering.ClearFlag.All;
					}
				}
				else
				{
					ConfigureTarget(renderer.cameraDepthTargetHandle);
					clearFlag = global::UnityEngine.Rendering.ClearFlag.Depth;
				}
			}
			else
			{
				global::UnityEngine.Rendering.RTHandle rTHandle = destination;
				useNativeRenderPass = true;
				ConfigureTarget(rTHandle);
				clearFlag = global::UnityEngine.Rendering.ClearFlag.All;
			}
			ConfigureClear(clearFlag, new global::UnityEngine.Color
			{
				a = 1f
			});
		}

		private static void ExecutePass(global::UnityEngine.Rendering.ScriptableRenderContext context, PassData passData, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = passData.shaderTagId;
			global::UnityEngine.Rendering.FilteringSettings filteringSettings = passData.filteringSettings;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(global::UnityEngine.Rendering.Universal.URPProfileId.DepthPrepass);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				global::UnityEngine.Rendering.DrawingSettings drawingSettings = global::UnityEngine.Rendering.Universal.RenderingUtils.CreateDrawingSettings(shaderTagId, ref renderingData, renderingData.cameraData.defaultOpaqueSortFlags);
				drawingSettings.perObjectData = global::UnityEngine.Rendering.PerObjectData.None;
				scriptableRenderContext.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
			}
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			m_PassData.shaderTagId = shaderTagId;
			m_PassData.filteringSettings = m_FilteringSettings;
			ExecutePass(context, m_PassData, ref renderingData);
		}

		internal void Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, out global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraDepthTexture, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			renderGraphBuilder = renderGraph.AddRenderPass<PassData>("DepthOnly Prepass", out var passData, profilingSampler);
			global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			try
			{
				cameraTargetDescriptor.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraTargetDescriptor;
				renderTextureDescriptor.depthStencilFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.D32_SFloat_S8_UInt;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
				renderTextureDescriptor2.depthBufferBits = 32;
				global::UnityEngine.RenderTextureDescriptor desc = renderTextureDescriptor2;
				desc.msaaSamples = 1;
				cameraDepthTexture = global::UnityEngine.Rendering.Universal.UniversalRenderer.CreateRenderGraphTexture(renderGraph, desc, "_CameraDepthTexture", clear: true);
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraDepthTexture2 = renderGraphBuilder.UseDepthBuffer(in cameraDepthTexture, global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.Write);
				passData.cameraDepthTexture = cameraDepthTexture2;
				global::UnityEngine.Rendering.Universal.RenderingData renderingData2 = renderingData;
				passData.renderingData = renderingData2;
				global::UnityEngine.Rendering.ShaderTagId shaderTagId = this.shaderTagId;
				passData.shaderTagId = shaderTagId;
				global::UnityEngine.Rendering.FilteringSettings filteringSettings = m_FilteringSettings;
				passData.filteringSettings = filteringSettings;
				renderGraphBuilder.AllowPassCulling(value: false);
				renderGraphBuilder.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
				{
					if (data == null)
					{
						throw new global::System.NullReferenceException();
					}
					ExecutePass(context.renderContext, data, ref data.renderingData);
				});
			}
			finally
			{
				renderGraphBuilder.Dispose();
			}
		}

		static DepthOnlyPass()
		{
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			k_ShaderTagId = new global::UnityEngine.Rendering.ShaderTagId("DepthOnly");
		}
	}
}
