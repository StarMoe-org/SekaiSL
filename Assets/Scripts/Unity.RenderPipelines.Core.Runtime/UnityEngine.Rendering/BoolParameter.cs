using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class BoolParameter : VolumeParameter<bool>
	{
		public enum DisplayType
		{
			Checkbox,
			EnumPopup
		}

		[global::System.NonSerializedAttribute]
		public DisplayType displayType;

		public BoolParameter(bool value, bool overrideState = false)
			: base(value, overrideState)
		{
		}

		public BoolParameter(bool value, DisplayType displayType, bool overrideState = false)
			: base(value, overrideState)
		{
			this.displayType = displayType;
		}
	}
}
