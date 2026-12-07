using Sekai.Rendering.FlipBookProjector;
using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteAlways]
	public class SekaiGlobalFlipBookProjector : global::UnityEngine.MonoBehaviour, global::Sekai.Rendering.FlipBookProjector.ISekaiGlobalFlipBookProjectorData
	{
		private static class ShaderPropertyId
		{
			public static readonly int Time = global::UnityEngine.Shader.PropertyToID("_GlobalFlipBookTime");
		}

		private const string ShaderKeyword = "_USE_OVERLAY_FLIPBOOK";

		private const string GROUP_COMMON = "■ 1. 全体設定";

		private const string GROUP_STAGE = "■ 2. ステージ設定";

		private const string GROUP_CHARACTER = "■ 3. スキャラクター設定";

		private static global::UnityEngine.Vector3 _centerPosition = global::UnityEngine.Vector3.zero;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("■ 1. 全体設定")]
		private global::UnityEngine.Texture2D texture;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("■ 1. 全体設定")]
		private float fps = 15f;

		[global::UnityEngine.HeaderAttribute("■ 1. 全体設定")]
		[global::UnityEngine.SerializeField]
		private int frameCountX = 6;

		[global::UnityEngine.HeaderAttribute("■ 1. 全体設定")]
		[global::UnityEngine.SerializeField]
		private int frameCountY = 6;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.HeaderAttribute("不透明度")]
		[global::UnityEngine.HeaderAttribute("■ 1. 全体設定")]
		[global::UnityEngine.SerializeField]
		private float opacity;

		[global::UnityEngine.HeaderAttribute("■ 1. 全体設定")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("距離フェード 半径")]
		private float fadeRadius;

		[global::UnityEngine.HeaderAttribute("■ 1. 全体設定")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("距離フェード なめらかさ")]
		private float fadeFallOff;

		[global::UnityEngine.HeaderAttribute("■ 1. 全体設定")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("UVスクロール")]
		private global::UnityEngine.Vector2 uvScroll;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("■ 2. ステージ設定")]
		[global::UnityEngine.HeaderAttribute("カラー (ステージ)")]
		private global::UnityEngine.Color flipBookColor_Stage = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.HeaderAttribute("スクロールスピード (ステージ)")]
		[global::UnityEngine.HeaderAttribute("■ 2. ステージ設定")]
		[global::UnityEngine.SerializeField]
		private float scrollSpeed_Stage;

		[global::UnityEngine.HeaderAttribute("■ 2. ステージ設定")]
		[global::UnityEngine.HeaderAttribute("テクスチャ スケール")]
		[global::UnityEngine.SerializeField]
		private float uvScale_Stage;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.HeaderAttribute("ドット積 マスクしきい値 (ステージ)")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("■ 2. ステージ設定")]
		private float dotMaskThreshold_Stage;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.HeaderAttribute("■ 2. ステージ設定")]
		[global::UnityEngine.HeaderAttribute("ドット積 マスク なめらかさ(ステージ)")]
		[global::UnityEngine.SerializeField]
		private float dotMaskFallOff_Stage;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.HeaderAttribute("上からの光の強度(ステージ)")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("■ 2. ステージ設定")]
		private float flipBookUpperDotMaskOpacity_Stage = 1f;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("■ 2. ステージ設定")]
		[global::UnityEngine.HeaderAttribute("下からの光の強度(ステージ)")]
		private float flipBookLowerDotMaskOpacity_Stage = 1f;

		[global::UnityEngine.HeaderAttribute("カラー (キャラクター)")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("■ 3. スキャラクター設定")]
		private global::UnityEngine.Color flipBookColor_Character;

		[global::UnityEngine.HeaderAttribute("■ 3. スキャラクター設定")]
		[global::UnityEngine.HeaderAttribute("スクロールスピード")]
		[global::UnityEngine.SerializeField]
		private float scrollSpeed_Character;

		[global::UnityEngine.HeaderAttribute("■ 3. スキャラクター設定")]
		[global::UnityEngine.HeaderAttribute("テクスチャ スケール")]
		[global::UnityEngine.SerializeField]
		private float uvScale_Character;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.HeaderAttribute("ドット積 マスクしきい値 (キャラクター)")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("■ 3. スキャラクター設定")]
		private float dotMaskThreshold_Character;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.HeaderAttribute("ドット積 マスク なめらかさ(キャラクター)")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("■ 3. スキャラクター設定")]
		private float dotMaskFallOff_Character;

		[global::UnityEngine.HeaderAttribute("上からの光の強度(キャラクター)")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("■ 3. スキャラクター設定")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float flipBookUpperDotMaskOpacity_Character;

		[global::UnityEngine.HeaderAttribute("■ 3. スキャラクター設定")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("下からの光の強度(キャラクター)")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float flipBookLowerDotMaskOpacity_Character;

		public global::UnityEngine.Vector3 CenterPosition => _centerPosition;

		public float FlipBookOpacity => opacity;

		public float FlipBookFadeRadius => fadeRadius;

		public float FlipBookFadeFallOff => fadeFallOff;

		public global::UnityEngine.Texture FlipBookTex => texture;

		public int FlipBookFrameCountX => frameCountX;

		public int FlipBookFrameCountY => frameCountY;

		public float FlipBookFPS => fps;

		public global::UnityEngine.Color FlipBookColor_Stage => flipBookColor_Stage;

		public global::UnityEngine.Color FlipBookColor_Character => flipBookColor_Character;

		public float FlipBookScale_Stage => uvScale_Stage;

		public float FlipBookScale_Character => uvScale_Character;

		public global::UnityEngine.Vector2 FlipBookUVScroll => uvScroll;

		public float FlipBookMaskThreshold_Stage => dotMaskThreshold_Stage;

		public float FlipBookMaskThreshold_Character => dotMaskThreshold_Character;

		public float FlipBookMaskFallOff_Stage => dotMaskFallOff_Stage;

		public float FlipBookMaskFallOff_Character => dotMaskFallOff_Character;

		public float FlipBookUpperDotMaskOpacity_Stage => flipBookUpperDotMaskOpacity_Stage;

		public float FlipBookUpperDotMaskOpacity_Character => flipBookUpperDotMaskOpacity_Character;

		public float FlipBookLowerDotMaskOpacity_Stage => flipBookLowerDotMaskOpacity_Stage;

		public float FlipBookLowerDotMaskOpacity_Character => flipBookLowerDotMaskOpacity_Character;

		public float ScrollSpeed_Stage => scrollSpeed_Stage;

		public float SrollSpeed_Character => scrollSpeed_Character;

		public void Setup()
		{
			global::Sekai.Rendering.FlipBookProjector.SekaiGlobalFlipBookProjection.Set(this);
		}

		private void OnValidate()
		{
			global::Sekai.Rendering.FlipBookProjector.SekaiGlobalFlipBookProjection.Set(this);
		}

		public void SetOpacity(float opacity)
		{
			this.opacity = opacity;
			global::Sekai.Rendering.FlipBookProjector.SekaiGlobalFlipBookProjection.Set(this);
		}

		public static void SetTime(float time)
		{
			global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.Time, time);
		}

		public static void SetFlipBookActive(bool active)
		{
			if (active)
			{
				global::UnityEngine.Shader.EnableKeyword("_USE_OVERLAY_FLIPBOOK");
			}
			else
			{
				global::UnityEngine.Shader.DisableKeyword("_USE_OVERLAY_FLIPBOOK");
			}
		}

		private void Update()
		{
			global::Sekai.Rendering.FlipBookProjector.SekaiGlobalFlipBookProjection.Set(this);
		}

		public SekaiGlobalFlipBookProjector()
		{
			flipBookColor_Character.r = 1f;
			flipBookColor_Character.g = 1f;
			uvScroll = new global::UnityEngine.Vector2
			{
				x = 0.2f,
				y = 0.2f
			};
			opacity = 1f;
			fadeRadius = 0.5f;
			scrollSpeed_Stage = 1f;
			uvScale_Stage = 0.5f;
			dotMaskThreshold_Stage = 0.9f;
			dotMaskFallOff_Stage = 0.2f;
			fadeFallOff = 7.5f;
			flipBookColor_Character.b = 1f;
			flipBookColor_Character.a = 1f;
			scrollSpeed_Character = 1f;
			uvScale_Character = 2f;
			dotMaskThreshold_Character = 0.33f;
			dotMaskFallOff_Character = 0.91f;
			flipBookUpperDotMaskOpacity_Character = 1f;
			flipBookLowerDotMaskOpacity_Character = 0.65f;
		}
	}
}
