using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class IntParameter : VolumeParameter<int>
	{
		public IntParameter(int value, bool overrideState = false)
			: base(value, overrideState)
		{
		}

		public sealed override void Interp(int from, int to, float t)
		{
			int num;
			if ((float)(to - from) * t + (float)from == float.PositiveInfinity)
			{
				num = int.MinValue;
			}
			else
			{
				float num2 = (float)(to - from) * t + (float)from;
				num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			m_Value = num;
		}
	}
}
