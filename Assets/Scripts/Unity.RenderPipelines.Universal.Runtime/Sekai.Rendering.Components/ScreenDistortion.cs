using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Sekai/ExtraPostProcess/ScreenDistortion")]
	public class ScreenDistortion : SekaiVolumeComponent
	{
		public global::UnityEngine.Rendering.FloatParameter IntensityAmount = new global::UnityEngine.Rendering.FloatParameter(0f);

		public global::UnityEngine.Rendering.FloatParameter ScaleAmount = new global::UnityEngine.Rendering.FloatParameter(30f);

		public global::UnityEngine.Rendering.FloatParameter OffsetAmount = new global::UnityEngine.Rendering.FloatParameter(0f);

		public global::UnityEngine.Rendering.BoolParameter UseNoise = new global::UnityEngine.Rendering.BoolParameter(value: false);

		public global::UnityEngine.Rendering.Vector2Parameter NoiseScale = new global::UnityEngine.Rendering.Vector2Parameter(global::UnityEngine.Vector2.one);

		public global::UnityEngine.Rendering.Vector2Parameter NoiseScrollSpeed = new global::UnityEngine.Rendering.Vector2Parameter(global::UnityEngine.Vector2.zero);

		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Rendering.FloatParameter Time = new global::UnityEngine.Rendering.FloatParameter(0f);

		public new bool IsActive()
		{
			return IntensityAmount.value > 0f;
		}

		private void Reset()
		{
			ResetName();
		}

		private void ResetName()
		{
			displayName = "Screen Distortion (Sekai)";
		}
	}
}
