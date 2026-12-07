using System;
using System.Collections.Generic;

namespace Sekai
{
	public static class EnumUtility
	{
		private static readonly global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Array> Cache = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Array>();

		public static T[] GetValues<T>() where T : global::System.Enum
		{
			global::System.Type typeFromHandle = typeof(T);
			if (!Cache.ContainsKey(typeFromHandle))
			{
				Cache[typeFromHandle] = global::System.Enum.GetValues(typeFromHandle);
			}
			global::System.Array array = Cache[typeFromHandle];
			T[] array2;
			if (array != null)
			{
				array2 = array as T[];
				if (array2 == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				array2 = null;
			}
			return array2;
		}
	}
}
