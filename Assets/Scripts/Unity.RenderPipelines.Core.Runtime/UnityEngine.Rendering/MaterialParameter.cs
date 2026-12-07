using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class MaterialParameter : VolumeParameter<global::UnityEngine.Material>
	{
		public MaterialParameter(global::UnityEngine.Material value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
