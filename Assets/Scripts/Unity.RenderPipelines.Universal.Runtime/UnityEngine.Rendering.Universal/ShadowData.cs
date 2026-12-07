using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	public struct ShadowData
	{
		public bool supportsMainLightShadows;

		internal bool mainLightShadowsEnabled;

		[global::System.ObsoleteAttribute("Obsolete, this feature was replaced by new 'ScreenSpaceShadows' renderer feature")]
		public bool requiresScreenSpaceShadowResolve;

		public int mainLightShadowmapWidth;

		public int mainLightShadowmapHeight;

		public int mainLightShadowCascadesCount;

		public global::UnityEngine.Vector3 mainLightShadowCascadesSplit;

		public float mainLightShadowCascadeBorder;

		public bool supportsAdditionalLightShadows;

		internal bool additionalLightShadowsEnabled;

		public int additionalLightsShadowmapWidth;

		public int additionalLightsShadowmapHeight;

		public bool supportsSoftShadows;

		public int shadowmapDepthBufferBits;

		public global::System.Collections.Generic.List<global::UnityEngine.Vector4> bias;

		public global::System.Collections.Generic.List<int> resolution;

		internal bool isKeywordAdditionalLightShadowsEnabled;

		internal bool isKeywordSoftShadowsEnabled;
	}
}
