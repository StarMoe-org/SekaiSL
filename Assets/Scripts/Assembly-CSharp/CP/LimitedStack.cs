using System.Collections.Generic;

namespace CP
{
	public class LimitedStack<T>
	{
		private global::System.Collections.Generic.List<T> list;

		private int maxStacks;

		public int Count => list.Count;

		public T this[int index] => list[index];

		public LimitedStack(int maxStacks)
		{
			list = new global::System.Collections.Generic.List<T>(maxStacks);
			this.maxStacks = maxStacks;
		}

		public void Push(T obj)
		{
			this.list.Add(obj);
			global::System.Collections.Generic.List<T> list = this.list;
			if (list.Count > maxStacks)
			{
				list.RemoveAt(0);
			}
		}

		public T Pop()
		{
			global::System.Collections.Generic.List<T> list = this.list;
			int count = list.Count;
			T result;
			if (count >= 1)
			{
				result = list[count + -1];
				global::System.Collections.Generic.List<T> list2 = this.list;
				list2.RemoveAt(list2.Count + -1);
			}
			else
			{
				result = default;
			}
			return result;
		}

		public T Peek()
		{
			global::System.Collections.Generic.List<T> list = this.list;
			int count = list.Count;
			if (count >= 1)
			{
				return list[count + -1];
			}
			return default;
		}

		public void Clear()
		{
			global::System.Collections.Generic.List<T> list = this.list;
			int count = list.Count;
			list.Clear();
		}
	}
}
