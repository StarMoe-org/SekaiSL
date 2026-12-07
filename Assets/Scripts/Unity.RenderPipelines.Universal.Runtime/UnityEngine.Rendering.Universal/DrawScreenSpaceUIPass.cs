using System;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal
{
	internal class DrawScreenSpaceUIPass : ScriptableRenderPass
	{
		internal class PassData
		{
			internal global::UnityEngine.Rendering.CommandBuffer cmd;

			internal global::UnityEngine.Camera camera;

			internal global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle offscreenTexture;
		}

		private PassData m_PassData;

		private global::UnityEngine.Rendering.RTHandle m_ColorTarget;

		private global::UnityEngine.Rendering.RTHandle m_DepthTarget;

		private bool m_RenderOffscreen;

		public DrawScreenSpaceUIPass(RenderPassEvent evt, bool renderOffscreen)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("DrawScreenSpaceUIPass");
			renderPassEvent = evt;
			useNativeRenderPass = false;
			m_RenderOffscreen = renderOffscreen;
			m_PassData = new PassData();
		}

		public static void ConfigureColorDescriptor(ref global::UnityEngine.RenderTextureDescriptor descriptor, int cameraWidth, int cameraHeight)
		{
			descriptor.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB;
			descriptor.depthBufferBits = 0;
			descriptor.width = cameraWidth;
			descriptor.height = cameraHeight;
		}

		public static void ConfigureDepthDescriptor(ref global::UnityEngine.RenderTextureDescriptor descriptor, int depthBufferBits, int cameraWidth, int cameraHeight)
		{
			descriptor.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
			descriptor.depthBufferBits = depthBufferBits;
			descriptor.width = cameraWidth;
			descriptor.height = cameraHeight;
		}

		private static void ExecutePass(global::UnityEngine.Rendering.ScriptableRenderContext context, PassData passData)
		{
			global::UnityEngine.Rendering.CommandBuffer cmd = passData.cmd;
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
			scriptableRenderContext.ExecuteCommandBuffer(cmd);
			passData.cmd.Clear();
			scriptableRenderContext.DrawUIOverlay(passData.camera);
		}

		public void Dispose()
		{
			m_ColorTarget?.Release();
			m_DepthTarget?.Release();
		}

		public void Setup(ref CameraData cameraData, int depthBufferBits)
		{
			if (m_RenderOffscreen)
			{
				global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = cameraData.cameraTargetDescriptor;
				int pixelWidth = cameraData.pixelWidth;
				int pixelHeight = cameraData.pixelHeight;
				cameraTargetDescriptor.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB;
				cameraTargetDescriptor.depthBufferBits = 0;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraTargetDescriptor;
				renderTextureDescriptor.width = pixelWidth;
				renderTextureDescriptor.height = pixelHeight;
				bool flag = RenderingUtils.ReAllocateIfNeeded(ref m_ColorTarget, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, "_OverlayUITexture");
				global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor2 = cameraData.cameraTargetDescriptor;
				int pixelWidth2 = cameraData.pixelWidth;
				int pixelHeight2 = cameraData.pixelHeight;
				cameraTargetDescriptor2.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
				cameraTargetDescriptor2.depthBufferBits = depthBufferBits;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = cameraTargetDescriptor2;
				renderTextureDescriptor2.width = pixelWidth2;
				renderTextureDescriptor2.height = pixelHeight2;
				bool flag2 = RenderingUtils.ReAllocateIfNeeded(ref m_DepthTarget, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor2, global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, "_OverlayUITexture_Depth");
			}
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			m_PassData.cmd = renderingData.commandBuffer;
			m_PassData.camera = renderingData.cameraData.camera;
			if (m_RenderOffscreen)
			{
				global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(renderingData.commandBuffer, m_ColorTarget, m_DepthTarget, global::UnityEngine.Rendering.ClearFlag.Color, default, 0, global::UnityEngine.CubemapFace.Unknown, -1);
				renderingData.commandBuffer.SetGlobalTexture(ShaderPropertyId.overlayUITexture, m_ColorTarget);
			}
			else
			{
				DebugHandler activeDebugHandler = ScriptableRenderPass.GetActiveDebugHandler(ref renderingData);
				global::UnityEngine.Rendering.RenderTargetIdentifier cameraTargetIdentifier = RenderingUtils.GetCameraTargetIdentifier(ref renderingData);
				if (activeDebugHandler != null && activeDebugHandler.WriteToDebugScreenTexture(ref renderingData.cameraData))
				{
					global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(renderingData.commandBuffer, activeDebugHandler.DebugScreenColorHandle, activeDebugHandler.DebugScreenDepthHandle);
				}
				else
				{
					global::UnityEngine.Rendering.RTHandleStaticHelpers.SetRTHandleStaticWrapper(cameraTargetIdentifier);
					global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(renderingData.commandBuffer, global::UnityEngine.Rendering.RTHandleStaticHelpers.s_RTHandleWrapper);
				}
			}
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.DrawScreenSpaceUI);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler);
			PassData passData = m_PassData;
			try
			{
				ExecutePass(context, passData);
			}
			finally
			{
				profilingScope.Dispose();
			}
		}

		internal void RenderOffscreen(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, int depthBufferBits, out global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle output, ref RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			renderGraphBuilder = renderGraph.AddRenderPass<PassData>("Draw Screen Space UI Pass - Offscreen", out var passData, profilingSampler);
			global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			int pixelWidth = renderingData.cameraData.pixelWidth;
			int pixelHeight = renderingData.cameraData.pixelHeight;
			try
			{
				cameraTargetDescriptor.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB;
				cameraTargetDescriptor.depthBufferBits = 0;
				global::UnityEngine.RenderTextureDescriptor desc = cameraTargetDescriptor;
				desc.width = pixelWidth;
				desc.height = pixelHeight;
				output = UniversalRenderer.CreateRenderGraphTexture(renderGraph, desc, "_OverlayUITexture", clear: true);
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle = renderGraphBuilder.UseColorBuffer(in output, 0);
				global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor2 = renderingData.cameraData.cameraTargetDescriptor;
				int pixelWidth2 = renderingData.cameraData.pixelWidth;
				int pixelHeight2 = renderingData.cameraData.pixelHeight;
				cameraTargetDescriptor2.graphicsFormat = global::UnityEngine.Experimental.Rendering.GraphicsFormat.None;
				cameraTargetDescriptor2.depthBufferBits = depthBufferBits;
				global::UnityEngine.RenderTextureDescriptor desc2 = cameraTargetDescriptor2;
				desc2.width = pixelWidth2;
				desc2.height = pixelHeight2;
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle2 = renderGraphBuilder.UseDepthBuffer(UniversalRenderer.CreateRenderGraphTexture(renderGraph, desc2, "_OverlayUITexture_Depth", clear: false), global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.ReadWrite);
				global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
				passData.cmd = commandBuffer;
				global::UnityEngine.Camera camera = renderingData.cameraData.camera;
				passData.camera = camera;
				global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle offscreenTexture = output;
				passData.offscreenTexture = offscreenTexture;
				renderGraphBuilder.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
				{
					ExecutePass(context.renderContext, data);
					global::UnityEngine.Rendering.CommandBuffer cmd = data.cmd;
					global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle offscreenTexture2 = data.offscreenTexture;
					int overlayUITexture = ShaderPropertyId.overlayUITexture;
					global::UnityEngine.Rendering.RenderTargetIdentifier value = offscreenTexture2;
					if (cmd == null)
					{
						throw new global::System.NullReferenceException();
					}
					cmd.SetGlobalTexture(overlayUITexture, value);
				});
			}
			finally
			{
				renderGraphBuilder.Dispose();
			}
		}

		internal void RenderOverlay(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, in global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle colorBuffer, in global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle depthBuffer, ref RenderingData renderingData)
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder = default;
			PassData passData;
			using global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder renderGraphBuilder2 = renderGraph.AddRenderPass<PassData>("Draw Screen Space UI Pass - Overlay", out passData, profilingSampler);
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle = renderGraphBuilder2.UseColorBuffer(in colorBuffer, 0);
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle textureHandle2 = renderGraphBuilder2.UseDepthBuffer(in depthBuffer, global::UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess.ReadWrite);
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			passData.cmd = commandBuffer;
			global::UnityEngine.Camera camera = renderingData.cameraData.camera;
			passData.camera = camera;
			renderGraphBuilder2.SetRenderFunc((PassData data, global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext context) =>
			{
				ExecutePass(context.renderContext, data);
			});
		}
	}
}
