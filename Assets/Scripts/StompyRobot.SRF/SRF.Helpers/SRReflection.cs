using System;
using System.Reflection;

namespace SRF.Helpers
{
	public static class SRReflection
	{
		public static void SetPropertyValue(object obj, global::System.Reflection.PropertyInfo p, object value)
		{
			global::System.Reflection.MethodInfo setMethod = p.GetSetMethod();
			object[] array = new object[1];
			if (value != null)
			{
				array[0] = value;
				setMethod.Invoke(obj, array);
			}
			else
			{
				array[0] = value;
				setMethod.Invoke(obj, array);
			}
		}

		public static object GetPropertyValue(object obj, global::System.Reflection.PropertyInfo p)
		{
			return p.GetGetMethod().Invoke(obj, null);
		}

		public static T GetAttribute<T>(global::System.Reflection.MemberInfo t) where T : global::System.Attribute
		{
			T val2;
			if (global::System.Attribute.GetCustomAttribute(t, typeof(T)) is T val)
			{
				val2 = val;
				if (val2 == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val2 = null;
			}
			return val2;
		}
	}
}
