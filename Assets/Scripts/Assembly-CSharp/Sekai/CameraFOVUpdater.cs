using Sekai.Core;
using UnityEngine;

namespace Sekai
{
	public class CameraFOVUpdater : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera camera;

		private void Awake()
		{
			UpdateFOVSize();
		}

		private void UpdateFOVSize()
		{
			global::UnityEngine.Camera camera = this.camera;
			camera.fieldOfView = global::Sekai.Core.SekaiCameraAspect.CalculateVerticalFov(camera.fieldOfView);
		}
	}
}
