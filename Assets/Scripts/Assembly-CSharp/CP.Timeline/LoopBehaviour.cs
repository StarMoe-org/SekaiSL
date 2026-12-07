using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CP.Timeline
{
	[global::System.SerializableAttribute]
	public class LoopBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public struct ClipParam
		{
			public double Start;

			public double BlendInDuration;

			public double BlendOutDuration;
		}

		private global::System.Collections.Generic.Dictionary<global::UnityEngine.Timeline.TimelineClip, global::CP.Timeline.LoopBehaviour.ClipParam> clipDict = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Timeline.TimelineClip, global::CP.Timeline.LoopBehaviour.ClipParam>();

		private global::System.Collections.Generic.List<global::UnityEngine.Timeline.Marker> markerList = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.Marker>();

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public LoopWaitTimeline WaitTimeline { get; set; }

		public global::UnityEngine.Timeline.TimelineClip TimelineClip { get; set; }

		public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
		{
			CreateClipDict();
		}

		public override void OnGraphStop(global::UnityEngine.Playables.Playable playable)
		{
			Reset();
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			WaitTimeline.AddTrigger(OnTrigger);
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			LoopWaitTimeline loopWaitTimeline = WaitTimeline;
			if (loopWaitTimeline.Trigger)
			{
				loopWaitTimeline.Trigger = false;
				loopWaitTimeline.RemoveTrigger(OnTrigger);
			}
			else if (playable.GetTime() >= 1.0)
			{
				global::UnityEngine.Playables.PlayableDirector playableDirector = Director;
				playableDirector.time -= playable.GetDuration();
			}
		}

		private void OnTrigger()
		{
			double end = TimelineClip.end;
			double time = Director.time;
			double time2 = Director.time;
			Director.Stop();
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TrackAsset> outputTracks = (Director.playableAsset as global::UnityEngine.Timeline.TimelineAsset).GetOutputTracks();
			foreach (global::System.Collections.Generic.KeyValuePair<global::UnityEngine.Timeline.TimelineClip, global::CP.Timeline.LoopBehaviour.ClipParam> item in clipDict)
			{
				double end2 = TimelineClip.end;
				double start = item.Key.start;
				if (!(end2 <= start))
				{
					if (TimelineClip.end < item.Key.end)
					{
						double duration = item.Key.duration;
						item.Key.duration = duration - (end - time);
					}
					else
					{
						item.Key.blendOutDuration = end - time;
						item.Key.mixOutCurve = null;
					}
					continue;
				}
				item.Key.start = start - (end - time);
				global::UnityEngine.Timeline.TimelineClip timelineClip = TimelineClip;
				if (item.Key.start <= timelineClip.end)
				{
					item.Key.blendInDuration = end - time;
					item.Key.mixInCurve = null;
				}
			}
			foreach (global::UnityEngine.Timeline.Marker marker in markerList)
			{
				marker.time -= end - time;
			}
			global::UnityEngine.Timeline.TrackAsset trackAsset = outputTracks.FirstOrDefault((global::UnityEngine.Timeline.TrackAsset x) =>
			{
				if (x is not null)
				{
					bool flag = x is LoopTrack;
					if (!flag)
					{
						return false;
					}
					LoopTrack loopTrack = x as LoopTrack;
					return flag;
				}
				return false;
			});
			if (trackAsset != null)
			{
				trackAsset.muted = true;
			}
			Director.Play();
			Director.time = time2;
			WaitTimeline.TriggerInvokedOffesetTime = end - time;
		}

		private void Reset()
		{
			if (!global::UnityEngine.Application.isPlaying)
			{
				foreach (global::System.Collections.Generic.KeyValuePair<global::UnityEngine.Timeline.TimelineClip, global::CP.Timeline.LoopBehaviour.ClipParam> item in clipDict)
				{
					item.Key.start = item.Value.Start;
					item.Key.blendInDuration = item.Value.BlendInDuration;
					item.Key.blendOutDuration = item.Value.BlendOutDuration;
				}
			}
			clipDict.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.Marker> list = markerList;
			int count = list.Count;
			list.Clear();
		}

		private void CreateClipDict()
		{
			Reset();
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TrackAsset> outputTracks = ((global::UnityEngine.Timeline.TimelineAsset)Director.playableAsset).GetOutputTracks();
			global::UnityEngine.Timeline.TimelineClip[] array = outputTracks.SelectMany((global::UnityEngine.Timeline.TrackAsset x) => x.GetClips()).ToArray();
			global::UnityEngine.Timeline.IMarker[] array2 = outputTracks.SelectMany((global::UnityEngine.Timeline.TrackAsset x) => x.GetMarkers()).ToArray();
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num];
					double start = timelineClip.start;
					double blendInDuration = timelineClip.blendInDuration;
					double blendOutDuration = timelineClip.blendOutDuration;
					clipDict.Add(timelineClip, new ClipParam
					{
						Start = start,
						BlendInDuration = blendInDuration,
						BlendOutDuration = blendOutDuration
					});
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			int num3 = array2.Length;
			if (num3 < 1)
			{
				return;
			}
			long num4 = 0L;
			uint num5 = (uint)num3;
			while (true)
			{
				if ((uint)num4 >= num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.Marker> list = markerList;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Timeline.IMarker marker = array2[(nint)num4];
				if (marker != null)
				{
					bool flag = marker is global::UnityEngine.Timeline.Marker;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::UnityEngine.Timeline.Marker marker2 = marker as global::UnityEngine.Timeline.Marker;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				list.Add(marker as global::UnityEngine.Timeline.Marker);
				int num6 = array2.Length;
				if (num4 + 1L >= num6)
				{
					break;
				}
				num4++;
				num5 = (uint)num6;
			}
		}
	}
}
