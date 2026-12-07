using System;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Sekai/FadeOut")]
	public class FadeOut : SekaiVolumeComponent
	{
		public global::UnityEngine.Rendering.ClampedFloatParameter fadeOut = new global::UnityEngine.Rendering.ClampedFloatParameter(0.5f, 0f, 1f);

		public global::UnityEngine.Rendering.ClampedFloatParameter fadeOutLerp = new global::UnityEngine.Rendering.ClampedFloatParameter(0.5f, 0f, 1f);

		public override bool IsActive()
		{
			return isActive = global::System.Math.Abs(fadeOut.value + -0.5f) > 0.01f || global::System.Math.Abs(fadeOutLerp.value + -0.5f) > 0.01f;
		}
	}
}
