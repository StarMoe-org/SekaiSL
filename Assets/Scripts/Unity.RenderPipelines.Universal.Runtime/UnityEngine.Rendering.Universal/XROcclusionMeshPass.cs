using System;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal
{
	public class XROcclusionMeshPass : ScriptableRenderPass
	{
		internal class PassData
		{
			internal RenderingData renderingData;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraDepthAttachment;
		}

		private PassData m_PassData;

		public XROcclusionMeshPass(RenderPassEvent evt)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("XROcclusionMeshPass");
			renderPassEvent = evt;
			m_PassData = new PassData();
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("XR Occlusion Pass");
		}

		private static void ExecutePass(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.XRPass xr = ((CameraData)renderingData.cameraData).xr;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			if (xr.hasValidOcclusionMesh)
			{
				((CameraData)renderingData.cameraData).xr.RenderOcclusionMesh(commandBuffer);
				((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
			}
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			ExecutePass(context, ref renderingData);
		}

		internal void Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, in global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraDepthAttachment, ref RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			renderGraphBuilder = renderGraph.AddRenderPass<PassData>("XR Occlusion Pass", out var passData, profilingSampler);
			RenderingData renderingData2 = renderingData;
			try
			{
				passData.renderingData = renderingData2;
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle cameraDepthAttachment2 = renderGraphBuilder.UseDepthBuffer(in cameraDepthAttachment, global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.Write);
				passData.cameraDepthAttachment = cameraDepthAttachment2;
				renderGraphBuilder.AllowPassCulling(value: false);
				renderGraphBuilder.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
				{
					if (data == null)
					{
						throw new global::System.NullReferenceException();
					}
					ExecutePass(context.renderContext, ref data.renderingData);
				});
			}
			finally
			{
				renderGraphBuilder.Dispose();
			}
		}
	}
}
