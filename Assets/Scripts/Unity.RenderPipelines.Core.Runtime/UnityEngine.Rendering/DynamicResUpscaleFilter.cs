using System;

namespace UnityEngine.Rendering
{
	public enum DynamicResUpscaleFilter : byte
	{
		[global::System.ObsoleteAttribute("Bilinear upscale filter is considered obsolete and is not supported anymore, please use CatmullRom for a very cheap, but blurry filter.", false)]
		Bilinear,
		CatmullRom,
		[global::System.ObsoleteAttribute("Lanczos upscale filter is considered obsolete and is not supported anymore, please use Contrast Adaptive Sharpening for very sharp filter or FidelityFX Super Resolution 1.0.", false)]
		Lanczos,
		ContrastAdaptiveSharpen,
		[global::UnityEngine.InspectorNameAttribute("FidelityFX Super Resolution 1.0")]
		EdgeAdaptiveScalingUpres,
		[global::UnityEngine.InspectorNameAttribute("TAA Upscale")]
		TAAU
	}
}
