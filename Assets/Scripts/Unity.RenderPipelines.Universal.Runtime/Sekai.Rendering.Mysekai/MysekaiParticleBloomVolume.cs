using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Mysekai/Bloom (Mysekai)")]
	public sealed class MysekaiParticleBloomVolume : global::UnityEngine.Rendering.VolumeComponent, global::UnityEngine.Rendering.Universal.IPostProcessComponent
	{
		public enum QualityLevel
		{
			Low,
			Middle,
			High
		}

		[global::System.SerializableAttribute]
		public class QualityLevelParameter : global::UnityEngine.Rendering.VolumeParameter<global::Sekai.Rendering.Mysekai.MysekaiParticleBloomVolume.QualityLevel>
		{
			public QualityLevelParameter(QualityLevel value, bool overrideState = false)
				: base(value, overrideState)
			{
			}
		}

		public const int BLOOM_MAX_ITERATION = 8;

		[global::UnityEngine.HeaderAttribute("Bright Bloom")]
		public global::UnityEngine.Rendering.BoolParameter brightEnable = new global::UnityEngine.Rendering.BoolParameter(value: false);

		[global::UnityEngine.TooltipAttribute("Filters out pixels under this level of brightness. Value is in gamma-space.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter threshold = new global::UnityEngine.Rendering.ClampedFloatParameter(0.9f, 0f, 1f);

		[global::UnityEngine.TooltipAttribute("Strength of the bloom filter.")]
		public global::UnityEngine.Rendering.MinFloatParameter intensity = new global::UnityEngine.Rendering.MinFloatParameter(0f, 0f);

		[global::UnityEngine.TooltipAttribute("Changes the extent of veiling effects.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter scatter = new global::UnityEngine.Rendering.ClampedFloatParameter(0.7f, 0f, 1f);

		[global::UnityEngine.TooltipAttribute("Global tint of the bloom filter.")]
		public global::UnityEngine.Rendering.ColorParameter tint = new global::UnityEngine.Rendering.ColorParameter(new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		}, hdr: false, showAlpha: false, showEyeDropper: true);

		[global::UnityEngine.TooltipAttribute("Clamps pixels to control the bloom amount.")]
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Rendering.MinFloatParameter clamp = new global::UnityEngine.Rendering.MinFloatParameter(65472f, 0f);

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.HeaderAttribute("Lens Dirt")]
		[global::UnityEngine.TooltipAttribute("Dirtiness texture to add smudges or dust to the bloom effect.")]
		public global::UnityEngine.Rendering.TextureParameter dirtTexture = new global::UnityEngine.Rendering.TextureParameter(null);

		[global::UnityEngine.TooltipAttribute("Amount of dirtiness.")]
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Rendering.MinFloatParameter dirtIntensity = new global::UnityEngine.Rendering.MinFloatParameter(0f, 0f);

		[global::UnityEngine.HeaderAttribute("Fixed Bloom Buffer Size")]
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Rendering.ClampedIntParameter fixedBufferHeight = new global::UnityEngine.Rendering.ClampedIntParameter(540, 135, 2160);

		[global::UnityEngine.HeaderAttribute("Use Area Override")]
		[global::UnityEngine.TooltipAttribute("Need [_BloomOverrideGBuffer] GBuffer")]
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Rendering.BoolParameter useAreaOverride = new global::UnityEngine.Rendering.BoolParameter(value: false);

		[global::UnityEngine.HeaderAttribute("OverLay Strength")]
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Rendering.ClampedFloatParameter overlayStrength = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, 0f, 1f);

		public QualityLevel QualityLevelValue => QualityLevel.Low;

		public int MaxIterationValue => 6;

		public MysekaiParticleBloomVolume()
		{
			displayName = "Bloom (Mysekai)";
		}

		public bool IsActive()
		{
			if (brightEnable.value)
			{
				return intensity.value > 0.001f;
			}
			return false;
		}

		public bool IsTileCompatible()
		{
			return false;
		}
	}
}
