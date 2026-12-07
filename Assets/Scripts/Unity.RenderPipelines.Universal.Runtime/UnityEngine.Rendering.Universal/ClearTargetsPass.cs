using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal
{
	internal class ClearTargetsPass
	{
		internal class PassData
		{
			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle color;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depth;

			internal global::UnityEngine.Rendering.RTClearFlags clearFlags;

			internal global::UnityEngine.Color clearColor;
		}

		private static global::UnityEngine.Rendering.ProfilingSampler s_ClearProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Clear Targets");

		internal static void Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph graph, UniversalRenderer renderer, global::UnityEngine.Rendering.RTClearFlags clearFlags, global::UnityEngine.Color clearColor)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			PassData passData;
			using global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder2 = graph.AddRenderPass<PassData>("Clear Targets Pass", out passData, s_ClearProfilingSampler);
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle color = renderGraphBuilder2.UseColorBuffer(in UniversalRenderer.m_ActiveRenderGraphColor, 0);
			passData.color = color;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depth = renderGraphBuilder2.UseDepthBuffer(in UniversalRenderer.m_ActiveRenderGraphDepth, global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.Write);
			passData.depth = depth;
			passData.clearFlags = clearFlags;
			passData.clearColor = clearColor;
			renderGraphBuilder2.AllowPassCulling(value: false);
			renderGraphBuilder2.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
			{
				context.cmd.ClearRenderTarget(data.clearFlags, data.clearColor, 1f, 0u);
			});
		}
	}
}
