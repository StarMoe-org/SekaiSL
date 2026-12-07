using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Live
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(VolumeClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.9f, 0.1f, 0.1f)]
	public class VolumeTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Live.VolumeMixerBehaviour>.Create(graph, inputCount);
		}
	}
}
