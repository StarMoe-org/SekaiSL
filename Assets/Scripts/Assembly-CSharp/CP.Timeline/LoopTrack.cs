using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CP.Timeline
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(LoopClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 0.2794118f, 0.7117646f)]
	public class LoopTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				(clip.asset as LoopClip).TimelineClip = clip;
			}
			return base.CreateTrackMixer(graph, go, inputCount);
		}
	}
}
