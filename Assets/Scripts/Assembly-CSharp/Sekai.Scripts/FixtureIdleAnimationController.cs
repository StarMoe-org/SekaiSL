using System.Collections.Generic;
using CP;
using Sekai.Extensions;
using Sekai.Mysekai;

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Scripts
{
	public class FixtureIdleAnimationController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		private global::UnityEngine.Timeline.TimelineAsset _timelineAsset;

		private global::System.Collections.Generic.HashSet<string> _seBundleList = new global::System.Collections.Generic.HashSet<string>();

		public void Setup()
		{
			global::UnityEngine.Playables.PlayableAsset playableAsset = _playableDirector.playableAsset;
			global::UnityEngine.Timeline.TimelineAsset timelineAsset = ((playableAsset is null) ? null : (playableAsset as global::UnityEngine.Timeline.TimelineAsset));
			if (timelineAsset == null)
			{
				global::UnityEngine.Playables.PlayableDirector playableDirector = _playableDirector;
				global::CP.LogUtility.OnError("TimelineAsset is null. PlayableDirector: " + playableDirector.name);
			}
			else
			{
				_timelineAsset = timelineAsset;
				LoadSoundData();
			}
		}

		public void SetPlayableDirector(global::UnityEngine.Playables.PlayableDirector playableDirector)
		{
			_playableDirector = playableDirector;
		}

		

		

		private void LoadSoundData()
		{
			_seBundleList = CollectSeBundle();
			if (_seBundleList.IsNullOrEmpty())
			{
				return;
			}
			foreach (string seBundle in _seBundleList)
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(seBundle))
				{
					bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(seBundle, unloadAssetLoader: false);
				}
			}
		}

		public void Play()
		{
			if (!(_playableDirector == null))
			{
				_playableDirector.Play();
			}
		}

		public void Stop()
		{
			if (!(_playableDirector == null))
			{
				_playableDirector.Stop();
			}
		}

		public bool IsAnimation()
		{
			if (_playableDirector.extrapolationMode == global::UnityEngine.Playables.DirectorWrapMode.None)
			{
				return _playableDirector.state == global::UnityEngine.Playables.PlayState.Playing;
			}
			return true;
		}

		private global::System.Collections.Generic.HashSet<string> CollectSeBundle()
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			if (_timelineAsset == null)
			{
				global::CP.LogUtility.LogError("TimelineAssetではありません");
				return hashSet;
			}
			foreach (global::UnityEngine.Timeline.TrackAsset outputTrack in _timelineAsset.GetOutputTracks())
			{
				foreach (global::UnityEngine.Timeline.TimelineClip clip in outputTrack.GetClips())
				{
					global::UnityEngine.Object asset = clip.asset;
					
					
				}
			}
			return hashSet;
		}

		private void OnDestroy()
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.ExistsInstance || _seBundleList.IsNullOrEmpty())
			{
				return;
			}
			foreach (string seBundle in _seBundleList)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(seBundle);
			}
		}
	}
}
