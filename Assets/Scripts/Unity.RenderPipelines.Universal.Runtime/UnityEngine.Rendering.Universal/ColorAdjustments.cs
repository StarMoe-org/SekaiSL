using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenuForRenderPipeline("Post-processing/Color Adjustments", new global::System.Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class ColorAdjustments : global::UnityEngine.Rendering.VolumeComponent, IPostProcessComponent
	{
		[global::UnityEngine.TooltipAttribute("Adjusts the overall exposure of the scene in EV100. This is applied after HDR effect and right before tonemapping so it won't affect previous effects in the chain.")]
		public global::UnityEngine.Rendering.FloatParameter postExposure = new global::UnityEngine.Rendering.FloatParameter(0f);

		[global::UnityEngine.TooltipAttribute("Expands or shrinks the overall range of tonal values.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter contrast = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -100f, 100f);

		[global::UnityEngine.TooltipAttribute("Tint the render by multiplying a color.")]
		public global::UnityEngine.Rendering.ColorParameter colorFilter = new global::UnityEngine.Rendering.ColorParameter(new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		}, hdr: true, showAlpha: false, showEyeDropper: true);

		[global::UnityEngine.TooltipAttribute("Shift the hue of all colors.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter hueShift = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -180f, 180f);

		[global::UnityEngine.TooltipAttribute("Pushes the intensity of all colors.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter saturation = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -100f, 100f);

		public bool IsActive()
		{
			if (postExposure.value == 0f)
			{
				if (contrast.value != 0f)
				{
					return true;
				}
				if (colorFilter != new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				})
				{
					return true;
				}
				if (hueShift != 0f)
				{
					return true;
				}
				return saturation != 0f;
			}
			return true;
		}

		public bool IsTileCompatible()
		{
			return true;
		}
	}
}
