using System;

namespace UnityEngine.Rendering
{
	public static class UnsafeGenericPool<T> where T : new()
	{
		private static readonly ObjectPool<T> s_Pool = new ObjectPool<T>(null, null, collectionCheck: false);

		public static T Get()
		{
			ObjectPool<T> objectPool = s_Pool;
			if (objectPool == null)
			{
				throw new global::System.NullReferenceException();
			}
			return objectPool.Get();
		}

		public static ObjectPool<T>.PooledObject Get(out T value)
		{
			ObjectPool<T> objectPool = s_Pool;
			if (objectPool == null)
			{
				throw new global::System.NullReferenceException();
			}
			return objectPool.Get(out value);
		}

		public static void Release(T toRelease)
		{
			s_Pool.Release(toRelease);
		}
	}
}
