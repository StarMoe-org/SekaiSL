namespace UnityEngine.Rendering.Universal
{
	[global::UnityEngine.Rendering.GenerateHLSL(global::UnityEngine.Rendering.PackingRules.Exact, true, false, false, 1, false, false, false, -1, "./Packages/sekai_urp/ShaderLibrary/Debug/DebugViewEnums.cs")]
	public enum DebugValidationMode
	{
		None,
		[global::UnityEngine.InspectorNameAttribute("Highlight NaN, Inf and Negative Values")]
		HighlightNanInfNegative,
		[global::UnityEngine.InspectorNameAttribute("Highlight Values Outside Range")]
		HighlightOutsideOfRange
	}
}
