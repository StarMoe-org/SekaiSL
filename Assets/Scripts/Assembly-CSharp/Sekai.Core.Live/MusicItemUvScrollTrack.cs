using System;
using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.8f, 0.2f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(MusicItemUvScrollClip))]
	public class MusicItemUvScrollTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private bool needUpdateTrackName = true;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Timeline.TimelineClip[] array = GetClips().ToArray();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.MusicItemUvScrollMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.MusicItemUvScrollMixerBehaviour>.Create(graph, inputCount);
			UnityEngine.Object genericBinding = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>().GetGenericBinding(this);
			scriptPlayable.GetBehaviour().Initialize((genericBinding is null) ? null : (genericBinding as global::Sekai.Core.MusicItemModel), array);
			return scriptPlayable;
		}

		private void OnValidate()
		{
			needUpdateTrackName = true;
		}

		protected override void OnBeforeTrackSerialize()
		{
			base.OnBeforeTrackSerialize();
			if (needUpdateTrackName)
			{
				(int, int) tuple = this.FindIndex();
				if ((uint)tuple.Item2 >> 31 << 31 == 0)
				{
					name = MusicItemUtility.GetMusicItemTrackName(tuple.Item2) + "_UvScroll";
					needUpdateTrackName = false;
				}
			}
		}
	}
}
