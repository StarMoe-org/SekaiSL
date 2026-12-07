using System;

namespace UnityEngine.Timeline
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Class)]
	public class TrackBindingTypeAttribute : global::System.Attribute
	{
		public readonly global::System.Type type;

		public readonly TrackBindingFlags flags;

		public TrackBindingTypeAttribute(global::System.Type type)
		{
			this.type = type;
			flags = TrackBindingFlags.AllowCreateComponent;
		}

		public TrackBindingTypeAttribute(global::System.Type type, TrackBindingFlags flags)
		{
			this.type = type;
			this.flags = flags;
		}
	}
}
