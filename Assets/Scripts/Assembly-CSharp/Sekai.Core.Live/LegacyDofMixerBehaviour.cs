using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class LegacyDofMixerBehaviour : PostEffectMixerBehaviourBase<IPostEffectTrack<LegacyDofParamType>, LegacyDofParamType>
	{
		private LegacyDofClip[] m_Clips;

		protected override void OnSetupClip(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			if (clips != null)
			{
				m_Clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<LegacyDofClip>().ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends = m_Clips.Select((LegacyDofClip c) => c.TransitionRange).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends2 = m_Clips.Select((LegacyDofClip c) => c.FocalRegion).ToArray();
				bool flag = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends, clips);
				global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends2, clips);
			}
		}

		protected override void DisablePostEffect(IPostEffect target, LegacyDofParamType paramType)
		{
		}

		protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, LegacyDofParamType paramType)
		{
			LegacyDofClip legacyDofClip = m_Clips[currentClipIndex];
			switch (paramType)
			{
			case LegacyDofParamType.TransitionRange:
				target.SetTransitionRange(legacyDofClip.TransitionRange.CalcBlend(timelineTimeStamp));
				break;
			case LegacyDofParamType.FocalRegion:
				target.SetFocalRegion(legacyDofClip.FocalRegion.CalcBlend(timelineTimeStamp));
				break;
			}
		}
	}
}
