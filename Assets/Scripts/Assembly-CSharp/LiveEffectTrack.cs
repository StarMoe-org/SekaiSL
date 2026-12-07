using Sekai.Core.Live;
using Sekai.Live;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[global::UnityEngine.Timeline.TrackColorAttribute(0.855f, 0.8623f, 0.87f)]
[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::UnityEngine.GameObject))]
[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(LiveEffectClip))]
public class LiveEffectTrack : global::UnityEngine.Timeline.TrackAsset, global::Sekai.Core.Live.IRetryHandleTrack
{
	private global::UnityEngine.Playables.PlayableDirector playableDirector;

	private LiveEffectMixerBehaviour liveEffectMixerBehaviour;

	public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
	{
		global::UnityEngine.Playables.ScriptPlayable<global::LiveEffectMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::LiveEffectMixerBehaviour>.Create(graph, inputCount);
		global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
		global::UnityEngine.Object genericBinding = component.GetGenericBinding(this);
		global::UnityEngine.GameObject gameObject = ((genericBinding is null) ? null : (genericBinding as global::UnityEngine.GameObject));
		global::Sekai.Live.LiveEffectTimelineManager component2 = component.GetComponent<global::Sekai.Live.LiveEffectTimelineManager>();
		liveEffectMixerBehaviour = scriptPlayable.GetBehaviour();
		liveEffectMixerBehaviour.Setup((gameObject != null) ? gameObject.transform : null, component2);
		return scriptPlayable;
	}

	public void OnRetry()
	{
		liveEffectMixerBehaviour?.OnRetry();
	}
}
