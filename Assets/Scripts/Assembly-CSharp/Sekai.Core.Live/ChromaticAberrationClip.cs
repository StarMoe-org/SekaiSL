using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class ChromaticAberrationClip : PostEffectClipBase, IPostEffectClip<ChromaticAberrationParamType>
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend _offsetR = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.zero);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend _offsetG = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.zero);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend _offsetB = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.zero);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _scaleR = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _scaleG = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _scaleB = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		public global::Sekai.Timeline.Common.ReferenceVector2Blend OffsetR => _offsetR;

		public global::Sekai.Timeline.Common.ReferenceVector2Blend OffsetG => _offsetG;

		public global::Sekai.Timeline.Common.ReferenceVector2Blend OffsetB => _offsetB;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend ScaleR => _scaleR;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend ScaleG => _scaleG;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend ScaleB => _scaleB;

		public ChromaticAberrationParamType ParamType { get; private set; }

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public void SetParamType(ChromaticAberrationParamType paramType)
		{
			ParamType = paramType;
		}
	}
}
