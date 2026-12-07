using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	public sealed class AntialiasingQualityParameter : global::UnityEngine.Rendering.VolumeParameter<global::UnityEngine.Rendering.Universal.AntialiasingQuality>
	{
		public AntialiasingQualityParameter(global::UnityEngine.Rendering.Universal.AntialiasingQuality value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
