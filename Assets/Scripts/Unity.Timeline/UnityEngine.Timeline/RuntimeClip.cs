using System;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	internal class RuntimeClip : RuntimeClipBase
	{
		private TimelineClip m_Clip;

		private global::UnityEngine.Playables.Playable m_Playable;

		private global::UnityEngine.Playables.Playable m_ParentMixer;

		public override double start => m_Clip.extrapolatedStart;

		public override double duration => m_Clip.extrapolatedDuration;

		public TimelineClip clip => m_Clip;

		public global::UnityEngine.Playables.Playable mixer => m_ParentMixer;

		public global::UnityEngine.Playables.Playable playable => m_Playable;

		public override bool enable
		{
			set
			{
				global::UnityEngine.Playables.PlayState playState = m_Playable.GetPlayState();
				if (value)
				{
					if (playState != global::UnityEngine.Playables.PlayState.Playing)
					{
						m_Playable.Play();
						SetTime(m_Clip.clipIn);
					}
				}
				else if (playState != global::UnityEngine.Playables.PlayState.Paused)
				{
					m_Playable.Pause();
					if (m_ParentMixer.IsValid())
					{
						m_ParentMixer.SetInputWeight(m_Playable, 0f);
					}
				}
			}
		}

		public RuntimeClip(TimelineClip clip, global::UnityEngine.Playables.Playable clipPlayable, global::UnityEngine.Playables.Playable parentMixer)
		{
			Create(clip, clipPlayable, parentMixer);
		}

		private void Create(TimelineClip clip, global::UnityEngine.Playables.Playable clipPlayable, global::UnityEngine.Playables.Playable parentMixer)
		{
			m_Clip = clip;
			m_Playable = clipPlayable;
			m_ParentMixer = parentMixer;
			clipPlayable.Pause();
		}

		public void SetTime(double time)
		{
			m_Playable.SetTime(time);
		}

		public void SetDuration(double duration)
		{
			m_Playable.SetDuration(duration);
		}

		public override void EvaluateAt(double localTime, global::UnityEngine.Playables.FrameData frameData)
		{
			enable = true;
			if (((global::UnityEngine.Playables.FrameData)frameData).timeLooped)
			{
				SetTime(m_Clip.clipIn);
				SetTime(m_Clip.clipIn);
			}
			bool flag = m_Clip.IsPreExtrapolatedTime(localTime);
			TimelineClip timelineClip = m_Clip;
			float weight;
			if (flag)
			{
				weight = timelineClip.EvaluateMixIn((float)timelineClip.start);
			}
			else
			{
				bool flag2 = timelineClip.IsPostExtrapolatedTime(localTime);
				TimelineClip timelineClip2 = m_Clip;
				weight = ((!flag2) ? (timelineClip2.EvaluateMixIn(localTime) * m_Clip.EvaluateMixOut(localTime)) : timelineClip2.EvaluateMixOut((float)(timelineClip2.start + timelineClip2.duration)));
			}
			if (m_ParentMixer.IsValid())
			{
				m_ParentMixer.SetInputWeight(m_Playable, weight);
			}
			double num = m_Clip.ToLocalTime(localTime);
			if (num >= -5E-13)
			{
				SetTime(num);
			}
			SetDuration(m_Clip.extrapolatedDuration);
		}

		public override void DisableAt(double localTime, double rootDuration, global::UnityEngine.Playables.FrameData frameData)
		{
			double num = global::System.Math.Min(localTime, (double)new DiscreteTime(intervalEnd));
			if (((global::UnityEngine.Playables.FrameData)frameData).timeLooped)
			{
				num = global::System.Math.Min(num, rootDuration);
			}
			double num2 = m_Clip.ToLocalTime(num);
			if (num2 > -5E-13)
			{
				SetTime(num2);
			}
			enable = false;
		}
	}
}
