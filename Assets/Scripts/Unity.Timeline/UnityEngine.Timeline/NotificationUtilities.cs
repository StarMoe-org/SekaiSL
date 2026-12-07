using System;
using System.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	internal static class NotificationUtilities
	{
		public static global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimeNotificationBehaviour> CreateNotificationsPlayable(global::UnityEngine.Playables.PlayableGraph graph, global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.IMarker> markers, global::UnityEngine.Playables.PlayableDirector director)
		{
			return CreateNotificationsPlayable(graph, markers, null, director);
		}

		public static global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimeNotificationBehaviour> CreateNotificationsPlayable(global::UnityEngine.Playables.PlayableGraph graph, global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.IMarker> markers, TimelineAsset timelineAsset)
		{
			return CreateNotificationsPlayable(graph, markers, timelineAsset, null);
		}

		private static global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimeNotificationBehaviour> CreateNotificationsPlayable(global::UnityEngine.Playables.PlayableGraph graph, global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.IMarker> markers, global::UnityEngine.Playables.IPlayableAsset asset, global::UnityEngine.Playables.PlayableDirector director)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimeNotificationBehaviour> result = global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimeNotificationBehaviour>.Null;
			global::UnityEngine.Playables.DirectorWrapMode loopMode = ((!(director != null)) ? global::UnityEngine.Playables.DirectorWrapMode.None : director.extrapolationMode);
			using global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.IMarker> enumerator = markers.GetEnumerator();
			bool flag = false;
			double num = 0.0;
			while (enumerator.MoveNext())
			{
				IMarker current = enumerator.Current;
				if (!(current is global::UnityEngine.Playables.INotification payload))
				{
					continue;
				}
				if (!flag)
				{
					num = ((!(director != null)) ? asset.duration : director.playableAsset.duration);
				}
				if (result.Equals(global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.TimeNotificationBehaviour>.Null))
				{
					result = TimeNotificationBehaviour.Create(graph, num, loopMode);
				}
				DiscreteTime discreteTime = (DiscreteTime)current.time;
				DiscreteTime discreteTime2 = (DiscreteTime)num;
				if (discreteTime >= discreteTime2 && discreteTime <= discreteTime2.OneTickAfter())
				{
					DiscreteTime discreteTime3 = 0;
					if (discreteTime2 != discreteTime3)
					{
						discreteTime = discreteTime2.OneTickBefore();
					}
				}
				if (current is INotificationOptionProvider notificationOptionProvider)
				{
					result.GetBehaviour().AddNotification((double)discreteTime, payload, notificationOptionProvider.flags);
					flag = true;
				}
				else
				{
					result.GetBehaviour().AddNotification((double)discreteTime, payload);
					flag = true;
				}
			}
			return result;
		}

		public static bool TrackTypeSupportsNotifications(global::System.Type type)
		{
			global::System.Attribute customAttribute = global::System.Attribute.GetCustomAttribute(type, typeof(TrackBindingTypeAttribute));
			if (customAttribute == null)
			{
				return false;
			}
			if (!(customAttribute is TrackBindingTypeAttribute))
			{
				throw new global::System.InvalidCastException();
			}
			TrackBindingTypeAttribute trackBindingTypeAttribute = customAttribute as TrackBindingTypeAttribute;
			if (typeof(global::UnityEngine.Component).IsAssignableFrom(trackBindingTypeAttribute.type))
			{
				return true;
			}
			return typeof(global::UnityEngine.GameObject).IsAssignableFrom(trackBindingTypeAttribute.type);
		}
	}
}
