using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal interface ILight2DCullResult
	{
		global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Light2D> visibleLights { get; }

		global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D> visibleShadows { get; }

		LightStats GetLightStatsByLayer(int layer);

		bool IsSceneLit();
	}
}
