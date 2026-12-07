using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class NoInterpMaxFloatParameter : VolumeParameter<float>
	{
		[global::System.NonSerializedAttribute]
		public float max;

		public override float value
		{
			get
			{
				return m_Value;
			}
			set
			{
				float num = max;
				m_Value = ((!(num > value)) ? num : value);
			}
		}

		public NoInterpMaxFloatParameter(float value, float max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.max = max;
		}
	}
}
