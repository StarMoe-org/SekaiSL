using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::UnityEngine.Timeline.TrackColorAttribute(0.9f, 0.5f, 0.2f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::UnityEngine.GameObject))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(StageSpecularActiveClip))]
	public class StageSpecularActiveTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.StageSpecularActiveMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.StageSpecularActiveMixerBehaviour>.Create(graph, inputCount);
			StageSpecularActiveMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			if (component != null)
			{
				global::UnityEngine.Object genericBinding = component.GetGenericBinding(this);
				global::UnityEngine.GameObject gameObject = ((genericBinding is null) ? null : (genericBinding as global::UnityEngine.GameObject));
				if (!(gameObject != null))
				{
					return scriptPlayable;
				}
				behaviour.Initialize(gameObject);
			}
			return scriptPlayable;
		}
	}
}
