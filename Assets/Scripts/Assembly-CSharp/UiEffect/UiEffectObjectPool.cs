using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace UiEffect
{
	public class UiEffectObjectPool<T> where T : new()
	{
		private readonly global::System.Collections.Generic.Stack<T> m_Stack = new global::System.Collections.Generic.Stack<T>();

		private readonly global::UnityEngine.Events.UnityAction<T> m_ActionOnGet;

		private readonly global::UnityEngine.Events.UnityAction<T> m_ActionOnRelease;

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

		public UiEffectObjectPool(global::UnityEngine.Events.UnityAction<T> actionOnGet, global::UnityEngine.Events.UnityAction<T> actionOnRelease)
		{
			m_ActionOnGet = actionOnGet;
			m_ActionOnRelease = actionOnRelease;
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

		public void Release(T element)
		{
			//IL_00ad: Expected VT, but got Obj
			global::System.Collections.Generic.Stack<T> stack = m_Stack;
			if (stack.Count >= 1 && (object)stack.Peek() == (object)element)
			{
				global::UnityEngine.Debug.LogError("Internal error. Trying to destroy object that is already released to pool.");
			}
			m_ActionOnRelease?.Invoke(element);
			m_Stack.Push(element);
		}
	}
}
