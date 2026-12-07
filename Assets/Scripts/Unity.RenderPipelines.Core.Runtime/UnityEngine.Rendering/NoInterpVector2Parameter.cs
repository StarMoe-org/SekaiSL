using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class NoInterpVector2Parameter : VolumeParameter<global::UnityEngine.Vector2>
	{
		public NoInterpVector2Parameter(global::UnityEngine.Vector2 value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
