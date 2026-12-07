using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class NoInterpFloatRangeParameter : VolumeParameter<global::UnityEngine.Vector2>
	{
		[global::System.NonSerializedAttribute]
		public float min;

		[global::System.NonSerializedAttribute]
		public float max;

		public override global::UnityEngine.Vector2 value
		{
			get
			{
				return m_Value;
			}
			set
			{
				float num = min;
				float num2 = max;
				m_Value = new global::UnityEngine.Vector2
				{
					x = ((!(value.x > num)) ? num : value.x),
					y = ((!(value.y < num2)) ? num2 : value.y)
				};
			}
		}

		public NoInterpFloatRangeParameter(global::UnityEngine.Vector2 value, float min, float max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
			this.max = max;
		}
	}
}
