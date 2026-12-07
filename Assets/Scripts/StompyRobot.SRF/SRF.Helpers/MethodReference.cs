using System;
using System.Reflection;

namespace SRF.Helpers
{
	public sealed class MethodReference
	{
		private readonly global::System.Func<object[], object> _method;

		public MethodReference(object target, global::System.Reflection.MethodInfo method)
		{
			SRDebugUtil.AssertNotNull(target);
			_method = (object[] o) => method.Invoke(target, o);
		}

		public MethodReference(global::System.Func<object[], object> method)
		{
			_method = method;
		}

		public object Invoke(object[] parameters)
		{
			return _method(parameters);
		}

		public static implicit operator MethodReference(global::System.Action action)
		{
			return new MethodReference((object[] args) =>
			{
				action();
				return (object)null;
			});
		}
	}
}
