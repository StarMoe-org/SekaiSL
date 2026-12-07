using NaughtyAttributes;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.ExecuteAlways]
	public class SekaiCharacterDirectionalLight : global::UnityEngine.MonoBehaviour
	{
		public enum FadeMode
		{
			FadeOut,
			Spread
		}

		private const string GROUP_NAME_CHARACTER_FACE_SHADOW = "■ 顔影";

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("顔影に範囲制限をかける")]
		[global::NaughtyAttributes.BoxGroupAttribute("■ 顔影")]
		private bool useFaceShadowLimiter = true;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("制限範囲")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::NaughtyAttributes.BoxGroupAttribute("■ 顔影")]
		private float faceShadowLimitRange;

		private const string GROUP_NAME_CHARACTER_SHADOW_WEIGHT = "■ 影色調整";

		[global::NaughtyAttributes.LabelAttribute("影色調整機能")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.BoxGroupAttribute("■ 影色調整")]
		private float shadowTexWeight;

		private const string GROUP_NAME_CHARACTER_SHADOW_FADE = "■ 影フェード";

		[global::NaughtyAttributes.BoxGroupAttribute("■ 影フェード")]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("影フェード機能を使用する")]
		private bool useShadowFade;

		[global::NaughtyAttributes.LabelAttribute("フェードする方法")]
		[global::NaughtyAttributes.BoxGroupAttribute("■ 影フェード")]
		[global::UnityEngine.SerializeField]
		private FadeMode fade = FadeMode.Spread;

		[global::NaughtyAttributes.BoxGroupAttribute("■ 影フェード")]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("フェード")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float shadowWidth;

		private const string GROUP_NAME_CHARACTER_HSVC = "■ 色調";

		[global::NaughtyAttributes.LabelAttribute("色調機能を使用する")]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.BoxGroupAttribute("■ 色調")]
		private bool useHsvControl;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("色相")]
		[global::NaughtyAttributes.BoxGroupAttribute("■ 色調")]
		private float hue;

		[global::NaughtyAttributes.LabelAttribute("彩度")]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.BoxGroupAttribute("■ 色調")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float saturation = 0.5f;

		[global::NaughtyAttributes.BoxGroupAttribute("■ 色調")]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("明度")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float value = 0.5f;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::NaughtyAttributes.BoxGroupAttribute("■ 色調")]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("コントラスト")]
		private float contrast = 0.5f;

		public bool UseFaceShadowLimiter => useFaceShadowLimiter;

		public float FaceShadowLimitRange => faceShadowLimitRange;

		public float ShadowTexWeight => shadowTexWeight;

		public bool UseShadowFade => useShadowFade;

		public FadeMode Fade => fade;

		public float ShadowWidth => shadowWidth;

		public bool UseHsvControl => useHsvControl;

		public float Hue => hue;

		public float Saturation => saturation;

		public float Value => value;

		public float Contrast => contrast;

		public void Initialize()
		{
			useShadowFade = false;
			shadowWidth = 0f;
			useHsvControl = false;
			useFaceShadowLimiter = true;
			faceShadowLimitRange = 0f;
			shadowTexWeight = 1f;
			hue = 0f;
			saturation = 0.5f;
			value = 0.5f;
			contrast = 0.5f;
		}

		public void UpdateDatas()
		{
		}
	}
}
