using System;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Sekai/Solarisation")]
	public class Solarisation : SekaiVolumeComponent
	{
		public global::UnityEngine.Rendering.ClampedFloatParameter solarisation = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, 0f, 1f);

		public override bool IsActive()
		{
			float value = solarisation.value;
			isActive = value > 0f;
			return value > 0f;
		}
	}
}
