using System;
using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class SekaiDofMixerBehaviour : PostEffectMixerBehaviourBase<IPostEffectTrack<SekaiDofParamType>, SekaiDofParamType>
	{
		private SekaiDofClip[] m_Clips;

		protected override void OnSetupClip(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			if (clips != null)
			{
				m_Clips = clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<SekaiDofClip>().ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends = m_Clips.Select((SekaiDofClip c) => c.Aperture).ToArray();
				global::Sekai.Timeline.Common.ReferenceFloatBlend[] blends2 = m_Clips.Select((SekaiDofClip c) => c.FocalLength).ToArray();
				global::Sekai.Timeline.Common.ReferenceBoolParam[] array = m_Clips.Select((SekaiDofClip c) => c.DisableForeBokeh).ToArray();
				bool flag = global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends, clips);
				global::Sekai.Timeline.Common.BlendBase<float>.Setup(blends2, clips);
			}
		}

		protected override void DisablePostEffect(IPostEffect target, SekaiDofParamType paramType)
		{
			switch (paramType)
			{
			case SekaiDofParamType.Aperture:
				target.SetAperture(32f);
				break;
			case SekaiDofParamType.FocalLength:
				target.SetFocalLength(0f);
				break;
			case SekaiDofParamType.DisableForeBokeh:
				target.SetDisableForeBokeh(disableForeBokeh: false);
				break;
			}
		}

		protected override void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, SekaiDofParamType paramType)
		{
			SekaiDofClip[] clips = m_Clips;
			if ((uint)currentClipIndex >= (uint)clips.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (paramType != SekaiDofParamType.DisableForeBokeh)
			{
				SekaiDofClip sekaiDofClip = clips[currentClipIndex];
				switch (paramType)
				{
				case SekaiDofParamType.Aperture:
					target.SetAperture(sekaiDofClip.Aperture.CalcBlend(timelineTimeStamp));
					break;
				case SekaiDofParamType.FocalLength:
					target.SetFocalLength(sekaiDofClip.FocalLength.CalcBlend(timelineTimeStamp));
					break;
				}
			}
			else
			{
				target.SetDisableForeBokeh(disableForeBokeh: true);
			}
		}
	}
}
