using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai.Light
{
	public class MysekaiLightFeature : global::UnityEngine.Rendering.Universal.ScriptableRendererFeature
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Rendering.Universal.RenderPassEvent renderPassEvent = global::UnityEngine.Rendering.Universal.RenderPassEvent.BeforeRenderingOpaques;

		private global::Sekai.Rendering.Mysekai.MysekaiLightPass _mysekaiLightPass;

		public override void Create()
		{
			if (_mysekaiLightPass == null)
			{
				_mysekaiLightPass = new global::Sekai.Rendering.Mysekai.MysekaiLightPass();
			}
		}

		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (renderingData.cameraData.renderType != global::UnityEngine.Rendering.Universal.CameraRenderType.Overlay)
			{
				global::Sekai.Rendering.Mysekai.MysekaiLightPass mysekaiLightPass = _mysekaiLightPass;
				mysekaiLightPass.renderPassEvent = renderPassEvent;
				renderer.EnqueuePass(mysekaiLightPass);
			}
		}
	}
}
