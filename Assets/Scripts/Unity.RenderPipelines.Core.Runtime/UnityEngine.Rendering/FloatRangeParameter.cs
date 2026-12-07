using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class FloatRangeParameter : VolumeParameter<global::UnityEngine.Vector2>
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

		public FloatRangeParameter(global::UnityEngine.Vector2 value, float min, float max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
			this.max = max;
		}

		public override void Interp(global::UnityEngine.Vector2 from, global::UnityEngine.Vector2 to, float t)
		{
			m_Value = new global::UnityEngine.Vector2
			{
				x = from.x + (to.x - from.x) * t,
				y = from.y + (to.y - from.y) * t
			};
		}
	}
}
