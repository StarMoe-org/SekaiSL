using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class LayerMaskParameter : VolumeParameter<global::UnityEngine.LayerMask>
	{
		public LayerMaskParameter(global::UnityEngine.LayerMask value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
