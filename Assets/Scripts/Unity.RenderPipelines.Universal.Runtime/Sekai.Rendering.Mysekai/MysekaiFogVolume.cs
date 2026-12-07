using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Mysekai
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Mysekai/Fog (Mysekai)")]
	public class MysekaiFogVolume : global::UnityEngine.Rendering.VolumeComponent
	{
		public global::UnityEngine.Rendering.BoolParameter enabled = new global::UnityEngine.Rendering.BoolParameter(value: false);

		public global::UnityEngine.Rendering.FloatParameter density = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, 0f, 1f);

		[global::UnityEngine.HeaderAttribute("Near")]
		[global::UnityEngine.SpaceAttribute(2f)]
		public global::UnityEngine.Rendering.ColorParameter nearColor = new global::UnityEngine.Rendering.ColorParameter(default, hdr: false, showAlpha: false, showEyeDropper: true);

		public global::UnityEngine.Rendering.FloatParameter nearDensity = new global::UnityEngine.Rendering.ClampedFloatParameter(0f, 0f, 2f);

		[global::UnityEngine.SpaceAttribute(2f)]
		[global::UnityEngine.HeaderAttribute("Far")]
		public global::UnityEngine.Rendering.ColorParameter farColor = new global::UnityEngine.Rendering.ColorParameter(default, hdr: false, showAlpha: false, showEyeDropper: true);

		public global::UnityEngine.Rendering.FloatParameter farDensity = new global::UnityEngine.Rendering.ClampedFloatParameter(1f, 0f, 2f);

		[global::UnityEngine.SpaceAttribute(2f)]
		[global::UnityEngine.HeaderAttribute("Distance")]
		public global::UnityEngine.Rendering.FloatParameter fogStartDistance = new global::UnityEngine.Rendering.MinFloatParameter(1f, 0f);

		public global::UnityEngine.Rendering.FloatParameter fogEndDistance = new global::UnityEngine.Rendering.MinFloatParameter(10f, 0f);

		[global::UnityEngine.SpaceAttribute(2f)]
		[global::UnityEngine.HeaderAttribute("Height Fog")]
		public global::UnityEngine.Rendering.FloatParameter fogHeight = new global::UnityEngine.Rendering.ClampedFloatParameter(1f, 0.1f, 30f);

		protected override void OnEnable()
		{
			displayName = "Fog (Mysekai)";
			base.OnEnable();
		}

		public bool IsActive()
		{
			return enabled.value;
		}
	}
}
