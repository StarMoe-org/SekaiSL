using System;
using System.Collections.Generic;
using UnityEngine.Events;

namespace UnityEngine.Rendering
{
	public class ObjectPool<T> where T : new()
	{
		public struct PooledObject : global::System.IDisposable
		{
			private T m_ToReturn;

			private ObjectPool<T> m_Pool;

			internal PooledObject(T value, ObjectPool<T> pool)
			{
				this.m_ToReturn = value;
				this.m_Pool = pool;
			}

			void global::System.IDisposable.Dispose()
			{
				m_Pool.Release(m_ToReturn);
			}
		}

		private readonly global::System.Collections.Generic.Stack<T> m_Stack = new global::System.Collections.Generic.Stack<T>();

		private readonly global::UnityEngine.Events.UnityAction<T> m_ActionOnGet;

		private readonly global::UnityEngine.Events.UnityAction<T> m_ActionOnRelease;

		private readonly bool m_CollectionCheck = true;

		public int countAll { get; private set; }

		public int countActive
		{
			get
			{
				global::System.Collections.Generic.Stack<T> stack = m_Stack;
				return countAll - stack.Count;
			}
		}

		public int countInactive => m_Stack.Count;

		public ObjectPool(global::UnityEngine.Events.UnityAction<T> actionOnGet, global::UnityEngine.Events.UnityAction<T> actionOnRelease, bool collectionCheck = true)
		{
			m_ActionOnGet = actionOnGet;
			m_ActionOnRelease = actionOnRelease;
			m_CollectionCheck = collectionCheck;
		}

		public T Get()
		{
			//IL_00a7: Expected VT, but got Obj
			global::System.Collections.Generic.Stack<T> stack = m_Stack;
			T val;
			if (stack.Count != 0)
			{
				val = stack.Pop();
			}
			else
			{
				val = new T();
				countAll++;
			}
			m_ActionOnGet?.Invoke(val);
			return val;
		}

		public PooledObject Get(out T v)
		{
			T value = (v = Get());
			PooledObject pooledObject = default;
			return new PooledObject(value, this);
		}

		public void Release(T element)
		{
			//IL_0035: Expected VT, but got Obj
			m_ActionOnRelease?.Invoke(element);
			m_Stack.Push(element);
		}
	}
}
