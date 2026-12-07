using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class FloatParameter : VolumeParameter<float>
	{
		public FloatParameter(float value, bool overrideState = false)
			: base(value, overrideState)
		{
		}

		public sealed override void Interp(float from, float to, float t)
		{
			m_Value = (to - from) * t + from;
		}
	}
}
