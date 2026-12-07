using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.ExcludeFromPresetAttribute]
	public class TimelineAsset : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.ISerializationCallbackReceiver, ITimelineClipAsset, IPropertyPreview
	{
		private enum Versions
		{
			Initial
		}

		private static class TimelineAssetUpgrade
		{
		}

		[global::System.ObsoleteAttribute("MediaType has been deprecated. It is no longer required, and will be removed in a future release.", false)]
		public enum MediaType
		{
			Animation = 0,
			Audio = 1,
			Texture = 2,
			[global::System.ObsoleteAttribute("Use Texture MediaType instead. (UnityUpgradable) -> UnityEngine.Timeline.TimelineAsset/MediaType.Texture", false)]
			Video = Texture,
			Script = 3,
			Hybrid = 4,
			Group = 5
		}

		public enum DurationMode
		{
			BasedOnClips,
			FixedLength
		}

		[global::System.SerializableAttribute]
		public class EditorSettings
		{
			internal static readonly double kMinFrameRate = TimeUtility.kFrameRateEpsilon;

			internal static readonly double kMaxFrameRate = 1000.0;

			internal static readonly double kDefaultFrameRate = 60.0;

			[global::UnityEngine.HideInInspector]
			[global::UnityEngine.SerializeField]
			[FrameRateField]
			private double m_Framerate;

			[global::UnityEngine.HideInInspector]
			[global::UnityEngine.SerializeField]
			private bool m_ScenePreview;

			[global::System.ObsoleteAttribute("EditorSettings.fps has been deprecated. Use editorSettings.frameRate instead.", false)]
			public float fps
			{
				get
				{
					return (float)m_Framerate;
				}
				set
				{
					double num = kMinFrameRate;
					double num2 = kMaxFrameRate;
					m_Framerate = (((float)num > value) ? ((float)num) : ((!((float)num2 < value)) ? value : ((float)num2)));
				}
			}

			public double frameRate
			{
				get
				{
					return m_Framerate;
				}
				set
				{
					m_Framerate = GetValidFrameRate(value);
				}
			}

			public bool scenePreview
			{
				get
				{
					return m_ScenePreview;
				}
				set
				{
					m_ScenePreview = value;
				}
			}

			public void SetStandardFrameRate(StandardFrameRates enumValue)
			{
				global::UnityEngine.Playables.FrameRate frameRate = TimeUtility.ToFrameRate(enumValue);
				if (frameRate.IsValid())
				{
					m_Framerate = frameRate.rate;
					return;
				}
				throw new global::System.ArgumentException($"StandardFrameRates {enumValue.ToString()}, is not defined");
			}

			public EditorSettings()
			{
				double framerate = kDefaultFrameRate;
				m_ScenePreview = true;
				m_Framerate = framerate;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003Cget_outputs_003Ed__27 : global::System.Collections.Generic.IEnumerable<global::UnityEngine.Playables.PlayableBinding>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::UnityEngine.Playables.PlayableBinding>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal global::UnityEngine.Playables.PlayableBinding _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			public TimelineAsset _003C_003E4__this;

			internal global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TrackAsset> _003C_003E7__wrap1;

			internal global::System.Collections.Generic.IEnumerator<global::UnityEngine.Playables.PlayableBinding> _003C_003E7__wrap2;

			global::UnityEngine.Playables.PlayableBinding global::System.Collections.Generic.IEnumerator<global::UnityEngine.Playables.PlayableBinding>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003Cget_outputs_003Ed__27(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = global::System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if ((uint)num >> 1 << 1 == 4294967292u)
				{
					if (num != -4)
					{
						_003C_003Em__Finally1();
						return;
					}
				}
				else if (num != 1)
				{
					return;
				}
				try
				{
					_003C_003Em__Finally2();
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}

			public bool MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					if (num != 1)
					{
						if (num != 0)
						{
							return false;
						}
						TimelineAsset timelineAsset = _003C_003E4__this;
						_003C_003E1__state = -1;
						timelineAsset.UpdateOutputTrackCache();
						_003C_003E7__wrap1 = ((global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TrackAsset>)timelineAsset.m_CacheOutputTracks).GetEnumerator();
						_003C_003E1__state = -3;
						goto IL_0130;
					}
					_003C_003E1__state = -4;
					IL_00d3:
					if (!_003C_003E7__wrap2.MoveNext())
					{
						_003C_003Em__Finally2();
						_003C_003E7__wrap2 = null;
					}
					else
					{
						_003C_003E2__current = _003C_003E7__wrap2.Current;
						_003C_003E1__state = 1;
						return true;
					}
					IL_0130:
					if (_003C_003E7__wrap1.MoveNext())
					{
						_003C_003E7__wrap2 = _003C_003E7__wrap1.Current.outputs.GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_00d3;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = null;
					return false;
				}
				catch
				{
					//try-fault
					((global::System.IDisposable)this).Dispose();
					throw;
				}
			}

			internal void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				_003C_003E7__wrap1?.Dispose();
			}

			internal void _003C_003Em__Finally2()
			{
				_003C_003E1__state = -3;
				_003C_003E7__wrap2?.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Playables.PlayableBinding> global::System.Collections.Generic.IEnumerable<global::UnityEngine.Playables.PlayableBinding>.GetEnumerator()
			{
				_003Cget_outputs_003Ed__27 result;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != global::System.Environment.CurrentManagedThreadId)
					{
						result = new _003Cget_outputs_003Ed__27(0)
						{
							_003C_003E4__this = _003C_003E4__this
						};
					}
					else
					{
						_003C_003E1__state = 0;
						result = this;
					}
				}
				else
				{
					result = new _003Cget_outputs_003Ed__27(0)
					{
						_003C_003E4__this = _003C_003E4__this
					};
				}
				return result;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<global::UnityEngine.Playables.PlayableBinding>)this).GetEnumerator();
			}
		}

		private const int k_LatestVersion = 0;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private int m_Version;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> m_Tracks;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private double m_FixedDuration;

		[global::System.NonSerializedAttribute]
		[global::UnityEngine.HideInInspector]
		private TrackAsset[] m_CacheOutputTracks;

		[global::System.NonSerializedAttribute]
		[global::UnityEngine.HideInInspector]
		private global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> m_CacheRootTracks;

		[global::System.NonSerializedAttribute]
		[global::UnityEngine.HideInInspector]
		private TrackAsset[] m_CacheFlattenedTracks;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private EditorSettings m_EditorSettings = new EditorSettings();

		[global::UnityEngine.SerializeField]
		private DurationMode m_DurationMode;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private MarkerTrack m_MarkerTrack;

		public EditorSettings editorSettings => m_EditorSettings;

		public override double duration
		{
			get
			{
				if (m_DurationMode != DurationMode.BasedOnClips)
				{
					return m_FixedDuration;
				}
				DiscreteTime discreteTime = CalculateItemsDuration();
				DiscreteTime discreteTime2 = default;
				discreteTime2 = new DiscreteTime(0);
				if (discreteTime.GetTick() <= discreteTime2.GetTick())
				{
					return 0.0;
				}
				return (double)new DiscreteTime(discreteTime.GetTick() + -1L);
			}
		}

		public double fixedDuration
		{
			get
			{
				double time = m_FixedDuration;
				DiscreteTime discreteTime = default;
				discreteTime = new DiscreteTime(time);
				DiscreteTime discreteTime2 = default;
				discreteTime2 = new DiscreteTime(0);
				if (discreteTime.GetTick() > discreteTime2.GetTick())
				{
					return (double)new DiscreteTime(discreteTime.GetTick() + -1L);
				}
				return 0.0;
			}
			set
			{
				m_FixedDuration = global::System.Math.Max(0.0, value);
			}
		}

		public DurationMode durationMode
		{
			get
			{
				return m_DurationMode;
			}
			set
			{
				m_DurationMode = value;
			}
		}

		public override global::System.Collections.Generic.IEnumerable<global::UnityEngine.Playables.PlayableBinding> outputs
		{
			[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003Cget_outputs_003Ed__27))]
			get
			{
				//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
				_003Cget_outputs_003Ed__27 obj = new _003Cget_outputs_003Ed__27(-2);
				obj._003C_003E4__this = this;
				return obj;
			}
		}

		public ClipCaps clipCaps
		{
			get
			{
				UpdateRootTrackCache();
				using global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TrackAsset> enumerator = ((global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TrackAsset>)m_CacheRootTracks).GetEnumerator();
				ClipCaps clipCaps = ClipCaps.All;
				clipCaps = ClipCaps.All;
				while (enumerator.MoveNext())
				{
					TimelineClip[] clips = enumerator.Current.clips;
					if (clips.Length < 1)
					{
						continue;
					}
					long num = 0L;
					int num2 = 0;
					ClipCaps clipCaps2;
					while (true)
					{
						clipCaps2 = clips[(nint)num].clipCaps;
						if (num2 + 1 >= clips.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
						clipCaps = clipCaps2 & clipCaps;
					}
					clipCaps = clipCaps2 & clipCaps;
				}
				return clipCaps;
			}
		}

		public int outputTrackCount
		{
			get
			{
				UpdateOutputTrackCache();
				return m_CacheOutputTracks.Length;
			}
		}

		public int rootTrackCount
		{
			get
			{
				UpdateRootTrackCache();
				return m_CacheRootTracks.Count;
			}
		}

		internal TrackAsset[] flattenedTracks
		{
			get
			{
				TrackAsset[] cacheFlattenedTracks = m_CacheFlattenedTracks;
				if (cacheFlattenedTracks == null)
				{
					global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>((m_Tracks.Count & 0x7FFFFFFF) << 1);
					UpdateRootTrackCache();
					list.AddRange(m_CacheRootTracks);
					global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> cacheRootTracks = m_CacheRootTracks;
					int num = 0;
					global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> allTracks = list;
					while (num < cacheRootTracks.Count)
					{
						AddSubTracksRecursive(cacheRootTracks[num], ref allTracks);
						cacheRootTracks = m_CacheRootTracks;
						num++;
					}
					m_CacheFlattenedTracks = list.ToArray();
					cacheFlattenedTracks = m_CacheFlattenedTracks;
				}
				return cacheFlattenedTracks;
			}
		}

		public MarkerTrack markerTrack => m_MarkerTrack;

		internal global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> trackObjects => m_Tracks;

		private void UpgradeToLatestVersion()
		{
		}

		private void OnValidate()
		{
			EditorSettings editorSettings = m_EditorSettings;
			editorSettings.frameRate = GetValidFrameRate(editorSettings.frameRate);
		}

		public TrackAsset GetRootTrack(int index)
		{
			UpdateRootTrackCache();
			return m_CacheRootTracks[index];
		}

		public global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TrackAsset> GetRootTracks()
		{
			UpdateRootTrackCache();
			return m_CacheRootTracks;
		}

		public TrackAsset GetOutputTrack(int index)
		{
			UpdateOutputTrackCache();
			return m_CacheOutputTracks[index];
		}

		public global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TrackAsset> GetOutputTracks()
		{
			UpdateOutputTrackCache();
			return m_CacheOutputTracks;
		}

		private static double GetValidFrameRate(double frameRate)
		{
			return global::System.Math.Min(global::System.Math.Max(frameRate, EditorSettings.kMinFrameRate), EditorSettings.kMaxFrameRate);
		}

		private void UpdateRootTrackCache()
		{
			if (m_CacheRootTracks != null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> tracks = m_Tracks;
			if (tracks != null)
			{
				m_CacheRootTracks = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>(tracks.Count);
				if (m_MarkerTrack != null)
				{
					m_CacheRootTracks.Add(m_MarkerTrack);
				}
				{
					foreach (global::UnityEngine.ScriptableObject track in m_Tracks)
					{
						TrackAsset trackAsset = ((track is null || !(track is TrackAsset)) ? null : (track as TrackAsset));
						if (trackAsset != null)
						{
							m_CacheRootTracks.Add(trackAsset);
						}
					}
					return;
				}
			}
			m_CacheRootTracks = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>();
		}

		private void UpdateOutputTrackCache()
		{
			if (m_CacheOutputTracks != null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>();
			TrackAsset[] array = flattenedTracks;
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					TrackAsset trackAsset = array[(nint)num];
					if (trackAsset != null && trackAsset.GetType() != typeof(GroupTrack) && !trackAsset.isSubTrack)
					{
						list.Add(trackAsset);
					}
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
				m_CacheOutputTracks = list.ToArray();
			}
			else
			{
				m_CacheOutputTracks = list.ToArray();
			}
		}

		internal void AddTrackInternal(TrackAsset track)
		{
			m_Tracks.Add(track);
			track.parent = this;
			Invalidate();
		}

		internal void RemoveTrack(TrackAsset track)
		{
			bool flag = m_Tracks.Remove(track);
			Invalidate();
			global::UnityEngine.Playables.PlayableAsset parent = track.parent;
			TrackAsset trackAsset = ((parent is null) ? null : (parent as TrackAsset));
			if (trackAsset != null)
			{
				trackAsset.RemoveSubTrack(track);
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go)
		{
			global::UnityEngine.Playables.PlayableGraph graph2 = graph;
			int playableCount = graph2.GetPlayableCount();
			UpdateOutputTrackCache();
			global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimelinePlayable> scriptPlayable = TimelinePlayable.Create(graph2, m_CacheOutputTracks, go, false, playableCount == 0);
			scriptPlayable.SetDuration(duration);
			scriptPlayable.SetPropagateSetTime(value: true);
			if (scriptPlayable.IsValid())
			{
				return scriptPlayable;
			}
			return global::UnityEngine.Playables.Playable.Null;
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			m_Version = 0;
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			Invalidate();
		}

		private void __internalAwake()
		{
			global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> tracks = m_Tracks;
			if (tracks == null)
			{
				m_Tracks = new global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject>();
				tracks = m_Tracks;
			}
			int count = tracks.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int num = count + -1;
			while (true)
			{
				global::UnityEngine.ScriptableObject scriptableObject = tracks[num];
				TrackAsset trackAsset = ((scriptableObject is null || !(scriptableObject is TrackAsset)) ? null : (scriptableObject as TrackAsset));
				if (trackAsset != null)
				{
					trackAsset.parent = this;
				}
				if (num + -1 < 0)
				{
					break;
				}
				tracks = m_Tracks;
				num += -1;
			}
		}

		public void GatherProperties(global::UnityEngine.Playables.PlayableDirector director, IPropertyCollector driver)
		{
			UpdateOutputTrackCache();
			foreach (TrackAsset item in (global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TrackAsset>)m_CacheOutputTracks)
			{
				if (!item.mutedInHierarchy)
				{
					item.GatherProperties(director, driver);
				}
			}
		}

		public void CreateMarkerTrack()
		{
			if (m_MarkerTrack == null)
			{
				m_MarkerTrack = global::UnityEngine.ScriptableObject.CreateInstance<MarkerTrack>();
				TimelineCreateUtilities.SaveAssetIntoObject(m_MarkerTrack, this);
				m_MarkerTrack.parent = this;
				m_MarkerTrack.name = "Markers";
				Invalidate();
			}
		}

		internal void Invalidate()
		{
			m_CacheRootTracks = null;
			m_CacheOutputTracks = null;
			m_CacheFlattenedTracks = null;
		}

		internal void UpdateFixedDurationWithItemsDuration()
		{
			m_FixedDuration = (double)CalculateItemsDuration();
		}

		private DiscreteTime CalculateItemsDuration()
		{
			DiscreteTime discreteTime = default;
			discreteTime = new DiscreteTime(0);
			TrackAsset[] array = flattenedTracks;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					TrackAsset trackAsset = array[(nint)num];
					if (!trackAsset.muted)
					{
						double end = trackAsset.end;
						DiscreteTime discreteTime2 = default;
						discreteTime = DiscreteTime.Max(discreteTime, new DiscreteTime(end));
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			DiscreteTime discreteTime3 = default;
			discreteTime3 = new DiscreteTime(0);
			if (discreteTime.GetTick() <= discreteTime3.GetTick())
			{
				discreteTime = default;
				discreteTime = new DiscreteTime(0);
			}
			return discreteTime;
		}

		private static void AddSubTracksRecursive(TrackAsset track, ref global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> allTracks)
		{
			if (track == null)
			{
				return;
			}
			allTracks.AddRange(track.GetChildTracks());
			foreach (TrackAsset childTrack in track.GetChildTracks())
			{
				AddSubTracksRecursive(childTrack, ref allTracks);
			}
		}

		public TrackAsset CreateTrack(global::System.Type type, TrackAsset parent, string name)
		{
			string message;
			if (parent != null && parent.timelineAsset != this)
			{
				message = "Addtrack cannot parent to a track not in the Timeline";
			}
			else
			{
				if (typeof(TrackAsset).IsAssignableFrom(type))
				{
					if (parent != null && !TimelineCreateUtilities.ValidateParentTrack(parent, type))
					{
						throw new global::System.InvalidOperationException("Cannot assign a child of type " + type.Name + " to a parent of type " + parent.GetType().Name);
					}
					return AllocateTrack(parent, TimelineCreateUtilities.GenerateUniqueActorName(name: string.IsNullOrEmpty(name) ? type.Name : name, tracks: (!(parent != null)) ? m_Tracks : parent.subTracksObjects), type);
				}
				message = "Supplied type must be a track asset";
			}
			throw new global::System.InvalidOperationException(message);
		}

		public T CreateTrack<T>(TrackAsset parent, string trackName) where T : TrackAsset, new()
		{
			TrackAsset trackAsset = CreateTrack(typeof(T), parent, trackName);
			T val;
			if (trackAsset is not null)
			{
				val = trackAsset as T;
				if (val is null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val = null;
			}
			return val;
		}

		public T CreateTrack<T>(string trackName) where T : TrackAsset, new()
		{
			TrackAsset trackAsset = CreateTrack(typeof(T), null, trackName);
			T val;
			if (trackAsset is not null)
			{
				val = trackAsset as T;
				if (val is null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val = null;
			}
			return val;
		}

		public T CreateTrack<T>() where T : TrackAsset, new()
		{
			TrackAsset trackAsset = CreateTrack(typeof(T), null, null);
			T val;
			if (trackAsset is not null)
			{
				val = trackAsset as T;
				if (val is null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val = null;
			}
			return val;
		}

		public bool DeleteClip(TimelineClip clip)
		{
			if (clip != null)
			{
				if (clip.parentTrack == null)
				{
					return false;
				}
				if (this != clip.parentTrack.timelineAsset)
				{
					global::UnityEngine.Debug.LogError("Cannot delete a clip from this timeline");
					return false;
				}
				if (clip.curves != null)
				{
					TimelineUndo.PushDestroyUndo(this, clip.parentTrack, clip.curves);
				}
				if (clip.asset != null)
				{
					DeleteRecordedAnimation(clip);
					TimelineUndo.PushDestroyUndo(this, clip.parentTrack, clip.asset);
				}
				TrackAsset parentTrack = clip.parentTrack;
				parentTrack.RemoveClip(clip);
				parentTrack.CalculateExtrapolationTimes();
				return true;
			}
			return false;
		}

		public bool DeleteTrack(TrackAsset track)
		{
			if (track.timelineAsset != this)
			{
				return false;
			}
			global::UnityEngine.Playables.PlayableAsset parent = track.parent;
			bool flag = ((parent is null) ? null : (parent as TrackAsset)) != null;
			foreach (TrackAsset childTrack in track.GetChildTracks())
			{
				bool flag2 = DeleteTrack(childTrack);
			}
			DeleteRecordedAnimation(track);
			foreach (TimelineClip item in new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>(track.clips))
			{
				bool flag3 = DeleteClip(item);
			}
			RemoveTrack(track);
			TimelineUndo.PushDestroyUndo(this, this, track);
			return true;
		}

		internal void MoveLastTrackBefore(TrackAsset asset)
		{
			global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> tracks = m_Tracks;
			if (tracks == null || tracks.Count < 2 || asset == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> tracks2 = m_Tracks;
			global::UnityEngine.ScriptableObject scriptableObject = tracks2[tracks2.Count + -1];
			if (scriptableObject == asset)
			{
				return;
			}
			global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> tracks3 = m_Tracks;
			int num = 0;
			while (true)
			{
				if (num >= tracks3.Count + -1)
				{
					return;
				}
				if (tracks3[num] == asset)
				{
					break;
				}
				tracks3 = m_Tracks;
				num++;
			}
			global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> tracks4 = m_Tracks;
			for (int num2 = tracks4.Count + -1; num2 > num; num2 += -1)
			{
				tracks4[num2] = tracks4[num2 + -1];
				tracks4 = m_Tracks;
				if (tracks4 == null)
				{
					throw new global::System.NullReferenceException();
				}
			}
			tracks4[num] = scriptableObject;
			Invalidate();
		}

		private TrackAsset AllocateTrack(TrackAsset trackAssetParent, string trackName, global::System.Type trackType)
		{
			string message;
			if (trackAssetParent != null && trackAssetParent.timelineAsset != this)
			{
				message = "Addtrack cannot parent to a track not in the Timeline";
			}
			else
			{
				if (typeof(TrackAsset).IsAssignableFrom(trackType))
				{
					TrackAsset trackAsset = (TrackAsset)global::UnityEngine.ScriptableObject.CreateInstance(trackType);
					trackAsset.name = trackName;
					TimelineCreateUtilities.SaveAssetIntoObject(trackAsset, (!(trackAssetParent != null)) ? ((global::UnityEngine.Object)this) : ((global::UnityEngine.Object)trackAssetParent));
					if (trackAssetParent != null)
					{
						trackAssetParent.AddChild(trackAsset);
					}
					else
					{
						AddTrackInternal(trackAsset);
					}
					return trackAsset;
				}
				message = "Supplied type must be a track asset";
			}
			throw new global::System.InvalidOperationException(message);
		}

		private void DeleteRecordedAnimation(TrackAsset track)
		{
			AnimationTrack animationTrack = ((track is null) ? null : (track as AnimationTrack));
			if (animationTrack != null && animationTrack.infiniteClip != null)
			{
				TimelineUndo.PushDestroyUndo(this, track, animationTrack.infiniteClip);
			}
			if (track.curves != null)
			{
				TimelineUndo.PushDestroyUndo(this, track, track.curves);
			}
		}

		private void DeleteRecordedAnimation(TimelineClip clip)
		{
			if (clip == null)
			{
				return;
			}
			if (clip.curves != null)
			{
				TimelineUndo.PushDestroyUndo(this, clip.parentTrack, clip.curves);
			}
			if (clip.recordable)
			{
				global::UnityEngine.Object asset = clip.asset;
				AnimationPlayableAsset animationPlayableAsset = ((asset is null) ? null : (asset as AnimationPlayableAsset));
				if (!(animationPlayableAsset == null) && !(animationPlayableAsset.clip == null))
				{
					TimelineUndo.PushDestroyUndo(this, null, animationPlayableAsset.clip);
				}
			}
		}
	}
}
