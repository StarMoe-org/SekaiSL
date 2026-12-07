using System.Collections.Generic;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Timeline.Common
{
	public interface IControlGroupMixerBehaviour<TValue>
	{
		void Setup(global::UnityEngine.Playables.PlayableDirector director, global::UnityEngine.Timeline.TimelineClip[] clips, ControlGroupBase controlGroup, IControlGroupTrack<TValue> track);

		int GetGroupCount();

		void ApplyRange(global::System.Collections.Generic.List<int> rangeIndexes, global::System.Collections.Generic.List<TValue> processResults, ControlGroupLayerType layerType = ControlGroupLayerType.Override);
	}
}
