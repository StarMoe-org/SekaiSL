using System;
using System.Linq;
using Sekai.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(TextUpdateClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0f, 1f, 0f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::TMPro.TextMeshPro))]
	public class TextUpdateTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private bool needUpdateTrackName = true;

		[global::System.NonSerializedAttribute]
		public TextUpdateParamType paramType;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.TextUpdateMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.TextUpdateMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Timeline.TimelineClip[] ie = GetClips().ToArray();
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			UnityEngine.Object genericBinding = component.GetGenericBinding(this);
			global::TMPro.TextMeshPro bindingText = ((genericBinding is null) ? null : (genericBinding as global::TMPro.TextMeshPro));
			ie.ForEach((global::UnityEngine.Timeline.TimelineClip clip) =>
			{
				(clip.asset as TextUpdateClip).ParentTrack = this;
			});
			scriptPlayable.GetBehaviour().Setup(bindingText, ie, component);
			return scriptPlayable;
		}

		private void OnValidate()
		{
			needUpdateTrackName = true;
		}

		protected override void OnBeforeTrackSerialize()
		{
			base.OnBeforeTrackSerialize();
			if (needUpdateTrackName)
			{
				needUpdateTrackName = false;
			}
		}
	}
}
