using System;
using System.Reflection;
using UnityEngine;

namespace Sekai.Utility
{
	public static class ComponentUtility
	{
		public static T CopyFrom<T>(this T self, T other) where T : global::UnityEngine.Component
		{
			global::System.Type typeFromHandle = typeof(T);
			global::System.Reflection.FieldInfo[] fields = typeFromHandle.GetFields();
			if (fields.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::System.Reflection.FieldInfo fieldInfo = fields[(nint)num];
					if (!fieldInfo.IsStatic)
					{
						fieldInfo.SetValue(self, fieldInfo.GetValue(other));
					}
					if (num2 + 1 >= fields.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::System.Reflection.PropertyInfo[] properties = typeFromHandle.GetProperties();
			if (properties.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					global::System.Reflection.PropertyInfo propertyInfo = properties[(nint)num3];
					if (propertyInfo.CanWrite && propertyInfo.CanRead && !(propertyInfo.Name == "name"))
					{
						propertyInfo.SetValue(self, propertyInfo.GetValue(other));
					}
					if (num4 + 1 >= properties.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
				return self;
			}
			return self;
		}

		public static T AddComponentCopyFrom<T>(this global::UnityEngine.GameObject self, T other) where T : global::UnityEngine.Component
		{
			return self.AddComponent<T>().CopyFrom(other);
		}

		public static T GetOrAddComponentCopyFrom<T>(this global::UnityEngine.GameObject self, T other) where T : global::UnityEngine.Component
		{
			T component = self.GetComponent<T>();
			if (component != null)
			{
				return component.CopyFrom(other);
			}
			return self.AddComponentCopyFrom(other);
		}
	}
}
