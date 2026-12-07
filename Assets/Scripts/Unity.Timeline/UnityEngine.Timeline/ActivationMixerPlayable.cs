using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	internal class ActivationMixerPlayable : global::UnityEngine.Playables.PlayableBehaviour
	{
		private ActivationTrack.PostPlaybackState m_PostPlaybackState;

		private bool m_BoundGameObjectInitialStateIsActive;

		private global::UnityEngine.GameObject m_BoundGameObject;

		public ActivationTrack.PostPlaybackState postPlaybackState
		{
			get
			{
				return m_PostPlaybackState;
			}
			set
			{
				m_PostPlaybackState = value;
			}
		}

		public static global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.ActivationMixerPlayable> Create(global::UnityEngine.Playables.PlayableGraph graph, int inputCount)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.ActivationMixerPlayable>.Create(graph, inputCount);
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			if (!(m_BoundGameObject == null))
			{
				global::UnityEngine.GameObject boundGameObject;
				bool active;
				switch (m_PostPlaybackState)
				{
				default:
					return;
				case ActivationTrack.PostPlaybackState.Active:
					boundGameObject = m_BoundGameObject;
					active = true;
					break;
				case ActivationTrack.PostPlaybackState.Inactive:
					boundGameObject = m_BoundGameObject;
					active = false;
					break;
				case ActivationTrack.PostPlaybackState.Revert:
					boundGameObject = m_BoundGameObject;
					active = m_BoundGameObjectInitialStateIsActive;
					break;
				}
				boundGameObject.SetActive(active);
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (m_BoundGameObject == null)
			{
				if (playerData != null)
				{
					m_BoundGameObject = playerData as global::UnityEngine.GameObject;
					global::UnityEngine.GameObject gameObject = playerData as global::UnityEngine.GameObject;
				}
				else
				{
					m_BoundGameObject = null;
				}
				m_BoundGameObjectInitialStateIsActive = m_BoundGameObject != null && m_BoundGameObject.activeSelf;
			}
			if (m_BoundGameObject == null)
			{
				return;
			}
			int inputCount = playable.GetInputCount();
			bool active;
			if (inputCount >= 1)
			{
				if (playable.GetInputWeight(0) > 0f)
				{
					active = true;
				}
				else
				{
					int num = 1;
					while (true)
					{
						if (inputCount != num)
						{
							if (!(playable.GetInputWeight(num) > 0f))
							{
								num++;
								continue;
							}
							active = num < inputCount;
							break;
						}
						active = num < inputCount;
						break;
					}
				}
			}
			else
			{
				active = false;
			}
			m_BoundGameObject.SetActive(active);
		}
	}
}
