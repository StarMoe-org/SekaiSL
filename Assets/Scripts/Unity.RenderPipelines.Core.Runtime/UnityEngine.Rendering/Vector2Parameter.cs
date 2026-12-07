using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class Vector2Parameter : VolumeParameter<global::UnityEngine.Vector2>
	{
		public Vector2Parameter(global::UnityEngine.Vector2 value, bool overrideState = false)
			: base(value, overrideState)
		{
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
