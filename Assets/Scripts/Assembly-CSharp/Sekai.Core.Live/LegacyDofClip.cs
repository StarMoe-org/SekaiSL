using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class LegacyDofClip : PostEffectClipBase, IPostEffectClip<LegacyDofParamType>
	{
		[global::UnityEngine.RangeAttribute(0.1f, 100f)]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend transitionRange = new global::Sekai.Timeline.Common.ReferenceFloatBlend(5f);

		[global::UnityEngine.RangeAttribute(0f, 100f)]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend focalRegion = new global::Sekai.Timeline.Common.ReferenceFloatBlend(2f);

		public global::Sekai.Timeline.Common.ReferenceFloatBlend TransitionRange => transitionRange;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend FocalRegion => focalRegion;

		public LegacyDofParamType ParamType { get; private set; }

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public void SetParamType(LegacyDofParamType paramType)
		{
			ParamType = paramType;
		}
	}
}
