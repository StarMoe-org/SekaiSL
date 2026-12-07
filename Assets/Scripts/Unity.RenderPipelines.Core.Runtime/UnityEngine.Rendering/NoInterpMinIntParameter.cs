using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class NoInterpMinIntParameter : VolumeParameter<int>
	{
		[global::System.NonSerializedAttribute]
		public int min;

		public override int value
		{
			get
			{
				return m_Value;
			}
			set
			{
				int num = min;
				m_Value = ((num >= value) ? num : value);
			}
		}

		public NoInterpMinIntParameter(int value, int min, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
		}
	}
}
