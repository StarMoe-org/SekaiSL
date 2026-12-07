using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenuForRenderPipeline("Post-processing/Motion Blur", new global::System.Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class MotionBlur : global::UnityEngine.Rendering.VolumeComponent, IPostProcessComponent
	{
		[global::UnityEngine.TooltipAttribute("The motion blur technique to use. If you don't need object motion blur, CameraOnly will result in better performance.")]
		public MotionBlurModeParameter mode = new MotionBlurModeParameter(MotionBlurMode.CameraOnly);

		[global::UnityEngine.TooltipAttribute("The quality of the effect. Lower presets will result in better performance at the expense of visual quality.")]
		public MotionBlurQualityParameter quality = new MotionBlurQualityParameter(MotionBlurQuality.Low);

		[global::UnityEngine.TooltipAttribute("The strength of the motion blur filter. Acts as a multiplier for velocities.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter intensity = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, 0f, 1f);

		[global::UnityEngine.TooltipAttribute("Sets the maximum length, as a fraction of the screen's full resolution, that the velocity resulting from Camera rotation can have. Lower values will improve performance.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter clamp = new global::UnityEngine.Rendering.ClampedFloatParameter(0.05f, 0f, 0.2f);

		public bool IsActive()
		{
			if (intensity.value > 0f)
			{
				return mode.value == MotionBlurMode.CameraOnly;
			}
			return false;
		}

		public bool IsTileCompatible()
		{
			return false;
		}
	}
}
