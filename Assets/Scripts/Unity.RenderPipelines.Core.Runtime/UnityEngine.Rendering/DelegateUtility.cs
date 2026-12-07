using System;

namespace UnityEngine.Rendering
{
	public static class DelegateUtility
	{
		public static global::System.Delegate Cast(global::System.Delegate source, global::System.Type type)
		{
			if (source is not null)
			{
				global::System.Delegate[] invocationList = source.GetInvocationList();
				int num = invocationList.Length;
				if (num == 1)
				{
					global::System.Delegate obj = invocationList[0];
					return global::System.Delegate.CreateDelegate(type, obj.Target, obj.Method);
				}
				global::System.Delegate[] array = new global::System.Delegate[num];
				if (invocationList.Length >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						global::System.Delegate obj2 = invocationList[(nint)num2];
						global::System.Delegate obj3 = global::System.Delegate.CreateDelegate(type, obj2.Target, obj2.Method);
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (obj3 is not null && !(obj3 is global::System.Delegate))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num2] = obj3;
						if (num3 + 1 >= invocationList.Length)
						{
							break;
						}
						num2++;
						num3++;
					}
					return global::System.Delegate.Combine(array);
				}
				return global::System.Delegate.Combine(array);
			}
			return null;
		}
	}
}
