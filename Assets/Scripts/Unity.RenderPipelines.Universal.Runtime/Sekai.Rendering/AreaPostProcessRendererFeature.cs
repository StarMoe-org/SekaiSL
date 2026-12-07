using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class AreaPostProcessRendererFeature : global::UnityEngine.Rendering.Universal.ScriptableRendererFeature
	{
		public global::UnityEngine.Shader shader;

		private AreaPostProcessRenderPass areaPostProcessRenderPass;

		public override void Create()
		{
			areaPostProcessRenderPass = new AreaPostProcessRenderPass(global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(shader));
		}

		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			renderer.EnqueuePass(areaPostProcessRenderPass);
		}

		public override void SetupRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, in global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			areaPostProcessRenderPass.Setup(renderer.cameraColorTargetHandle);
		}

		protected override void Dispose(bool disposing)
		{
			areaPostProcessRenderPass.Dispose();
		}
	}
}
