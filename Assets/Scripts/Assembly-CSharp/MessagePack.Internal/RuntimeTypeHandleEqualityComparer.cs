using System;
using System.Collections.Generic;

namespace MessagePack.Internal
{
	public class RuntimeTypeHandleEqualityComparer : global::System.Collections.Generic.IEqualityComparer<global::System.RuntimeTypeHandle>
	{
		public static global::System.Collections.Generic.IEqualityComparer<global::System.RuntimeTypeHandle> Default = new RuntimeTypeHandleEqualityComparer();

		private RuntimeTypeHandleEqualityComparer()
		{
		}

		public bool Equals(global::System.RuntimeTypeHandle x, global::System.RuntimeTypeHandle y)
		{
			return ((global::System.RuntimeTypeHandle)x).Equals(y);
		}

		public int GetHashCode(global::System.RuntimeTypeHandle obj)
		{
			return ((global::System.RuntimeTypeHandle)obj).GetHashCode();
		}
	}
}
