using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenuForRenderPipeline("Post-processing/Film Grain", new global::System.Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class FilmGrain : global::UnityEngine.Rendering.VolumeComponent, IPostProcessComponent
	{
		[global::UnityEngine.TooltipAttribute("The type of grain to use. You can select a preset or provide your own texture by selecting Custom.")]
		public FilmGrainLookupParameter type = new FilmGrainLookupParameter(FilmGrainLookup.Thin1);

		[global::UnityEngine.TooltipAttribute("Use the slider to set the strength of the Film Grain effect.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter intensity = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, 0f, 1f);

		[global::UnityEngine.TooltipAttribute("Controls the noisiness response curve based on scene luminance. Higher values mean less noise in light areas.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter response = new global::UnityEngine.Rendering.ClampedFloatParameter(0.8f, 0f, 1f);

		[global::UnityEngine.TooltipAttribute("A tileable texture to use for the grain. The neutral value is 0.5 where no grain is applied.")]
		public global::UnityEngine.Rendering.NoInterpTextureParameter texture = new global::UnityEngine.Rendering.NoInterpTextureParameter(null);

		public bool IsActive()
		{
			if (intensity.value > 0f)
			{
				if (type.value == FilmGrainLookup.Custom)
				{
					return texture.value != null;
				}
				return true;
			}
			return false;
		}

		public bool IsTileCompatible()
		{
			return true;
		}
	}
}
