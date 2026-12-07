using System;
using System.Reflection;

namespace JsonFx.Json
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.All, AllowMultiple = false)]
	public class JsonNameAttribute : global::System.Attribute
	{
		private string jsonName;

		public string Name => jsonName;

		public static string GetJsonName(object value)
		{
			if (value != null)
			{
				global::System.Type type = value.GetType();
				object obj;
				if (type.IsEnum)
				{
					string name = global::System.Enum.GetName(type, value);
					if (string.IsNullOrEmpty(name))
					{
						return null;
					}
					obj = type.GetField(name);
				}
				else
				{
					bool flag = value is global::System.Reflection.MemberInfo;
					if (!flag)
					{
						throw new global::System.ArgumentException();
					}
					if (!flag)
					{
						throw new global::System.ArgumentException();
					}
					obj = value;
				}
				if (obj == null)
				{
					throw new global::System.ArgumentException();
				}
				if (!global::System.Attribute.IsDefined((global::System.Reflection.MemberInfo)obj, typeof(JsonNameAttribute)))
				{
					return null;
				}
				return ((JsonNameAttribute)global::System.Attribute.GetCustomAttribute((global::System.Reflection.MemberInfo)obj, typeof(JsonNameAttribute))).jsonName;
			}
			return null;
		}
	}
}
