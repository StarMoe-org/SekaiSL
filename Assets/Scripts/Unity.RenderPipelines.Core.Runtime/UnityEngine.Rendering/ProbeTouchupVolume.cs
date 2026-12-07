namespace UnityEngine.Rendering
{
	[global::UnityEngine.AddComponentMenu("Rendering/Probe Volume Touchup")]
	[global::UnityEngine.ExecuteAlways]
	public class ProbeTouchupVolume : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.RangeAttribute(0.0001f, 2f)]
		public float intensityScale = 1f;

		public bool invalidateProbes;

		public bool overrideDilationThreshold;

		[global::UnityEngine.RangeAttribute(0f, 0.99f)]
		public float overriddenDilationThreshold = 0.75f;

		public global::UnityEngine.Vector3 size;

		public ProbeTouchupVolume()
		{
			size.x = 1f;
			size.y = 1f;
			size.z = 1f;
		}
	}
}
