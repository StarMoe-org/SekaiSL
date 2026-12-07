using System;

namespace UnityEngine.Rendering
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Class | global::System.AttributeTargets.Field, AllowMultiple = false)]
	public class DisplayInfoAttribute : global::System.Attribute
	{
		public string name;

		public int order;
	}
}
