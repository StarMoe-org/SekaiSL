using UnityEngine;

namespace Sekai.Rendering.FlipBookProjector
{
	public interface ISekaiGlobalFlipBookProjectorData
	{
		global::UnityEngine.Vector3 CenterPosition { get; }

		float FlipBookOpacity { get; }

		float FlipBookFadeRadius { get; }

		float FlipBookFadeFallOff { get; }

		global::UnityEngine.Texture FlipBookTex { get; }

		int FlipBookFrameCountX { get; }

		int FlipBookFrameCountY { get; }

		float FlipBookFPS { get; }

		global::UnityEngine.Color FlipBookColor_Stage { get; }

		global::UnityEngine.Color FlipBookColor_Character { get; }

		float FlipBookScale_Stage { get; }

		float FlipBookScale_Character { get; }

		global::UnityEngine.Vector2 FlipBookUVScroll { get; }

		float FlipBookMaskThreshold_Stage { get; }

		float FlipBookMaskThreshold_Character { get; }

		float FlipBookMaskFallOff_Stage { get; }

		float FlipBookMaskFallOff_Character { get; }

		float FlipBookUpperDotMaskOpacity_Stage { get; }

		float FlipBookUpperDotMaskOpacity_Character { get; }

		float FlipBookLowerDotMaskOpacity_Stage { get; }

		float FlipBookLowerDotMaskOpacity_Character { get; }

		float ScrollSpeed_Stage { get; }

		float SrollSpeed_Character { get; }
	}
}
