using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiDitherFeature : global::UnityEngine.Rendering.Universal.ScriptableRendererFeature
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Rendering.Universal.RenderPassEvent renderPassEvent;

		private MysekaiDitherPass _mysekaiDitherPass;

		public override void Create()
		{
			_mysekaiDitherPass = new MysekaiDitherPass();
		}

		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (renderingData.cameraData.renderType != global::UnityEngine.Rendering.Universal.CameraRenderType.Overlay)
			{
				MysekaiDitherPass mysekaiDitherPass = _mysekaiDitherPass;
				mysekaiDitherPass.renderPassEvent = renderPassEvent;
				renderer.EnqueuePass(mysekaiDitherPass);
			}
		}
	}
}
