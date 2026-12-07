using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[global::System.SerializableAttribute]
public class LiveEffectClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
{
	public LiveEffectBehaviour template = new LiveEffectBehaviour();

	public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

	public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
	{
		global::UnityEngine.Playables.ScriptPlayable<global::LiveEffectBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::LiveEffectBehaviour>.Create(graph, template);
		LiveEffectBehaviour behaviour = scriptPlayable.GetBehaviour();
		return scriptPlayable;
	}
}
