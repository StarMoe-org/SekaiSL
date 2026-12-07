using System;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	public class TextureCurveParameter : VolumeParameter<TextureCurve>
	{
		public TextureCurveParameter(TextureCurve value, bool overrideState = false)
			: base(value, overrideState)
		{
		}

		public override void Release()
		{
			m_Value.Release();
		}
	}
}
