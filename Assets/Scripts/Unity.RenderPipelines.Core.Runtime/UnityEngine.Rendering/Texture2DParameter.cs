using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class Texture2DParameter : VolumeParameter<global::UnityEngine.Texture>
	{
		public Texture2DParameter(global::UnityEngine.Texture value, bool overrideState = false)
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
