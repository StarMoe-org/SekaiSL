using System;

namespace CP
{
	public struct PooledObject<T> : global::System.IDisposable where T : class
	{
		private T m_ToReturn;

		private IObjectPool<T> m_Pool;

		internal PooledObject(T value, IObjectPool<T> pool)
		{
			this.m_ToReturn = value;
			this.m_Pool = pool;
		}

		void global::System.IDisposable.Dispose()
		{
			m_Pool.Release(m_ToReturn);
		}
	}
}
