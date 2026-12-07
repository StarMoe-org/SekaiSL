using System;
using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class LightOverlayMixerBehaviour : PostEffectMixerBehaviourBase<IPostEffectTrack<LightOverlayParamType>, LightOverlayParamType>
	{
		private LightOverlayClip[] m_Clips;

		protected override void OnSetupClip(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			if (clips != null)
			{
				m_Clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<LightOverlayClip>().ToArray();
				global::Sekai.Timeline.Common.ReferenceColorBlend[] blends = m_Clips.Select((LightOverlayClip c) => c.BrightColor).ToArray();
				global::Sekai.Timeline.Common.ReferenceColorBlend[] blends2 = m_Clips.Select((LightOverlayClip c) => c.DarkColor).ToArray();
				global::Sekai.Timeline.Common.ReferenceVector2Blend[] blends3 = m_Clips.Select((LightOverlayClip c) => c.BrightPosition).ToArray();
				global::Sekai.Timeline.Common.ReferenceVector2Blend[] blends4 = m_Clips.Select((LightOverlayClip c) => c.DarkPosition).ToArray();
				bool flag = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Color>.Setup(blends, clips);
				bool flag2 = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Color>.Setup(blends2, clips);
				bool flag3 = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(blends3, clips);
				global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(blends4, clips);
			}
		}

		protected override void DisablePostEffect(IPostEffect target, LightOverlayParamType paramType)
		{
			switch (paramType)
			{
			case LightOverlayParamType.BrightColor:
				target.SetLightOverlayBrightColor(new global::UnityEngine.Color
				{
					r = 0.5f,
					g = 0.5f,
					b = 0.5f,
					a = 1f
				});
				break;
			case LightOverlayParamType.DarkColor:
				target.SetLightOverlayDarkColor(new global::UnityEngine.Color
				{
					r = 0.5f,
					g = 0.5f,
					b = 0.5f,
					a = 1f
				});
				break;
			}
		}

		protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, LightOverlayParamType paramType)
		{
			LightOverlayClip[] clips = m_Clips;
			if ((uint)currentClipIndex >= (uint)clips.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)paramType <= 3u)
			{
				LightOverlayClip lightOverlayClip = clips[currentClipIndex];
				switch (paramType)
				{
				case LightOverlayParamType.DarkPosition:
					target.SetLightOverlayDarkPosition(lightOverlayClip.DarkPosition.CalcBlend(timelineTimeStamp));
					break;
				case LightOverlayParamType.BrightPosition:
					target.SetLightOverlayBrightPosition(lightOverlayClip.BrightPosition.CalcBlend(timelineTimeStamp));
					break;
				case LightOverlayParamType.DarkColor:
					target.SetLightOverlayDarkColor(lightOverlayClip.DarkColor.CalcBlend(timelineTimeStamp));
					break;
				default:
					target.SetLightOverlayBrightColor(lightOverlayClip.BrightColor.CalcBlend(timelineTimeStamp));
					break;
				}
			}
		}
	}
}
