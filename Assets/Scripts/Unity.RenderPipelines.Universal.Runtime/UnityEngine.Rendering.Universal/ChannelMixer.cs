using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenuForRenderPipeline("Post-processing/Channel Mixer", new global::System.Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class ChannelMixer : global::UnityEngine.Rendering.VolumeComponent, IPostProcessComponent
	{
		[global::UnityEngine.TooltipAttribute("Modify influence of the red channel in the overall mix.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter redOutRedIn = new global::UnityEngine.Rendering.ClampedFloatParameter(100f, -200f, 200f);

		[global::UnityEngine.TooltipAttribute("Modify influence of the green channel in the overall mix.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter redOutGreenIn = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -200f, 200f);

		[global::UnityEngine.TooltipAttribute("Modify influence of the blue channel in the overall mix.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter redOutBlueIn = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -200f, 200f);

		[global::UnityEngine.TooltipAttribute("Modify influence of the red channel in the overall mix.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter greenOutRedIn = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -200f, 200f);

		[global::UnityEngine.TooltipAttribute("Modify influence of the green channel in the overall mix.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter greenOutGreenIn = new global::UnityEngine.Rendering.ClampedFloatParameter(100f, -200f, 200f);

		[global::UnityEngine.TooltipAttribute("Modify influence of the blue channel in the overall mix.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter greenOutBlueIn = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -200f, 200f);

		[global::UnityEngine.TooltipAttribute("Modify influence of the red channel in the overall mix.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter blueOutRedIn = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -200f, 200f);

		[global::UnityEngine.TooltipAttribute("Modify influence of the green channel in the overall mix.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter blueOutGreenIn = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -200f, 200f);

		[global::UnityEngine.TooltipAttribute("Modify influence of the blue channel in the overall mix.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter blueOutBlueIn = new global::UnityEngine.Rendering.ClampedFloatParameter(100f, -200f, 200f);

		public bool IsActive()
		{
			if (redOutRedIn.value == 100f && redOutGreenIn.value == 0f && redOutBlueIn.value == 0f && greenOutRedIn.value == 0f && greenOutGreenIn.value == 100f && greenOutBlueIn.value == 0f && blueOutRedIn.value == 0f && blueOutGreenIn.value == 0f)
			{
				return blueOutBlueIn.value != 100f;
			}
			return true;
		}

		public bool IsTileCompatible()
		{
			return true;
		}
	}
}
