using System;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Sekai/Bloom")]
	public class LegacyBloom : SekaiVolumeComponent
	{
		public global::UnityEngine.Rendering.ClampedFloatParameter intensity = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, 0f, 1f);

		public global::UnityEngine.Rendering.ClampedFloatParameter scatter = new global::UnityEngine.Rendering.ClampedFloatParameter(2f, 0f, 3f);

		public global::UnityEngine.Rendering.BoolParameter useNewBlend = new global::UnityEngine.Rendering.BoolParameter(value: false);

		public override bool IsActive()
		{
			float value = intensity.value;
			isActive = value > 0f;
			return value > 0f;
		}
	}
}
