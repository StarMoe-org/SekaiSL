using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenuForRenderPipeline("Post-processing/White Balance", new global::System.Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class WhiteBalance : global::UnityEngine.Rendering.VolumeComponent, IPostProcessComponent
	{
		[global::UnityEngine.TooltipAttribute("Sets the white balance to a custom color temperature.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter temperature = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -100f, 100f);

		[global::UnityEngine.TooltipAttribute("Sets the white balance to compensate for a green or magenta tint.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter tint = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -100f, 100f);

		public bool IsActive()
		{
			if (temperature.value == 0f)
			{
				return tint.value != 0f;
			}
			return true;
		}

		public bool IsTileCompatible()
		{
			return true;
		}
	}
}
