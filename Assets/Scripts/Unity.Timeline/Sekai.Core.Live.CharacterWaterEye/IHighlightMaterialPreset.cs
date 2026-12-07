using UnityEngine;

namespace Sekai.Core.Live.CharacterWaterEye
{
	public interface IHighlightMaterialPreset
	{
		global::UnityEngine.Texture DistortionTex { get; }

		float DistortionTexTilingX { get; }

		float DistortionTexTilingY { get; }

		float DistortionScrollSpeed { get; }

		float DistortionScrollX { get; }

		float DistortionScrollY { get; }

		float DistortionFPS { get; }

		float DistortionIntensity { get; }

		float DistortionIntensityX { get; }

		float DistortionIntensityY { get; }

		float DistortionOffsetX { get; }

		float DistortionOffsetY { get; }
	}
}
