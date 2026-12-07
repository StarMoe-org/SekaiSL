namespace Sekai.Rendering.Mysekai
{
	public class DepthOfFieldOverrideData
	{
		public bool IsActive;

		public float Indensity = 1f;

		public float FocusNearEndDistance = 5f;

		public float FocusFarStartDistance = 7.5f;

		public float FocusNearFallOff = 2f;

		public float FocusFarFallOff = 2f;

		public float BokehRadius = 2f;

		public bool IsShowCoC;
	}
}
