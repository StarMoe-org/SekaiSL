using System;
using System.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	[global::System.SerializableAttribute]
	internal struct MarkerList : global::UnityEngine.ISerializationCallbackReceiver
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> m_Objects;

		[global::System.NonSerializedAttribute]
		[global::UnityEngine.HideInInspector]
		private global::System.Collections.Generic.List<global::UnityEngine.Timeline.IMarker> m_Cache;

		private bool m_CacheDirty;

		private bool m_HasNotifications;

		public global::System.Collections.Generic.List<global::UnityEngine.Timeline.IMarker> markers
		{
			get
			{
				BuildCache();
				return m_Cache;
			}
		}

		public int Count
		{
			get
			{
				BuildCache();
				return m_Cache.Count;
			}
		}

		public IMarker this[int idx]
		{
			get
			{
				BuildCache();
				return m_Cache[idx];
			}
		}

		public MarkerList(int capacity)
		{
			m_Objects = new global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject>(capacity);
			m_Cache = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.IMarker>(capacity);
			m_CacheDirty = true;
			m_HasNotifications = false;
		}

		public void Add(global::UnityEngine.ScriptableObject item)
		{
			if (!(item == null))
			{
				m_Objects.Add(item);
				m_CacheDirty = true;
			}
		}

		public bool Remove(IMarker item)
		{
			if (item != null)
			{
				if (!(item is global::UnityEngine.ScriptableObject))
				{
					throw new global::System.InvalidOperationException("Supplied type must be a ScriptableObject");
				}
				global::UnityEngine.ScriptableObject scriptableObject = item as global::UnityEngine.ScriptableObject;
				TimelineAsset timelineAsset = ((IMarker)scriptableObject).parent.timelineAsset;
				TrackAsset parent = ((IMarker)scriptableObject).parent;
				if (!(item is global::UnityEngine.ScriptableObject))
				{
					throw new global::System.InvalidCastException();
				}
				global::UnityEngine.ScriptableObject scriptableObject2 = item as global::UnityEngine.ScriptableObject;
				return Remove(scriptableObject, timelineAsset, parent);
			}
			throw new global::System.InvalidOperationException("Supplied type must be a ScriptableObject");
		}

		public bool Remove(global::UnityEngine.ScriptableObject item, TimelineAsset timelineAsset, global::UnityEngine.Playables.PlayableAsset thingToDirty)
		{
			bool flag = m_Objects.Contains(item);
			if (flag)
			{
				bool flag2 = m_Objects.Remove(item);
				m_CacheDirty = true;
				TimelineUndo.PushDestroyUndo(timelineAsset, thingToDirty, item);
			}
			return flag;
		}

		public void Clear()
		{
			global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> objects = m_Objects;
			int count = objects.Count;
			objects.Clear();
			m_CacheDirty = true;
		}

		public bool Contains(global::UnityEngine.ScriptableObject item)
		{
			return m_Objects.Contains(item);
		}

		public global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.IMarker> GetMarkers()
		{
			BuildCache();
			return m_Cache;
		}

		public global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> GetRawMarkerList()
		{
			return m_Objects;
		}

		public IMarker CreateMarker(global::System.Type type, double time, TrackAsset owner)
		{
			string message;
			if (typeof(global::UnityEngine.ScriptableObject).IsAssignableFrom(type))
			{
				if (!typeof(IMarker).IsAssignableFrom(type))
				{
					message = "The requested type needs to inherit from ScriptableObject and implement IMarker";
				}
				else
				{
					if (owner.supportsNotifications || !typeof(global::UnityEngine.Playables.INotification).IsAssignableFrom(type))
					{
						global::UnityEngine.ScriptableObject scriptableObject = global::UnityEngine.ScriptableObject.CreateInstance(type);
						if (scriptableObject is null)
						{
							throw new global::System.NullReferenceException();
						}
						if (!(scriptableObject is IMarker marker))
						{
							throw new global::System.InvalidCastException();
						}
						marker.time = time;
						TimelineCreateUtilities.SaveAssetIntoObject(scriptableObject, owner);
						Add(scriptableObject);
						marker.Initialize(owner);
						return marker;
					}
					message = "Markers implementing the INotification interface cannot be added on tracks that do not support notifications";
				}
			}
			else
			{
				message = "The requested type needs to inherit from ScriptableObject and implement IMarker";
			}
			throw new global::System.InvalidOperationException(message);
		}

		public bool HasNotifications()
		{
			BuildCache();
			return m_HasNotifications;
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			m_CacheDirty = true;
		}

		private void BuildCache()
		{
			if (!m_CacheDirty)
			{
				return;
			}
			m_Cache = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.IMarker>(m_Objects.Count);
			global::System.Collections.Generic.List<global::UnityEngine.ScriptableObject> objects = m_Objects;
			m_HasNotifications = false;
			foreach (global::UnityEngine.ScriptableObject item in objects)
			{
				if (item != null)
				{
					m_Cache.Add(item as IMarker);
					if (item is global::UnityEngine.Playables.INotification)
					{
						m_HasNotifications = true;
					}
				}
			}
			m_CacheDirty = false;
		}
	}
}
