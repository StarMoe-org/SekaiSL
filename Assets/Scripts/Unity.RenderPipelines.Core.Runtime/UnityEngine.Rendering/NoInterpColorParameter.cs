using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class NoInterpColorParameter : VolumeParameter<global::UnityEngine.Color>
	{
		public bool hdr;

		[global::System.NonSerializedAttribute]
		public bool showAlpha = true;

		[global::System.NonSerializedAttribute]
		public bool showEyeDropper = true;

		public NoInterpColorParameter(global::UnityEngine.Color value, bool overrideState = false)
			: base(value, overrideState)
		{
		}

		public NoInterpColorParameter(global::UnityEngine.Color value, bool hdr, bool showAlpha, bool showEyeDropper, bool overrideState = false)
			: base(value, overrideState)
		{
			this.hdr = hdr;
			this.showAlpha = showAlpha;
			this.showEyeDropper = showEyeDropper;
			this.overrideState = overrideState;
		}
	}
}
