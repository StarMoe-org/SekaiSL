using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenuForRenderPipeline("Post-processing/Lens Distortion", new global::System.Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class LensDistortion : global::UnityEngine.Rendering.VolumeComponent, IPostProcessComponent
	{
		[global::UnityEngine.TooltipAttribute("Total distortion amount.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter intensity = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -1f, 1f);

		[global::UnityEngine.TooltipAttribute("Intensity multiplier on X axis. Set it to 0 to disable distortion on this axis.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter xMultiplier = new global::UnityEngine.Rendering.ClampedFloatParameter(1f, 0f, 1f);

		[global::UnityEngine.TooltipAttribute("Intensity multiplier on Y axis. Set it to 0 to disable distortion on this axis.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter yMultiplier = new global::UnityEngine.Rendering.ClampedFloatParameter(1f, 0f, 1f);

		[global::UnityEngine.TooltipAttribute("Distortion center point. 0.5,0.5 is center of the screen")]
		public global::UnityEngine.Rendering.Vector2Parameter center = new global::UnityEngine.Rendering.Vector2Parameter(new global::UnityEngine.Vector2
		{
			x = 0.5f,
			y = 0.5f
		});

		[global::UnityEngine.TooltipAttribute("Controls global screen scaling for the distortion effect. Use this to hide screen borders when using high \"Intensity.\"")]
		public global::UnityEngine.Rendering.ClampedFloatParameter scale = new global::UnityEngine.Rendering.ClampedFloatParameter(1f, 0.01f, 5f);

		public bool IsActive()
		{
			float value = intensity.value;
			if (value == 0f)
			{
				return false;
			}
			float num = value;
			float num2 = 0f;
			if (!(num >= num2) & !(num <= num2))
			{
				return false;
			}
			if (xMultiplier.value > 0f)
			{
				return true;
			}
			return yMultiplier.value > 0f;
		}

		public bool IsTileCompatible()
		{
			return false;
		}
	}
}
