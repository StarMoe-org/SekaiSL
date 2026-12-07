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
	
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(MeshFlareParaClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	public class MeshFlareParaTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.SerializeField]
		private MeshFlareParaOrder _meshFlareParaOrder;

		private bool needUpdateTrackName = true;

		public MeshFlareParaOrder MeshFlareParaTrackOrder => _meshFlareParaOrder;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> enumerable = GetClips();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.MeshFlareParaMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.MeshFlareParaMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			UnityEngine.Object genericBinding = component.GetGenericBinding(this);
			
			if (enumerable != null)
			{
				
				goto IL_00cf;
			}
			throw new global::System.ArgumentNullException("clips");
			IL_00cf:
			global::UnityEngine.Timeline.TimelineClip[] array = enumerable.ToArray();
			SetParamTypeForClip();
			
			return scriptPlayable;
		}

		protected override void OnCreateClip(global::UnityEngine.Timeline.TimelineClip clip)
		{
			SetParamTypeForClip(clip);
		}

		private void OnValidate()
		{
			needUpdateTrackName = true;
			SetParamTypeForClip();
		}

		protected override void OnBeforeTrackSerialize()
		{
			base.OnBeforeTrackSerialize();
			if (needUpdateTrackName)
			{
				(int, int) tuple = this.FindIndex();
				name = "MeshFlareParaTrack";
				needUpdateTrackName = false;
			}
		}

		private void SetParamTypeForClip()
		{
			global::UnityEngine.Timeline.TimelineClip[] array = GetClips().ToArray();
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				SetParamTypeForClip(array[(nint)num]);
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		private void SetParamTypeForClip(global::UnityEngine.Timeline.TimelineClip clip)
		{
			if (clip != null)
			{
				clip.displayName = _meshFlareParaOrder.ToString();
				UnityEngine.Object asset = clip.asset;
				if (asset is not null && asset is MeshFlareParaClip)
				{
					(asset as MeshFlareParaClip).SetParamType(_meshFlareParaOrder);
				}
			}
		}
	}
}
