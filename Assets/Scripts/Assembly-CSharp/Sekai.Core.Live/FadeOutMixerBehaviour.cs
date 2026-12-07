using System;
using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class FadeOutMixerBehaviour : PostEffectMixerBehaviourBase<IPostEffectTrack<FadeOutParamType>, FadeOutParamType>
	{
		private FadeOutClip[] m_Clips;

		protected override void OnSetupClip(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			if (clips != null)
			{
				m_Clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<FadeOutClip>().ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends = m_Clips.Select((FadeOutClip c) => c.FadeOut).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends2 = m_Clips.Select((FadeOutClip c) => c.FadeOutLerp).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends3 = m_Clips.Select((FadeOutClip c) => c.FadeOutBeforeProp).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends4 = m_Clips.Select((FadeOutClip c) => c.FadeOutBeforePropLerp).ToArray();
				bool flag = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends, clips);
				bool flag2 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends2, clips);
				bool flag3 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends3, clips);
				global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends4, clips);
			}
		}

		protected override void DisablePostEffect(IPostEffect target, FadeOutParamType paramType)
		{
			if ((uint)paramType <= 3u)
			{
				switch (paramType)
				{
				case FadeOutParamType.FadeOutBeforePropLerp:
					target.SetFadeOutBeforePropLerp(0.5f);
					break;
				case FadeOutParamType.FadeOutBeforeProp:
					target.SetFadeOutBeforeProp(0.5f);
					break;
				case FadeOutParamType.FadeOutLerp:
					target.SetFadeOutLerp(0.5f);
					break;
				default:
					target.SetFadeOut(0.5f);
					break;
				}
			}
		}

		protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, FadeOutParamType paramType)
		{
			FadeOutClip[] clips = m_Clips;
			if ((uint)currentClipIndex >= (uint)clips.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)paramType <= 3u)
			{
				FadeOutClip fadeOutClip = clips[currentClipIndex];
				switch (paramType)
				{
				case FadeOutParamType.FadeOutBeforePropLerp:
					target.SetFadeOutBeforePropLerp(fadeOutClip.FadeOutBeforePropLerp.CalcBlend(timelineTimeStamp));
					break;
				case FadeOutParamType.FadeOutBeforeProp:
					target.SetFadeOutBeforeProp(fadeOutClip.FadeOutBeforeProp.CalcBlend(timelineTimeStamp));
					break;
				case FadeOutParamType.FadeOutLerp:
					target.SetFadeOutLerp(fadeOutClip.FadeOutLerp.CalcBlend(timelineTimeStamp));
					break;
				default:
					target.SetFadeOut(fadeOutClip.FadeOut.CalcBlend(timelineTimeStamp));
					break;
				}
			}
		}
	}
}
