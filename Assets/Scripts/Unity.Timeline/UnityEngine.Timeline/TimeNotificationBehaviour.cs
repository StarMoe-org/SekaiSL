using System.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	public class TimeNotificationBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		internal struct NotificationEntry
		{
			public double time;

			public global::UnityEngine.Playables.INotification payload;

			public bool notificationFired;

			public NotificationFlags flags;

			public bool triggerInEditor => (ushort)(short)((ushort)flags & (ushort)1) != (ushort)0;

			public bool prewarm => (byte)(sbyte)((byte)(sbyte)((uint)(byte)(ushort)flags >> (1 & 7)) & (byte)1) != (byte)0;

			public bool triggerOnce => (byte)(sbyte)((byte)(sbyte)((uint)(byte)(ushort)flags >> (2 & 7)) & (byte)1) != (byte)0;
		}

		private readonly global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimeNotificationBehaviour.NotificationEntry> m_Notifications = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimeNotificationBehaviour.NotificationEntry>();

		private double m_PreviousTime;

		private bool m_NeedSortNotifications;

		private global::UnityEngine.Playables.Playable m_TimeSource;

		public global::UnityEngine.Playables.Playable timeSource
		{
			set
			{
				m_TimeSource = value;
			}
		}

		public static global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimeNotificationBehaviour> Create(global::UnityEngine.Playables.PlayableGraph graph, double duration, global::UnityEngine.Playables.DirectorWrapMode loopMode)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimeNotificationBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimeNotificationBehaviour>.Create(graph);
			scriptPlayable.SetDuration(duration);
			scriptPlayable.SetTimeWrapMode(loopMode);
			scriptPlayable.SetPropagateSetTime(value: true);
			return scriptPlayable;
		}

		public void AddNotification(double time, global::UnityEngine.Playables.INotification payload, NotificationFlags flags = NotificationFlags.Retroactive)
		{
			m_Notifications.Add(new NotificationEntry
			{
				time = time,
				payload = payload,
				flags = flags
			});
			m_NeedSortNotifications = true;
		}

		public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
		{
			SortNotifications();
			double time = playable.GetTime();
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimeNotificationBehaviour.NotificationEntry> notifications = m_Notifications;
			for (int num = 0; num < notifications.Count; num++)
			{
				if (notifications[num].time > time && (ushort)(short)((ushort)(short)((uint)(ushort)m_Notifications[num].flags >> (2 & 0xF)) & (ushort)1) << 2 == 0)
				{
					NotificationEntry notificationEntry = m_Notifications[num];
					m_Notifications[num] = new NotificationEntry
					{
						time = notificationEntry.time,
						payload = notificationEntry.payload,
						flags = notificationEntry.flags
					};
				}
				notifications = m_Notifications;
			}
			m_PreviousTime = playable.GetTime();
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (!playable.IsDone())
			{
				return;
			}
			SortNotifications();
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimeNotificationBehaviour.NotificationEntry> notifications = m_Notifications;
			int num = 0;
			global::UnityEngine.Playables.FrameData frameData = info;
			while (num < notifications.Count)
			{
				NotificationEntry e = notifications[num];
				if (!e.notificationFired)
				{
					double duration = playable.GetDuration();
					if (m_PreviousTime <= e.time && e.time <= duration)
					{
						Trigger_internal(playable, frameData.output, ref e);
						m_Notifications[num] = e;
					}
				}
				notifications = m_Notifications;
				num++;
			}
		}

		public override void PrepareFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			global::UnityEngine.Playables.FrameData frameData = info;
			if (frameData.evaluationType == global::UnityEngine.Playables.FrameData.EvaluationType.Evaluate)
			{
				return;
			}
			SyncDurationWithExternalSource(playable);
			SortNotifications();
			double time = playable.GetTime();
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimeNotificationBehaviour.NotificationEntry> notifications;
			if (frameData.timeLooped)
			{
				double duration = playable.GetDuration();
				TriggerNotificationsInRange(m_PreviousTime, duration, frameData, playable, checkState: true);
				double duration2 = playable.GetDuration();
				double previousTime = m_PreviousTime;
				float deltaTime = frameData.deltaTime;
				float effectiveSpeed = frameData.effectiveSpeed;
				double duration3 = playable.GetDuration();
				int num;
				if (((double)(deltaTime * effectiveSpeed) - (duration2 - previousTime)) / duration3 == double.PositiveInfinity)
				{
					num = int.MinValue;
				}
				else
				{
					double num2 = ((double)(deltaTime * effectiveSpeed) - (duration2 - previousTime)) / duration3;
					num = ((num2 == num2) ? ((!(num2 < 2147483648.0)) ? int.MaxValue : ((num2 > -2147483648.0) ? ((int)num2) : int.MinValue)) : 0);
				}
				if (num >= 1)
				{
					int num3;
					if (((double)(deltaTime * effectiveSpeed) - (duration2 - previousTime)) / duration3 == double.PositiveInfinity)
					{
						num3 = int.MinValue;
					}
					else
					{
						double num4 = ((double)(deltaTime * effectiveSpeed) - (duration2 - previousTime)) / duration3;
						num3 = ((num4 == num4) ? ((!(num4 < 2147483648.0)) ? int.MaxValue : ((num4 > -2147483648.0) ? ((int)num4) : int.MinValue)) : 0);
					}
					int num5 = num3;
					while (true)
					{
						TriggerNotificationsInRange(0.0, duration, frameData, playable, checkState: false);
						if (num5 == 1)
						{
							break;
						}
						num5 += -1;
					}
					TriggerNotificationsInRange(0.0, time, frameData, playable, checkState: false);
					notifications = m_Notifications;
				}
				else
				{
					TriggerNotificationsInRange(0.0, time, frameData, playable, checkState: false);
					notifications = m_Notifications;
				}
			}
			else
			{
				TriggerNotificationsInRange(end: playable.GetTime(), start: m_PreviousTime, info: frameData, playable: playable, checkState: true);
				notifications = m_Notifications;
			}
			for (int num6 = 0; num6 < notifications.Count; num6++)
			{
				NotificationEntry notificationEntry = notifications[num6];
				if (notificationEntry.notificationFired && (ushort)(short)((ushort)(short)((uint)(ushort)notificationEntry.flags >> (2 & 0xF)) & (ushort)1) << 2 == 0)
				{
					double previousTime2 = m_PreviousTime;
					if (((global::UnityEngine.Playables.FrameData)frameData).timeLooped || (previousTime2 > time && notificationEntry.time >= time))
					{
						m_Notifications[num6] = new NotificationEntry
						{
							time = notificationEntry.time,
							payload = notificationEntry.payload,
							flags = notificationEntry.flags
						};
					}
				}
				notifications = m_Notifications;
			}
			m_PreviousTime = playable.GetTime();
		}

		private void SortNotifications()
		{
			if (m_NeedSortNotifications)
			{
				m_Notifications.Sort((NotificationEntry x, NotificationEntry y) => ((double)x.time).CompareTo(y.time));
				m_NeedSortNotifications = false;
			}
		}

		private static bool CanRestoreNotification(NotificationEntry e, global::UnityEngine.Playables.FrameData info, double currentTime, double previousTime)
		{
			if ((ushort)(short)((ushort)(short)((uint)(ushort)e.flags >> (2 & 0xF)) & (ushort)1) << 2 == 0)
			{
				if (((global::UnityEngine.Playables.FrameData)info).timeLooped)
				{
					return true;
				}
				if (!(previousTime > currentTime))
				{
					return false;
				}
				return e.time >= currentTime;
			}
			return false;
		}

		private void TriggerNotificationsInRange(double start, double end, global::UnityEngine.Playables.FrameData info, global::UnityEngine.Playables.Playable playable, bool checkState)
		{
			if (!(start <= end))
			{
				return;
			}
			bool isPlaying = global::UnityEngine.Application.isPlaying;
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimeNotificationBehaviour.NotificationEntry> notifications = m_Notifications;
			int num = 0;
			global::UnityEngine.Playables.FrameData frameData = info;
			while (num < notifications.Count)
			{
				NotificationEntry e = notifications[num];
				if ((!e.notificationFired || (!checkState && (ushort)(short)((ushort)(short)((uint)(ushort)e.flags >> (2 & 0xF)) & (ushort)1) << 2 == 0)) && ((e.time < end && (ushort)(short)((ushort)(short)((uint)(ushort)e.flags >> (1 & 0xF)) & (ushort)1) << 1 != 0 && ((byte)(ushort)(short)((ushort)e.flags & (ushort)1) != 0 || isPlaying)) || (!(e.time < start) && !(e.time > end) && ((byte)(ushort)(short)((ushort)e.flags & (ushort)1) != 0 || isPlaying))))
				{
					Trigger_internal(playable, frameData.output, ref e);
					m_Notifications[num] = e;
				}
				notifications = m_Notifications;
				num++;
			}
		}

		private void SyncDurationWithExternalSource(global::UnityEngine.Playables.Playable playable)
		{
			if (m_TimeSource.IsValid())
			{
				playable.SetDuration(m_TimeSource.GetDuration());
				playable.SetTimeWrapMode(m_TimeSource.GetTimeWrapMode());
			}
		}

		private static void Trigger_internal(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.PlayableOutput output, ref NotificationEntry e)
		{
			output.PushNotification(playable, e.payload);
			e.notificationFired = true;
		}

		private static void Restore_internal(ref NotificationEntry e)
		{
			e.notificationFired = false;
		}
	}
}
