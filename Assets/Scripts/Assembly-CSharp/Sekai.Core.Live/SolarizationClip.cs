using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class SolarizationClip : PostEffectClipBase, IPostEffectClip<SolarizationParamType>
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend solarization = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		public global::Sekai.Timeline.Common.ReferenceFloatBlend Solarization => solarization;

		public SolarizationParamType ParamType { get; private set; }

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public void SetParamType(SolarizationParamType paramType)
		{
			ParamType = paramType;
		}
	}
}
