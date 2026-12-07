using System;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal.Internal
{
	internal class DeferredPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		internal class PassData
		{
			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle color;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depth;

			internal global::UnityEngine.Rendering.Universal.RenderingData renderingData;

			internal DeferredLights deferredLights;
		}

		private DeferredLights m_DeferredLights;

		public DeferredPass(global::UnityEngine.Rendering.Universal.RenderPassEvent evt, DeferredLights deferredLights)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("DeferredPass");
			m_DeferredLights = deferredLights;
			renderPassEvent = evt;
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescripor)
		{
			DeferredLights deferredLights = m_DeferredLights;
			global::UnityEngine.Rendering.RTHandle[] gbufferAttachments = deferredLights.GbufferAttachments;
			int gBufferLightingIndex = deferredLights.GBufferLightingIndex;
			if ((uint)gBufferLightingIndex >= (uint)gbufferAttachments.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			DeferredLights deferredLights2 = m_DeferredLights;
			bool useRenderPass = deferredLights2.UseRenderPass;
			global::UnityEngine.Rendering.RTHandle rTHandle = gbufferAttachments[gBufferLightingIndex];
			global::UnityEngine.Rendering.RTHandle rTHandle2 = deferredLights2.DepthAttachmentHandle;
			if (useRenderPass)
			{
				ConfigureInputAttachments(deferredLights2.DeferredInputAttachments, deferredLights2.DeferredInputIsTransient);
			}
			ConfigureTarget(rTHandle, rTHandle2);
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			m_DeferredLights.ExecuteDeferredPass(context, ref renderingData);
		}

		internal void Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle color, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depth, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle[] gbuffer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			PassData passData;
			using global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder2 = renderGraph.AddRenderPass<PassData>("Deferred Lighting Pass", out passData, profilingSampler);
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle color2 = renderGraphBuilder2.UseColorBuffer((global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle)color, 0);
			passData.color = color2;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depth2 = renderGraphBuilder2.UseDepthBuffer((global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle)depth, global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.ReadWrite);
			passData.depth = depth2;
			DeferredLights deferredLights = m_DeferredLights;
			passData.deferredLights = deferredLights;
			global::UnityEngine.Rendering.Universal.RenderingData renderingData2 = renderingData;
			passData.renderingData = renderingData2;
			if (gbuffer.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					if (num != (uint)m_DeferredLights.GBufferLightingIndex)
					{
						if ((uint)num >= (uint)gbuffer.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle = renderGraphBuilder2.ReadTexture(in gbuffer[(nint)num]);
					}
					if (num + 1L >= gbuffer.Length)
					{
						break;
					}
					num++;
				}
			}
			renderGraphBuilder2.AllowPassCulling(value: false);
			renderGraphBuilder2.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
			{
				data.deferredLights.ExecuteDeferredPass(context.renderContext, ref data.renderingData);
			});
		}

		public override void OnCameraCleanup(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			m_DeferredLights.OnCameraCleanup(cmd);
		}
	}
}
