using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class ScreenDistortionClip : PostEffectClipBase, IPostEffectClip<ScreenDistortionParamType>
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend intensity = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend scale = new global::Sekai.Timeline.Common.ReferenceFloatBlend(5f);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend offset = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceBoolParam useNoiseTexture = new global::Sekai.Timeline.Common.ReferenceBoolParam();

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Texture2D noiseTexture;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend noiseTextureScale = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.one);

		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend noiseUVScrollSpeed = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.zero);

		public global::Sekai.Timeline.Common.ReferenceFloatBlend Intensity => intensity;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend Scale => scale;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend Offset => offset;

		public global::Sekai.Timeline.Common.ReferenceBoolParam UseNoiseTexture => useNoiseTexture;

		public global::UnityEngine.Texture2D NoiseTexture => noiseTexture;

		public global::Sekai.Timeline.Common.ReferenceVector2Blend NoiseTextureScale => noiseTextureScale;

		public global::Sekai.Timeline.Common.ReferenceVector2Blend NoiseUVScrollSpeed => noiseUVScrollSpeed;

		public ScreenDistortionParamType ParamType { get; private set; }

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public void SetParamType(ScreenDistortionParamType paramType)
		{
			ParamType = paramType;
		}
	}
}
