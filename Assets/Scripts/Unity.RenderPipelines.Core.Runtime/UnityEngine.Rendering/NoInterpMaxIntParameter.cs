using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class NoInterpMaxIntParameter : VolumeParameter<int>
	{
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
				int num = max;
				m_Value = ((num <= value) ? num : value);
			}
		}

		public NoInterpMaxIntParameter(int value, int max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.max = max;
		}
	}
}
