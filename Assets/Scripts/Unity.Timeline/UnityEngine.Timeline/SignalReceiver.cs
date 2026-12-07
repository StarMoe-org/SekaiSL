using System;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	public class SignalReceiver : global::UnityEngine.MonoBehaviour, global::UnityEngine.Playables.INotificationReceiver
	{
		[global::System.SerializableAttribute]
		private class EventKeyValue
		{
			[global::UnityEngine.SerializeField]
			private global::System.Collections.Generic.List<global::UnityEngine.Timeline.SignalAsset> m_Signals = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.SignalAsset>();

			[global::UnityEngine.SerializeField]
			[CustomSignalEventDrawer]
			private global::System.Collections.Generic.List<global::UnityEngine.Events.UnityEvent> m_Events = new global::System.Collections.Generic.List<global::UnityEngine.Events.UnityEvent>();

			public global::System.Collections.Generic.List<global::UnityEngine.Timeline.SignalAsset> signals => m_Signals;

			public global::System.Collections.Generic.List<global::UnityEngine.Events.UnityEvent> events => m_Events;

			public bool TryGetValue(SignalAsset key, out global::UnityEngine.Events.UnityEvent value)
			{
				int num = m_Signals.IndexOf(key);
				if (num != -1)
				{
					value = m_Events[num];
				}
				else
				{
					value = null;
				}
				return num != -1;
			}

			public void Append(SignalAsset key, global::UnityEngine.Events.UnityEvent value)
			{
				m_Signals.Add(key);
				m_Events.Add(value);
			}

			public void Remove(int idx)
			{
				if (idx != -1)
				{
					m_Signals.RemoveAt(idx);
					m_Events.RemoveAt(idx);
				}
			}

			public void Remove(SignalAsset key)
			{
				int num = m_Signals.IndexOf(key);
				if (num != -1)
				{
					m_Signals.RemoveAt(num);
					m_Events.RemoveAt(num);
				}
			}
		}

		[global::UnityEngine.SerializeField]
		private EventKeyValue m_Events = new EventKeyValue();

		public void OnNotify(global::UnityEngine.Playables.Playable origin, global::UnityEngine.Playables.INotification notification, object context)
		{
			SignalEmitter signalEmitter = ((notification != null) ? (notification as SignalEmitter) : null);
			if (signalEmitter != null && signalEmitter.asset != null && m_Events.TryGetValue(signalEmitter.asset, out var value))
			{
				value?.Invoke();
			}
		}

		public void AddReaction(SignalAsset asset, global::UnityEngine.Events.UnityEvent reaction)
		{
			global::System.ArgumentException ex;
			if (!(asset == null))
			{
				if (!m_Events.signals.Contains(asset))
				{
					m_Events.Append(asset, reaction);
					return;
				}
				ex = new global::System.ArgumentException("SignalAsset already used.");
			}
			else
			{
				ex = new global::System.ArgumentNullException("asset");
			}
			throw ex;
		}

		public int AddEmptyReaction(global::UnityEngine.Events.UnityEvent reaction)
		{
			m_Events.Append(null, reaction);
			return m_Events.events.Count + -1;
		}

		public void Remove(SignalAsset asset)
		{
			if (m_Events.signals.Contains(asset))
			{
				m_Events.Remove(asset);
				return;
			}
			throw new global::System.ArgumentException("The SignalAsset is not registered with this receiver.");
		}

		public global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.SignalAsset> GetRegisteredSignals()
		{
			return m_Events.signals;
		}

		public global::UnityEngine.Events.UnityEvent GetReaction(SignalAsset key)
		{
			global::UnityEngine.Events.UnityEvent value;
			return (!m_Events.TryGetValue(key, out value)) ? null : value;
		}

		public int Count()
		{
			return m_Events.signals.Count;
		}

		public void ChangeSignalAtIndex(int idx, SignalAsset newKey)
		{
			global::System.SystemException ex;
			if ((uint)idx >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.SignalAsset> signals = m_Events.signals;
				if (signals.Count + -1 < idx)
				{
					ex = new global::System.IndexOutOfRangeException();
				}
				else
				{
					if (signals[idx] == newKey)
					{
						return;
					}
					bool flag = m_Events.signals.Contains(newKey);
					if (!(newKey == null))
					{
						if (m_Events.signals[idx] == null)
						{
							m_Events.signals[idx] = newKey;
						}
						else if (!flag)
						{
							m_Events.signals[idx] = newKey;
						}
					}
					else
					{
						m_Events.signals[idx] = newKey;
					}
					bool flag2 = newKey != null;
					if (!flag || !flag2)
					{
						return;
					}
					ex = new global::System.ArgumentException("SignalAsset already used.");
				}
			}
			else
			{
				ex = new global::System.IndexOutOfRangeException();
			}
			throw ex;
		}

		public void RemoveAtIndex(int idx)
		{
			if ((uint)idx >> 31 << 31 == 0)
			{
				EventKeyValue events = m_Events;
				if (events.signals.Count + -1 < idx)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				events.Remove(idx);
				return;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public void ChangeReactionAtIndex(int idx, global::UnityEngine.Events.UnityEvent reaction)
		{
			if ((uint)idx >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Events.UnityEvent> events = m_Events.events;
				if (events.Count + -1 < idx)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				events[idx] = reaction;
				return;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public global::UnityEngine.Events.UnityEvent GetReactionAtIndex(int idx)
		{
			if ((uint)idx >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Events.UnityEvent> events = m_Events.events;
				if (events.Count + -1 < idx)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return events[idx];
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public SignalAsset GetSignalAssetAtIndex(int idx)
		{
			if ((uint)idx >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.SignalAsset> signals = m_Events.signals;
				if (signals.Count + -1 < idx)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return signals[idx];
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void OnEnable()
		{
		}
	}
}
