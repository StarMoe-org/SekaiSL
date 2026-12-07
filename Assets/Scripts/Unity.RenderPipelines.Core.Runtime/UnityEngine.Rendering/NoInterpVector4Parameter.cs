using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class NoInterpVector4Parameter : VolumeParameter<global::UnityEngine.Vector4>
	{
		public NoInterpVector4Parameter(global::UnityEngine.Vector4 value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
