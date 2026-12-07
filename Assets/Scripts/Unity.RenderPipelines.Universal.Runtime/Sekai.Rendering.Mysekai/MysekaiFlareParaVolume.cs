using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

namespace Sekai.Rendering.Mysekai
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Mysekai/Flare Para (Mysekai)")]
	public class MysekaiFlareParaVolume : global::UnityEngine.Rendering.VolumeComponent
	{
		[global::UnityEngine.HeaderAttribute("向き固定 フレア (Screen Flare)")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Active")]
		public global::UnityEngine.Rendering.BoolParameter isScreenFlareActive = new global::UnityEngine.Rendering.BoolParameter(value: false);

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Intensity")]
		public global::UnityEngine.Rendering.ClampedFloatParameter screenFlareIntensity = new global::UnityEngine.Rendering.ClampedFloatParameter(1f, 0f, 2f);

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("ScreenDirection")]
		public global::UnityEngine.Rendering.ClampedFloatParameter screenFlareDirection = new global::UnityEngine.Rendering.ClampedFloatParameter(45f, 0f, 180f);

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Color")]
		public global::UnityEngine.Rendering.ColorParameter screenFlareColor1 = new global::UnityEngine.Rendering.ColorParameter(new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		});

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Color2")]
		public global::UnityEngine.Rendering.ColorParameter screenFlareColor2 = new global::UnityEngine.Rendering.ColorParameter(default);

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Offset")]
		public global::UnityEngine.Rendering.ClampedFloatParameter screenFlareOffset1 = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -2f, 2f);

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Offset2")]
		public global::UnityEngine.Rendering.ClampedFloatParameter screenFlareOffset2 = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -2f, 2f);

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Exponent")]
		public global::UnityEngine.Rendering.ClampedFloatParameter screenFlareExponent = new global::UnityEngine.Rendering.ClampedFloatParameter(1f, 0.001f, 10f);

		[global::UnityEngine.HeaderAttribute("太陽追従 フレア (Sun Flare)")]
		public global::UnityEngine.Rendering.BoolParameter isSunFlareActive = new global::UnityEngine.Rendering.BoolParameter(value: false);

		public global::UnityEngine.Rendering.ClampedFloatParameter sunFlareIntensity = new global::UnityEngine.Rendering.ClampedFloatParameter(1f, 0f, 2f);

		public global::UnityEngine.Rendering.ColorParameter sunFlareColor1 = new global::UnityEngine.Rendering.ColorParameter(new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		});

		public global::UnityEngine.Rendering.ColorParameter sunFlareColor2 = new global::UnityEngine.Rendering.ColorParameter(default);

		public global::UnityEngine.Rendering.ClampedFloatParameter sunFlareOffset1 = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -2f, 2f);

		public global::UnityEngine.Rendering.ClampedFloatParameter sunFlareOffset2 = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, -2f, 2f);

		public global::UnityEngine.Rendering.ClampedFloatParameter sunFlareExponent = new global::UnityEngine.Rendering.ClampedFloatParameter(1f, 0.001f, 10f);

		protected override void OnEnable()
		{
			displayName = "Flare Para (Mysekai)";
			base.OnEnable();
		}

		public bool IsScreenFlareActive()
		{
			if (isScreenFlareActive.value)
			{
				return screenFlareIntensity.value > 0.001f;
			}
			return false;
		}

		public bool IsSunFlareActive()
		{
			if (isSunFlareActive.value)
			{
				return sunFlareIntensity.value > 0.001f;
			}
			return false;
		}
	}
}
