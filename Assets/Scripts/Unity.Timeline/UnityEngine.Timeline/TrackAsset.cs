using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Serialization;

namespace UnityEngine.Timeline
{
	[global::System.SerializableAttribute]
	[IgnoreOnPlayableTrack]
	public abstract class TrackAsset : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.ISerializationCallbackReceiver, IPropertyPreview, ICurvesOwner
	{
		internal enum Versions
		{
			Initial,
			RotationAsEuler,
			RootMotionUpgrade,
			AnimatedTrackProperties
		}

		private static class TrackAssetUpgrade
		{
		}

		private struct TransientBuildData
		{
			public global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> trackList;

			public global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> clipList;

			public global::System.Collections.Generic.List<global::UnityEngine.Timeline.IMarker> markerList;

			public static TransientBuildData Create()
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>(20);
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>(500);
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.IMarker> list3 = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.IMarker>(100);
				return new TransientBuildData
				{
					trackList = list,
					clipList = list2,
					markerList = list3
				};
			}

			public void Clear()
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = trackList;
				int count = list.Count;
				list.Clear();
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> list2 = clipList;
				int count2 = list2.Count;
				list2.Clear();
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.IMarker> list3 = markerList;
				int count3 = list3.Count;
				list3.Clear();
			}
		}

		private const int k_LatestVersion = 3;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private int m_Version;

		[global::UnityEngine.HideInInspector]
		[global::System.ObsoleteAttribute("Please use m_InfiniteClip (on AnimationTrack) instead.", false)]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_animClip")]
		internal global::UnityEngine.AnimationClip m_AnimClip;

		private static TransientBuildData s_BuildData = TransientBuildData.Create();

		internal const string kDefaultCurvesName = "Track Parameters";

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private bool m_Locked;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool m_Muted;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private string m_CustomPlayableFullTypename = string.Empty;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private global::UnityEngine.AnimationClip m_Curves;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private global::UnityEngine.Playables.PlayableAsset m_Parent;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> m_Children;

		[global::System.NonSerializedAttribute]
		private int m_ItemsHash;

		[global::System.NonSerializedAttribute]
		private TimelineClip[] m_ClipsCache;

		private DiscreteTime m_Start;

		private DiscreteTime m_End;

		private bool m_CacheSorted;

		private bool? m_SupportsNotifications;

		private static TrackAsset[] s_EmptyCache = new TrackAsset[0];

		private global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TrackAsset> m_ChildTrackCache;

		private static global::System.Collections.Generic.Dictionary<global::System.Type, global::UnityEngine.Timeline.TrackBindingTypeAttribute> s_TrackBindingTypeAttributeCache = new global::System.Collections.Generic.Dictionary<global::System.Type, global::UnityEngine.Timeline.TrackBindingTypeAttribute>();

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		protected internal global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> m_Clips = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>();

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private MarkerList m_Markers;

		public double start
		{
			get
			{
				UpdateDuration();
				return (double)m_Start;
			}
		}

		public double end
		{
			get
			{
				UpdateDuration();
				return (double)m_End;
			}
		}

		public sealed override double duration
		{
			get
			{
				UpdateDuration();
				DiscreteTime discreteTime = m_Start;
				return (double)new DiscreteTime(((DiscreteTime)m_End).GetTick() - discreteTime.GetTick());
			}
		}

		public bool muted
		{
			get
			{
				return m_Muted;
			}
			set
			{
				m_Muted = value;
			}
		}

		public bool mutedInHierarchy
		{
			get
			{
				TrackAsset trackAsset = this;
				bool flag;
				while (true)
				{
					flag = trackAsset.m_Muted;
					if (flag)
					{
						break;
					}
					while (true)
					{
						global::UnityEngine.Playables.PlayableAsset playableAsset = trackAsset.m_Parent;
						if (!(((playableAsset is null || !(playableAsset is TrackAsset)) ? null : (playableAsset as TrackAsset)) != null))
						{
							return flag;
						}
						global::UnityEngine.Playables.PlayableAsset playableAsset2 = trackAsset.m_Parent;
						if (playableAsset2 is not null)
						{
							bool flag2 = playableAsset2 is TrackAsset;
							if (!flag2)
							{
								throw new global::System.InvalidCastException();
							}
							TrackAsset trackAsset2 = playableAsset2 as TrackAsset;
							if (!flag2)
							{
								throw new global::System.InvalidCastException();
							}
						}
						trackAsset = playableAsset2 as TrackAsset;
						if (trackAsset is null)
						{
							if ((global::UnityEngine.Object)null != (global::UnityEngine.Object)null)
							{
								throw new global::System.NullReferenceException();
							}
							trackAsset = null;
							continue;
						}
						bool flag3 = playableAsset2 is GroupTrack;
						TrackAsset trackAsset3;
						if (!flag3)
						{
							trackAsset3 = null;
						}
						else
						{
							GroupTrack groupTrack = playableAsset2 as GroupTrack;
							trackAsset3 = ((!flag3) ? null : trackAsset);
						}
						if (!(trackAsset3 != null))
						{
							continue;
						}
						break;
					}
				}
				return flag;
			}
		}

		public TimelineAsset timelineAsset
		{
			get
			{
				TrackAsset trackAsset = this;
				TimelineAsset timelineAsset;
				while (true)
				{
					if (trackAsset != null)
					{
						if (trackAsset.m_Parent == null)
						{
							timelineAsset = null;
							break;
						}
						global::UnityEngine.Playables.PlayableAsset playableAsset = trackAsset.m_Parent;
						timelineAsset = ((playableAsset is null || !(playableAsset is TimelineAsset)) ? null : (playableAsset as TimelineAsset));
						if (timelineAsset != null)
						{
							break;
						}
						global::UnityEngine.Playables.PlayableAsset playableAsset2 = trackAsset.m_Parent;
						trackAsset = ((playableAsset2 is null || !(playableAsset2 is TrackAsset)) ? null : (playableAsset2 as TrackAsset));
						continue;
					}
					timelineAsset = null;
					break;
				}
				return timelineAsset;
			}
		}

		public global::UnityEngine.Playables.PlayableAsset parent
		{
			get
			{
				return m_Parent;
			}
			internal set
			{
				m_Parent = value;
			}
		}

		internal TimelineClip[] clips
		{
			get
			{
				if (m_Clips == null)
				{
					m_Clips = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>();
				}
				TimelineClip[] clipsCache = m_ClipsCache;
				if (clipsCache == null)
				{
					global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> list = m_Clips;
					m_CacheSorted = false;
					m_ClipsCache = list.ToArray();
					clipsCache = m_ClipsCache;
				}
				return clipsCache;
			}
		}

		public virtual bool isEmpty
		{
			get
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> list = m_Clips;
				if (list == null || list.Count == 0)
				{
					if (hasCurves)
					{
						return false;
					}
					return m_Markers.Count == 0;
				}
				return false;
			}
		}

		public bool hasClips
		{
			get
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> list = m_Clips;
				if (list != null)
				{
					return list.Count != 0;
				}
				return false;
			}
		}

		public bool hasCurves
		{
			get
			{
				if (m_Curves != null)
				{
					return !m_Curves.empty;
				}
				return false;
			}
		}

		public bool isSubTrack
		{
			get
			{
				global::UnityEngine.Playables.PlayableAsset playableAsset = m_Parent;
				TrackAsset trackAsset = ((playableAsset is null) ? null : (playableAsset as TrackAsset));
				if (trackAsset != null)
				{
					return trackAsset.GetType() == GetType();
				}
				return false;
			}
		}

		public override global::System.Collections.Generic.IEnumerable<global::UnityEngine.Playables.PlayableBinding> outputs
		{
			get
			{
				TrackAsset trackAsset = this;
				TrackBindingTypeAttribute trackBindingTypeAttribute;
				if (s_TrackBindingTypeAttributeCache.TryGetValue(trackAsset.GetType(), out var value))
				{
					trackBindingTypeAttribute = value;
				}
				else
				{
					global::System.Attribute customAttribute = global::System.Attribute.GetCustomAttribute(trackAsset.GetType(), typeof(TrackBindingTypeAttribute));
					if (customAttribute != null)
					{
						bool flag = customAttribute is TrackBindingTypeAttribute;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
					}
					trackBindingTypeAttribute = customAttribute as TrackBindingTypeAttribute;
					s_TrackBindingTypeAttributeCache.Add(trackAsset.GetType(), trackBindingTypeAttribute);
				}
				yield return global::UnityEngine.Playables.ScriptPlayableBinding.Create(type: trackBindingTypeAttribute?.type, name: trackAsset.name, key: trackAsset);
			}
		}

		internal string customPlayableTypename
		{
			get
			{
				return m_CustomPlayableFullTypename;
			}
			set
			{
				m_CustomPlayableFullTypename = value;
			}
		}

		public global::UnityEngine.AnimationClip curves
		{
			get
			{
				return m_Curves;
			}
			internal set
			{
				m_Curves = value;
			}
		}

		string ICurvesOwner.defaultCurvesName => "Track Parameters";

		global::UnityEngine.Object ICurvesOwner.asset => this;

		global::UnityEngine.Object ICurvesOwner.assetOwner => timelineAsset;

		TrackAsset ICurvesOwner.targetTrack => this;

		internal global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> subTracksObjects => m_Children;

		public bool locked
		{
			get
			{
				return m_Locked;
			}
			set
			{
				m_Locked = value;
			}
		}

		public bool lockedInHierarchy
		{
			get
			{
				TrackAsset trackAsset = this;
				bool flag;
				while (true)
				{
					flag = trackAsset.m_Locked;
					if (flag)
					{
						break;
					}
					while (true)
					{
						global::UnityEngine.Playables.PlayableAsset playableAsset = trackAsset.m_Parent;
						if (!(((playableAsset is null || !(playableAsset is TrackAsset)) ? null : (playableAsset as TrackAsset)) != null))
						{
							return flag;
						}
						global::UnityEngine.Playables.PlayableAsset playableAsset2 = trackAsset.m_Parent;
						if (playableAsset2 is not null)
						{
							bool flag2 = playableAsset2 is TrackAsset;
							if (!flag2)
							{
								throw new global::System.InvalidCastException();
							}
							TrackAsset trackAsset2 = playableAsset2 as TrackAsset;
							if (!flag2)
							{
								throw new global::System.InvalidCastException();
							}
						}
						trackAsset = playableAsset2 as TrackAsset;
						if (trackAsset is null)
						{
							if ((global::UnityEngine.Object)null != (global::UnityEngine.Object)null)
							{
								throw new global::System.NullReferenceException();
							}
							trackAsset = null;
							continue;
						}
						bool flag3 = playableAsset2 is GroupTrack;
						TrackAsset trackAsset3;
						if (!flag3)
						{
							trackAsset3 = null;
						}
						else
						{
							GroupTrack groupTrack = playableAsset2 as GroupTrack;
							trackAsset3 = ((!flag3) ? null : trackAsset);
						}
						if (!(trackAsset3 != null))
						{
							continue;
						}
						break;
					}
				}
				return flag;
			}
		}

		public bool supportsNotifications
		{
			get
			{
				if (!((bool?)m_SupportsNotifications).HasValue)
				{
					bool value = NotificationUtilities.TrackTypeSupportsNotifications(GetType());
					bool? flag = null;
					m_SupportsNotifications = value;
				}
				return m_SupportsNotifications.Value;
			}
		}

		internal static event global::System.Action<global::UnityEngine.Timeline.TimelineClip, global::UnityEngine.GameObject, global::UnityEngine.Playables.Playable> OnClipPlayableCreate;

		internal static event global::System.Action<global::UnityEngine.Timeline.TrackAsset, global::UnityEngine.GameObject, global::UnityEngine.Playables.Playable> OnTrackAnimationPlayableCreate;

		protected virtual void OnBeforeTrackSerialize()
		{
		}

		protected virtual void OnAfterTrackDeserialize()
		{
		}

		internal virtual void OnUpgradeFromVersion(int oldVersion)
		{
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> children = m_Children;
			m_Version = 3;
			if (children != null)
			{
				int count = children.Count;
				if (count + -1 < 0)
				{
					OnBeforeTrackSerialize();
					return;
				}
				int num = count + -1;
				while (true)
				{
					global::UnityEngine.ScriptableObject scriptableObject = children[num];
					TrackAsset trackAsset = ((scriptableObject is null || !(scriptableObject is TrackAsset)) ? null : (scriptableObject as TrackAsset));
					if (trackAsset != null && trackAsset.m_Parent != this)
					{
						trackAsset.m_Parent = this;
					}
					if (num + -1 < 0)
					{
						break;
					}
					children = m_Children;
					num += -1;
				}
				OnBeforeTrackSerialize();
			}
			else
			{
				OnBeforeTrackSerialize();
			}
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			m_ClipsCache = null;
			Invalidate();
			int version = m_Version;
			if (version <= 2)
			{
				OnUpgradeFromVersion(version);
			}
			foreach (IMarker item in (global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.IMarker>)m_Markers.markers)
			{
				item.Initialize(this);
			}
			OnAfterTrackDeserialize();
		}

		private void UpgradeToLatestVersion()
		{
		}

		public global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> GetClips()
		{
			return clips;
		}

		public global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TrackAsset> GetChildTracks()
		{
			UpdateChildTrackCache();
			return m_ChildTrackCache;
		}

		private void __internalAwake()
		{
			if (m_Clips == null)
			{
				m_Clips = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>();
			}
			m_ChildTrackCache = null;
			if (m_Children == null)
			{
				m_Children = new global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject>();
			}
		}

		public void CreateCurves(string curvesClipName)
		{
			if (!(m_Curves != null))
			{
				m_Curves = TimelineCreateUtilities.CreateAnimationClipForTrack((!string.IsNullOrEmpty(curvesClipName)) ? curvesClipName : "Track Parameters", this, isLegacy: true);
			}
		}

		public virtual global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			return global::UnityEngine.Playables.Playable.Create(graph, inputCount);
		}

		public sealed override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go)
		{
			return global::UnityEngine.Playables.Playable.Null;
		}

		public TimelineClip CreateDefaultClip()
		{
			object[] customAttributes = GetType().GetCustomAttributes(typeof(TrackClipTypeAttribute), inherit: true);
			global::System.Type type;
			if (customAttributes.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					object obj = customAttributes[(nint)num];
					if (obj != null && obj is TrackClipTypeAttribute)
					{
						TrackClipTypeAttribute trackClipTypeAttribute = obj as TrackClipTypeAttribute;
						if (typeof(global::UnityEngine.Playables.IPlayableAsset).IsAssignableFrom(trackClipTypeAttribute.inspectedType) && typeof(global::UnityEngine.ScriptableObject).IsAssignableFrom(trackClipTypeAttribute.inspectedType))
						{
							type = trackClipTypeAttribute.inspectedType;
							break;
						}
					}
					if (num + 1L < customAttributes.Length)
					{
						num++;
						continue;
					}
					type = null;
					break;
				}
			}
			else
			{
				type = null;
			}
			TimelineClip timelineClip;
			if (type == null)
			{
				global::UnityEngine.Debug.LogWarning("Cannot create a default clip for type " + GetType());
				timelineClip = null;
			}
			else
			{
				timelineClip = CreateClipOfType(type);
				AddClip(timelineClip);
			}
			return timelineClip;
		}

		public TimelineClip CreateClip<T>() where T : global::UnityEngine.ScriptableObject, global::UnityEngine.Playables.IPlayableAsset
		{
			return CreateClip(typeof(T));
		}

		public bool DeleteClip(TimelineClip clip)
		{
			if (m_Clips.Contains(clip))
			{
				if (timelineAsset != null)
				{
					return timelineAsset.DeleteClip(clip);
				}
				return false;
			}
			throw new global::System.InvalidOperationException("Cannot delete clip since it is not a child of the TrackAsset.");
		}

		public IMarker CreateMarker(global::System.Type type, double time)
		{
			return m_Markers.CreateMarker(type, time, this);
		}

		public T CreateMarker<T>(double time) where T : global::UnityEngine.ScriptableObject, IMarker
		{
			IMarker marker = CreateMarker(typeof(T), time);
			T val;
			if (marker != null)
			{
				val = marker as T;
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

		public bool DeleteMarker(IMarker marker)
		{
			return m_Markers.Remove(marker);
		}

		public global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.IMarker> GetMarkers()
		{
			return m_Markers.markers;
		}

		public int GetMarkerCount()
		{
			return m_Markers.Count;
		}

		public IMarker GetMarker(int idx)
		{
			return m_Markers[idx];
		}

		internal TimelineClip CreateClip(global::System.Type requestedType)
		{
			if (ValidateClipType(requestedType))
			{
				TimelineClip timelineClip = CreateClipOfType(requestedType);
				AddClip(timelineClip);
				return timelineClip;
			}
			throw new global::System.InvalidOperationException("Clips of type " + requestedType?.ToString() + " are not permitted on tracks of type " + GetType());
		}

		internal TimelineClip CreateAndAddNewClipOfType(global::System.Type requestedType)
		{
			TimelineClip timelineClip = CreateClipOfType(requestedType);
			AddClip(timelineClip);
			return timelineClip;
		}

		internal TimelineClip CreateClipOfType(global::System.Type requestedType)
		{
			string message;
			if (ValidateClipType(requestedType))
			{
				global::UnityEngine.ScriptableObject scriptableObject = global::UnityEngine.ScriptableObject.CreateInstance(requestedType);
				bool flag = scriptableObject == null;
				string text = requestedType.Name;
				if (!flag)
				{
					scriptableObject.name = text;
					TimelineCreateUtilities.SaveAssetIntoObject(scriptableObject, this);
					return CreateClipFromAsset(scriptableObject);
				}
				message = "Could not create an instance of the ScriptableObject type " + text;
			}
			else
			{
				message = "Clips of type " + requestedType?.ToString() + " are not permitted on tracks of type " + GetType();
			}
			throw new global::System.InvalidOperationException(message);
		}

		internal TimelineClip CreateClipFromPlayableAsset(global::UnityEngine.Playables.IPlayableAsset asset)
		{
			global::System.ArgumentException ex;
			if (asset != null)
			{
				if (!(asset as global::UnityEngine.ScriptableObject == null))
				{
					if (ValidateClipType(asset.GetType()))
					{
						return CreateClipFromAsset(asset as global::UnityEngine.ScriptableObject);
					}
					throw new global::System.InvalidOperationException("Clips of type " + asset.GetType()?.ToString() + " are not permitted on tracks of type " + GetType());
				}
				ex = new global::System.ArgumentException("CreateClipFromPlayableAsset  only supports ScriptableObject-derived Types");
			}
			else
			{
				ex = new global::System.ArgumentNullException("asset");
			}
			throw ex;
		}

		private TimelineClip CreateClipFromAsset(global::UnityEngine.ScriptableObject playableAsset)
		{
			TimelineClip timelineClip = CreateNewClipContainerInternal();
			timelineClip.displayName = playableAsset.name;
			timelineClip.asset = playableAsset;
			if (playableAsset is global::UnityEngine.Playables.IPlayableAsset { duration: var num } && num > 0.0 && (global::System.BitConverter.DoubleToInt64Bits(num) & 0x7FFFFFFFFFFFFFFFL) != 9218868437227405312L)
			{
				timelineClip.duration = global::System.Math.Min(global::System.Math.Max(num, TimelineClip.kMinDuration), TimelineClip.kMaxTimeValue);
			}
			try
			{
				OnCreateClip(timelineClip);
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError(ex.Message, playableAsset);
				timelineClip = null;
			}
			return timelineClip;
		}

		internal global::System.Collections.Generic.IEnumerable<global::UnityEngine.ScriptableObject> GetMarkersRaw()
		{
			return ((MarkerList)m_Markers).GetRawMarkerList();
		}

		internal void ClearMarkers()
		{
			m_Markers.Clear();
		}

		internal void AddMarker(global::UnityEngine.ScriptableObject e)
		{
			m_Markers.Add(e);
		}

		internal bool DeleteMarkerRaw(global::UnityEngine.ScriptableObject marker)
		{
			TimelineAsset timelineAsset = this.timelineAsset;
			return m_Markers.Remove(marker, timelineAsset, this);
		}

		private int GetTimeRangeHash()
		{
			int count = m_Markers.Count;
			double num2;
			double num3;
			uint num4;
			uint num5;
			if (m_Markers.Count >= 1)
			{
				int num = 0;
				num2 = double.MaxValue;
				num3 = double.MinValue;
				num4 = 2146435071u;
				num5 = 4293918719u;
				while (true)
				{
					IMarker marker = m_Markers[num];
					if (marker is global::UnityEngine.Playables.INotification)
					{
						if (marker.time < num2)
						{
							num2 = marker.time;
							num4 = (uint)((ulong)global::System.BitConverter.DoubleToInt64Bits(num2) >> 32);
						}
						if (marker.time > num3)
						{
							num3 = marker.time;
							num5 = (uint)((ulong)global::System.BitConverter.DoubleToInt64Bits(num3) >> 32);
						}
					}
					if (num + 1 >= m_Markers.Count)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				num2 = double.MaxValue;
				num4 = 2146435071u;
				num3 = double.MinValue;
				num5 = 4293918719u;
			}
			ulong value = (ulong)((num5 >> 20) & 0x7FF) << 52;
			ulong value2 = (ulong)((num4 >> 20) & 0x7FF) << 52;
			return ((int)((ulong)global::System.BitConverter.DoubleToInt64Bits(((((ulong)(0L - global::System.BitConverter.DoubleToInt64Bits(num2)) >> 52) & 0x7FFL) << 52 != 0L) ? num2 : global::System.BitConverter.Int64BitsToDouble((long)value2)) >> 32) ^ (int)(global::System.BitConverter.DoubleToInt64Bits(((((ulong)(0L - global::System.BitConverter.DoubleToInt64Bits(num2)) >> 52) & 0x7FFL) << 52 != 0L) ? num2 : global::System.BitConverter.Int64BitsToDouble((long)value2)) & 0xFFFFFFFFL)).CombineHash((int)((ulong)global::System.BitConverter.DoubleToInt64Bits(((((ulong)(0L - global::System.BitConverter.DoubleToInt64Bits(num3)) >> 52) & 0x7FFL) << 52 != 0L) ? num3 : global::System.BitConverter.Int64BitsToDouble((long)value)) >> 32) ^ (int)(global::System.BitConverter.DoubleToInt64Bits(((((ulong)(0L - global::System.BitConverter.DoubleToInt64Bits(num3)) >> 52) & 0x7FFL) << 52 != 0L) ? num3 : global::System.BitConverter.Int64BitsToDouble((long)value)) & 0xFFFFFFFFL));
		}

		internal void AddClip(TimelineClip newClip)
		{
			if (!m_Clips.Contains(newClip))
			{
				m_Clips.Add(newClip);
				m_ClipsCache = null;
			}
		}

		private global::UnityEngine.Playables.Playable CreateNotificationsPlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.Playables.Playable mixerPlayable, global::UnityEngine.GameObject go, global::UnityEngine.Playables.Playable timelinePlayable)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.IMarker> markerList = s_BuildData.markerList;
			int count = markerList.Count;
			markerList.Clear();
			if (count > 0)
			{
				markerList = s_BuildData.markerList;
			}
			GatherNotifications(markerList);
			bool flag = go.TryGetComponent<global::UnityEngine.Playables.PlayableDirector>(out var component);
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.IMarker> markerList2 = s_BuildData.markerList;
			global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimeNotificationBehaviour> scriptPlayable = ((!flag) ? NotificationUtilities.CreateNotificationsPlayable(graph, markerList2, timelineAsset) : NotificationUtilities.CreateNotificationsPlayable(graph, markerList2, component));
			if (scriptPlayable.IsValid())
			{
				scriptPlayable.GetBehaviour().timeSource = timelinePlayable;
				if (!mixerPlayable.IsValid())
				{
					return scriptPlayable;
				}
				scriptPlayable.SetInputCount(1);
				bool flag2 = ((global::UnityEngine.Playables.PlayableGraph)graph).Connect(mixerPlayable, 0, scriptPlayable, 0);
				scriptPlayable.SetInputWeight(mixerPlayable, 1f);
			}
			return scriptPlayable;
		}

		internal global::UnityEngine.Playables.Playable CreatePlayableGraph(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, IntervalTree<RuntimeElement> tree, global::UnityEngine.Playables.Playable timelinePlayable)
		{
			UpdateDuration();
			global::UnityEngine.Playables.Playable playable = global::UnityEngine.Playables.Playable.Null;
			global::UnityEngine.Playables.Playable playable2;
			if (!CanCreateMixerRecursive())
			{
				playable2 = playable;
			}
			else
			{
				playable = CreateMixerPlayableGraph(graph, go, tree);
				playable2 = playable;
			}
			global::UnityEngine.Playables.Playable playable3 = CreateNotificationsPlayable(graph, playable, go, timelinePlayable);
			s_BuildData.Clear();
			if (!playable3.IsValid())
			{
				if (playable.IsValid())
				{
					return (!playable3.IsValid()) ? playable2 : playable3;
				}
				object[] array = new object[2] { name, null };
				string fullName = GetType().FullName;
				if (fullName != null)
				{
					array[1] = fullName;
					global::UnityEngine.Debug.LogErrorFormat("Track {0} of type {1} has no notifications and returns an invalid mixer Playable", array);
					return global::UnityEngine.Playables.Playable.Create(graph);
				}
				array[1] = fullName;
				global::UnityEngine.Debug.LogErrorFormat("Track {0} of type {1} has no notifications and returns an invalid mixer Playable", array);
				return global::UnityEngine.Playables.Playable.Create(graph);
			}
			return (!playable3.IsValid()) ? playable2 : playable3;
		}

		internal virtual global::UnityEngine.Playables.Playable CompileClips(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TimelineClip> timelineClips, IntervalTree<RuntimeElement> tree)
		{
			global::UnityEngine.Playables.Playable playable = CreateTrackMixer(graph, go, timelineClips.Count);
			int num = 0;
			global::UnityEngine.Playables.PlayableGraph graph2 = graph;
			while (num < timelineClips.Count)
			{
				global::UnityEngine.Playables.Playable playable2 = CreatePlayable(clip: timelineClips[num], graph: graph2, gameObject: go);
				if (playable2.IsValid())
				{
					playable2.SetDuration(timelineClips[num].duration);
					tree.Add(new RuntimeClip(timelineClips[num], playable2, playable));
					bool flag = graph2.Connect(playable2, 0, playable, num);
					playable.SetInputWeight(num, 0f);
				}
				num++;
			}
			ConfigureTrackAnimation(tree, go, playable);
			return playable;
		}

		private void GatherCompilableTracks(global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TrackAsset> tracks)
		{
			if (!m_Muted && CanCreateTrackMixer())
			{
				tracks.Add(this);
			}
			UpdateChildTrackCache();
			foreach (TrackAsset item in m_ChildTrackCache)
			{
				if (item != null)
				{
					item.GatherCompilableTracks(tracks);
				}
			}
		}

		private void GatherNotifications(global::System.Collections.Generic.List<global::UnityEngine.Timeline.IMarker> markers)
		{
			if (!m_Muted && CanCompileNotifications())
			{
				markers.AddRange(m_Markers.markers);
			}
			UpdateChildTrackCache();
			foreach (TrackAsset item in m_ChildTrackCache)
			{
				if (item != null)
				{
					item.GatherNotifications(markers);
				}
			}
		}

		internal virtual global::UnityEngine.Playables.Playable CreateMixerPlayableGraph(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, IntervalTree<RuntimeElement> tree)
		{
			string paramName;
			string message;
			if (tree != null)
			{
				if (!(go == null))
				{
					s_BuildData.Clear();
					GatherCompilableTracks(s_BuildData.trackList);
					int count = s_BuildData.trackList.Count;
					global::UnityEngine.Playables.Playable playable = global::UnityEngine.Playables.Playable.Null;
					if (count != 0)
					{
						global::UnityEngine.Playables.Playable result;
						if (!(this is ILayerable layerable))
						{
							result = playable;
						}
						else
						{
							playable = layerable.CreateLayerMixer(graph, go, s_BuildData.trackList.Count);
							result = playable;
						}
						if (playable.IsValid())
						{
							int num = 0;
							global::UnityEngine.Playables.PlayableGraph graph2 = graph;
							while (num < s_BuildData.trackList.Count)
							{
								global::UnityEngine.Playables.Playable playable2 = s_BuildData.trackList[num].CompileClips(timelineClips: s_BuildData.trackList[num].clips, graph: graph2, go: go, tree: tree);
								if (playable2.IsValid())
								{
									bool flag = graph2.Connect(playable2, 0, playable, num);
									playable.SetInputWeight(num, 1f);
								}
								num++;
							}
							return result;
						}
						if (s_BuildData.trackList.Count == 1)
						{
							return s_BuildData.trackList[0].CompileClips(graph, go, s_BuildData.trackList[0].clips, tree);
						}
						for (int num2 = 0; num2 < s_BuildData.trackList.Count; num2++)
						{
							global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> trackList = s_BuildData.trackList;
							s_BuildData.clipList.AddRange(trackList[num2].clips);
						}
						return CompileClips(graph, go, s_BuildData.clipList, tree);
					}
					return playable;
				}
				paramName = "go";
				message = "GameObject argument cannot be null";
			}
			else
			{
				paramName = "tree";
				message = "IntervalTree argument cannot be null";
			}
			throw new global::System.ArgumentException(message, paramName);
		}

		internal void ConfigureTrackAnimation(IntervalTree<RuntimeElement> tree, global::UnityEngine.GameObject go, global::UnityEngine.Playables.Playable blend)
		{
			if (hasCurves)
			{
				blend.SetAnimatedProperties(m_Curves);
				tree.Add(new InfiniteRuntimeClip(blend));
				if (TrackAsset.OnTrackAnimationPlayableCreate != null)
				{
					TrackAsset.OnTrackAnimationPlayableCreate(this, go, blend);
				}
			}
		}

		internal void SortClips()
		{
			TimelineClip[] array = clips;
			if (!m_CacheSorted)
			{
				global::System.Array.Sort(clips, (TimelineClip clip1, TimelineClip clip2) => clip1.start.CompareTo(clip2.start));
				m_CacheSorted = true;
			}
		}

		internal void ClearClipsInternal()
		{
			m_Clips = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>();
			m_ClipsCache = null;
		}

		internal void ClearSubTracksInternal()
		{
			m_Children = new global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject>();
			Invalidate();
		}

		internal void OnClipMove()
		{
			m_CacheSorted = false;
		}

		internal TimelineClip CreateNewClipContainerInternal()
		{
			TimelineClip timelineClip = new TimelineClip(this);
			timelineClip.asset = null;
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> list = m_Clips;
			int num = 0;
			double val = 0.0;
			while (num < list.Count + -1)
			{
				double num2 = list[num].duration;
				if ((global::System.BitConverter.DoubleToInt64Bits(num2) & 0x7FFFFFFFFFFFFFFFL) == 9218868437227405312L)
				{
					num2 = TimelineClip.kDefaultClipDurationInSeconds;
				}
				val = global::System.Math.Max(val, num2 + m_Clips[num].start);
				list = m_Clips;
				num++;
			}
			timelineClip.mixInCurve = global::UnityEngine.AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
			timelineClip.mixOutCurve = global::UnityEngine.AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
			timelineClip.start = val;
			timelineClip.duration = TimelineClip.kDefaultClipDurationInSeconds;
			timelineClip.displayName = "untitled";
			return timelineClip;
		}

		internal void AddChild(TrackAsset child)
		{
			if (!(child == null))
			{
				m_Children.Add(child);
				child.m_Parent = this;
				Invalidate();
			}
		}

		internal void MoveLastTrackBefore(TrackAsset asset)
		{
			global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> children = m_Children;
			if (children == null || children.Count < 2 || asset == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> children2 = m_Children;
			global::UnityEngine.ScriptableObject scriptableObject = children2[children2.Count + -1];
			if (scriptableObject == asset)
			{
				return;
			}
			global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> children3 = m_Children;
			int num = 0;
			while (true)
			{
				if (num >= children3.Count + -1)
				{
					return;
				}
				if (children3[num] == asset)
				{
					break;
				}
				children3 = m_Children;
				num++;
			}
			global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> children4 = m_Children;
			for (int num2 = children4.Count + -1; num2 > num; num2 += -1)
			{
				children4[num2] = children4[num2 + -1];
				children4 = m_Children;
				if (children4 == null)
				{
					throw new global::System.NullReferenceException();
				}
			}
			children4[num] = scriptableObject;
			Invalidate();
		}

		internal bool RemoveSubTrack(TrackAsset child)
		{
			bool flag = m_Children.Remove(child);
			if (flag)
			{
				Invalidate();
				child.m_Parent = null;
			}
			return flag;
		}

		internal void RemoveClip(TimelineClip clip)
		{
			bool flag = m_Clips.Remove(clip);
			m_ClipsCache = null;
		}

		internal virtual void GetEvaluationTime(out double outStart, out double outDuration)
		{
			outDuration = 1.0;
			outStart = double.PositiveInfinity;
			double num;
			if (hasCurves)
			{
				outStart = 0.0;
				num = TimeUtility.GetAnimationClipLength(m_Curves);
			}
			else
			{
				num = double.NegativeInfinity;
			}
			TimelineClip[] array = clips;
			if (array.Length >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					TimelineClip timelineClip = array[(nint)num2];
					outStart = global::System.Math.Min(timelineClip.start, outStart);
					num = global::System.Math.Max(timelineClip.start + timelineClip.duration, num);
					if (num3 + 1 >= array.Length)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			if (m_Markers.HasNotifications())
			{
				double notificationDuration = GetNotificationDuration();
				outStart = global::System.Math.Min(notificationDuration, outStart);
				num = global::System.Math.Max(notificationDuration, num);
			}
			double num4 = outStart;
			if ((global::System.BitConverter.DoubleToInt64Bits(num4) & 0x7FFFFFFFFFFFFFFFL) != 9218868437227405312L && (global::System.BitConverter.DoubleToInt64Bits(num) & 0x7FFFFFFFFFFFFFFFL) != 9218868437227405312L)
			{
				outDuration = num - num4;
				return;
			}
			outDuration = 0.0;
			outStart = 0.0;
		}

		internal virtual void GetSequenceTime(out double outStart, out double outDuration)
		{
			GetEvaluationTime(out outStart, out outDuration);
		}

		public virtual void GatherProperties(global::UnityEngine.Playables.PlayableDirector director, IPropertyCollector driver)
		{
			global::UnityEngine.GameObject gameObjectBinding = GetGameObjectBinding(director);
			if (gameObjectBinding != null)
			{
				driver.PushActiveGameObject(gameObjectBinding);
			}
			if (hasCurves)
			{
				driver.AddObjectProperties(this, m_Curves);
			}
			TimelineClip[] array = clips;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					TimelineClip timelineClip = array[(nint)num];
					if (timelineClip.curves != null && timelineClip.asset != null)
					{
						driver.AddObjectProperties(timelineClip.asset, timelineClip.curves);
					}
					if (timelineClip.asset is IPropertyPreview propertyPreview)
					{
						propertyPreview.GatherProperties(director, driver);
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			UpdateChildTrackCache();
			foreach (TrackAsset item in m_ChildTrackCache)
			{
				if (item != null)
				{
					item.GatherProperties(director, driver);
				}
			}
			if (gameObjectBinding != null)
			{
				driver.PopActiveGameObject();
			}
		}

		internal global::UnityEngine.GameObject GetGameObjectBinding(global::UnityEngine.Playables.PlayableDirector director)
		{
			if (director == null)
			{
				return null;
			}
			global::UnityEngine.Object genericBinding = director.GetGenericBinding(this);
			global::UnityEngine.GameObject gameObject = ((genericBinding is null) ? null : (genericBinding as global::UnityEngine.GameObject));
			if (gameObject != null)
			{
				return gameObject;
			}
			global::UnityEngine.Component component = ((genericBinding is not null) ? (genericBinding as global::UnityEngine.Component) : null);
			if (!(component != null))
			{
				return null;
			}
			return component.gameObject;
		}

		internal bool ValidateClipType(global::System.Type clipType)
		{
			object[] customAttributes = GetType().GetCustomAttributes(typeof(TrackClipTypeAttribute), inherit: true);
			if (customAttributes.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					if (!((TrackClipTypeAttribute)customAttributes[(nint)num]).inspectedType.IsAssignableFrom(clipType))
					{
						if (num2 + 1 >= customAttributes.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					return true;
				}
			}
			if (typeof(PlayableTrack).IsAssignableFrom(GetType()))
			{
				if (!typeof(global::UnityEngine.Playables.IPlayableAsset).IsAssignableFrom(clipType))
				{
					return false;
				}
				return typeof(global::UnityEngine.ScriptableObject).IsAssignableFrom(clipType);
			}
			return false;
		}

		protected virtual void OnCreateClip(TimelineClip clip)
		{
		}

		private void UpdateDuration()
		{
			int num = CalculateItemsHash();
			if (num != m_ItemsHash)
			{
				m_ItemsHash = num;
				GetSequenceTime(out var outStart, out var outDuration);
				DiscreteTime discreteTime = default;
				m_Start = new DiscreteTime(outStart);
				DiscreteTime discreteTime2 = default;
				m_End = new DiscreteTime(outStart + outDuration);
				this.CalculateExtrapolationTimes();
			}
		}

		protected internal virtual int CalculateItemsHash()
		{
			return HashUtility.CombineHash(GetClipsHash(), GetAnimationClipHash(m_Curves), GetTimeRangeHash());
		}

		protected virtual global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, TimelineClip clip)
		{
			global::UnityEngine.Playables.PlayableGraph graph2 = graph;
			global::System.ArgumentException ex;
			if (graph2.IsValid())
			{
				if (clip != null)
				{
					global::UnityEngine.Playables.Playable playable;
					if (clip.asset is global::UnityEngine.Playables.IPlayableAsset playableAsset)
					{
						playable = playableAsset.CreatePlayable(graph2, gameObject);
						if (playable.IsValid())
						{
							playable.SetAnimatedProperties(clip.curves);
							playable.SetSpeed(clip.timeScale);
							if (TrackAsset.OnClipPlayableCreate == null)
							{
								return playable;
							}
							TrackAsset.OnClipPlayableCreate(clip, gameObject, playable);
						}
					}
					else
					{
						playable = global::UnityEngine.Playables.Playable.Null;
					}
					return playable;
				}
				ex = new global::System.ArgumentNullException("clip");
			}
			else
			{
				ex = new global::System.ArgumentException("graph must be a valid PlayableGraph");
			}
			throw ex;
		}

		internal void Invalidate()
		{
			m_ChildTrackCache = null;
			TimelineAsset timelineAsset = this.timelineAsset;
			if (timelineAsset != null)
			{
				timelineAsset.Invalidate();
			}
		}

		internal double GetNotificationDuration()
		{
			if (!supportsNotifications)
			{
				return 0.0;
			}
			int count = m_Markers.Count;
			if (count < 1)
			{
				return 0.0;
			}
			int num = 0;
			double num2 = 0.0;
			while (true)
			{
				IMarker marker = m_Markers[num];
				if (marker is global::UnityEngine.Playables.INotification)
				{
					num2 = global::System.Math.Max(num2, marker.time);
				}
				if (num + 1 == count)
				{
					break;
				}
				num++;
			}
			return num2;
		}

		internal virtual bool CanCompileClips()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> list = m_Clips;
			if (list != null)
			{
				if (list.Count == 0)
				{
					return hasCurves;
				}
				return true;
			}
			return hasCurves;
		}

		public virtual bool CanCreateTrackMixer()
		{
			return CanCompileClips();
		}

		internal bool IsCompilable()
		{
			if (typeof(GroupTrack).IsAssignableFrom(GetType()))
			{
				return false;
			}
			if (!mutedInHierarchy)
			{
				if (CanCreateTrackMixer())
				{
					return true;
				}
				if (CanCompileNotifications())
				{
					return true;
				}
			}
			UpdateChildTrackCache();
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TrackAsset> enumerator = m_ChildTrackCache.GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					if (enumerator.Current.IsCompilable())
					{
						goto IL_014c;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_0182;
			}
			ex2 = null;
			goto IL_0182;
			IL_01ac:
			enumerator.Dispose();
			goto IL_01bb;
			IL_014c:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_01ac;
			}
			ex2 = null;
			IL_01bb:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
			IL_0182:
			if (enumerator != null)
			{
				flag = false;
				goto IL_01ac;
			}
			flag = false;
			goto IL_01bb;
		}

		private void UpdateChildTrackCache()
		{
			if (m_ChildTrackCache != null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> children = m_Children;
			object childTrackCache;
			if (children != null)
			{
				int count = children.Count;
				if (count == 0)
				{
					childTrackCache = s_EmptyCache;
				}
				else
				{
					global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>(count);
					global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> children2 = m_Children;
					for (int num = 0; num < children2.Count; num++)
					{
						global::UnityEngine.ScriptableObject scriptableObject = children2[num];
						TrackAsset trackAsset = ((scriptableObject is null || !(scriptableObject is TrackAsset)) ? null : (scriptableObject as TrackAsset));
						if (trackAsset != null)
						{
							list.Add(trackAsset);
						}
						children2 = m_Children;
					}
					childTrackCache = list;
				}
			}
			else
			{
				childTrackCache = s_EmptyCache;
			}
			m_ChildTrackCache = (global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TrackAsset>)childTrackCache;
		}

		internal virtual int Hash()
		{
			TimelineClip[] array = clips;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			int count = m_Markers.Count;
			return array.Length + ((count & 0xFFFF) << 16);
		}

		private int GetClipsHash()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>.Enumerator enumerator = m_Clips.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					num = num.CombineHash(enumerator.Current.Hash());
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		protected static int GetAnimationClipHash(global::UnityEngine.AnimationClip clip)
		{
			if (clip != null)
			{
				if (clip.empty)
				{
					return 0;
				}
				return 0.CombineHash(clip.frameRate.GetHashCode()).CombineHash(clip.length.GetHashCode());
			}
			return 0;
		}

		private bool HasNotifications()
		{
			return m_Markers.HasNotifications();
		}

		private bool CanCompileNotifications()
		{
			if (supportsNotifications)
			{
				return m_Markers.HasNotifications();
			}
			return false;
		}

		private bool CanCreateMixerRecursive()
		{
			if (CanCreateTrackMixer())
			{
				return true;
			}
			UpdateChildTrackCache();
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TrackAsset> enumerator = m_ChildTrackCache.GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					if (enumerator.Current.CanCreateMixerRecursive())
					{
						goto IL_00bb;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00f1;
			}
			ex2 = null;
			IL_00f1:
			if (enumerator != null)
			{
				flag = false;
			}
			else
			{
				flag = false;
				goto IL_012a;
			}
			IL_011b:
			enumerator.Dispose();
			goto IL_012a;
			IL_00bb:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_011b;
			}
			ex2 = null;
			IL_012a:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
		}

		protected TrackAsset()
		{
			MarkerList markerList = default;
			m_Markers = new MarkerList(0);
		}
	}
}
