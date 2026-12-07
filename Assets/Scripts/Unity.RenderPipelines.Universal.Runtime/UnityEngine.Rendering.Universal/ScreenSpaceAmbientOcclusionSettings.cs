using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	internal class ScreenSpaceAmbientOcclusionSettings
	{
		internal enum DepthSource
		{
			Depth,
			DepthNormals
		}

		internal enum NormalQuality
		{
			Low,
			Medium,
			High
		}

		internal enum AOSampleOption
		{
			High,
			Medium,
			Low
		}

		internal enum AOMethodOptions
		{
			BlueNoise,
			InterleavedGradient
		}

		internal enum BlurQualityOptions
		{
			High,
			Medium,
			Low
		}

		[global::UnityEngine.SerializeField]
		internal AOMethodOptions AOMethod;

		[global::UnityEngine.SerializeField]
		internal bool Downsample;

		[global::UnityEngine.SerializeField]
		internal bool AfterOpaque;

		[global::UnityEngine.SerializeField]
		internal DepthSource Source = DepthSource.DepthNormals;

		[global::UnityEngine.SerializeField]
		internal NormalQuality NormalSamples = NormalQuality.Medium;

		[global::UnityEngine.SerializeField]
		internal float Intensity = 3f;

		[global::UnityEngine.SerializeField]
		internal float DirectLightingStrength = 0.25f;

		[global::UnityEngine.SerializeField]
		internal float Radius = 0.035f;

		[global::UnityEngine.SerializeField]
		internal AOSampleOption Samples = AOSampleOption.Medium;

		[global::UnityEngine.SerializeField]
		internal BlurQualityOptions BlurQuality;

		[global::UnityEngine.SerializeField]
		internal float Falloff = 100f;

		[global::UnityEngine.SerializeField]
		internal int SampleCount = -1;
	}
}
