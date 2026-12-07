using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Live
{
	[global::System.SerializableAttribute]
	public class VolumeClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public VolumeBehaviour template = new VolumeBehaviour();

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Extrapolation | global::UnityEngine.Timeline.ClipCaps.Blending;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Live.VolumeBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Live.VolumeBehaviour>.Create(graph, template);
			VolumeBehaviour behaviour = scriptPlayable.GetBehaviour();
			return scriptPlayable;
		}
	}
}
