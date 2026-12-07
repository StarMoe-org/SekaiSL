using Sekai.Rendering;
using UnityEngine;

namespace Sekai
{
	public class AreaCameraPostParamater : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private bool UseBloom;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(1f, 8f)]
		private int iteration;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float threshold = 1f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float softThreshold = 1f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 10f)]
		private float intensity;

		[global::UnityEngine.SerializeField]
		private bool debug;

		[global::UnityEngine.SerializeField]
		private bool isUpSample;

		[global::UnityEngine.RangeAttribute(0f, 10f)]
		[global::UnityEngine.SerializeField]
		private float downSamplingDelta = 2f;

		[global::UnityEngine.RangeAttribute(0f, 10f)]
		[global::UnityEngine.SerializeField]
		private float brightnessIntensity = 4f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color bloomColor;

		[global::UnityEngine.SerializeField]
		private bool UseVignette;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		private float vignettePower;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float vignetteTop;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float vignetteBottom;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color vignetteColor;

		private void Start()
		{
			UpdateParam();
		}

		public void UpdateParam()
		{
			global::Sekai.Rendering.AreaPostProcessRenderPass.Param.ApplyEffect = 0;
			if (UseBloom)
			{
				global::Sekai.Rendering.AreaPostProcessRenderPass.Param.ApplyEffect |= 1;
				global::Sekai.Rendering.AreaPostProcessRenderPass.Param.Bloom.Color = bloomColor;
				global::Sekai.Rendering.AreaPostProcessRenderPass.BloomParam bloom = global::Sekai.Rendering.AreaPostProcessRenderPass.Param.Bloom;
				bloom.Iterations = iteration;
				float num = threshold;
				float num2 = softThreshold;
				bloom.Threshold = num;
				bloom.SoftThreshold = num2;
				bloom.Intensity = intensity;
				float num3 = downSamplingDelta;
				float num4 = brightnessIntensity;
				bloom.DownSamplingDelta = num3;
				bloom.BrightnessIntensity = num4;
				bloom.IsUpSampling = isUpSample;
			}
			if (UseVignette)
			{
				int applyEffect = global::Sekai.Rendering.AreaPostProcessRenderPass.Param.ApplyEffect;
				global::Sekai.Rendering.AreaPostProcessRenderPass.VignetteParam vignette = global::Sekai.Rendering.AreaPostProcessRenderPass.Param.Vignette;
				global::Sekai.Rendering.AreaPostProcessRenderPass.Param.ApplyEffect = applyEffect | 2;
				float power = vignettePower;
				float top = vignetteTop;
				vignette.Power = power;
				vignette.Top = top;
				vignette.Bottom = vignetteBottom;
				vignette.Color = vignetteColor;
			}
		}

		public AreaCameraPostParamater()
		{
			bloomColor.r = 0.95f;
			bloomColor.g = 1f;
			vignetteTop = 1f;
			vignetteBottom = 1f;
			vignetteColor.r = 0f;
			vignetteColor.g = 0f;
			iteration = 4;
			bloomColor.b = 0.73f;
			bloomColor.a = 1f;
			intensity = 2f;
			vignetteColor.b = 0f;
			vignetteColor.a = 1f;
		}
	}
}
