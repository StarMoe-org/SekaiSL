using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Timeline.Common
{
	public abstract class ControlGroupTrackBase<TValue> : global::UnityEngine.Timeline.TrackAsset, IControlGroupTrack<TValue>, IControlGroupApplyDefault<TValue>
	{
		[global::UnityEngine.SerializeField]
		private bool isApplyDefault;

		[global::UnityEngine.SerializeField]
		private TValue defaultValue;

		public bool IsApplyDefault => isApplyDefault;

		public TValue Default => defaultValue;

		protected global::UnityEngine.Timeline.TimelineClip[] GetTimelineClips()
		{
			return clips;
		}
	}
}
