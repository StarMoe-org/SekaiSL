using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Timeline.Common
{
	public abstract class ReferenceClipBase : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public abstract global::UnityEngine.Timeline.ClipCaps clipCaps { get; }

		private void OnEnable()
		{
			OnEnableClip();
		}

		private void OnValidate()
		{
		}

		protected virtual void OnEnableClip()
		{
		}

		protected virtual void OnChangedParentClip()
		{
		}
	}
}
