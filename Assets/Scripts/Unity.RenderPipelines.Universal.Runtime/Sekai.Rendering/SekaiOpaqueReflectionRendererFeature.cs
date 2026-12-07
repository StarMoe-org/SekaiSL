using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class SekaiOpaqueReflectionRendererFeature : SekaiDrawObjectsRendererFeature
	{
		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			AddCharacterReflectionPasses(renderer);
		}

		public void AddCharacterReflectionPasses<T>(T renderer) where T : global::UnityEngine.Rendering.Universal.ScriptableRenderer
		{
			if (!SekaiCharacterReflectionOffSettings.ExistCharacterReflection() && !SekaiCharacterReflectionOffSettings.isHidingAll && !PlanarReflectionPass.Instance.EnablePlanarReflection)
			{
				EnqueuePasses(Passes, renderer);
			}
		}
	}
}
