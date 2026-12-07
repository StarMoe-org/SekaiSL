using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class SekaiUIBlurSetupPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private SekaiUIBuffer m_UIBuffer;

		public void Setup(SekaiUIBuffer uiBuffer, global::UnityEngine.RenderTextureDescriptor colorDescriptor, global::UnityEngine.RenderTextureDescriptor depthDescriptor)
		{
			m_UIBuffer = uiBuffer;
			m_UIBuffer?.TryGetRTHandle(colorDescriptor, depthDescriptor);
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
		}

		public void Dispose()
		{
			m_UIBuffer?.Dispose();
			m_UIBuffer = null;
		}
	}
}
