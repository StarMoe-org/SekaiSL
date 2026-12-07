namespace UnityEngine.Rendering.Universal
{
	public enum UpscalingFilterSelection
	{
		[global::UnityEngine.InspectorNameAttribute("Automatic")]
		[global::UnityEngine.TooltipAttribute("Unity selects a filtering option automatically based on the Render Scale value and the current screen resolution.")]
		Auto,
		[global::UnityEngine.InspectorNameAttribute("Bilinear")]
		Linear,
		[global::UnityEngine.InspectorNameAttribute("Nearest-Neighbor")]
		Point,
		[global::UnityEngine.TooltipAttribute("If the target device does not support Unity shader model 4.5, Unity falls back to the Automatic option.")]
		[global::UnityEngine.InspectorNameAttribute("FidelityFX Super Resolution 1.0")]
		FSR
	}
}
