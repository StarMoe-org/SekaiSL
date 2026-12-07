#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
/****************************************************************************
 *
 * Copyright (c) 2019 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/

#if UNITY_2018_1_OR_NEWER && CRIWARE_TIMELINE_1_OR_NEWER

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriWare {

namespace CriTimeline.Mana
{
	[TrackColor(0.15f, 0.5f, 1f)]
	[TrackBindingType(typeof(CriManaMovieMaterialBase))]
	[TrackClipType(typeof(CriManaClipBase))]
	public class CriManaTrack : TrackAsset {
		public bool frameSync = false;
		public bool checkPosWithinClip = true;
		public readonly Guid guid = Guid.NewGuid();

		static private Dictionary<int, Guid> bindDict = new Dictionary<int, Guid>();

		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) {
			var mixer = ScriptPlayable<CriManaMixerBehaviour>.Create(graph, inputCount);
			var director = go.GetComponent<PlayableDirector>();
			if (director != null) {
				CriManaMovieMaterialBase boundMovieMaterial = director.GetGenericBinding(this) as CriManaMovieMaterialBase;
				CriManaMixerBehaviour bh = mixer.GetBehaviour();
				bh.m_clips = GetClips() as TimelineClip[];
				if (bh.m_clips == null) { // Fallback to Linq.ToArray if failed in casting
					bh.m_clips = GetClips().ToArray();
				}
				bh.m_PlayableDirector = director;
				bh.m_frameSync = this.frameSync;

				foreach (var clip in bh.m_clips) {
					var clipAsset = (clip.asset as CriManaClipBase);
					clipAsset.m_clip = clip;
					clip.displayName = clipAsset.MovieName;
				}

				/* make sure binding is unique across all tracks */
				if (boundMovieMaterial != null) {
					var movieInstanceID = boundMovieMaterial.GetInstanceID();

					if (bindDict.ContainsKey(movieInstanceID) && bindDict[movieInstanceID] != guid) {
						director.SetGenericBinding(this, null);
						boundMovieMaterial = null;
						Debug.LogWarning("[CRIWARE] Binding the same movie controller to multiple tracks is not allowed. Operation has been cancelled.");
					} else {
						if (bindDict.ContainsKey(movieInstanceID)) {
							try {
								bindDict.Remove(movieInstanceID);
							} catch {
								Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
							}
						}
						RemoveTrackFromBindDict(this);
						try {
							bindDict.Add(movieInstanceID, guid);
						} catch {
							Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
						}
					}
				} else {
					RemoveTrackFromBindDict(this);
				}

				bh.m_boundMovieMaterial = boundMovieMaterial;
				bh.m_CheckPosWithinClip = checkPosWithinClip;
			}
			return mixer;
		}

		private void OnDestroy() {
			/* remove binding record when track is destroyed */
			RemoveTrackFromBindDict(this);
		}

		static private void RemoveTrackFromBindDict(CriManaTrack trackAsset) {
			List<int> deleteKeyList = new List<int>();
			foreach (var pair in bindDict) {
				if (pair.Value == trackAsset.guid) {
					deleteKeyList.Add(pair.Key);
				}
			}
			foreach (var key in deleteKeyList) {
				try {
					bindDict.Remove(key);
				} catch {
					Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
				}
			}
			deleteKeyList.Clear();
		}
	}
}

} //namespace CriWare

#endif
#else
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriWare.CriTimeline.Mana
{
	[global::UnityEngine.Timeline.TrackColorAttribute(0.15f, 0.5f, 1f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::CriWare.CriManaMovieMaterialBase))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CriManaClipBase))]
	public class CriManaTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public bool frameSync;

		public bool checkPosWithinClip = true;

		public readonly global::System.Guid guid = global::System.Guid.NewGuid();

		private static global::System.Collections.Generic.Dictionary<int, global::System.Guid> bindDict = new global::System.Collections.Generic.Dictionary<int, global::System.Guid>();

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::CriWare.CriTimeline.Mana.CriManaMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::CriWare.CriTimeline.Mana.CriManaMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			if (component != null)
			{
				UnityEngine.Object genericBinding = component.GetGenericBinding(this);
				global::CriWare.CriManaMovieMaterialBase criManaMovieMaterialBase = ((genericBinding is null) ? null : (genericBinding as global::CriWare.CriManaMovieMaterialBase));
				CriManaMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
				global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> enumerable = GetClips();
				behaviour.m_clips = enumerable as global::UnityEngine.Timeline.TimelineClip[];
				global::UnityEngine.Timeline.TimelineClip[] array = enumerable as global::UnityEngine.Timeline.TimelineClip[];
				if (behaviour.m_clips == null)
				{
					behaviour.m_clips = GetClips().ToArray();
				}
				behaviour.m_PlayableDirector = component;
				bool flag = frameSync;
				global::UnityEngine.Timeline.TimelineClip[] array2 = behaviour.m_clips;
				behaviour.m_frameSync = flag;
				if (array2.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.Timeline.TimelineClip timelineClip = array2[(nint)num];
						CriManaClipBase criManaClipBase = timelineClip.asset as CriManaClipBase;
						criManaClipBase.m_clip = timelineClip;
						timelineClip.displayName = criManaClipBase.MovieName;
						if (num2 + 1 >= array2.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
				if (criManaMovieMaterialBase != null)
				{
					int instanceID = criManaMovieMaterialBase.GetInstanceID();
					if (bindDict.ContainsKey(instanceID) && bindDict[instanceID] != guid)
					{
						component.SetGenericBinding(this, null);
						global::UnityEngine.Debug.LogWarning("[CRIWARE] Binding the same movie controller to multiple tracks is not allowed. Operation has been cancelled.");
						criManaMovieMaterialBase = null;
					}
					else
					{
						if (bindDict.ContainsKey(instanceID))
						{
							try
							{
								bool flag2 = bindDict.Remove(instanceID);
							}
							catch (global::System.Exception ex)
							{
								if (!(ex is object))
								{
									throw ex;
								}
								global::UnityEngine.Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
							}
						}
						RemoveTrackFromBindDict(this);
						try
						{
							bindDict.Add(instanceID, guid);
						}
						catch (global::System.Exception ex2)
						{
							if (!(ex2 is object))
							{
								throw ex2;
							}
							global::UnityEngine.Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
						}
					}
				}
				else
				{
					RemoveTrackFromBindDict(this);
				}
				behaviour.m_boundMovieMaterial = criManaMovieMaterialBase;
				behaviour.m_CheckPosWithinClip = checkPosWithinClip;
			}
			return scriptPlayable;
		}

		private void OnDestroy()
		{
			RemoveTrackFromBindDict(this);
		}

		private static void RemoveTrackFromBindDict(CriManaTrack trackAsset)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Guid> item in bindDict)
			{
				global::System.Guid guid = trackAsset.guid;
				if (item.Value == guid)
				{
					list.Add(item.Key);
				}
			}
			foreach (int item2 in list)
			{
				try
				{
					bool flag = bindDict.Remove(item2);
				}
				catch (global::System.Exception ex)
				{
					if (ex is object)
					{
						global::UnityEngine.Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
						continue;
					}
					throw ex;
				}
			}
			list.Clear();
		}
	}
}

#endif
