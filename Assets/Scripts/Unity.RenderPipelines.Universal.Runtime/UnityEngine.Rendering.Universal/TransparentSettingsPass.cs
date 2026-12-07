namespace UnityEngine.Rendering.Universal
{
	internal class TransparentSettingsPass : ScriptableRenderPass
	{
		private bool m_shouldReceiveShadows;

		private const string m_ProfilerTag = "Transparent Settings Pass";

		private static readonly global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Transparent Settings Pass");

		public TransparentSettingsPass(RenderPassEvent evt, bool shadowReceiveSupported)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("TransparentSettingsPass");
			renderPassEvent = evt;
			m_shouldReceiveShadows = shadowReceiveSupported;
		}

		public bool Setup(ref RenderingData renderingData)
		{
			return !m_shouldReceiveShadows;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
		{
			ExecutePass(renderingData.commandBuffer, m_shouldReceiveShadows);
		}

		public static void ExecutePass(global::UnityEngine.Rendering.CommandBuffer cmd, bool shouldReceiveShadows)
		{
			global::UnityEngine.Rendering.ProfilingSampler sampler = m_ProfilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, sampler))
			{
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_MAIN_LIGHT_SHADOWS", shouldReceiveShadows);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_MAIN_LIGHT_SHADOWS_CASCADE", shouldReceiveShadows);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_ADDITIONAL_LIGHT_SHADOWS", shouldReceiveShadows);
			}
		}
	}
}
