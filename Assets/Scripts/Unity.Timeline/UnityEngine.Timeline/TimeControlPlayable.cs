using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	public class TimeControlPlayable : global::UnityEngine.Playables.PlayableBehaviour
	{
		private ITimeControl m_timeControl;

		private bool m_started;

		public static global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimeControlPlayable> Create(global::UnityEngine.Playables.PlayableGraph graph, ITimeControl timeControl)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimeControlPlayable> result;
			if (timeControl == null)
			{
				result = global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimeControlPlayable>.Null;
			}
			else
			{
				result = global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimeControlPlayable>.Create(graph);
				result.GetBehaviour().m_timeControl = timeControl;
			}
			return result;
		}

		public void Initialize(ITimeControl timeControl)
		{
			m_timeControl = timeControl;
		}

		public override void PrepareFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			m_timeControl?.SetTime(playable.GetTime());
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			ITimeControl timeControl = m_timeControl;
			if (timeControl != null && !m_started)
			{
				timeControl.OnControlTimeStart();
				m_started = true;
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			ITimeControl timeControl = m_timeControl;
			if (timeControl != null && m_started)
			{
				timeControl.OnControlTimeStop();
				m_started = false;
			}
		}
	}
}
