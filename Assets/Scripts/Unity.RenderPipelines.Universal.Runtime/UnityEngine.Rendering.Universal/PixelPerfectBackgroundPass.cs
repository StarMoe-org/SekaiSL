namespace UnityEngine.Rendering.Universal
{
	internal class PixelPerfectBackgroundPass : ScriptableRenderPass
	{
		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingScope = new global::UnityEngine.Rendering.ProfilingSampler("Pixel Perfect Background Pass");

		public PixelPerfectBackgroundPass(RenderPassEvent evt)
		{
			renderPassEvent = evt;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
			global::UnityEngine.Rendering.ProfilingSampler profilingScope = m_ProfilingScope;
			global::UnityEngine.Rendering.ProfilingScope profilingScope2 = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, profilingScope))
			{
				global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(commandBuffer, global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, global::UnityEngine.Rendering.ClearFlag.Color, new global::UnityEngine.Color
				{
					a = 1f
				});
			}
		}
	}
}
