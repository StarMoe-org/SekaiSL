using System;

namespace UnityEngine.Rendering.Universal
{
	[global::UnityEngine.Rendering.GenerateHLSL(global::UnityEngine.Rendering.PackingRules.Exact, true, false, false, 1, false, false, false, -1, "./Packages/sekai_urp/ShaderLibrary/Debug/DebugViewEnums.cs")]
	[global::System.FlagsAttribute]
	public enum DebugLightingFeatureFlags
	{
		None = 0,
		GlobalIllumination = 1,
		MainLight = 2,
		AdditionalLights = 4,
		VertexLighting = 8,
		Emission = 0x10,
		AmbientOcclusion = 0x20
	}
}
