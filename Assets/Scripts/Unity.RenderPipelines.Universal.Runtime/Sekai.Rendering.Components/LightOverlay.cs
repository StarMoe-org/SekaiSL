using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Sekai/LightOverlay")]
	public sealed class LightOverlay : SekaiVolumeComponent
	{
		public global::UnityEngine.Rendering.ColorParameter brightColor = new global::UnityEngine.Rendering.ColorParameter(new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		});

		public global::UnityEngine.Rendering.ColorParameter darkColor = new global::UnityEngine.Rendering.ColorParameter(new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		});

		public global::UnityEngine.Rendering.Vector2Parameter brightPosition = new global::UnityEngine.Rendering.Vector2Parameter(global::UnityEngine.Vector2.zero);

		public global::UnityEngine.Rendering.Vector2Parameter darkPosition = new global::UnityEngine.Rendering.Vector2Parameter(global::UnityEngine.Vector2.zero);

		public override bool IsActive()
		{
			global::UnityEngine.Color value = brightColor.value;
			bool result;
			if (!((value.a + -1f) * (value.a + -1f) + ((value.b + -0.5f) * (value.b + -0.5f) + ((value.r + -0.5f) * (value.r + -0.5f) + (value.g + -0.5f) * (value.g + -0.5f))) < 9.9999994E-11f))
			{
				result = true;
			}
			else
			{
				global::UnityEngine.Color value2 = darkColor.value;
				result = !((value2.a + -1f) * (value2.a + -1f) + ((value2.b + -0.5f) * (value2.b + -0.5f) + ((value2.r + -0.5f) * (value2.r + -0.5f) + (value2.g + -0.5f) * (value2.g + -0.5f))) < 9.9999994E-11f);
			}
			isActive = result;
			return result;
		}
	}
}
