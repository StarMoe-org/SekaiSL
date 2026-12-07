using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenuForRenderPipeline("Post-processing/Bloom", new global::System.Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class Bloom : global::UnityEngine.Rendering.VolumeComponent, IPostProcessComponent
	{
		[global::System.ObsoleteAttribute("This is obsolete, please use maxIterations instead.", false)]
		[global::UnityEngine.TooltipAttribute("The number of final iterations to skip in the effect processing sequence.")]
		public global::UnityEngine.Rendering.ClampedIntParameter skipIterations = new global::UnityEngine.Rendering.ClampedIntParameter(1, 0, 16);

		[global::UnityEngine.HeaderAttribute("Bloom")]
		[global::UnityEngine.TooltipAttribute("Filters out pixels under this level of brightness. Value is in gamma-space.")]
		public global::UnityEngine.Rendering.MinFloatParameter threshold = new global::UnityEngine.Rendering.MinFloatParameter(0.9f, 0f);

		[global::UnityEngine.TooltipAttribute("Strength of the bloom filter.")]
		public global::UnityEngine.Rendering.MinFloatParameter intensity = new global::UnityEngine.Rendering.MinFloatParameter(0f, 0f);

		[global::UnityEngine.TooltipAttribute("Set the radius of the bloom effect.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter scatter = new global::UnityEngine.Rendering.ClampedFloatParameter(0.7f, 0f, 1f);

		[global::UnityEngine.TooltipAttribute("Set the maximum intensity that Unity uses to calculate Bloom. If pixels in your Scene are more intense than this, URP renders them at their current intensity, but uses this intensity value for the purposes of Bloom calculations.")]
		public global::UnityEngine.Rendering.MinFloatParameter clamp = new global::UnityEngine.Rendering.MinFloatParameter(65472f, 0f);

		[global::UnityEngine.TooltipAttribute("Use the color picker to select a color for the Bloom effect to tint to.")]
		public global::UnityEngine.Rendering.ColorParameter tint = new global::UnityEngine.Rendering.ColorParameter(new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		}, hdr: false, showAlpha: false, showEyeDropper: true);

		[global::UnityEngine.TooltipAttribute("Use bicubic sampling instead of bilinear sampling for the upsampling passes. This is slightly more expensive but helps getting smoother visuals.")]
		public global::UnityEngine.Rendering.BoolParameter highQualityFiltering = new global::UnityEngine.Rendering.BoolParameter(value: false);

		[global::UnityEngine.TooltipAttribute("The starting resolution that this effect begins processing.")]
		[global::UnityEngine.Rendering.AdditionalPropertyAttribute]
		public DownscaleParameter downscale = new DownscaleParameter(BloomDownscaleMode.Half);

		[global::UnityEngine.TooltipAttribute("The maximum number of iterations in the effect processing sequence.")]
		[global::UnityEngine.Rendering.AdditionalPropertyAttribute]
		public global::UnityEngine.Rendering.ClampedIntParameter maxIterations = new global::UnityEngine.Rendering.ClampedIntParameter(6, 2, 8);

		[global::UnityEngine.HeaderAttribute("Lens Dirt")]
		[global::UnityEngine.TooltipAttribute("Dirtiness texture to add smudges or dust to the bloom effect.")]
		public global::UnityEngine.Rendering.TextureParameter dirtTexture = new global::UnityEngine.Rendering.TextureParameter(null);

		[global::UnityEngine.TooltipAttribute("Amount of dirtiness.")]
		public global::UnityEngine.Rendering.MinFloatParameter dirtIntensity = new global::UnityEngine.Rendering.MinFloatParameter(0f, 0f);

		public bool IsActive()
		{
			return intensity.value > 0f;
		}

		public bool IsTileCompatible()
		{
			return false;
		}
	}
}
