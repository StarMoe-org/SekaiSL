namespace UnityEngine.Rendering.Universal
{
	internal enum DecalSurfaceData
	{
		[global::UnityEngine.TooltipAttribute("Decals will affect only base color and emission.")]
		Albedo,
		[global::UnityEngine.TooltipAttribute("Decals will affect only base color, normal and emission.")]
		AlbedoNormal,
		[global::UnityEngine.TooltipAttribute("Decals will affect base color, normal, metallic, ambient occlusion, smoothness and emission.")]
		AlbedoNormalMAOS
	}
}
