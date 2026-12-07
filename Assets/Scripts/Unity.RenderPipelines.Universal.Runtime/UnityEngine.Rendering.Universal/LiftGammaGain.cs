using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenuForRenderPipeline("Post-processing/Lift, Gamma, Gain", new global::System.Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class LiftGammaGain : global::UnityEngine.Rendering.VolumeComponent, IPostProcessComponent
	{
		[global::UnityEngine.TooltipAttribute("Use this to control and apply a hue to the dark tones. This has a more exaggerated effect on shadows.")]
		public global::UnityEngine.Rendering.Vector4Parameter lift = new global::UnityEngine.Rendering.Vector4Parameter(new global::UnityEngine.Vector4
		{
			x = 1f,
			y = 1f,
			z = 1f
		});

		[global::UnityEngine.TooltipAttribute("Use this to control and apply a hue to the mid-range tones with a power function.")]
		public global::UnityEngine.Rendering.Vector4Parameter gamma = new global::UnityEngine.Rendering.Vector4Parameter(new global::UnityEngine.Vector4
		{
			x = 1f,
			y = 1f,
			z = 1f
		});

		[global::UnityEngine.TooltipAttribute("Use this to increase and apply a hue to the signal and make highlights brighter.")]
		public global::UnityEngine.Rendering.Vector4Parameter gain = new global::UnityEngine.Rendering.Vector4Parameter(new global::UnityEngine.Vector4
		{
			x = 1f,
			y = 1f,
			z = 1f
		});

		public bool IsActive()
		{
			if (!(lift != new global::UnityEngine.Vector4
			{
				x = 1f,
				y = 1f,
				z = 1f
			}))
			{
				if (gamma != new global::UnityEngine.Vector4
				{
					x = 1f,
					y = 1f,
					z = 1f
				})
				{
					return true;
				}
				return gain != new global::UnityEngine.Vector4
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
