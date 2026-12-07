using System;

namespace UnityEngine.Timeline
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Class)]
	public class CustomStyleAttribute : global::System.Attribute
	{
		public readonly string ussStyle;

		public CustomStyleAttribute(string ussStyle)
		{
			this.ussStyle = ussStyle;
		}
	}
}
