using System;

namespace UnityEngine.Timeline
{
	[global::System.SerializableAttribute]
	[global::System.FlagsAttribute]
	public enum NotificationFlags : short
	{
		TriggerInEditMode = 1,
		Retroactive = 2,
		TriggerOnce = 4
	}
}
