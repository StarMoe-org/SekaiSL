using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class NoInterpClampedIntParameter : VolumeParameter<int>
	{
		[global::System.NonSerializedAttribute]
		public int min;

		[global::System.NonSerializedAttribute]
		public int max;

		public override int value
		{
			get
			{
				return m_Value;
			}
			set
			{
				int num = min;
				int num2 = max;
				m_Value = ((num > value) ? num : ((num2 >= value) ? value : num2));
			}
		}

		public NoInterpClampedIntParameter(int value, int min, int max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
			this.max = max;
		}
	}
}
