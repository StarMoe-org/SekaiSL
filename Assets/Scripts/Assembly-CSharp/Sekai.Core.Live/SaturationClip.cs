using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class SaturationClip : PostEffectClipBase, IPostEffectClip<SaturationParamType>
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(-1f, 2f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend saturation = new global::Sekai.Timeline.Common.ReferenceFloatBlend(1f);

		public global::Sekai.Timeline.Common.ReferenceFloatBlend Saturation => saturation;

		public SaturationParamType ParamType { get; private set; }

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public void SetParamType(SaturationParamType paramType)
		{
			ParamType = paramType;
		}
	}
}
