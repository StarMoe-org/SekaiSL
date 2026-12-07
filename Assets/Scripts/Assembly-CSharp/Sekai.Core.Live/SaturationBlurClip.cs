using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class SaturationBlurClip : PostEffectClipBase, IPostEffectClip<SaturationBlurParamType>
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 2f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend sat = new global::Sekai.Timeline.Common.ReferenceFloatBlend(1f);

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend satAlpha = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		public global::Sekai.Timeline.Common.ReferenceFloatBlend Sat => sat;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend SatAlpha => satAlpha;

		public SaturationBlurParamType ParamType { get; private set; }

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public void SetParamType(SaturationBlurParamType paramType)
		{
			ParamType = paramType;
		}
	}
}
