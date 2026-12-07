using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiFogFeature : global::UnityEngine.Rendering.Universal.ScriptableRendererFeature
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Rendering.Universal.RenderPassEvent renderPassEvent;

		private MysekaiFogPass _mysekaiFogPass;

		public override void Create()
		{
			_mysekaiFogPass = new MysekaiFogPass();
		}

		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (renderingData.cameraData.renderType != global::UnityEngine.Rendering.Universal.CameraRenderType.Overlay)
			{
				MysekaiFogVolume component = global::UnityEngine.Rendering.VolumeManager.instance.stack.GetComponent<MysekaiFogVolume>();
				_mysekaiFogPass.Setup(renderPassEvent, component);
				renderer.EnqueuePass(_mysekaiFogPass);
			}
		}
	}
}
