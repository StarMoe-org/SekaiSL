using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Timeline.Common
{
	public abstract class ControlGroupMixerBehaviourBase<TValue> : global::UnityEngine.Playables.PlayableBehaviour, IControlGroupMixerBehaviour<TValue>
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

		public int GetGroupCount()
		{
			if (!(ControlGroup == null))
			{
				if ((global::System.Collections.Generic.List<global::UnityEngine.GameObject>)ControlGroup.GroupTargets == null)
				{
					return 0;
				}
				return ((global::System.Collections.Generic.IReadOnlyCollection<global::UnityEngine.GameObject>)(global::System.Collections.Generic.List<global::UnityEngine.GameObject>)ControlGroup.GroupTargets).Count;
			}
			return 0;
		}

		public abstract void ApplyRange(global::System.Collections.Generic.List<int> rangeIndexes, global::System.Collections.Generic.List<TValue> processResults, ControlGroupLayerType layerType = ControlGroupLayerType.Override);
	}
}
