using Unity.Collections;

namespace UnityEngine.Rendering.Universal
{
	public struct LightData
	{
		public int mainLightIndex;

		public int additionalLightsCount;

		public int maxPerObjectAdditionalLightsCount;

		public global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleLight> visibleLights;

		public bool shadeAdditionalLightsPerVertex;

		public bool supportsMixedLighting;

		public bool reflectionProbeBoxProjection;

		public bool reflectionProbeBlending;

		public bool supportsLightLayers;

		public bool supportsAdditionalLights;
	}
}
