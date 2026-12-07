using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class ColorParameter : VolumeParameter<global::UnityEngine.Color>
	{
		[global::System.NonSerializedAttribute]
		public bool hdr;

		[global::System.NonSerializedAttribute]
		public bool showAlpha = true;

		[global::System.NonSerializedAttribute]
		public bool showEyeDropper = true;

		public ColorParameter(global::UnityEngine.Color value, bool overrideState = false)
			: base(value, overrideState)
		{
		}

		public ColorParameter(global::UnityEngine.Color value, bool hdr, bool showAlpha, bool showEyeDropper, bool overrideState = false)
			: base(value, overrideState)
		{
			this.hdr = hdr;
			this.showAlpha = showAlpha;
			this.showEyeDropper = showEyeDropper;
			this.overrideState = overrideState;
		}

		public override void Interp(global::UnityEngine.Color from, global::UnityEngine.Color to, float t)
		{
			m_Value = new global::UnityEngine.Color
			{
				r = from.r + (to.r - from.r) * t,
				g = from.g + (to.g - from.g) * t,
				b = from.b + (to.b - from.b) * t,
				a = from.a + (to.a - from.a) * t
			};
		}
	}
}
