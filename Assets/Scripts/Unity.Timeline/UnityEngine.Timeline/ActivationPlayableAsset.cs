using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	internal class ActivationPlayableAsset : global::UnityEngine.Playables.PlayableAsset, ITimelineClipAsset
	{
		public ClipCaps clipCaps => ClipCaps.None;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go)
		{
			return global::UnityEngine.Playables.Playable.Create(graph);
		}
	}
}
