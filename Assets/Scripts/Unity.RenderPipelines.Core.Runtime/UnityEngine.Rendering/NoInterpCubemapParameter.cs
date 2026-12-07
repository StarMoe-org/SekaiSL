using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class NoInterpCubemapParameter : VolumeParameter<global::UnityEngine.Cubemap>
	{
		public NoInterpCubemapParameter(global::UnityEngine.Cubemap value, bool overrideState = false)
			: base(value, overrideState)
		{
		}

		public override int GetHashCode()
		{
			int result = base.GetHashCode();
			if (value != null)
			{
				result = CoreUtils.GetTextureHash(value) * 23;
			}
			return result;
		}
	}
}
