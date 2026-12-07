using System.Collections.Generic;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Timeline.Common
{
	public abstract class MetaControlGroupMixerBehaviourBase<TValue> : global::UnityEngine.Playables.PlayableBehaviour, IMetaControlGroupMixerBehaviour<TValue>
	{
		protected global::UnityEngine.Playables.PlayableDirector Director { get; private set; }

		protected global::UnityEngine.Timeline.TimelineClip[] TimelineClips { get; private set; }

		protected ControlGroupBase ControlGroup { get; private set; }

		protected IControlGroupTrack<TValue> Track { get; private set; }

		public void Setup(global::UnityEngine.Playables.PlayableDirector director, global::UnityEngine.Timeline.TimelineClip[] clips, ControlGroupBase controlGroup, IControlGroupTrack<TValue> track)
		{
			Director = director;
			TimelineClips = clips;
			ControlGroup = controlGroup;
			Track = track;
			OnSetup();
		}

		public override void PrepareFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (!(Director == null) && TimelineClips != null && Track != null && (uint)PlayableUtil.GetCurrentClipIndex(TimelineClips, Director.time) >> 31 << 31 != 0 && Track.IsApplyDefault)
			{
				ApplyAll(Track.Default);
			}
		}

		protected abstract void OnSetup();

		protected abstract void ApplyAll(TValue value, ControlGroupLayerType layerType = ControlGroupLayerType.Override);

		public abstract int GetSubGroupMinCount();

		public abstract void ApplyRange(global::System.Collections.Generic.List<int> rangeIndexes, global::System.Collections.Generic.List<TValue> processResults, ControlGroupLayerType layerType = ControlGroupLayerType.Override);
	}
}
