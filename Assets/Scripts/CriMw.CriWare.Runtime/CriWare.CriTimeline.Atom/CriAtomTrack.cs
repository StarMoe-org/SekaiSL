#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
/****************************************************************************
 *
 * Copyright (c) 2019 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/

#if UNITY_2018_1_OR_NEWER && CRIWARE_TIMELINE_1_OR_NEWER

using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriWare {

namespace CriTimeline.Atom
{
	[TrackColor(0.3317462f, 0.6611561f, 0.990566f)]
	[TrackClipType(typeof(CriAtomClipBase))]
	[TrackBindingType(typeof(CriAtomSourceBase))]
	public class CriAtomTrack : TrackAsset {
		public string m_AisacControls;
		public bool m_StopOnWrapping = true;
		public bool m_StopAtGraphEnd = true;
		public bool m_ApplyPlayableSpeed = false;
		public bool m_CheckPosWithinClip = true;
		public float m_ZeroSeekTolerance = 0f;
#if UNITY_EDITOR
		public bool m_IsRenderMono = true;
#endif

		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject owner, int inputCount) {
			var mixerPlayable = ScriptPlayable<CriAtomMixerBehaviour>.Create(graph, inputCount);
			var mixerBehaviour = mixerPlayable.GetBehaviour();
			if (mixerBehaviour != null) {
				mixerBehaviour.m_Director = owner.GetComponent<PlayableDirector>();
				mixerBehaviour.m_Clips = this.GetClips() as TimelineClip[];
				if (mixerBehaviour.m_Clips == null) { // Fallback to Linq.ToArray if failed in casting
					mixerBehaviour.m_Clips = this.GetClips().ToArray();
				}
				mixerBehaviour.m_Bind = mixerBehaviour.m_Director.GetGenericBinding(this) as CriAtomSourceBase;

				if(mixerBehaviour.m_Bind != null) {
					CriAtomClipBase criAtomClip;
					foreach (var clip in mixerBehaviour.m_Clips) {
						criAtomClip = clip.asset as CriAtomClipBase;

						criAtomClip.SetCueFromAtomSource(mixerBehaviour.m_Bind);

						clip.displayName = criAtomClip.CueName;
					}
				}
				mixerBehaviour.m_AisacControls = this.m_AisacControls;
				mixerBehaviour.m_StopOnWrapping = this.m_StopOnWrapping;
				mixerBehaviour.m_StopAtGraphEnd = this.m_StopAtGraphEnd;
				mixerBehaviour.m_ApplyPlayableSpeed = this.m_ApplyPlayableSpeed;
				mixerBehaviour.m_CheckPosWithinClip = this.m_CheckPosWithinClip;
				mixerBehaviour.m_ZeroSeekTolerance = this.m_ZeroSeekTolerance;
			}
			return mixerPlayable;
		}
	}
}

} //namespace CriWare

#endif
#else
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriWare.CriTimeline.Atom
{
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::CriWare.CriAtomSourceBase))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.3317462f, 0.6611561f, 105f / 106f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CriAtomClipBase))]
	public class CriAtomTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public string m_AisacControls;

		public bool m_StopOnWrapping = true;

		public bool m_StopAtGraphEnd = true;

		public bool m_ApplyPlayableSpeed;

		public bool m_CheckPosWithinClip = true;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::CriWare.CriTimeline.Atom.CriAtomMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::CriWare.CriTimeline.Atom.CriAtomMixerBehaviour>.Create(graph, inputCount);
			CriAtomMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
			if (behaviour != null)
			{
				behaviour.m_Director = owner.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
				global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> enumerable = GetClips();
				behaviour.m_Clips = enumerable as global::UnityEngine.Timeline.TimelineClip[];
				global::UnityEngine.Timeline.TimelineClip[] array = enumerable as global::UnityEngine.Timeline.TimelineClip[];
				if (behaviour.m_Clips == null)
				{
					behaviour.m_Clips = GetClips().ToArray();
				}
				global::UnityEngine.Object genericBinding = behaviour.m_Director.GetGenericBinding(this);
				if (genericBinding is not null)
				{
					behaviour.m_Bind = genericBinding as global::CriWare.CriAtomSourceBase;
					if (genericBinding is global::CriWare.CriAtomSourceBase)
					{
						global::CriWare.CriAtomSourceBase criAtomSourceBase = genericBinding as global::CriWare.CriAtomSourceBase;
					}
				}
				else
				{
					behaviour.m_Bind = null;
				}
				if (behaviour.m_Bind != null)
				{
					global::UnityEngine.Timeline.TimelineClip[] array2 = behaviour.m_Clips;
					if (array2.Length >= 1)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							global::UnityEngine.Timeline.TimelineClip timelineClip = array2[(nint)num];
							CriAtomClipBase criAtomClipBase = timelineClip.asset as CriAtomClipBase;
							criAtomClipBase.SetCueFromAtomSource(behaviour.m_Bind);
							timelineClip.displayName = criAtomClipBase.CueName;
							if (num2 + 1 >= array2.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
				}
				behaviour.m_AisacControls = m_AisacControls;
				behaviour.m_StopOnWrapping = m_StopOnWrapping;
				behaviour.m_StopAtGraphEnd = m_StopAtGraphEnd;
				behaviour.m_ApplyPlayableSpeed = m_ApplyPlayableSpeed;
				behaviour.m_CheckPosWithinClip = m_CheckPosWithinClip;
			}
			return scriptPlayable;
		}
	}
}

#endif
