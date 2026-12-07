using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class LegacyBloomClip : PostEffectClipBase, IPostEffectClip<LegacyBloomParamType>
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceBoolParam newBloomBlend = new global::Sekai.Timeline.Common.ReferenceBoolParam();

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend intensity = new global::Sekai.Timeline.Common.ReferenceFloatBlend(0.05f);

		[global::UnityEngine.RangeAttribute(0f, 3f)]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend scatter = new global::Sekai.Timeline.Common.ReferenceFloatBlend(2f);

		public global::Sekai.Timeline.Common.ReferenceBoolParam NewBloomBlend => newBloomBlend;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend Intensity => intensity;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend Scatter => scatter;

		public LegacyBloomParamType ParamType { get; private set; }

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public void SetParamType(LegacyBloomParamType paramType)
		{
			ParamType = paramType;
		}
	}
}
