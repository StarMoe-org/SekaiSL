using System;
using System.Linq.Expressions;
using System.Reflection;

namespace MessagePack.Internal
{
	public static class ExpressionUtility
	{
		private static global::System.Reflection.MethodInfo GetMethodInfoCore(global::System.Linq.Expressions.LambdaExpression expression)
		{
			if (expression != null)
			{
				return (expression.Body as global::System.Linq.Expressions.MethodCallExpression).Method;
			}
			throw new global::System.ArgumentNullException("expression");
		}

		public static global::System.Reflection.MethodInfo GetMethodInfo<T>(global::System.Linq.Expressions.Expression<global::System.Func<T>> expression)
		{
			return GetMethodInfoCore(expression);
		}

		public static global::System.Reflection.MethodInfo GetMethodInfo(global::System.Linq.Expressions.Expression<global::System.Action> expression)
		{
			return GetMethodInfoCore(expression);
		}

		public static global::System.Reflection.MethodInfo GetMethodInfo<T, TR>(global::System.Linq.Expressions.Expression<global::System.Func<T, TR>> expression)
		{
			return GetMethodInfoCore(expression);
		}

		public static global::System.Reflection.MethodInfo GetMethodInfo<T>(global::System.Linq.Expressions.Expression<global::System.Action<T>> expression)
		{
			return GetMethodInfoCore(expression);
		}

		public static global::System.Reflection.MethodInfo GetMethodInfo<T, TArg1, TR>(global::System.Linq.Expressions.Expression<global::System.Func<T, TArg1, TR>> expression)
		{
			return GetMethodInfoCore(expression);
		}

		private static global::System.Reflection.MemberInfo GetMemberInfoCore<T>(global::System.Linq.Expressions.Expression<T> source)
		{
			if (source != null)
			{
				return (source.Body as global::System.Linq.Expressions.MemberExpression).Member;
			}
			throw new global::System.ArgumentNullException("source");
		}

		public static global::System.Reflection.PropertyInfo GetPropertyInfo<T, TR>(global::System.Linq.Expressions.Expression<global::System.Func<T, TR>> expression)
		{
			global::System.Reflection.MemberInfo memberInfoCore = GetMemberInfoCore(expression);
			if (memberInfoCore is null)
			{
				return null;
			}
			if (!(memberInfoCore is global::System.Reflection.PropertyInfo))
			{
				return null;
			}
			return memberInfoCore as global::System.Reflection.PropertyInfo;
		}

		public static global::System.Reflection.FieldInfo GetFieldInfo<T, TR>(global::System.Linq.Expressions.Expression<global::System.Func<T, TR>> expression)
		{
			global::System.Reflection.MemberInfo memberInfoCore = GetMemberInfoCore(expression);
			if (memberInfoCore is null)
			{
				return null;
			}
			if (!(memberInfoCore is global::System.Reflection.FieldInfo))
			{
				return null;
			}
			return memberInfoCore as global::System.Reflection.FieldInfo;
		}
	}
}
