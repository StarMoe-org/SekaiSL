using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class NoInterpClampedFloatParameter : VolumeParameter<float>
	{
		[global::System.NonSerializedAttribute]
		public float min;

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
				float num = min;
				float num2 = max;
				m_Value = ((num > value) ? num : ((!(num2 < value)) ? value : num2));
			}
		}

		public NoInterpClampedFloatParameter(float value, float min, float max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
			this.max = max;
		}
	}
}
