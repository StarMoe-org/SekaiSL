namespace UnityEngine.Rendering.Universal
{
	public static class CameraExtensions
	{
		public static UniversalAdditionalCameraData GetUniversalAdditionalCameraData(this global::UnityEngine.Camera camera)
		{
			global::UnityEngine.GameObject gameObject = camera.gameObject;
			if (gameObject.TryGetComponent<UniversalAdditionalCameraData>(out var component))
			{
				return component;
			}
			return gameObject.AddComponent<UniversalAdditionalCameraData>();
		}

		public static VolumeFrameworkUpdateMode GetVolumeFrameworkUpdateMode(this global::UnityEngine.Camera camera)
		{
			return camera.GetUniversalAdditionalCameraData().volumeFrameworkUpdateMode;
		}

		public static void SetVolumeFrameworkUpdateMode(this global::UnityEngine.Camera camera, VolumeFrameworkUpdateMode mode)
		{
			UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
			if (universalAdditionalCameraData.volumeFrameworkUpdateMode != mode)
			{
				bool requiresVolumeFrameworkUpdate = universalAdditionalCameraData.requiresVolumeFrameworkUpdate;
				universalAdditionalCameraData.volumeFrameworkUpdateMode = mode;
				if (requiresVolumeFrameworkUpdate && !universalAdditionalCameraData.requiresVolumeFrameworkUpdate)
				{
					camera.UpdateVolumeStack(universalAdditionalCameraData);
				}
			}
		}

		public static void UpdateVolumeStack(this global::UnityEngine.Camera camera)
		{
			camera.UpdateVolumeStack(camera.GetUniversalAdditionalCameraData());
		}

		public static void UpdateVolumeStack(this global::UnityEngine.Camera camera, UniversalAdditionalCameraData cameraData)
		{
			if (!cameraData.requiresVolumeFrameworkUpdate)
			{
				if (cameraData.volumeStack == null)
				{
					cameraData.GetOrCreateVolumeStack();
				}
				camera.GetVolumeLayerMaskAndTrigger(cameraData, out var layerMask, out var trigger);
				global::UnityEngine.Rendering.VolumeManager.instance.Update(cameraData.volumeStack, trigger, layerMask);
			}
		}

		public static void DestroyVolumeStack(this global::UnityEngine.Camera camera)
		{
			camera.DestroyVolumeStack(camera.GetUniversalAdditionalCameraData());
		}

		public static void DestroyVolumeStack(this global::UnityEngine.Camera camera, UniversalAdditionalCameraData cameraData)
		{
			if (!(cameraData == null) && cameraData.volumeStack != null)
			{
				cameraData.volumeStack = null;
			}
		}

		internal static void GetVolumeLayerMaskAndTrigger(this global::UnityEngine.Camera camera, UniversalAdditionalCameraData cameraData, out global::UnityEngine.LayerMask layerMask, out global::UnityEngine.Transform trigger)
		{
			layerMask = 1;
			trigger = camera.transform;
			if (cameraData != null)
			{
				layerMask = cameraData.volumeLayerMask;
				trigger = (!(cameraData.volumeTrigger != null) ? ref trigger : ref cameraData.m_VolumeTrigger);
			}
			else if (camera.cameraType == global::UnityEngine.CameraType.SceneView)
			{
				global::UnityEngine.Camera main = global::UnityEngine.Camera.main;
				UniversalAdditionalCameraData universalAdditionalCameraData;
				UniversalAdditionalCameraData universalAdditionalCameraData2;
				UniversalAdditionalCameraData component;
				if (!(main != null))
				{
					universalAdditionalCameraData = null;
					universalAdditionalCameraData2 = null;
				}
				else if (main.TryGetComponent<UniversalAdditionalCameraData>(out component))
				{
					layerMask = component.volumeLayerMask;
					universalAdditionalCameraData = component;
					universalAdditionalCameraData2 = component;
				}
				else
				{
					universalAdditionalCameraData = component;
					universalAdditionalCameraData2 = component;
				}
				if (!(universalAdditionalCameraData != null))
				{
					trigger = trigger;
				}
				else if (!(universalAdditionalCameraData2.volumeTrigger != null))
				{
					trigger = trigger;
				}
				else
				{
					trigger = universalAdditionalCameraData2.volumeTrigger;
				}
			}
		}
	}
}
