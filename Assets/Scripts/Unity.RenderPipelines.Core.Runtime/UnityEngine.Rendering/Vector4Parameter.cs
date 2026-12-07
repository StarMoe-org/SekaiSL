using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class Vector4Parameter : VolumeParameter<global::UnityEngine.Vector4>
	{
		public Vector4Parameter(global::UnityEngine.Vector4 value, bool overrideState = false)
			: base(value, overrideState)
		{
		}

		public override void Interp(global::UnityEngine.Vector4 from, global::UnityEngine.Vector4 to, float t)
		{
			m_Value = new global::UnityEngine.Vector4
			{
				x = from.x + (to.x - from.x) * t,
				y = from.y + (to.y - from.y) * t,
				z = from.z + (to.z - from.z) * t,
				w = from.w + (to.w - from.w) * t
			};
		}
	}
}
