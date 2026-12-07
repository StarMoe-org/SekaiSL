using UnityEngine;

namespace Sekai.Rendering.FlipBookProjector
{
	public static class SekaiGlobalFlipBookProjection
	{
		private static class ShaderPropertyId
		{
			public static readonly int FlipBookCenterPosition = global::UnityEngine.Shader.PropertyToID("_FlipBookCenterPosition");

			public static readonly int FlipBookOpacity = global::UnityEngine.Shader.PropertyToID("_FlipBookOpacity");

			public static readonly int FlipBookFadeRadius = global::UnityEngine.Shader.PropertyToID("_FlipBookFadeRadius");

			public static readonly int FlipBookFadeFallOff = global::UnityEngine.Shader.PropertyToID("_FlipBookFadeFallOff");

			public static readonly int FlipBookTex = global::UnityEngine.Shader.PropertyToID("_FlipBookTex");

			public static readonly int FlipBookFrameCountX = global::UnityEngine.Shader.PropertyToID("_FlipBookFrameCountX");

			public static readonly int FlipBookFrameCountY = global::UnityEngine.Shader.PropertyToID("_FlipBookFrameCountY");

			public static readonly int FlipBookFPS = global::UnityEngine.Shader.PropertyToID("_FlipBookFPS");

			public static readonly int FlipBookColor_Stage = global::UnityEngine.Shader.PropertyToID("_FlipBookColor_Stage");

			public static readonly int FlipBookColor_Character = global::UnityEngine.Shader.PropertyToID("_FlipBookColor_Character");

			public static readonly int FlipBookScale_Stage = global::UnityEngine.Shader.PropertyToID("_FlipBookScale_Stage");

			public static readonly int FlipBookScale_Character = global::UnityEngine.Shader.PropertyToID("_FlipBookScale_Character");

			public static readonly int FlipBookUVScroll_Stage = global::UnityEngine.Shader.PropertyToID("_FlipBookUVScroll_Stage");

			public static readonly int FlipBookUVScroll_Character = global::UnityEngine.Shader.PropertyToID("_FlipBookUVScroll_Character");

			public static readonly int FlipBookMaskThreshold_Stage = global::UnityEngine.Shader.PropertyToID("_FlipBookMaskThreshold_Stage");

			public static readonly int FlipBookMaskThreshold_Character = global::UnityEngine.Shader.PropertyToID("_FlipBookMaskThreshold_Character");

			public static readonly int FlipBookMaskFallOff_Stage = global::UnityEngine.Shader.PropertyToID("_FlipBookMaskFallOff_Stage");

			public static readonly int FlipBookMaskFallOff_Character = global::UnityEngine.Shader.PropertyToID("_FlipBookMaskFallOff_Character");

			public static readonly int FlipBookUpperDotMaskOpacity_Stage = global::UnityEngine.Shader.PropertyToID("_FlipBookUpperDotMaskOpacity_Stage");

			public static readonly int FlipBookUpperDotMaskOpacity_Character = global::UnityEngine.Shader.PropertyToID("_FlipBookUpperDotMaskOpacity_Character");

			public static readonly int FlipBookLowerDotMaskOpacity_Stage = global::UnityEngine.Shader.PropertyToID("_FlipBookLowerDotMaskOpacity_Stage");

			public static readonly int FlipBookLowerDotMaskOpacity_Character = global::UnityEngine.Shader.PropertyToID("_FlipBookLowerDotMaskOpacity_Character");
		}

		public static void Set(ISekaiGlobalFlipBookProjectorData projectorData)
		{
			if (projectorData != null)
			{
				int flipBookCenterPosition = ShaderPropertyId.FlipBookCenterPosition;
				global::UnityEngine.Vector3 centerPosition = projectorData.CenterPosition;
				global::UnityEngine.Shader.SetGlobalVector(flipBookCenterPosition, new global::UnityEngine.Vector4
				{
					x = centerPosition.x,
					y = centerPosition.y,
					z = centerPosition.z
				});
				global::UnityEngine.Shader.SetGlobalTexture(ShaderPropertyId.FlipBookTex, projectorData.FlipBookTex);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookFrameCountX, projectorData.FlipBookFrameCountX);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookFrameCountY, projectorData.FlipBookFrameCountY);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookFPS, projectorData.FlipBookFPS);
				global::UnityEngine.Shader.SetGlobalColor(ShaderPropertyId.FlipBookColor_Character, projectorData.FlipBookColor_Character);
				global::UnityEngine.Shader.SetGlobalColor(ShaderPropertyId.FlipBookColor_Stage, projectorData.FlipBookColor_Stage);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookOpacity, projectorData.FlipBookOpacity);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookFadeRadius, projectorData.FlipBookFadeRadius);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookFadeFallOff, projectorData.FlipBookFadeFallOff);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookScale_Stage, projectorData.FlipBookScale_Stage);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookScale_Character, projectorData.FlipBookScale_Character);
				int flipBookUVScroll_Stage = ShaderPropertyId.FlipBookUVScroll_Stage;
				global::UnityEngine.Vector2 flipBookUVScroll = projectorData.FlipBookUVScroll;
				float scrollSpeed_Stage = projectorData.ScrollSpeed_Stage;
				global::UnityEngine.Shader.SetGlobalVector(flipBookUVScroll_Stage, new global::UnityEngine.Vector4
				{
					x = flipBookUVScroll.x * scrollSpeed_Stage,
					y = flipBookUVScroll.y * scrollSpeed_Stage
				});
				int flipBookUVScroll_Character = ShaderPropertyId.FlipBookUVScroll_Character;
				global::UnityEngine.Vector2 flipBookUVScroll2 = projectorData.FlipBookUVScroll;
				float srollSpeed_Character = projectorData.SrollSpeed_Character;
				global::UnityEngine.Shader.SetGlobalVector(flipBookUVScroll_Character, new global::UnityEngine.Vector4
				{
					x = flipBookUVScroll2.x * srollSpeed_Character,
					y = flipBookUVScroll2.y * srollSpeed_Character
				});
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookMaskThreshold_Stage, projectorData.FlipBookMaskThreshold_Stage);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookMaskThreshold_Character, projectorData.FlipBookMaskThreshold_Character);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookMaskFallOff_Character, projectorData.FlipBookMaskFallOff_Character);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookMaskFallOff_Stage, projectorData.FlipBookMaskFallOff_Stage);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookUpperDotMaskOpacity_Character, projectorData.FlipBookUpperDotMaskOpacity_Character);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookLowerDotMaskOpacity_Character, projectorData.FlipBookLowerDotMaskOpacity_Character);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookUpperDotMaskOpacity_Stage, projectorData.FlipBookUpperDotMaskOpacity_Stage);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.FlipBookLowerDotMaskOpacity_Stage, projectorData.FlipBookLowerDotMaskOpacity_Stage);
			}
			else
			{
				global::UnityEngine.Debug.LogWarning("projectorData is null");
			}
		}
	}
}
