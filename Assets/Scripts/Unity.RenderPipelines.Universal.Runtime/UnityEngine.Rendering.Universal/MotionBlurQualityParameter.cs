using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	public sealed class MotionBlurQualityParameter : global::UnityEngine.Rendering.VolumeParameter<global::UnityEngine.Rendering.Universal.MotionBlurQuality>
	{
		public MotionBlurQualityParameter(MotionBlurQuality value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
