using System;

namespace CP
{
	public class LinkedPool<T> : global::System.IDisposable, IObjectPool<T> where T : class
	{
		internal class LinkedPoolItem
		{
			internal LinkedPoolItem poolNext;

			internal T value;
		}

		private readonly global::System.Func<T> m_CreateFunc;

		private readonly global::System.Action<T> m_ActionOnGet;

		private readonly global::System.Action<T> m_ActionOnRelease;

		private readonly global::System.Action<T> m_ActionOnDestroy;

		private readonly int m_Limit;

		internal LinkedPoolItem m_PoolFirst;

		internal LinkedPoolItem m_NextAvailableListItem;

		private bool m_CollectionCheck;

		public int CountInactive { get; private set; }

		public LinkedPool(global::System.Func<T> createFunc, global::System.Action<T> actionOnGet = null, global::System.Action<T> actionOnRelease = null, global::System.Action<T> actionOnDestroy = null, bool collectionCheck = true, int maxSize = 10000)
		{
			global::System.ArgumentException ex;
			if (createFunc != null)
			{
				if (maxSize > 0)
				{
					m_CreateFunc = createFunc;
					m_ActionOnGet = actionOnGet;
					m_ActionOnRelease = actionOnRelease;
					m_ActionOnDestroy = actionOnDestroy;
					m_Limit = maxSize;
					m_CollectionCheck = collectionCheck;
					return;
				}
				ex = new global::System.ArgumentException("maxSize", "Max size must be greater than 0");
			}
			else
			{
				ex = new global::System.ArgumentNullException("createFunc");
			}
			throw ex;
		}

		public T Get()
		{
			LinkedPoolItem poolFirst = m_PoolFirst;
			object obj;
			if (poolFirst != null)
			{
				T value = poolFirst.value;
				m_PoolFirst = poolFirst.poolNext;
				poolFirst.poolNext = m_NextAvailableListItem;
				m_NextAvailableListItem = poolFirst;
				m_NextAvailableListItem.value = null;
				CountInactive += -1;
				obj = value;
			}
			else
			{
				obj = m_CreateFunc();
			}
			m_ActionOnGet?.Invoke((T)obj);
			return (T)obj;
		}

		public PooledObject<T> Get(out T v)
		{
			T value = (v = Get());
			PooledObject<T> pooledObject = default;
			return new PooledObject<T>(value, this);
		}

		public void Release(T item)
		{
			if (m_CollectionCheck)
			{
				LinkedPoolItem linkedPoolItem = m_PoolFirst;
				if (linkedPoolItem != null)
				{
					do
					{
						if (linkedPoolItem.value != item)
						{
							linkedPoolItem = linkedPoolItem.poolNext;
							continue;
						}
						throw new global::System.InvalidOperationException("Trying to release an object that has already been released to the pool.");
					}
					while (linkedPoolItem != null);
				}
			}
			m_ActionOnRelease?.Invoke(item);
			if (CountInactive < m_Limit)
			{
				LinkedPoolItem linkedPoolItem2 = m_NextAvailableListItem;
				if (linkedPoolItem2 != null)
				{
					m_NextAvailableListItem = linkedPoolItem2.poolNext;
					linkedPoolItem2.value = item;
				}
				else
				{
					linkedPoolItem2 = new LinkedPoolItem();
					linkedPoolItem2.value = item;
				}
				linkedPoolItem2.poolNext = m_PoolFirst;
				m_PoolFirst = linkedPoolItem2;
				CountInactive++;
			}
			else
			{
				m_ActionOnDestroy?.Invoke(item);
			}
		}

		public void Clear()
		{
			global::System.Action<T> actionOnDestroy = m_ActionOnDestroy;
			if (actionOnDestroy != null)
			{
				LinkedPoolItem linkedPoolItem = m_PoolFirst;
				if (linkedPoolItem == null)
				{
					m_PoolFirst = null;
					m_NextAvailableListItem = null;
					CountInactive = 0;
					return;
				}
				while (true)
				{
					actionOnDestroy(linkedPoolItem.value);
					linkedPoolItem = linkedPoolItem.poolNext;
					if (linkedPoolItem == null)
					{
						break;
					}
					actionOnDestroy = m_ActionOnDestroy;
				}
				m_PoolFirst = null;
				m_NextAvailableListItem = null;
				CountInactive = 0;
			}
			else
			{
				m_PoolFirst = null;
				m_NextAvailableListItem = null;
				CountInactive = 0;
			}
		}

		public void Dispose()
		{
			Clear();
		}
	}
}
