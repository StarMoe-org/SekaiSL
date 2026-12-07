using System;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal
{
	internal class InvokeOnRenderObjectCallbackPass : ScriptableRenderPass
	{
		internal class PassData
		{
			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle colorTarget;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depthTarget;
		}

		public InvokeOnRenderObjectCallbackPass(RenderPassEvent evt)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("InvokeOnRenderObjectCallbackPass");
			renderPassEvent = evt;
			useNativeRenderPass = false;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).InvokeOnRenderObjectCallback();
		}

		internal void Render(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle colorTarget, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depthTarget, ref RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			PassData passData;
			using global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder2 = renderGraph.AddRenderPass<PassData>("OnRenderObject Callback Pass", out passData, profilingSampler);
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle colorTarget2 = renderGraphBuilder2.UseColorBuffer((global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle)colorTarget, 0);
			passData.colorTarget = colorTarget2;
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depthTarget2 = renderGraphBuilder2.UseDepthBuffer((global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle)depthTarget, global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.ReadWrite);
			passData.depthTarget = depthTarget2;
			renderGraphBuilder2.AllowPassCulling(value: false);
			renderGraphBuilder2.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
			{
				if (context == null)
				{
					throw new global::System.NullReferenceException();
				}
				context.renderContext.InvokeOnRenderObjectCallback();
			});
		}
	}
}
