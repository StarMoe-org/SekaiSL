using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CP.Timeline
{
	[global::System.SerializableAttribute]
	public class LoopClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public global::UnityEngine.Timeline.TimelineClip TimelineClip { get; set; }

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::CP.Timeline.LoopBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::CP.Timeline.LoopBehaviour>.Create(graph);
			LoopBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.Director = owner.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			LoopWaitTimeline loopWaitTimeline = owner.GetComponent<LoopWaitTimeline>();
			if (loopWaitTimeline is null)
			{
				loopWaitTimeline = owner.AddComponent<LoopWaitTimeline>();
			}
			behaviour.WaitTimeline = loopWaitTimeline;
			behaviour.TimelineClip = TimelineClip;
			return scriptPlayable;
		}
	}
}
