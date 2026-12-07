using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenuForRenderPipeline("Post-processing/Chromatic Aberration", new global::System.Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class ChromaticAberration : global::UnityEngine.Rendering.VolumeComponent, IPostProcessComponent
	{
		[global::UnityEngine.TooltipAttribute("Use the slider to set the strength of the Chromatic Aberration effect.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter intensity = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, 0f, 1f);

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
