using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class Vector3Parameter : VolumeParameter<global::UnityEngine.Vector3>
	{
		public Vector3Parameter(global::UnityEngine.Vector3 value, bool overrideState = false)
			: base(value, overrideState)
		{
		}

		public override void Interp(global::UnityEngine.Vector3 from, global::UnityEngine.Vector3 to, float t)
		{
			m_Value = new global::UnityEngine.Vector3
			{
				x = from.x + (to.x - from.x) * t,
				y = from.y + (to.y - from.y) * t,
				z = from.z + (to.z - from.z) * t
			};
		}
	}
}
