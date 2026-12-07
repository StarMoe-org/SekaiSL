using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	public class ActivationControlPlayable : global::UnityEngine.Playables.PlayableBehaviour
	{
		public enum PostPlaybackState
		{
			Active,
			Inactive,
			Revert
		}

		private enum InitialState
		{
			Unset,
			Active,
			Inactive
		}

		public global::UnityEngine.GameObject gameObject;

		public PostPlaybackState postPlayback = PostPlaybackState.Revert;

		private InitialState m_InitialState;

		public static global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.ActivationControlPlayable> Create(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, PostPlaybackState postPlaybackState)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.ActivationControlPlayable> result;
			if (!(gameObject == null))
			{
				result = global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.ActivationControlPlayable>.Create(graph);
				ActivationControlPlayable behaviour = result.GetBehaviour();
				behaviour.gameObject = gameObject;
				behaviour.postPlayback = postPlaybackState;
			}
			else
			{
				result = global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.ActivationControlPlayable>.Null;
			}
			return result;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (!(gameObject == null))
			{
				gameObject.SetActive(value: true);
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (gameObject != null && ((global::UnityEngine.Playables.FrameData)info).effectivePlayState == global::UnityEngine.Playables.PlayState.Paused)
			{
				gameObject.SetActive(value: false);
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object userData)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(value: true);
			}
		}

		public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
		{
			if (gameObject != null && m_InitialState == InitialState.Unset)
			{
				m_InitialState = (gameObject.activeSelf ? InitialState.Active : InitialState.Inactive);
			}
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			if (this.gameObject == null)
			{
				return;
			}
			InitialState initialState = m_InitialState;
			if (initialState != InitialState.Unset)
			{
				global::UnityEngine.GameObject gameObject;
				bool active;
				switch (postPlayback)
				{
				default:
					return;
				case PostPlaybackState.Active:
					gameObject = this.gameObject;
					active = true;
					break;
				case PostPlaybackState.Inactive:
					gameObject = this.gameObject;
					active = false;
					break;
				case PostPlaybackState.Revert:
					gameObject = this.gameObject;
					active = initialState == InitialState.Active;
					break;
				}
				gameObject.SetActive(active);
			}
		}
	}
}
