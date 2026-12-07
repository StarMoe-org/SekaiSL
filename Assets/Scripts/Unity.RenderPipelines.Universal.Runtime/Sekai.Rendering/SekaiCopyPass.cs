using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class SekaiCopyPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private global::UnityEngine.Rendering.RTHandle m_Source;

		private global::UnityEngine.Rendering.RTHandle m_Dest;

		public SekaiCopyPass(string profilerTag)
		{
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler(profilerTag);
		}

		public void Setup(global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle dest)
		{
			m_Source = source;
			m_Dest = dest;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
			global::UnityEngine.Rendering.ProfilingSampler sampler = profilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler);
			global::UnityEngine.Rendering.RTHandle source = m_Source;
			global::UnityEngine.Rendering.RTHandle dest = m_Dest;
			try
			{
				global::UnityEngine.Rendering.Blitter.BlitCameraTexture(commandBuffer, source, dest);
			}
			finally
			{
				profilingScope.Dispose();
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}
	}
}
