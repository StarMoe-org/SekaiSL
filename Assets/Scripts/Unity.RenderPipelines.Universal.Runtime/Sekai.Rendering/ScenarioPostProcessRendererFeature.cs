using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class ScenarioPostProcessRendererFeature : global::UnityEngine.Rendering.Universal.ScriptableRendererFeature
	{
		public global::UnityEngine.Shader shader;

		private ScenarioPostProcessRenderPass scenarioPostProcessRenderPass;

		public override void Create()
		{
			scenarioPostProcessRenderPass = new ScenarioPostProcessRenderPass(shader);
		}

		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			renderer.EnqueuePass(scenarioPostProcessRenderPass);
		}

		public override void SetupRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, in global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			scenarioPostProcessRenderPass.Setup(renderer.cameraColorTargetHandle);
		}

		protected override void Dispose(bool disposing)
		{
			scenarioPostProcessRenderPass.Dispose();
		}
	}
}
