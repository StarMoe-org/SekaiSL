using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class DirectionalBlurClip : PostEffectClipBase, IPostEffectClip<DirectionalBlurParamType>
	{
		[global::UnityEngine.RangeAttribute(0f, 300f)]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend directionalBlurStrength = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.RangeAttribute(-360f, 360f)]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend directionalBlurDirection = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 300f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend radialBlurStrength = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend radialBlurCenterPosition = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.zero);

		public global::Sekai.Timeline.Common.ReferenceFloatBlend DirectionalBlurStrength => directionalBlurStrength;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend DirectionalBlurDirection => directionalBlurDirection;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend RadialBlurStrength => radialBlurStrength;

		public global::Sekai.Timeline.Common.ReferenceVector2Blend RadialBlurCenterPosition => radialBlurCenterPosition;

		public DirectionalBlurParamType ParamType { get; private set; }

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public void SetParamType(DirectionalBlurParamType paramType)
		{
			ParamType = paramType;
		}
	}
}
