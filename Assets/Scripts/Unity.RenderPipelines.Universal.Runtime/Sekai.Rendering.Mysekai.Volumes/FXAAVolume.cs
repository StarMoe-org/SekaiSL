using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai.Volumes
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Rendering.VolumeComponentMenu("Mysekai/FXAA")]
	public class FXAAVolume : global::UnityEngine.Rendering.VolumeComponent, global::UnityEngine.Rendering.Universal.IPostProcessComponent
	{
		public enum QualityLevel
		{
			Low,
			Medium,
			High
		}

		[global::System.SerializableAttribute]
		public class QualityLevelParameter : global::UnityEngine.Rendering.VolumeParameter<global::Sekai.Rendering.Mysekai.Volumes.FXAAVolume.QualityLevel>
		{
			public QualityLevelParameter(QualityLevel value, bool overrideState = false)
				: base(value, overrideState)
			{
			}
		}

		public global::UnityEngine.Rendering.BoolParameter enable = new global::UnityEngine.Rendering.BoolParameter(value: false);

		public QualityLevelParameter qualityLevel = new QualityLevelParameter(QualityLevel.Low);

		public FXAAVolume()
		{
			displayName = "FXAA (Mysekai)";
		}

		public bool IsActive()
		{
			return enable.value;
		}

		public bool IsTileCompatible()
		{
			return false;
		}
	}
}
