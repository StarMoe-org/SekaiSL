using System;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Components
{
	[global::System.SerializableAttribute]
	public sealed class SaturationBlurTypeParameter : global::UnityEngine.Rendering.VolumeParameter<global::Sekai.Rendering.Components.SaturationBlurVolumeType>
	{
		public override SaturationBlurVolumeType value
		{
			get
			{
				return m_Value;
			}
			set
			{
				m_Value = value;
			}
		}

		public SaturationBlurTypeParameter(SaturationBlurVolumeType value, bool overrideStage = false)
			: base(value, overrideStage)
		{
		}
	}
}
