using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal
{
	public class DrawSkyboxPass : ScriptableRenderPass
	{
		internal class PassData
		{
			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle color;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depth;

			internal RenderingData renderingData;

			internal DrawSkyboxPass pass;
		}

		public DrawSkyboxPass(RenderPassEvent evt)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("DrawSkyboxPass");
			renderPassEvent = evt;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			global::UnityEngine.Camera camera = renderingData.cameraData.camera;
			DebugHandler activeDebugHandler = ScriptableRenderPass.GetActiveDebugHandler(ref renderingData);
			if (activeDebugHandler != null && activeDebugHandler.IsScreenClearNeeded)
			{
				return;
			}
			if (((CameraData)renderingData.cameraData).xr.enabled)
			{
				if (((CameraData)renderingData.cameraData).xr.singlePassEnabled)
				{
					camera.SetStereoProjectionMatrix(global::UnityEngine.Camera.StereoscopicEye.Left, renderingData.cameraData.GetProjectionMatrix());
					camera.SetStereoViewMatrix(global::UnityEngine.Camera.StereoscopicEye.Left, renderingData.cameraData.GetViewMatrix());
					camera.SetStereoProjectionMatrix(global::UnityEngine.Camera.StereoscopicEye.Right, renderingData.cameraData.GetProjectionMatrix(1));
					camera.SetStereoViewMatrix(global::UnityEngine.Camera.StereoscopicEye.Right, renderingData.cameraData.GetViewMatrix(1));
					global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
					commandBuffer.SetSinglePassStereo(global::UnityEngine.SystemInfo.supportsMultiview ? global::UnityEngine.Rendering.SinglePassStereoMode.Multiview : global::UnityEngine.Rendering.SinglePassStereoMode.Instancing);
					global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
					scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
					commandBuffer.Clear();
					scriptableRenderContext.DrawSkybox(camera);
					commandBuffer.SetSinglePassStereo(global::UnityEngine.Rendering.SinglePassStereoMode.None);
					scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
					commandBuffer.Clear();
					camera.ResetStereoProjectionMatrices();
					camera.ResetStereoViewMatrices();
				}
				else
				{
					camera.projectionMatrix = renderingData.cameraData.GetProjectionMatrix();
					camera.worldToCameraMatrix = renderingData.cameraData.GetViewMatrix();
					global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext2 = context;
					scriptableRenderContext2.DrawSkybox(camera);
					scriptableRenderContext2.Submit();
					camera.ResetProjectionMatrix();
					camera.ResetWorldToCameraMatrix();
				}
			}
			else
			{
				((global::UnityEngine.Rendering.ScriptableRenderContext)context).DrawSkybox(camera);
			}
		}

		internal void Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle colorTarget, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depthTarget, ref RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			PassData passData;
			using global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder2 = renderGraph.AddRenderPass<PassData>("Draw Skybox Pass", out passData, profilingSampler);
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle color = renderGraphBuilder2.UseColorBuffer((global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle)colorTarget, 0);
			passData.color = color;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depth = renderGraphBuilder2.UseDepthBuffer((global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle)depthTarget, global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.Read);
			passData.depth = depth;
			RenderingData renderingData2 = renderingData;
			passData.renderingData = renderingData2;
			passData.pass = this;
			renderGraphBuilder2.AllowPassCulling(value: false);
			renderGraphBuilder2.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
			{
				data.pass.Execute(context.renderContext, ref data.renderingData);
			});
		}
	}
}
