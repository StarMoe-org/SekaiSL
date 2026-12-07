using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public abstract class PostEffectMixerBehaviourBase<TTrack, TParamType> : global::UnityEngine.Playables.PlayableBehaviour, IPostEffectMixerBehaviour<TTrack, TParamType> where TTrack : IPostEffectTrack<TParamType> where TParamType : global::System.Enum
	{
		private global::UnityEngine.Playables.PlayableDirector _Director;

		private global::UnityEngine.Timeline.TimelineClip[] _TimelineClips;

		private IPostEffect _Target;

		private TTrack _Track;

		protected global::UnityEngine.Playables.PlayableDirector Director
		{
			get
			{
				return _Director;
			}
			private set
			{
				_Director = value;
			}
		}

		protected global::UnityEngine.Timeline.TimelineClip[] TimelineClips
		{
			get
			{
				return _TimelineClips;
			}
			private set
			{
				_TimelineClips = value;
			}
		}

		protected IPostEffect Target
		{
			get
			{
				return _Target;
			}
			private set
			{
				_Target = value;
			}
		}

		protected TTrack Track
		{
			get
			{
				return _Track;
			}
			private set
			{
				_Track = value;
			}
		}

		public void Setup(global::UnityEngine.Playables.PlayableDirector director, global::UnityEngine.Timeline.TimelineClip[] clips, IPostEffect target, TTrack track)
		{
			Director = director;
			TimelineClips = clips;
			Target = target;
			Track = track;
			OnSetupClip(clips);
		}

		public override void OnPlayableCreate(global::UnityEngine.Playables.Playable playable)
		{
			if (this == null)
			{
				throw new global::System.NullReferenceException();
			}
			base.OnPlayableCreate(playable);
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			if (this == null)
			{
				throw new global::System.NullReferenceException();
			}
			base.OnPlayableDestroy(playable);
		}

		private void OnChangeTrack(global::UnityEngine.Timeline.TrackAsset track)
		{
		}

		private void OnDestroyClip(global::UnityEngine.Playables.PlayableAsset clip)
		{
		}

		public override void PrepareFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			TTrack val = default;
			if (Target != null)
			{
				if (Track != null)
				{
					if ((uint)playable.GetCurrentClipIndex() >> 31 << 31 != 0)
					{
						DisablePostEffect(Target, Track.ParamType);
					}
				}
				else
				{
					global::UnityEngine.Debug.LogError("[NullReferenceException] Track is null");
				}
			}
			else
			{
				global::UnityEngine.Debug.LogError("[NullReferenceException] Target(IPostEffect) is null");
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			TTrack val = default;
			if (!(Director == null) && Target != null && Track != null)
			{
				int currentClipIndex = playable.GetCurrentClipIndex();
				if ((uint)currentClipIndex >> 31 << 31 == 0)
				{
					ProcessPostEffect(currentClipIndex, Director.time, Target, Track.ParamType);
				}
			}
		}

		protected abstract void OnSetupClip(global::UnityEngine.Timeline.TimelineClip[] clips);

		protected abstract void DisablePostEffect(IPostEffect target, TParamType paramType);

		protected abstract void ProcessPostEffect(int currentClipIndex, double timelineTimeStamp, IPostEffect target, TParamType paramType);
	}
}
