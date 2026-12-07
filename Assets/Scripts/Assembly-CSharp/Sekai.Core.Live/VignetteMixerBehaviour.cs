using System;
using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class VignetteMixerBehaviour : PostEffectMixerBehaviourBase<IPostEffectTrack<VignetteParamType>, VignetteParamType>
	{
		private VignetteClip[] m_Clips;

		protected override void OnSetupClip(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			if (clips != null)
			{
				m_Clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<VignetteClip>().ToArray();
				global::Sekai.Timeline.Common.ReferenceColorBlend[] blends = m_Clips.Select((VignetteClip c) => c.Color).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends2 = m_Clips.Select((VignetteClip c) => c.CenterX).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends3 = m_Clips.Select((VignetteClip c) => c.CenterY).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends4 = m_Clips.Select((VignetteClip c) => c.Intensity).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends5 = m_Clips.Select((VignetteClip c) => c.smoothness).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends6 = m_Clips.Select((VignetteClip c) => c.roundness).ToArray();
				bool flag = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Color>.Setup(blends, clips);
				bool flag2 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends2, clips);
				bool flag3 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends3, clips);
				bool flag4 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends4, clips);
				bool flag5 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends5, clips);
				global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends6, clips);
			}
		}

		protected override void DisablePostEffect(IPostEffect target, VignetteParamType paramType)
		{
			target.SetVignetteIntensity(0f);
		}

		protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, VignetteParamType paramType)
		{
			VignetteClip[] clips = m_Clips;
			if ((uint)currentClipIndex >= (uint)clips.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (paramType == VignetteParamType.Default)
			{
				VignetteClip vignetteClip = clips[currentClipIndex];
				target.SetVignetteColor(vignetteClip.Color.CalcBlend(timelineTimeStamp));
				target.SetVignetteCenterX(vignetteClip.CenterX.CalcBlend(timelineTimeStamp));
				target.SetVignetteCenterY(vignetteClip.CenterY.CalcBlend(timelineTimeStamp));
				target.SetVignetteIntensity(vignetteClip.Intensity.CalcBlend(timelineTimeStamp));
				target.SetVignetteSmoothness(vignetteClip.smoothness.CalcBlend(timelineTimeStamp));
				target.SetVignetteRoundness(vignetteClip.roundness.CalcBlend(timelineTimeStamp));
			}
		}
	}
}
