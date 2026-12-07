using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.8f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(HeightFogClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Rendering.IHeightFogController))]
	public class HeightFogTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private bool needUpdateTrackName = true;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> enumerable = GetClips();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.HeightFogMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.HeightFogMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::Sekai.Rendering.IHeightFogController heightFogControllerController = component.GetGenericBinding(this) as global::Sekai.Rendering.IHeightFogController;
			if (enumerable != null)
			{
				global::UnityEngine.Timeline.TimelineClip[] array = enumerable.ToArray();
				scriptPlayable.GetBehaviour().Initialize(this, heightFogControllerController, array, component);
				return scriptPlayable;
			}
			throw new global::System.ArgumentNullException("clips");
		}

		protected override void OnBeforeTrackSerialize()
		{
			base.OnBeforeTrackSerialize();
			if (needUpdateTrackName)
			{
				name = "HeightFog";
				needUpdateTrackName = false;
			}
		}
	}
}
