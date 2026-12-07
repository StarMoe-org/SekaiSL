using System;
using UnityEngine.Audio;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	internal class ScheduleRuntimeClip : RuntimeClipBase
	{
		private TimelineClip m_Clip;

		private global::UnityEngine.Playables.Playable m_Playable;

		private global::UnityEngine.Playables.Playable m_ParentMixer;

		private double m_StartDelay;

		private double m_FinishTail;

		private bool m_Started;

		public override double start => global::System.Math.Max(0.0, m_Clip.start - m_StartDelay);

		public override double duration
		{
			get
			{
				TimelineClip timelineClip = m_Clip;
				double num = timelineClip.duration;
				double num2 = timelineClip.start;
				return num + m_FinishTail + num2 - start;
			}
		}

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
					}
				}
				else
				{
					if (playState == global::UnityEngine.Playables.PlayState.Paused)
					{
						m_Started = value & m_Started;
						return;
					}
					m_Playable.Pause();
					if (!m_ParentMixer.IsValid())
					{
						m_Started = value & m_Started;
						return;
					}
					m_ParentMixer.SetInputWeight(m_Playable, 0f);
				}
				m_Started = value & m_Started;
			}
		}

		public void SetTime(double time)
		{
			m_Playable.SetTime(time);
		}

		public ScheduleRuntimeClip(TimelineClip clip, global::UnityEngine.Playables.Playable clipPlayable, global::UnityEngine.Playables.Playable parentMixer, double startDelay = 0.2, double finishTail = 0.1)
		{
			Create(clip, clipPlayable, parentMixer, startDelay, finishTail);
		}

		private void Create(TimelineClip clip, global::UnityEngine.Playables.Playable clipPlayable, global::UnityEngine.Playables.Playable parentMixer, double startDelay, double finishTail)
		{
			m_Clip = clip;
			m_Playable = clipPlayable;
			m_ParentMixer = parentMixer;
			m_StartDelay = startDelay;
			m_FinishTail = finishTail;
			clipPlayable.Pause();
		}

		public override void EvaluateAt(double localTime, global::UnityEngine.Playables.FrameData frameData)
		{
			global::UnityEngine.Playables.FrameData frameData2 = frameData;
			if (frameData2.timeHeld)
			{
				enable = false;
				return;
			}
			int num = (frameData2.seekOccurred ? 1 : (frameData2.timeLooped ? 1 : (((frameData2.evaluationType == global::UnityEngine.Playables.FrameData.EvaluationType.Evaluate) ? 1 : 0) & 1)));
			if (start + duration - m_FinishTail < localTime)
			{
				return;
			}
			float num2 = m_Clip.EvaluateMixIn(localTime);
			float num3 = m_Clip.EvaluateMixOut(localTime);
			if (m_ParentMixer.IsValid())
			{
				m_ParentMixer.SetInputWeight(m_Playable, num2 * num3);
			}
			if ((num | ((m_Started ? 1 : 0) ^ 1)) != 0)
			{
				TimelineClip timelineClip = m_Clip;
				double startTime = timelineClip.ToLocalTime(global::System.Math.Max(localTime, timelineClip.start));
				double num4 = global::System.Math.Max(m_Clip.start - localTime, 0.0);
				double timeScale = m_Clip.timeScale;
				TimelineClip timelineClip2 = m_Clip;
				double num5 = timelineClip2.duration;
				double timeScale2 = timelineClip2.timeScale;
				if (m_Playable.IsPlayableOfType<global::UnityEngine.Audio.AudioClipPlayable>())
				{
					((global::UnityEngine.Audio.AudioClipPlayable)m_Playable).Seek(startTime, num4 * timeScale, num5 * timeScale2);
				}
				m_Started = true;
			}
		}

		public override void DisableAt(double localTime, double rootDuration, global::UnityEngine.Playables.FrameData frameData)
		{
			enable = false;
		}
	}
}
