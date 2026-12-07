using System;
using System.Reflection;
using System.Xml.Serialization;

namespace JsonFx.Json
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.All, AllowMultiple = false)]
	public sealed class JsonIgnoreAttribute : global::System.Attribute
	{
		public static bool IsJsonIgnore(object value)
		{
			if (value != null)
			{
				global::System.Type type = value.GetType();
				global::System.Reflection.ICustomAttributeProvider customAttributeProvider = ((!type.IsEnum) ? (value as global::System.Reflection.ICustomAttributeProvider) : type.GetField(global::System.Enum.GetName(type, value)));
				if (customAttributeProvider != null)
				{
					return customAttributeProvider.IsDefined(typeof(JsonIgnoreAttribute), inherit: true);
				}
				throw new global::System.ArgumentException();
			}
			return false;
		}

		public static bool IsXmlIgnore(object value)
		{
			if (value != null)
			{
				global::System.Type type = value.GetType();
				global::System.Reflection.ICustomAttributeProvider customAttributeProvider = ((!type.IsEnum) ? (value as global::System.Reflection.ICustomAttributeProvider) : type.GetField(global::System.Enum.GetName(type, value)));
				if (customAttributeProvider != null)
				{
					return customAttributeProvider.IsDefined(typeof(global::System.Xml.Serialization.XmlIgnoreAttribute), inherit: true);
				}
				throw new global::System.ArgumentException();
			}
			return false;
		}
	}
}
