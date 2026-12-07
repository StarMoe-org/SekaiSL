using System;

namespace CP
{
	public struct CacheHolder<T> : global::System.IDisposable where T : ICacheHolder
	{
		public T Cache { get; private set; }

		public CacheHolder(T data)
		{
			Cache = data;
		}

		public static implicit operator T(CacheHolder<T> holder)
		{
			return holder.Cache;
		}

		public void Dispose()
		{
			((T)Cache)?.RestoreCache();
		}
	}
}
