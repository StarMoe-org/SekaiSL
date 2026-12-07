using System;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Sekai/Saturation")]
	public class Saturation : SekaiVolumeComponent
	{
		public global::UnityEngine.Rendering.FloatParameter saturation = new global::UnityEngine.Rendering.ClampedFloatParameter(1f, -1f, 2f);

		public override bool IsActive()
		{
			float value = saturation.value;
			isActive = global::System.Math.Abs(value + -1f) > 0.01f;
			return global::System.Math.Abs(value + -1f) > 0.01f;
		}
	}
}
