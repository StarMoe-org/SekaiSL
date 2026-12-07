using UnityEngine;

namespace Sekai.Core
{
	public class ProgressiveShaderPreloader : global::UnityEngine.MonoBehaviour
	{
		private int _preloadCount;

		private global::UnityEngine.ShaderVariantCollection _shaderVariantCollection;

		public bool IsFinished;

		public static ProgressiveShaderPreloader WarmupShaderVariant(global::UnityEngine.ShaderVariantCollection s, int variantCount)
		{
			ProgressiveShaderPreloader progressiveShaderPreloader = new global::UnityEngine.GameObject("ProgressiveShaderPreloader").AddComponent<ProgressiveShaderPreloader>();
			progressiveShaderPreloader._shaderVariantCollection = s;
			progressiveShaderPreloader._preloadCount = variantCount;
			return progressiveShaderPreloader;
		}

		private void Setup(global::UnityEngine.ShaderVariantCollection s, int preloadCount)
		{
			_shaderVariantCollection = s;
			_preloadCount = preloadCount;
		}

		private void Update()
		{
			if (_shaderVariantCollection.WarmUpProgressively(_preloadCount))
			{
				IsFinished = true;
			}
		}

		public void Destroy()
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
	}
}
