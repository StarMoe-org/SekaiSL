using System.Collections;
using System.Collections.Generic;

namespace Sekai
{
	public class ResourcePool<T> : global::System.Collections.Generic.IEnumerable<T>, global::System.Collections.IEnumerable
	{
		protected internal int pickIndex;

		protected global::System.Collections.Generic.List<T> resources;

		public int Count => resources.Count;

		public T this[int index] => resources[index];

		public ResourcePool()
		{
			resources = new global::System.Collections.Generic.List<T>();
		}

		public ResourcePool(int capacity)
		{
			resources = new global::System.Collections.Generic.List<T>(capacity);
		}

		public virtual void Add(T resource)
		{
			resources.Add(resource);
		}

		public virtual void Clear()
		{
			global::System.Collections.Generic.List<T> list = resources;
			int count = list.Count;
			list.Clear();
		}

		public virtual T GetResource()
		{
			T result = resources[pickIndex];
			global::System.Collections.Generic.List<T> list = resources;
			int num = pickIndex;
			int count = list.Count;
			int num2 = num + 1;
			int num3 = num + 1;
			int num4 = count;
			int num5 = num3;
			pickIndex = num2 - num4 switch
			{
				0 => 0, 
				-1 => -num5, 
				_ => num5 / num4, 
			} * count;
			return result;
		}

		public global::System.Collections.Generic.IEnumerator<T> GetEnumerator()
		{
			return resources.GetEnumerator();
		}

		global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}
}
