using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class SekaiMusicItemRendererFeature : SekaiDrawObjectsRendererFeature
	{
		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			AddMusicItemPasses(renderer);
		}

		private void AddMusicItemPasses<T>(T renderer) where T : global::UnityEngine.Rendering.Universal.ScriptableRenderer
		{
			if (SekaiMusicItemSettings.ExistTransparentMusicItem())
			{
				EnqueuePasses(Passes, renderer);
			}
		}
	}
}
