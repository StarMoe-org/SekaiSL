using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Timeline
{
	public class SectionStopClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.SectionStopBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.SectionStopBehaviour>.Create(graph);
			SectionStopBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.Receiver = ((owner != null) ? owner.GetComponentInParent<ISectionStopReceiver>(includeInactive: true) : null);
			behaviour.OwnerName = ((!(owner != null)) ? string.Empty : owner.name);
			return scriptPlayable;
		}
	}
}
