namespace UnityEngine.Rendering.Universal
{
	internal enum DecalTechniqueOption
	{
		[global::UnityEngine.TooltipAttribute("Automatically selects technique based on build platform.")]
		Automatic,
		[global::UnityEngine.TooltipAttribute("Renders decals into DBuffer and then applied during opaque rendering. Requires DepthNormal prepass which makes not viable solution for the tile based renderers common on mobile.")]
		[global::UnityEngine.InspectorNameAttribute("DBuffer")]
		DBuffer,
		[global::UnityEngine.TooltipAttribute("Renders decals after opaque objects with normal reconstructed from depth. The decals are simply rendered as mesh on top of opaque ones, as result does not support blending per single surface data (etc. normal blending only).")]
		ScreenSpace
	}
}
