using UnityEngine;

namespace Sekai.Core.Live.SekaiLensFlare
{
	public interface ISekaiLensFlareMesh
	{
		void ApplyCrossLightColor(global::UnityEngine.Color color);

		void ApplyCrossLightIntensity(float intensity);

		void ApplyLensGhostColor(global::UnityEngine.Color color);

		void ApplyLensGhostIntensity(float intensity);

		void ApplyLensGhostPosition(global::UnityEngine.Vector3 position);
	}
}
