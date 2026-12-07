using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenuForRenderPipeline("Post-processing/Split Toning", new global::System.Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class SplitToning : global::UnityEngine.Rendering.VolumeComponent, IPostProcessComponent
	{
		[global::UnityEngine.TooltipAttribute("The color to use for shadows.")]
		public global::UnityEngine.Rendering.ColorParameter shadows = new global::UnityEngine.Rendering.ColorParameter(new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		}, hdr: false, showAlpha: false, showEyeDropper: true);

		[global::UnityEngine.TooltipAttribute("The color to use for highlights.")]
		public global::UnityEngine.Rendering.ColorParameter highlights = new global::UnityEngine.Rendering.ColorParameter(new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		}, hdr: false, showAlpha: false, showEyeDropper: true);

		[global::UnityEngine.TooltipAttribute("Balance between the colors in the highlights and shadows.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter balance = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -100f, 100f);

		public bool IsActive()
		{
			if (shadows != new global::UnityEngine.Color
			{
				r = 0.5f,
				g = 0.5f,
				b = 0.5f,
				a = 1f
			})
			{
				return true;
			}
			return highlights != new global::UnityEngine.Color
			{
				r = 0.5f,
				g = 0.5f,
				b = 0.5f,
				a = 1f
			};
		}

		public bool IsTileCompatible()
		{
			return true;
		}
	}
}
