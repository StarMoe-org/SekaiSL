using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	public sealed class DownscaleParameter : global::UnityEngine.Rendering.VolumeParameter<global::UnityEngine.Rendering.Universal.BloomDownscaleMode>
	{
		public DownscaleParameter(BloomDownscaleMode value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
