using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.2f, 0.8f, 0.6f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(MusicItemScaleOverrideClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Core.MusicItemModel))]
	public class MusicItemScaleOverrideTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Timeline.TimelineClip[] array = GetClips().ToArray();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.MusicItemScaleOverrideMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.MusicItemScaleOverrideMixerBehaviour>.Create(graph, inputCount);
			UnityEngine.Object genericBinding = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>().GetGenericBinding(this);
			scriptPlayable.GetBehaviour().Initialize((genericBinding is null) ? null : (genericBinding as global::Sekai.Core.MusicItemModel), array);
			return scriptPlayable;
		}
	}
}
