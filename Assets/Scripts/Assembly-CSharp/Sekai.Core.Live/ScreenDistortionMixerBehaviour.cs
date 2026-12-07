using System;
using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class ScreenDistortionMixerBehaviour : PostEffectMixerBehaviourBase<IPostEffectTrack<ScreenDistortionParamType>, ScreenDistortionParamType>
	{
		private ScreenDistortionClip[] m_Clips;

		protected override void OnSetupClip(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			if (clips != null)
			{
				m_Clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<ScreenDistortionClip>().ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends = m_Clips.Select((ScreenDistortionClip c) => c.Intensity).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends2 = m_Clips.Select((ScreenDistortionClip c) => c.Scale).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends3 = m_Clips.Select((ScreenDistortionClip c) => c.Offset).ToArray();
				global::Sekai.Timeline.Common.ReferenceVector2Blend[] blends4 = m_Clips.Select((ScreenDistortionClip c) => c.NoiseTextureScale).ToArray();
				global::Sekai.Timeline.Common.ReferenceVector2Blend[] blends5 = m_Clips.Select((ScreenDistortionClip c) => c.NoiseUVScrollSpeed).ToArray();
				bool flag = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends, clips);
				bool flag2 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends2, clips);
				bool flag3 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends3, clips);
				bool flag4 = global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(blends4, clips);
				global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Vector2>.Setup(blends5, clips);
			}
		}

		protected override void DisablePostEffect(IPostEffect target, ScreenDistortionParamType paramType)
		{
			target.SetDistortionIntensity(0f);
			target.SetDistortionUseNoiseTexture(value: false);
		}

		protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, ScreenDistortionParamType paramType)
		{
			ScreenDistortionClip[] clips = m_Clips;
			if ((uint)currentClipIndex >= (uint)clips.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)paramType <= 3u)
			{
				ScreenDistortionClip screenDistortionClip = clips[currentClipIndex];
				switch (paramType)
				{
				case ScreenDistortionParamType.Texture:
					target.SetDistortionUseNoiseTexture(screenDistortionClip.UseNoiseTexture.Param);
					target.SetDistortionTexture(screenDistortionClip.NoiseTexture);
					target.SetDistortionNoiseTextureScale(screenDistortionClip.NoiseTextureScale.CalcBlend(timelineTimeStamp));
					target.SetDistortionNoiseUVScrollSpeed(screenDistortionClip.NoiseUVScrollSpeed.CalcBlend(timelineTimeStamp));
					target.SetDistortionTime((float)timelineTimeStamp);
					break;
				case ScreenDistortionParamType.Offset:
					target.SetDistortionOffset(screenDistortionClip.Offset.CalcBlend(timelineTimeStamp));
					break;
				case ScreenDistortionParamType.Scale:
					target.SetDistortionScale(screenDistortionClip.Scale.CalcBlend(timelineTimeStamp));
					break;
				default:
					target.SetDistortionIntensity(screenDistortionClip.Intensity.CalcBlend(timelineTimeStamp));
					break;
				}
			}
		}
	}
}
