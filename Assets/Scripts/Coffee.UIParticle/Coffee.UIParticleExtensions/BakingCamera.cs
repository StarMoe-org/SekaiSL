using UnityEngine;

namespace Coffee.UIParticleExtensions
{
	[global::UnityEngine.AddComponentMenu("")]
	internal class BakingCamera : global::UnityEngine.MonoBehaviour
	{
		private static BakingCamera s_Instance;

		private static readonly global::UnityEngine.Vector3 s_OrthoPosition = new global::UnityEngine.Vector3
		{
			z = -1000f
		};

		private static readonly global::UnityEngine.Quaternion s_OrthoRotation = global::UnityEngine.Quaternion.identity;

		private global::UnityEngine.Camera _camera;

		private static BakingCamera Instance => s_Instance ? s_Instance : (s_Instance = Create());

		private static BakingCamera Create()
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject(typeof(BakingCamera).Name);
			gameObject.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
			BakingCamera bakingCamera = gameObject.AddComponent<BakingCamera>();
			bakingCamera._camera = gameObject.AddComponent<global::UnityEngine.Camera>();
			bakingCamera._camera.enabled = false;
			bakingCamera._camera.orthographic = true;
			gameObject.SetActive(value: false);
			return bakingCamera;
		}

		private void Awake()
		{
			if (this == s_Instance)
			{
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
		}

		public static global::UnityEngine.Camera GetCamera(global::UnityEngine.Canvas canvas)
		{
			if ((bool)canvas)
			{
				global::UnityEngine.Canvas rootCanvas = canvas.rootCanvas;
				global::UnityEngine.Rect rect = ((global::UnityEngine.RectTransform)rootCanvas.transform).rect;
				global::UnityEngine.Camera camera = Instance._camera;
				float scaleFactor = rootCanvas.scaleFactor;
				camera.orthographicSize = ((!(rect.width > rect.height)) ? rect.height : rect.width) * scaleFactor;
				global::UnityEngine.Camera worldCamera = rootCanvas.worldCamera;
				global::UnityEngine.Transform transform = Instance.transform;
				float w;
				float z2;
				float y2;
				float x2;
				if (rootCanvas.renderMode != global::UnityEngine.RenderMode.ScreenSpaceOverlay && (bool)worldCamera)
				{
					global::UnityEngine.Quaternion rotation = worldCamera.transform.rotation;
					float x = rotation.x;
					float y = rotation.y;
					float z = rotation.z;
					w = rotation.w;
					z2 = z;
					y2 = y;
					x2 = x;
				}
				else
				{
					x2 = s_OrthoRotation.x;
					y2 = s_OrthoRotation.y;
					z2 = s_OrthoRotation.z;
					w = s_OrthoRotation.w;
				}
				transform.SetPositionAndRotation(s_OrthoPosition, new global::UnityEngine.Quaternion
				{
					x = x2,
					y = y2,
					z = z2,
					w = w
				});
				Instance._camera.orthographic = true;
				Instance._camera.farClipPlane = 2000f;
				return Instance._camera;
			}
			return global::UnityEngine.Camera.main;
		}
	}
}
