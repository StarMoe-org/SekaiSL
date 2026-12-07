using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class LightOverlayClip : PostEffectClipBase, IPostEffectClip<LightOverlayParamType>
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceColorBlend brightColor = new global::Sekai.Timeline.Common.ReferenceColorBlend(new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		});

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceColorBlend darkColor = new global::Sekai.Timeline.Common.ReferenceColorBlend(new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		});

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend brightPosition = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.zero);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend darkPosition = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.zero);

		public global::Sekai.Timeline.Common.ReferenceColorBlend BrightColor => brightColor;

		public global::Sekai.Timeline.Common.ReferenceColorBlend DarkColor => darkColor;

		public global::Sekai.Timeline.Common.ReferenceVector2Blend BrightPosition => brightPosition;

		public global::Sekai.Timeline.Common.ReferenceVector2Blend DarkPosition => darkPosition;

		public LightOverlayParamType ParamType { get; private set; }

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public void SetParamType(LightOverlayParamType paramType)
		{
			ParamType = paramType;
		}
	}
}
