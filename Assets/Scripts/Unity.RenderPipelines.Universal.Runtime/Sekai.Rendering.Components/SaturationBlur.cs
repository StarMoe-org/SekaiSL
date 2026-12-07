using System;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Sekai/SaturationBlur")]
	public class SaturationBlur : SekaiVolumeComponent
	{
		public SaturationBlurTypeParameter saturationBlurType = new SaturationBlurTypeParameter(SaturationBlurVolumeType.V1);

		public global::UnityEngine.Rendering.ClampedFloatParameter saturation = new global::UnityEngine.Rendering.ClampedFloatParameter(1f, 0f, 2f);

		public global::UnityEngine.Rendering.ClampedFloatParameter alpha = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, 0f, 1f);

		public float SaturationValue => saturation.value;

		public override bool IsActive()
		{
			float value = alpha.value;
			isActive = value > 0f;
			return value > 0f;
		}
	}
}
