namespace Sekai.Rendering
{
	public class SekaiUIBlurParameter
	{
		public bool IsActive { get; set; }

		public float CaptureResolutionScale { get; set; } = 0.5f;

		public float BlurSamplingDistance { get; set; } = 3f;

		public SekaiUIBlurParameter()
		{
		}

		public SekaiUIBlurParameter(SekaiUIEffectParameter parameter)
		{
			CaptureResolutionScale = parameter.CaptureResolutionScale;
			BlurSamplingDistance = parameter.BlurSamplingDistance;
		}
	}
}
