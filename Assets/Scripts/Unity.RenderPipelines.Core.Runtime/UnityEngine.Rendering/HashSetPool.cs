using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	public static class HashSetPool<T>
	{
		private static readonly ObjectPool<global::System.Collections.Generic.HashSet<T>> s_Pool = new ObjectPool<global::System.Collections.Generic.HashSet<T>>(null, (global::System.Collections.Generic.HashSet<T> l) =>
		{
			if (l == null)
			{
				throw new global::System.NullReferenceException();
			}
			l.Clear();
		});

		public static global::System.Collections.Generic.HashSet<T> Get()
		{
			ObjectPool<global::System.Collections.Generic.HashSet<T>> objectPool = s_Pool;
			if (objectPool == null)
			{
				throw new global::System.NullReferenceException();
			}
			return objectPool.Get();
		}

		public static ObjectPool<global::System.Collections.Generic.HashSet<T>>.PooledObject Get(out global::System.Collections.Generic.HashSet<T> value)
		{
			ObjectPool<global::System.Collections.Generic.HashSet<T>> objectPool = s_Pool;
			if (objectPool == null)
			{
				throw new global::System.NullReferenceException();
			}
			return objectPool.Get(out value);
		}

		public static void Release(global::System.Collections.Generic.HashSet<T> toRelease)
		{
			s_Pool.Release(toRelease);
		}
	}
}
