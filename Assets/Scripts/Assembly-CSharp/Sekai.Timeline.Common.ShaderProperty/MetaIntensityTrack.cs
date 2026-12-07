using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Timeline.Common.ShaderProperty
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Timeline.Common.ControlGroupBase))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(IntensitySequenceClip))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(IntensityClip))]
	public class MetaIntensityTrack : global::Sekai.Timeline.Common.ControlGroupTrackBase<float>
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.ShaderProperty.MetaIntensityMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.ShaderProperty.MetaIntensityMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			UnityEngine.Object genericBinding = component.GetGenericBinding(this);
			scriptPlayable.GetBehaviour().Setup(component, GetTimelineClips(), (genericBinding is null) ? null : (genericBinding as global::Sekai.Timeline.Common.ControlGroupBase), this);
			return scriptPlayable;
		}
	}
}
