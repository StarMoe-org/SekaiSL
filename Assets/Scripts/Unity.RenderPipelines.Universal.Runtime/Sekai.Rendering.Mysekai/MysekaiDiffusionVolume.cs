using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Mysekai/Diffusion (Mysekai)")]
	public class MysekaiDiffusionVolume : global::UnityEngine.Rendering.VolumeComponent, global::UnityEngine.Rendering.Universal.IPostProcessComponent
	{
		public const int MAX_ITERATION = 8;

		public global::UnityEngine.Rendering.ClampedFloatParameter intensity = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, 0f, 1f);

		public global::UnityEngine.Rendering.ClampedFloatParameter scatter = new global::UnityEngine.Rendering.ClampedFloatParameter(0.7f, 0f, 1f);

		public global::UnityEngine.Rendering.ClampedFloatParameter contrast = new global::UnityEngine.Rendering.ClampedFloatParameter(1f, 0f, 10f);

		public DiffusionBlendModeParameter blendMode = new DiffusionBlendModeParameter(DiffusionBlendMode.HardLight);

		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Rendering.ClampedIntParameter maxIterations = new global::UnityEngine.Rendering.ClampedIntParameter(5, 2, 8);

		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Rendering.MinIntParameter bufferHeight = new global::UnityEngine.Rendering.MinIntParameter(540, 32);

		public MysekaiDiffusionVolume()
		{
			displayName = "Diffusion (Mysekai)";
		}

		public bool IsActive()
		{
			if (intensity.value > 0f)
			{
				return scatter.value > 0f;
			}
			return false;
		}

		public bool IsTileCompatible()
		{
			return false;
		}
	}
}
