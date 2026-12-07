using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class MeshFlareParaClip : PostEffectClipBase
	{
		[global::System.SerializableAttribute]
		public enum MeshBlendMode
		{
			Overwrite,
			Add,
			TransparentAdd,
			AlphaBlend,
			Multiply,
			MultiplyAdd
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode> meshFlareParaBlendMode = new global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode>(MeshBlendMode.Overwrite);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceColorBlend meshFlareParaColor = new global::Sekai.Timeline.Common.ReferenceColorBlend(new global::UnityEngine.Color
		{
			a = 1f
		});

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector3Blend meshFlareParaPosition = new global::Sekai.Timeline.Common.ReferenceVector3Blend(global::UnityEngine.Vector3.zero);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend meshFlareParaRadius = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.zero);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend meshFlareParaTheta = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend meshFlareParaTiling = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.one);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceBoolParam meshFlareParaZTest = new global::Sekai.Timeline.Common.ReferenceBoolParam();

		public global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Core.Live.MeshFlareParaClip.MeshBlendMode> MeshFlareParaBlendMode => meshFlareParaBlendMode;

		public global::Sekai.Timeline.Common.ReferenceColorBlend MeshFlareParaColor => meshFlareParaColor;

		public global::Sekai.Timeline.Common.ReferenceVector3Blend MeshFlareParaPosition => meshFlareParaPosition;

		public global::Sekai.Timeline.Common.ReferenceVector2Blend MeshFlareParaRadius => meshFlareParaRadius;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend MeshFlareParaTheta => meshFlareParaTheta;

		public global::Sekai.Timeline.Common.ReferenceVector2Blend MeshFlareParaTiling => meshFlareParaTiling;

		public global::Sekai.Timeline.Common.ReferenceBoolParam MeshFlareParaZTest => meshFlareParaZTest;

		public MeshFlareParaOrder ParamType { get; private set; }

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public void SetParamType(MeshFlareParaOrder paramType)
		{
			ParamType = paramType;
		}
	}
}
