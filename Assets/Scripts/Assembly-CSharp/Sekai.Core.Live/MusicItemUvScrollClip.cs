using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class MusicItemUvScrollClip : global::Sekai.Timeline.Common.ReferenceClipBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 uvScale = global::UnityEngine.Vector2.one;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 uvOffset = global::UnityEngine.Vector2.zero;

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public global::UnityEngine.Vector2 UvScale => uvScale;

		public global::UnityEngine.Vector2 UvOffset => uvOffset;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.EmptyPlayableBehaviour>.Create(graph, null);
		}

		private void OnDestroy()
		{
		}
	}
}
