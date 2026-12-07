using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(StageObjDrawCameraSelectClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(StageObjDrawCameraSelectController))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.8f, 1f)]
	public class StageObjDrawCameraSelectTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private bool _needUpdateTrackName = true;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> enumerable = GetClips();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.StageObjDrawCameraSelectMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.StageObjDrawCameraSelectMixerBehaviour>.Create(graph, inputCount);
			UnityEngine.Object genericBinding = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>().GetGenericBinding(this);
			StageObjDrawCameraSelectController stageObjDrawCameraSelectController;
			if (genericBinding is not null && genericBinding is StageObjDrawCameraSelectController)
			{
				stageObjDrawCameraSelectController = genericBinding as StageObjDrawCameraSelectController;
				if (enumerable != null)
				{
					goto IL_00cf;
				}
			}
			else if (enumerable != null)
			{
				stageObjDrawCameraSelectController = null;
				goto IL_00cf;
			}
			throw new global::System.ArgumentNullException("clips");
			IL_00cf:
			global::UnityEngine.Timeline.TimelineClip[] array = enumerable.ToArray();
			scriptPlayable.GetBehaviour().Initialize(stageObjDrawCameraSelectController, array);
			return scriptPlayable;
		}

		private void OnValidate()
		{
			_needUpdateTrackName = true;
		}

		protected override void OnBeforeTrackSerialize()
		{
			base.OnBeforeTrackSerialize();
			if (_needUpdateTrackName)
			{
				(int, int) tuple = this.FindIndex();
				if ((uint)tuple.Item2 >> 31 << 31 == 0)
				{
					name = "StageObjDrawCameraSelectTrack" + (int)tuple.Item2;
					_needUpdateTrackName = false;
				}
			}
		}
	}
}
