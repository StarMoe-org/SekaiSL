using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	public static class DictionaryPool<TKey, TValue>
	{
		private static readonly ObjectPool<global::System.Collections.Generic.Dictionary<TKey, TValue>> s_Pool = new ObjectPool<global::System.Collections.Generic.Dictionary<TKey, TValue>>(null, (global::System.Collections.Generic.Dictionary<TKey, TValue> l) =>
		{
			if (l == null)
			{
				throw new global::System.NullReferenceException();
			}
			l.Clear();
		});

		public static global::System.Collections.Generic.Dictionary<TKey, TValue> Get()
		{
			ObjectPool<global::System.Collections.Generic.Dictionary<TKey, TValue>> objectPool = s_Pool;
			if (objectPool == null)
			{
				throw new global::System.NullReferenceException();
			}
			return objectPool.Get();
		}

		public static ObjectPool<global::System.Collections.Generic.Dictionary<TKey, TValue>>.PooledObject Get(out global::System.Collections.Generic.Dictionary<TKey, TValue> value)
		{
			ObjectPool<global::System.Collections.Generic.Dictionary<TKey, TValue>> objectPool = s_Pool;
			if (objectPool == null)
			{
				throw new global::System.NullReferenceException();
			}
			return objectPool.Get(out value);
		}

		public static void Release(global::System.Collections.Generic.Dictionary<TKey, TValue> toRelease)
		{
			s_Pool.Release(toRelease);
		}
	}
}
