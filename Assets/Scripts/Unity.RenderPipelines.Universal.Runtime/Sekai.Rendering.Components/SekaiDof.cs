using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Sekai/SekaiDof")]
	public sealed class SekaiDof : SekaiVolumeComponent
	{
		[global::UnityEngine.TooltipAttribute("ピントが合うまでの距離(m)")]
		public global::UnityEngine.Rendering.MinFloatParameter focusDistance = new global::UnityEngine.Rendering.MinFloatParameter(2f, 0.1f);

		[global::UnityEngine.TooltipAttribute("レンズ口径（mm）")]
		public global::UnityEngine.Rendering.ClampedFloatParameter aperture = new global::UnityEngine.Rendering.ClampedFloatParameter(6.5f, 0f, 32f);

		[global::UnityEngine.TooltipAttribute("焦点距離(mm)")]
		public global::UnityEngine.Rendering.ClampedFloatParameter focalLength = new global::UnityEngine.Rendering.ClampedFloatParameter(150f, 0f, 330f);

		[global::UnityEngine.TooltipAttribute("前景ボケを無効化")]
		public global::UnityEngine.Rendering.BoolParameter disableForeBokeh = new global::UnityEngine.Rendering.BoolParameter(value: true);

		public override bool IsActive()
		{
			float value = focalLength.value;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			isActive = value > epsilon;
			return value > epsilon;
		}

		public void Disable()
		{
			focalLength.value = 0f;
		}
	}
}
