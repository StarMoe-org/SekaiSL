using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Components.PostProcessV2
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Sekai/Vignette")]
	public sealed class Vignette : global::Sekai.Rendering.Components.SekaiVolumeComponent
	{
		[global::UnityEngine.TooltipAttribute("Vignette color.")]
		public global::UnityEngine.Rendering.ColorParameter color = new global::UnityEngine.Rendering.ColorParameter(new global::UnityEngine.Color
		{
			a = 1f
		}, hdr: false, showAlpha: false, showEyeDropper: true);

		[global::UnityEngine.TooltipAttribute("Sets the vignette center point (screen center is [0.5,0.5]).")]
		public global::UnityEngine.Rendering.Vector2Parameter center = new global::UnityEngine.Rendering.Vector2Parameter(new global::UnityEngine.Vector2
		{
			x = 0.5f,
			y = 0.5f
		});

		[global::UnityEngine.TooltipAttribute("Amount of vignetting on screen.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter intensity = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, 0f, 1f);

		[global::UnityEngine.TooltipAttribute("Smoothness of the vignette borders.")]
		public global::UnityEngine.Rendering.ClampedFloatParameter smoothness = new global::UnityEngine.Rendering.ClampedFloatParameter(0.2f, 0.01f, 1f);

		[global::UnityEngine.TooltipAttribute("Should the vignette be perfectly round or be dependent on the current aspect ratio?")]
		public global::UnityEngine.Rendering.FloatParameter roundness = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, 0f, 1f);

		public override bool IsActive()
		{
			float value = intensity.value;
			isActive = value > 0f;
			return value > 0f;
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			displayName = "Vignette (Sekai)";
		}
	}
}
