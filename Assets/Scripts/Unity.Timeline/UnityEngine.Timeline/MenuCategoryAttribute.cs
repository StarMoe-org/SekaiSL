using System;

namespace UnityEngine.Timeline
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Class)]
	internal class MenuCategoryAttribute : global::System.Attribute
	{
		public readonly string category;

		public MenuCategoryAttribute(string category)
		{
			this.category = ((category == null) ? string.Empty : category);
		}
	}
}
