using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	public sealed class AntialiasingModeParameter : global::UnityEngine.Rendering.VolumeParameter<global::UnityEngine.Rendering.Universal.AntialiasingMode>
	{
		public AntialiasingModeParameter(global::UnityEngine.Rendering.Universal.AntialiasingMode value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
