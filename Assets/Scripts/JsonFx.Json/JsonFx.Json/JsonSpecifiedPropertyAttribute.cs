using System;
using System.Reflection;

namespace JsonFx.Json
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Property | global::System.AttributeTargets.Field, AllowMultiple = false)]
	public class JsonSpecifiedPropertyAttribute : global::System.Attribute
	{
		private string specifiedProperty;

		public string SpecifiedProperty => specifiedProperty;

		public static string GetJsonSpecifiedProperty(global::System.Reflection.MemberInfo memberInfo)
		{
			if (memberInfo is not null)
			{
				if (!global::System.Attribute.IsDefined(memberInfo, typeof(JsonSpecifiedPropertyAttribute)))
				{
					return null;
				}
				return ((JsonSpecifiedPropertyAttribute)global::System.Attribute.GetCustomAttribute(memberInfo, typeof(JsonSpecifiedPropertyAttribute))).specifiedProperty;
			}
			return null;
		}
	}
}
