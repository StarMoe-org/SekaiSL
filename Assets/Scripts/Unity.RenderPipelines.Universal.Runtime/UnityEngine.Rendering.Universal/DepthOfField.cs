using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenuForRenderPipeline("Post-processing/Depth Of Field", new global::System.Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class DepthOfField : global::UnityEngine.Rendering.VolumeComponent, IPostProcessComponent
	{
		[global::UnityEngine.TooltipAttribute("Use \"Gaussian\" for a faster but non physical depth of field; \"Bokeh\" for a more realistic but slower depth of field.")]
		public DepthOfFieldModeParameter mode = new DepthOfFieldModeParameter(DepthOfFieldMode.Off);

		[global::UnityEngine.TooltipAttribute("The distance at which the blurring will start.")]
		public global::UnityEngine.Rendering.MinFloatParameter gaussianStart = new global::UnityEngine.Rendering.MinFloatParameter(10f, 0f);

		[global::UnityEngine.TooltipAttribute("The distance at which the blurring will reach its maximum radius.")]
		public global::UnityEngine.Rendering.MinFloatParameter gaussianEnd = new global::UnityEngine.Rendering.MinFloatParameter(30f, 0f);

		[global::UnityEngine.TooltipAttribute("The maximum radius of the gaussian blur. Values above 1 may show under-sampling artifacts.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter gaussianMaxRadius = new global::UnityEngine.Rendering.ClampedFloatParameter(1f, 0.5f, 1.5f);

		[global::UnityEngine.TooltipAttribute("Use higher quality sampling to reduce flickering and improve the overall blur smoothness.")]
		public global::UnityEngine.Rendering.BoolParameter highQualitySampling = new global::UnityEngine.Rendering.BoolParameter(value: false);

		[global::UnityEngine.TooltipAttribute("The distance to the point of focus.")]
		public global::UnityEngine.Rendering.MinFloatParameter focusDistance = new global::UnityEngine.Rendering.MinFloatParameter(10f, 0.1f);

		[global::UnityEngine.TooltipAttribute("The ratio of aperture (known as f-stop or f-number). The smaller the value is, the shallower the depth of field is.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter aperture = new global::UnityEngine.Rendering.ClampedFloatParameter(5.6f, 1f, 32f);

		[global::UnityEngine.TooltipAttribute("The distance between the lens and the film. The larger the value is, the shallower the depth of field is.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter focalLength = new global::UnityEngine.Rendering.ClampedFloatParameter(50f, 1f, 300f);

		[global::UnityEngine.TooltipAttribute("The number of aperture blades.")]
		public global::UnityEngine.Rendering.ClampedIntParameter bladeCount = new global::UnityEngine.Rendering.ClampedIntParameter(5, 3, 9);

		[global::UnityEngine.TooltipAttribute("The curvature of aperture blades. The smaller the value is, the more visible aperture blades are. A value of 1 will make the bokeh perfectly circular.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter bladeCurvature = new global::UnityEngine.Rendering.ClampedFloatParameter(1f, 0f, 1f);

		[global::UnityEngine.TooltipAttribute("The rotation of aperture blades in degrees.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter bladeRotation = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -180f, 180f);

		public bool IsActive()
		{
			DepthOfFieldMode value = mode.value;
			if (value == DepthOfFieldMode.Off)
			{
				return (byte)(value & (DepthOfFieldMode)0xFF) != 0;
			}
			if (global::UnityEngine.SystemInfo.graphicsShaderLevel >= 35)
			{
				if (mode.value == DepthOfFieldMode.Gaussian)
				{
					return global::UnityEngine.SystemInfo.supportedRenderTargetCount > 1;
				}
				return true;
			}
			return false;
		}

		public bool IsTileCompatible()
		{
			return false;
		}
	}
}
