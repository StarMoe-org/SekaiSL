using System;
using System.Collections.Generic;

namespace CP
{
	public class ObjectPool<T> : global::System.IDisposable, IObjectPool<T> where T : class
	{
		internal readonly global::System.Collections.Generic.Stack<T> m_Stack;

		private readonly global::System.Func<T> m_CreateFunc;

		private readonly global::System.Action<T> m_ActionOnGet;

		private readonly global::System.Action<T> m_ActionOnRelease;

		private readonly global::System.Action<T> m_ActionOnDestroy;

		private readonly int m_MaxSize;

		internal bool m_CollectionCheck;

		public int CountAll { get; private set; }

		public int CountActive
		{
			get
			{
				global::System.Collections.Generic.Stack<T> stack = m_Stack;
				return CountAll - stack.Count;
			}
		}

		public int CountInactive => m_Stack.Count;

		public ObjectPool(global::System.Func<T> createFunc, global::System.Action<T> actionOnGet = null, global::System.Action<T> actionOnRelease = null, global::System.Action<T> actionOnDestroy = null, bool collectionCheck = true, int defaultCapacity = 10, int maxSize = 10000)
		{
			global::System.ArgumentException ex;
			if (createFunc != null)
			{
				if (maxSize > 0)
				{
					m_Stack = new global::System.Collections.Generic.Stack<T>(defaultCapacity);
					m_CreateFunc = createFunc;
					m_MaxSize = maxSize;
					m_ActionOnGet = actionOnGet;
					m_ActionOnRelease = actionOnRelease;
					m_ActionOnDestroy = actionOnDestroy;
					m_CollectionCheck = collectionCheck;
					return;
				}
				ex = new global::System.ArgumentException("Max Size must be greater than 0", "maxSize");
			}
			else
			{
				ex = new global::System.ArgumentNullException("createFunc");
			}
			throw ex;
		}

		public T Get()
		{
			global::System.Collections.Generic.Stack<T> stack = m_Stack;
			object obj;
			if (stack.Count != 0)
			{
				obj = stack.Pop();
			}
			else
			{
				obj = m_CreateFunc();
				CountAll++;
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

		public void Release(T element)
		{
			if (m_CollectionCheck)
			{
				global::System.Collections.Generic.Stack<T> stack = m_Stack;
				if (stack.Count >= 1 && stack.Contains(element))
				{
					throw new global::System.InvalidOperationException("Trying to release an object that has already been released to the pool.");
				}
			}
			m_ActionOnRelease?.Invoke(element);
			global::System.Collections.Generic.Stack<T> stack2 = m_Stack;
			if (stack2.Count < m_MaxSize)
			{
				stack2.Push(element);
			}
			else
			{
				m_ActionOnDestroy?.Invoke(element);
			}
		}

		public void Clear()
		{
			global::System.Collections.Generic.Stack<T>.Enumerator enumerator = default;
			if (m_ActionOnDestroy != null)
			{
				foreach (T item in m_Stack)
				{
					m_ActionOnDestroy(item);
				}
				m_Stack.Clear();
				CountAll = 0;
			}
			else
			{
				m_Stack.Clear();
				CountAll = 0;
			}
		}

		public void Dispose()
		{
			Clear();
		}
	}
}
