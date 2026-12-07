using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	[global::System.ObsoleteAttribute("This variant is obsolete and kept only for not breaking user code. Use IVolumeDebugSettings2 for all new usage.", false)]
	public interface IVolumeDebugSettings
	{
		int selectedComponent { get; set; }

		global::UnityEngine.Camera selectedCamera { get; }

		global::System.Collections.Generic.IEnumerable<global::UnityEngine.Camera> cameras { get; }

		int selectedCameraIndex { get; set; }

		VolumeStack selectedCameraVolumeStack { get; }

		global::UnityEngine.LayerMask selectedCameraLayerMask { get; }

		global::UnityEngine.Vector3 selectedCameraPosition { get; }

		global::System.Type selectedComponentType { get; set; }

		Volume[] GetVolumes();

		bool VolumeHasInfluence(Volume volume);

		bool RefreshVolumes(Volume[] newVolumes);

		float GetVolumeWeight(Volume volume);
	}
}
