using UnityEngine;

namespace Sekai.Rendering
{
	public interface IHeightFogController
	{
		void UpdateIntensity(float fogIntensity);

		void UpdateAxis(HeightFogEnums.FogAxisMode fogAxis);

		void UpdateMultiplyDistanceAndHeight(HeightFogEnums.FogLayersMode layerMode);

		void UpdateLightParams(float directionalIntensity);

		void UpdateDistanceParams(global::UnityEngine.Color distanceColorStart, global::UnityEngine.Color distanceColorEnd, float distanceColorDuo, float distanceStart, float distanceEnd);

		void UpdateHeightParams(float heightStart, float heightEnd, float farDistanceHeight, float farDistanceOffset);

		void UpdateTime(float time);

		bool UseDirectParams();
	}
}
