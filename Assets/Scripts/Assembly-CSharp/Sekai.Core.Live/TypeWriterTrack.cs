using System.Linq;
using Sekai.Timeline.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::TMPro.TextMeshPro))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0f, 1f, 0f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(TypeWriterClip))]
	public class TypeWriterTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private bool needUpdateTrackName = true;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.TypeWriterMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.TypeWriterMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Timeline.TimelineClip[] array = GetClips().ToArray();
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::UnityEngine.Object genericBinding = component.GetGenericBinding(this);
			global::TMPro.TextMeshPro bindingText = ((genericBinding is null) ? null : (genericBinding as global::TMPro.TextMeshPro));
			scriptPlayable.GetBehaviour().Clips = array;
			scriptPlayable.GetBehaviour().Director = component;
			scriptPlayable.GetBehaviour().Setup(bindingText);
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
				(int, int) tuple = this.FindIndex();
				if (tuple.Item2 >= -1)
				{
					name = "TypeWriter" + (int)tuple.Item2;
					needUpdateTrackName = false;
				}
			}
		}
	}
}
