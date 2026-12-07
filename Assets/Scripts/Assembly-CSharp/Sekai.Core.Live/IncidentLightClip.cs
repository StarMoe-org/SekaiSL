using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class IncidentLightClip : PostEffectClipBase, IPostEffectClip<IncidentLightOrder>
	{
		[global::System.SerializableAttribute]
		public enum IncidentLight
		{
			Flare,
			Para
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Core.Live.IncidentLightClip.IncidentLight> incidentLightType = new global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Core.Live.IncidentLightClip.IncidentLight>(IncidentLight.Flare);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceColorBlend incidentLightColor = new global::Sekai.Timeline.Common.ReferenceColorBlend(new global::UnityEngine.Color
		{
			a = 1f
		});

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceVector2Blend incidentLightPosition = new global::Sekai.Timeline.Common.ReferenceVector2Blend(global::UnityEngine.Vector2.zero);

		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend incidentLightLength = new global::Sekai.Timeline.Common.ReferenceFloatBlend();

		public global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Core.Live.IncidentLightClip.IncidentLight> IncidentLightType => incidentLightType;

		public global::Sekai.Timeline.Common.ReferenceColorBlend IncidentLightColor => incidentLightColor;

		public global::Sekai.Timeline.Common.ReferenceVector2Blend IncidentLightPosition => incidentLightPosition;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend IncidentLightLength => incidentLightLength;

		public IncidentLightOrder ParamType { get; private set; }

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public void SetParamType(IncidentLightOrder paramType)
		{
			ParamType = paramType;
		}
	}
}
