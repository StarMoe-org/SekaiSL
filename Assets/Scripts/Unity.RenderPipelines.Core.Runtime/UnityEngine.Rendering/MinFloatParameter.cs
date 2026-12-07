using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class MinFloatParameter : FloatParameter
	{
		[global::System.NonSerializedAttribute]
		public float min;

		public override float value
		{
			get
			{
				return m_Value;
			}
			set
			{
				float num = min;
				m_Value = ((!(num < value)) ? num : value);
			}
		}

		public MinFloatParameter(float value, float min, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
		}
	}
}
