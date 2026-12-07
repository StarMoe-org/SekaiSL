using System;

namespace NaughtyAttributes
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Method | global::System.AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
	public class EnableIfAttribute : EnableIfAttributeBase
	{
		public EnableIfAttribute(string condition)
			: base(condition)
		{
			Inverted = false;
		}

		public EnableIfAttribute(string enumName, object enumValue)
			: base(enumName, (enumValue == null) ? null : (enumValue as global::System.Enum))
		{
			Inverted = false;
		}
	}
}
