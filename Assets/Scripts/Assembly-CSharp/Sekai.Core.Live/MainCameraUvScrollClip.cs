using System;
using Sekai.Timeline.Common;
using UnityEngine;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class MainCameraUvScrollClip : PostEffectClipBase, IPostEffectClip<MainCameraUvScrollParamType>
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend scrollOffset = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.zero);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Core.Live.MainCameraUvScrollWrapMode> wrapMode = new global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Core.Live.MainCameraUvScrollWrapMode>(MainCameraUvScrollWrapMode.Clamp);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceBoolParam applyToScreenPos = new global::Sekai.Timeline.Common.ReferenceBoolParam();

		public global::Sekai.Timeline.Common.ReferenceVector2Blend ScrollOffset => scrollOffset;

		public global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Core.Live.MainCameraUvScrollWrapMode> WrapMode => wrapMode;

		public global::Sekai.Timeline.Common.ReferenceBoolParam ApplyToScreenPos => applyToScreenPos;

		public MainCameraUvScrollParamType ParamType { get; private set; }

		public void SetParamType(MainCameraUvScrollParamType paramType)
		{
			ParamType = paramType;
		}
	}
}
