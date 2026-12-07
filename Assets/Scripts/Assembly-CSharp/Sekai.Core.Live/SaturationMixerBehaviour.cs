using System;
using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class SaturationMixerBehaviour : PostEffectMixerBehaviourBase<IPostEffectTrack<SaturationParamType>, SaturationParamType>
	{
		private SaturationClip[] m_Clips;

		protected override void OnSetupClip(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			if (clips != null)
			{
				m_Clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<SaturationClip>().ToArray();
				global::Sekai.Timeline.Common.BlendBase<float>.Setup(m_Clips.Select((SaturationClip c) => c.Saturation).ToArray(), clips);
			}
		}

		protected override void DisablePostEffect(IPostEffect target, SaturationParamType paramType)
		{
			if (paramType == SaturationParamType.Saturation)
			{
				target.SetSaturationModuleSaturation(1f);
			}
		}

		protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, SaturationParamType paramType)
		{
			SaturationClip[] clips = m_Clips;
			if ((uint)currentClipIndex >= (uint)clips.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (paramType == SaturationParamType.Saturation)
			{
				target.SetSaturationModuleSaturation(clips[currentClipIndex].Saturation.CalcBlend(timelineTimeStamp));
			}
		}
	}
}
