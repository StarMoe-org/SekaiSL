using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class PlanarReflectionFeature : global::UnityEngine.Rendering.Universal.ScriptableRendererFeature
	{
		private PlanarReflectionPass _planarReflectionPass;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Shader _drawStencilShader;

		[global::UnityEngine.SerializeField]
		private PlanarReflectionInfo _planarReflectionInfo;

		private global::UnityEngine.Material _drawStencilMaterial;

		public override void Create()
		{
			if (_drawStencilMaterial == null)
			{
				_drawStencilMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(_drawStencilShader);
			}
			_planarReflectionPass?.Dispose();
			_planarReflectionPass = PlanarReflectionPass.Instance;
			PlanarReflectionPass.Instance.SetPass(_drawStencilMaterial, _planarReflectionInfo);
		}

		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			PlanarReflectionPass planarReflectionPass = _planarReflectionPass;
			if (planarReflectionPass.EnablePlanarReflection)
			{
				renderer.EnqueuePass(planarReflectionPass);
			}
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing: false);
			_planarReflectionPass.Dispose();
			global::UnityEngine.Rendering.CoreUtils.Destroy(_drawStencilMaterial);
			_drawStencilMaterial = null;
		}
	}
}
