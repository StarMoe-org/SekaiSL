using CP;
using NaughtyAttributes;
using Sekai.Core.Graphics;

using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteInEditMode]
	public class MainCamera : global::UnityEngine.MonoBehaviour
	{
		private global::Sekai.Core.Graphics.PostEffectV2 postEffect;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::UnityEngine.Camera _camera;

		public global::Sekai.Core.Graphics.PostEffectV2 PostEffect => postEffect;

		public void Setup(int rendererIndex, global::Sekai.Core.Graphics.RenderingQuality quality)
		{
			if (_camera == null)
			{
				_camera = GetComponentInChildren<global::UnityEngine.Camera>();
			}
			if (!(_camera == null))
			{
				if (!_camera.TryGetComponent<global::UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(out var component))
				{
					global::CP.LogUtility.LogError("Camera の取得に失敗しました");
				}
				else
				{
					component.SetRenderer(rendererIndex);
					component.renderPostProcessing = false;
				}
			}
			else
			{
				global::CP.LogUtility.LogError("Camera の取得に失敗しました");
			}
			
			postEffect = GetComponentInChildren<global::Sekai.Core.Graphics.PostEffectV2>();
			postEffect.Setup(default, quality);
		}

		public void Reset()
		{
			postEffect.Reset();
		}
	}
}
