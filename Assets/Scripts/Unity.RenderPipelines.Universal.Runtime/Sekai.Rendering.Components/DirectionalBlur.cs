using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Sekai/DirectionalBlur")]
	public class DirectionalBlur : SekaiVolumeComponent
	{
		[global::System.SerializableAttribute]
		public enum BlurType
		{
			Directional,
			Radial
		}

		[global::UnityEngine.TooltipAttribute("ブラーの種類")]
		public global::UnityEngine.Rendering.IntParameter blurType = new global::UnityEngine.Rendering.IntParameter(0);

		[global::UnityEngine.TooltipAttribute("ブラーの掛かる強さ")]
		public global::UnityEngine.Rendering.MinFloatParameter blurStrength = new global::UnityEngine.Rendering.MinFloatParameter(0f, 0f);

		[global::UnityEngine.TooltipAttribute("DirectionalBlur限定 ブラーの掛かる方向 0：上 90：右 180：下 270：左")]
		public global::UnityEngine.Rendering.ClampedFloatParameter blurDirection = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -360f, 360f);

		[global::UnityEngine.TooltipAttribute("RadialBlur限定 ブラーの中心座標")]
		public global::UnityEngine.Rendering.Vector2Parameter blurCenterPosition = new global::UnityEngine.Rendering.Vector2Parameter(global::UnityEngine.Vector2.zero);

		public override bool IsActive()
		{
			float value = blurStrength.value;
			isActive = value > 0f;
			return value > 0f;
		}

		public BlurType GetBlurType()
		{
			return (BlurType)blurType.value;
		}
	}
}
