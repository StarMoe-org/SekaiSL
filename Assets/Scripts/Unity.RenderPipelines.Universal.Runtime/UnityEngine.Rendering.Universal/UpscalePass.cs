using System;

namespace UnityEngine.Rendering.Universal
{
	internal class UpscalePass : ScriptableRenderPass
	{
		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingScope = new global::UnityEngine.Rendering.ProfilingSampler("Upscale Pass");

		private global::UnityEngine.Rendering.RTHandle m_Source;

		private global::UnityEngine.Rendering.RTHandle m_UpscaleHandle;

		private static global::UnityEngine.Material m_BlitMaterial;

		public UpscalePass(RenderPassEvent evt, global::UnityEngine.Material blitMaterial)
		{
			renderPassEvent = evt;
			m_BlitMaterial = blitMaterial;
		}

		public void Setup(global::UnityEngine.Rendering.RTHandle colorTargetHandle, int width, int height, global::UnityEngine.FilterMode mode, ref RenderingData renderingData, out global::UnityEngine.Rendering.RTHandle upscaleHandle)
		{
			m_Source = colorTargetHandle;
			global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.width = width;
			cameraTargetDescriptor.height = height;
			global::UnityEngine.RenderTextureDescriptor descriptor = cameraTargetDescriptor;
			descriptor.depthBufferBits = 0;
			bool flag = RenderingUtils.ReAllocateIfNeeded(ref m_UpscaleHandle, in descriptor, mode, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_UpscaleTexture");
			upscaleHandle = m_UpscaleHandle;
		}

		public void Dispose()
		{
			m_UpscaleHandle?.Release();
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler profilingScope = m_ProfilingScope;
			global::UnityEngine.Rendering.ProfilingScope profilingScope2 = default;
			profilingScope2 = new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, profilingScope);
			global::UnityEngine.Rendering.RTHandle upscaleHandle = m_UpscaleHandle;
			try
			{
				global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(commandBuffer, upscaleHandle, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, global::UnityEngine.Rendering.ClearFlag.None, default);
				Blit(commandBuffer, m_Source, m_UpscaleHandle, m_BlitMaterial);
			}
			finally
			{
				profilingScope2.Dispose();
			}
		}
	}
}
