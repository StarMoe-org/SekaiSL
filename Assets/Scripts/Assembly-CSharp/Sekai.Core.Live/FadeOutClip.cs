using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class FadeOutClip : PostEffectClipBase, IPostEffectClip<FadeOutParamType>
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend fadeOut = new global::Sekai.Timeline.Common.ReferenceFloatBlend(0.5f);

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend fadeOutLerp = new global::Sekai.Timeline.Common.ReferenceFloatBlend(0.5f);

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend fadeOutBeforeProp = new global::Sekai.Timeline.Common.ReferenceFloatBlend(0.5f);

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend fadeOutBeforePropLerp = new global::Sekai.Timeline.Common.ReferenceFloatBlend(0.5f);

		public global::Sekai.Timeline.Common.ReferenceFloatBlend FadeOut => fadeOut;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend FadeOutLerp => fadeOutLerp;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend FadeOutBeforeProp => fadeOutBeforeProp;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend FadeOutBeforePropLerp => fadeOutBeforePropLerp;

		public FadeOutParamType ParamType { get; private set; }

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public void SetParamType(FadeOutParamType paramType)
		{
			ParamType = paramType;
		}
	}
}
