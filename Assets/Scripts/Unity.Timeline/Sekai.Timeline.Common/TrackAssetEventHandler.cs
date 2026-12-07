using System;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Timeline.Common
{
	public class TrackAssetEventHandler
	{
		public static global::System.Action onCreateTrack;

		public static global::System.Action<global::UnityEngine.Timeline.TrackAsset> onChangeTrack;

		public static global::System.Action<global::UnityEngine.Playables.PlayableAsset> onDestroyClip;

		public static void OnCreateTrack()
		{
			onCreateTrack?.Invoke();
		}

		public static void OnChangeTrack(global::UnityEngine.Timeline.TrackAsset track)
		{
			if (!(track == null))
			{
				onChangeTrack?.Invoke(track);
			}
		}

		public static void OnDestroyClip(global::UnityEngine.Playables.PlayableAsset clip)
		{
			onDestroyClip?.Invoke(clip);
		}
	}
}
