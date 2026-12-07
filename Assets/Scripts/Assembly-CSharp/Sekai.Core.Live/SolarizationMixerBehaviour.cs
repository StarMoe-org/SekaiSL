using System;
using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class SolarizationMixerBehaviour : PostEffectMixerBehaviourBase<IPostEffectTrack<SolarizationParamType>, SolarizationParamType>
	{
		private SolarizationClip[] m_Clips;

		protected override void OnSetupClip(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			if (clips != null)
			{
				m_Clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<SolarizationClip>().ToArray();
				global::Sekai.Timeline.Common.BlendBase<float>.Setup(m_Clips.Select((SolarizationClip c) => c.Solarization).ToArray(), clips);
			}
		}

		protected override void DisablePostEffect(IPostEffect target, SolarizationParamType paramType)
		{
			if (paramType == SolarizationParamType.Solarization)
			{
				target.SetSolarization(0f);
			}
		}

		protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, SolarizationParamType paramType)
		{
			SolarizationClip[] clips = m_Clips;
			if ((uint)currentClipIndex >= (uint)clips.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (paramType == SolarizationParamType.Solarization)
			{
				target.SetSolarization(clips[currentClipIndex].Solarization.CalcBlend(timelineTimeStamp));
			}
		}
	}
}
