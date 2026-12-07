using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace MessagePack.Internal
{
	internal static class ReflectionExtensions
	{
		public static bool IsNullable(this global::System.Reflection.TypeInfo type)
		{
			if (type.IsGenericType)
			{
				return type.GetGenericTypeDefinition() == typeof(global::System.Nullable<>);
			}
			return false;
		}

		public static bool IsPublic(this global::System.Reflection.TypeInfo type)
		{
			return type.IsPublic;
		}

		public static bool IsAnonymous(this global::System.Reflection.TypeInfo type)
		{
			if (type.GetCustomAttribute<global::System.Runtime.CompilerServices.CompilerGeneratedAttribute>() == null)
			{
				return false;
			}
			if (type.IsGenericType)
			{
				if (!type.Name.Contains("AnonymousType"))
				{
					return false;
				}
				global::System.Reflection.TypeAttributes attributes;
				if (!type.Name.StartsWith("<>"))
				{
					if (type.Name.StartsWith("VB$"))
					{
						attributes = type.Attributes;
						return true;
					}
					return false;
				}
				attributes = type.Attributes;
				return true;
			}
			return false;
		}

		public static bool IsIndexer(this global::System.Reflection.PropertyInfo propertyInfo)
		{
			return propertyInfo.GetIndexParameters().Length != 0;
		}
	}
}
