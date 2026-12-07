using System;
using System.Collections.Generic;

namespace Sekai.Extensions
{
	public static class IReadOnlyListExtensions
	{
		public static int IndexOf<T>(this global::System.Collections.Generic.IReadOnlyList<T> list, T value)
		{
			int num = 0;
			while (true)
			{
				if (num < list.Count)
				{
					if (global::System.Collections.Generic.EqualityComparer<T>.Default.Equals(list[num], value))
					{
						break;
					}
					num++;
					continue;
				}
				num = -1;
				break;
			}
			return num;
		}

		public static int IndexOf<T>(this global::System.Collections.Generic.IReadOnlyList<T> list, global::System.Func<T, bool> isMatch)
		{
			//IL_005e: Expected VT, but got Obj
			int num = 0;
			while (true)
			{
				if (num < list.Count)
				{
					if (isMatch(list[num]))
					{
						break;
					}
					num++;
					continue;
				}
				num = -1;
				break;
			}
			return num;
		}
	}
}
