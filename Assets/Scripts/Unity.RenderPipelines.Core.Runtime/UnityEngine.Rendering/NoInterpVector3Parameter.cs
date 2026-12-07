using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class NoInterpVector3Parameter : VolumeParameter<global::UnityEngine.Vector3>
	{
		public NoInterpVector3Parameter(global::UnityEngine.Vector3 value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
