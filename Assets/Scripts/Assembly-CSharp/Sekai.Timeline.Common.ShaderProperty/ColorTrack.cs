using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Timeline.Common.ShaderProperty
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(ColorClip))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(ColorSequenceClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Timeline.Common.ControlGroupBase))]
	public class ColorTrack : global::Sekai.Timeline.Common.ControlGroupTrackBase<global::UnityEngine.Color>
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.ShaderProperty.ColorMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.ShaderProperty.ColorMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			UnityEngine.Object genericBinding = component.GetGenericBinding(this);
			scriptPlayable.GetBehaviour().Setup(component, GetTimelineClips(), (genericBinding is null) ? null : (genericBinding as global::Sekai.Timeline.Common.ControlGroupBase), this);
			return scriptPlayable;
		}
	}
}
