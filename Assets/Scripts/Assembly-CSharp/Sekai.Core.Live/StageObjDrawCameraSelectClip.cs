using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class StageObjDrawCameraSelectClip : global::Sekai.Timeline.Common.ReferenceClipBase
	{
		[global::UnityEngine.SerializeField]
		private DisplayCameraLayerKinds _displayCameraLayerKind = DisplayCameraLayerKinds.Both;

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public DisplayCameraLayerKinds DisplayCameraLayerKind => _displayCameraLayerKind;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.EmptyPlayableBehaviour>.Create(graph, null);
		}

		private void OnDestroy()
		{
		}
	}
}
