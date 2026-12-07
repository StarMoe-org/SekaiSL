namespace UnityEngine.Rendering.Universal
{
	public static class ShaderInput
	{
		[global::UnityEngine.Rendering.GenerateHLSL(global::UnityEngine.Rendering.PackingRules.Exact, false, false, false, 1, false, false, false, -1, "./Packages/sekai_urp/ShaderLibrary/ShaderTypes.cs")]
		public struct LightData
		{
			public global::UnityEngine.Vector4 position;

			public global::UnityEngine.Vector4 color;

			public global::UnityEngine.Vector4 attenuation;

			public global::UnityEngine.Vector4 spotDirection;

			public global::UnityEngine.Vector4 occlusionProbeChannels;

			public uint layerMask;
		}
	}
}
