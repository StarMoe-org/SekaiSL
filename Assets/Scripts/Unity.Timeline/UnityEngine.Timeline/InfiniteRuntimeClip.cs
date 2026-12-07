using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	internal class InfiniteRuntimeClip : RuntimeElement
	{
		private global::UnityEngine.Playables.Playable m_Playable;

		private static readonly long kIntervalEnd = DiscreteTime.GetNearestTick(TimelineClip.kMaxTimeValue);

		public override long intervalStart => 0L;

		public override long intervalEnd => kIntervalEnd;

		public override bool enable
		{
			set
			{
				global::UnityEngine.Playables.Playable playable = m_Playable;
				if (value)
				{
					playable.Play();
				}
				else
				{
					playable.Pause();
				}
			}
		}

		public InfiniteRuntimeClip(global::UnityEngine.Playables.Playable playable)
		{
			m_Playable = playable;
		}

		public override void EvaluateAt(double localTime, global::UnityEngine.Playables.FrameData frameData)
		{
			m_Playable.SetTime(localTime);
		}

		public override void DisableAt(double localTime, double rootDuration, global::UnityEngine.Playables.FrameData frameData)
		{
			m_Playable.SetTime(localTime);
			enable = false;
		}
	}
}
