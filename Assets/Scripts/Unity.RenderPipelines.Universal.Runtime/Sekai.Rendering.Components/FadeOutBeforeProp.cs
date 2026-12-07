using System;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Sekai/FadeOutBeforeProp")]
	public class FadeOutBeforeProp : SekaiVolumeComponent
	{
		public global::UnityEngine.Rendering.ClampedFloatParameter fadeOutBeforeProp = new global::UnityEngine.Rendering.ClampedFloatParameter(0.5f, 0f, 1f);

		public global::UnityEngine.Rendering.ClampedFloatParameter fadeOutBeforePropLerp = new global::UnityEngine.Rendering.ClampedFloatParameter(0.5f, 0f, 1f);

		public override bool IsActive()
		{
			return isActive = global::System.Math.Abs(fadeOutBeforeProp.value + -0.5f) > 0.01f || global::System.Math.Abs(fadeOutBeforePropLerp.value + -0.5f) > 0.01f;
		}
	}
}
