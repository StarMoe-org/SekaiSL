using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class IncidentLightMixerBehaviour : PostEffectMixerBehaviourBase<IPostEffectTrack<IncidentLightOrder>, IncidentLightOrder>
	{
		private IncidentLightClip[] m_Clips;

		protected override void OnSetupClip(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			if (clips != null)
			{
				m_Clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<IncidentLightClip>().ToArray();
				global::Sekai.Timeline.Common.ReferenceColorBlend[] blends = m_Clips.Select((IncidentLightClip c) => c.IncidentLightColor).ToArray();
				global::Sekai.Timeline.Common.ReferenceVector2Blend[] blends2 = m_Clips.Select((IncidentLightClip c) => c.IncidentLightPosition).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends3 = m_Clips.Select((IncidentLightClip c) => c.IncidentLightLength).ToArray();
				bool flag = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Color>.Setup(blends, clips);
				bool flag2 = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(blends2, clips);
				global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends3, clips);
			}
		}

		protected override void DisablePostEffect(IPostEffect target, IncidentLightOrder paramType)
		{
			target.SetIncidentLight(position: global::UnityEngine.Vector2.zero, order: (int)paramType, incidentLightType: 0, color: new global::UnityEngine.Color
			{
				a = 1f
			}, length: 0f);
		}

		protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, IncidentLightOrder paramType)
		{
			IncidentLightClip incidentLightClip = m_Clips[currentClipIndex];
			global::Sekai.Timeline.Common.ReferenceEnumParam<global::Sekai.Core.Live.IncidentLightClip.IncidentLight> incidentLightType = incidentLightClip.IncidentLightType;
			target.SetIncidentLight((int)paramType, (int)incidentLightType.Param, incidentLightClip.IncidentLightColor.CalcBlend(timelineTimeStamp), incidentLightClip.IncidentLightPosition.CalcBlend(timelineTimeStamp), incidentLightClip.IncidentLightLength.CalcBlend(timelineTimeStamp));
		}
	}
}
