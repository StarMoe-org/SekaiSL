using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenuForRenderPipeline("Post-processing/Panini Projection", new global::System.Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class PaniniProjection : global::UnityEngine.Rendering.VolumeComponent, IPostProcessComponent
	{
		[global::UnityEngine.TooltipAttribute("Panini projection distance.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter distance = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, 0f, 1f);

		[global::UnityEngine.TooltipAttribute("Panini projection crop to fit.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter cropToFit = new global::UnityEngine.Rendering.ClampedFloatParameter(1f, 0f, 1f);

		public bool IsActive()
		{
			return distance.value > 0f;
		}

		public bool IsTileCompatible()
		{
			return false;
		}
	}
}
