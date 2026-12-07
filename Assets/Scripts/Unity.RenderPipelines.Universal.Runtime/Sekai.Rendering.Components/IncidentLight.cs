using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Sekai/Legacy/IncidentLight")]
	public class IncidentLight : SekaiVolumeComponent
	{
		public global::UnityEngine.Rendering.BoolParameter incidentLightUse = new global::UnityEngine.Rendering.BoolParameter(value: true);

		public global::UnityEngine.Rendering.IntParameter incidentLightAddBlend = new global::UnityEngine.Rendering.IntParameter(0);

		public global::UnityEngine.Rendering.ColorParameter incidentLightColor = new global::UnityEngine.Rendering.ColorParameter(new global::UnityEngine.Color
		{
			a = 1f
		});

		public global::UnityEngine.Rendering.Vector2Parameter incidentLightPosition = new global::UnityEngine.Rendering.Vector2Parameter(global::UnityEngine.Vector2.zero);

		public global::UnityEngine.Rendering.FloatParameter incidentLightLength = new global::UnityEngine.Rendering.FloatParameter(0f);

		public override bool IsActive()
		{
			return isActive = IsValidLight();
		}

		public bool IsValidLight()
		{
			if (incidentLightUse.value)
			{
				return incidentLightLength.value > 0f;
			}
			return false;
		}
	}
}
