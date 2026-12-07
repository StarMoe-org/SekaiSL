namespace UnityEngine.Rendering
{
	public enum ShaderVariantLogLevel
	{
		[global::UnityEngine.TooltipAttribute("No shader variants are logged")]
		Disabled,
		[global::UnityEngine.TooltipAttribute("Only shaders that are compatible with SRPs (e.g., URP, HDRP) are logged")]
		OnlySRPShaders,
		[global::UnityEngine.TooltipAttribute("All shader variants are logged")]
		AllShaders
	}
}
