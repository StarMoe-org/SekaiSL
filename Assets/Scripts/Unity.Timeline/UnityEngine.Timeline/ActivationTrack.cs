using System;
using System.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.ExcludeFromPresetAttribute]
	[TrackBindingType(typeof(global::UnityEngine.GameObject))]
	[TrackClipType(typeof(ActivationPlayableAsset))]
	public class ActivationTrack : TrackAsset
	{
		public enum PostPlaybackState
		{
			Active,
			Inactive,
			Revert,
			LeaveAsIs
		}

		[global::UnityEngine.SerializeField]
		private PostPlaybackState m_PostPlaybackState = PostPlaybackState.LeaveAsIs;

		private ActivationMixerPlayable m_ActivationMixer;

		public PostPlaybackState postPlaybackState
		{
			get
			{
				return m_PostPlaybackState;
			}
			set
			{
				ActivationMixerPlayable activationMixer = m_ActivationMixer;
				m_PostPlaybackState = value;
				if (activationMixer != null)
				{
					activationMixer.postPlaybackState = value;
				}
			}
		}

		internal override bool CanCompileClips()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> list = m_Clips;
			if (list != null)
			{
				if (list.Count == 0)
				{
					return true;
				}
				return base.CanCompileClips();
			}
			return true;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.ActivationMixerPlayable> scriptPlayable = ActivationMixerPlayable.Create(graph, inputCount);
			m_ActivationMixer = scriptPlayable.GetBehaviour();
			ActivationMixerPlayable activationMixer = m_ActivationMixer;
			if (activationMixer != null)
			{
				activationMixer.postPlaybackState = m_PostPlaybackState;
			}
			return scriptPlayable;
		}

		internal void UpdateTrackMode()
		{
			ActivationMixerPlayable activationMixer = m_ActivationMixer;
			if (activationMixer != null)
			{
				activationMixer.postPlaybackState = m_PostPlaybackState;
			}
		}

		public override void GatherProperties(global::UnityEngine.Playables.PlayableDirector director, IPropertyCollector driver)
		{
			global::UnityEngine.GameObject gameObjectBinding = GetGameObjectBinding(director);
			if (gameObjectBinding != null)
			{
				driver.AddFromName(gameObjectBinding, "m_IsActive");
			}
		}

		protected override void OnCreateClip(TimelineClip clip)
		{
			clip.displayName = "Active";
		}
	}
}
