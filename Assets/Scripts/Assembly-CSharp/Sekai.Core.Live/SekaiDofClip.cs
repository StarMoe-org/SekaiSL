using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class SekaiDofClip : PostEffectClipBase, IPostEffectClip<SekaiDofParamType>
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 32f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend aperture = new global::Sekai.Timeline.Common.ReferenceFloatBlend(32f);

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 300f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend focalLength = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceBoolParam disableForeBokeh = new global::Sekai.Timeline.Common.ReferenceBoolParam();

		public global::Sekai.Timeline.Common.ReferenceFloatBlend Aperture => aperture;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend FocalLength => focalLength;

		public global::Sekai.Timeline.Common.ReferenceBoolParam DisableForeBokeh => disableForeBokeh;

		public SekaiDofParamType ParamType { get; private set; }

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public void SetParamType(SekaiDofParamType paramType)
		{
			ParamType = paramType;
		}
	}
}
