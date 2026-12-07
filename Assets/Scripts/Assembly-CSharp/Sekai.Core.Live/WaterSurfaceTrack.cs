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
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Rendering.WaterSurfaceController))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(WaterSurfaceClip))]
	public class WaterSurfaceTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private bool _needUpdateTrackName = true;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> enumerable = GetClips();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.WaterSurfaceMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.WaterSurfaceMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			UnityEngine.Object genericBinding = component.GetGenericBinding(this);
			global::Sekai.Rendering.WaterSurfaceController waterSurfaceController;
			if (genericBinding is not null && genericBinding is global::Sekai.Rendering.WaterSurfaceController)
			{
				waterSurfaceController = genericBinding as global::Sekai.Rendering.WaterSurfaceController;
				if (enumerable != null)
				{
					goto IL_00cf;
				}
			}
			else if (enumerable != null)
			{
				waterSurfaceController = null;
				goto IL_00cf;
			}
			throw new global::System.ArgumentNullException("clips");
			IL_00cf:
			global::UnityEngine.Timeline.TimelineClip[] array = enumerable.ToArray();
			scriptPlayable.GetBehaviour().Initialize(null, waterSurfaceController, array, component);
			return scriptPlayable;
		}

		protected override void OnBeforeTrackSerialize()
		{
			base.OnBeforeTrackSerialize();
			if (_needUpdateTrackName)
			{
				name = "WaterSurface";
				_needUpdateTrackName = false;
			}
		}
	}
}
