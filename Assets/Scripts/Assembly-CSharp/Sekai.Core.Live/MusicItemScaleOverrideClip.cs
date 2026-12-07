using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class MusicItemScaleOverrideClip : global::Sekai.Timeline.Common.ReferenceClipBase
	{
		public const float MIN_SCALE = 1.5f;

		public const float MAX_SCALE = 2f;

		[global::UnityEngine.RangeAttribute(1.5f, 2f)]
		[global::UnityEngine.SerializeField]
		private float scale = 1.5f;

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public float Scale => scale;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.EmptyPlayableBehaviour>.Create(graph, null);
		}

		private void OnDestroy()
		{
		}
	}
}
