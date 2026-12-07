using System;
using System.Diagnostics;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Mysekai
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public sealed class DiffusionBlendModeParameter : global::UnityEngine.Rendering.VolumeParameter<global::Sekai.Rendering.Mysekai.DiffusionBlendMode>
	{
		public DiffusionBlendModeParameter(DiffusionBlendMode value)
		{
			this.value = value;
		}
	}
}
