using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Sekai/Antialiasing")]
	public class Antialiasing : SekaiVolumeComponent
	{
		public AntialiasingModeParameter mode = new AntialiasingModeParameter(global::UnityEngine.Rendering.Universal.AntialiasingMode.None);

		public AntialiasingQualityParameter antialiasingQuality = new AntialiasingQualityParameter(global::UnityEngine.Rendering.Universal.AntialiasingQuality.High);

		public override bool IsActive()
		{
			global::UnityEngine.Rendering.Universal.AntialiasingMode value = mode.value;
			isActive = value != global::UnityEngine.Rendering.Universal.AntialiasingMode.None;
			return value != global::UnityEngine.Rendering.Universal.AntialiasingMode.None;
		}
	}
}
