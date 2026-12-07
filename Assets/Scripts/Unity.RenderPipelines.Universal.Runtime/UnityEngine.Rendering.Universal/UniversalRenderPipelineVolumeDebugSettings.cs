using System;

namespace UnityEngine.Rendering.Universal
{
	public class UniversalRenderPipelineVolumeDebugSettings : global::UnityEngine.Rendering.VolumeDebugSettings<global::UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>
	{
		public override global::System.Type targetRenderPipeline => typeof(UniversalRenderPipeline);

		public override global::UnityEngine.Rendering.VolumeStack selectedCameraVolumeStack
		{
			get
			{
				if (selectedCamera == null)
				{
					return null;
				}
				UniversalAdditionalCameraData component = selectedCamera.GetComponent<UniversalAdditionalCameraData>();
				if (component == null)
				{
					return null;
				}
				global::UnityEngine.Rendering.VolumeStack volumeStack = component.volumeStack;
				if (volumeStack != null)
				{
					return volumeStack;
				}
				return global::UnityEngine.Rendering.VolumeManager.instance.stack;
			}
		}

		public override global::UnityEngine.LayerMask selectedCameraLayerMask
		{
			get
			{
				if (selectedCamera != null)
				{
					return selectedCamera.GetComponent<UniversalAdditionalCameraData>().volumeLayerMask;
				}
				return 0;
			}
		}

		public override global::UnityEngine.Vector3 selectedCameraPosition
		{
			get
			{
				if (selectedCamera != null)
				{
					return selectedCamera.transform.position;
				}
				return global::UnityEngine.Vector3.zero;
			}
		}
	}
}
