using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.ObsoleteAttribute("This is obsolete, UnityEngine.Rendering.ShaderVariantLogLevel instead.", false)]
	public enum ShaderVariantLogLevel
	{
		Disabled,
		[global::UnityEngine.InspectorNameAttribute("Only URP Shaders")]
		OnlyUniversalRPShaders,
		[global::UnityEngine.InspectorNameAttribute("All Shaders")]
		AllShaders
	}
}
