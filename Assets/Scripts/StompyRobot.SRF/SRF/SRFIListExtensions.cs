using System;
using System.Collections.Generic;
using UnityEngine;

namespace SRF
{
	public static class SRFIListExtensions
	{
		public static T Random<T>(this global::System.Collections.Generic.IList<T> list)
		{
			if (list.Count != 0)
			{
				if (list.Count == 1)
				{
					return list[0];
				}
				return list[UnityEngine.Random.Range(0, list.Count)];
			}
			throw new global::System.IndexOutOfRangeException("List needs at least one entry to call Random()");
		}

		public static T RandomOrDefault<T>(this global::System.Collections.Generic.IList<T> list)
		{
			T val = default;
			if (list.Count != 0)
			{
				return list.Random();
			}
			return default;
		}

		public static T PopLast<T>(this global::System.Collections.Generic.IList<T> list)
		{
			if (list.Count != 0)
			{
				T result = list[list.Count + -1];
				list.RemoveAt(list.Count + -1);
				return result;
			}
			throw new global::System.InvalidOperationException();
		}
	}
}
