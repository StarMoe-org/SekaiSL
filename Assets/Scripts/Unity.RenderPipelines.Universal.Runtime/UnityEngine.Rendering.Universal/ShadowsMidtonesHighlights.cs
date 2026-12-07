using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenuForRenderPipeline("Post-processing/Shadows, Midtones, Highlights", new global::System.Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class ShadowsMidtonesHighlights : global::UnityEngine.Rendering.VolumeComponent, IPostProcessComponent
	{
		[global::UnityEngine.TooltipAttribute("Use this to control and apply a hue to the shadows.")]
		public global::UnityEngine.Rendering.Vector4Parameter shadows = new global::UnityEngine.Rendering.Vector4Parameter(new global::UnityEngine.Vector4
		{
			x = 1f,
			y = 1f,
			z = 1f
		});

		[global::UnityEngine.TooltipAttribute("Use this to control and apply a hue to the midtones.")]
		public global::UnityEngine.Rendering.Vector4Parameter midtones = new global::UnityEngine.Rendering.Vector4Parameter(new global::UnityEngine.Vector4
		{
			x = 1f,
			y = 1f,
			z = 1f
		});

		[global::UnityEngine.TooltipAttribute("Use this to control and apply a hue to the highlights.")]
		public global::UnityEngine.Rendering.Vector4Parameter highlights = new global::UnityEngine.Rendering.Vector4Parameter(new global::UnityEngine.Vector4
		{
			x = 1f,
			y = 1f,
			z = 1f
		});

		[global::UnityEngine.TooltipAttribute("Start point of the transition between shadows and midtones.")]
		[global::UnityEngine.HeaderAttribute("Shadow Limits")]
		public global::UnityEngine.Rendering.MinFloatParameter shadowsStart = new global::UnityEngine.Rendering.MinFloatParameter(0f, 0f);

		[global::UnityEngine.TooltipAttribute("End point of the transition between shadows and midtones.")]
		public global::UnityEngine.Rendering.MinFloatParameter shadowsEnd = new global::UnityEngine.Rendering.MinFloatParameter(0.3f, 0f);

		[global::UnityEngine.HeaderAttribute("Highlight Limits")]
		[global::UnityEngine.TooltipAttribute("Start point of the transition between midtones and highlights.")]
		public global::UnityEngine.Rendering.MinFloatParameter highlightsStart = new global::UnityEngine.Rendering.MinFloatParameter(0.55f, 0f);

		[global::UnityEngine.TooltipAttribute("End point of the transition between midtones and highlights.")]
		public global::UnityEngine.Rendering.MinFloatParameter highlightsEnd = new global::UnityEngine.Rendering.MinFloatParameter(1f, 0f);

		public bool IsActive()
		{
			if (!(shadows != new global::UnityEngine.Vector4
			{
				x = 1f,
				y = 1f,
				z = 1f
			}))
			{
				if (midtones != new global::UnityEngine.Vector4
				{
					x = 1f,
					y = 1f,
					z = 1f
				})
				{
					return true;
				}
				return highlights != new global::UnityEngine.Vector4
				{
					x = 1f,
					y = 1f,
					z = 1f
				};
			}
			return true;
		}

		public bool IsTileCompatible()
		{
			return true;
		}
	}
}
