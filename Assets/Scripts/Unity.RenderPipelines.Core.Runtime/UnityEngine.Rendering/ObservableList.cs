using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace UnityEngine.Rendering
{
	public class ObservableList<T> : global::System.Collections.Generic.IList<T>, global::System.Collections.Generic.ICollection<T>, global::System.Collections.Generic.IEnumerable<T>, global::System.Collections.IEnumerable
	{
		private global::System.Collections.Generic.IList<T> m_List;

		public T this[int index]
		{
			get
			{
				return m_List[index];
			}
			set
			{
				OnEvent(e: this.ItemRemoved, index: index, item: m_List[index]);
				m_List[index] = value;
				OnEvent(this.ItemAdded, index, value);
			}
		}

		public int Count => m_List.Count;

		public bool IsReadOnly => false;

		public event ListChangedEventHandler<T> ItemAdded;

		public event ListChangedEventHandler<T> ItemRemoved;

		public ObservableList()
			: this(0)
		{
		}

		public ObservableList(int capacity)
		{
			m_List = new global::System.Collections.Generic.List<T>(capacity);
		}

		public ObservableList(global::System.Collections.Generic.IEnumerable<T> collection)
		{
			m_List = new global::System.Collections.Generic.List<T>(collection);
		}

		private void OnEvent(ListChangedEventHandler<T> e, int index, T item)
		{
			e?.Invoke(this, new ListChangedEventArgs<T>(index, item));
		}

		public bool Contains(T item)
		{
			return m_List.Contains(item);
		}

		public int IndexOf(T item)
		{
			return m_List.IndexOf(item);
		}

		public void Add(T item)
		{
			m_List.Add(item);
			OnEvent(e: this.ItemAdded, index: m_List.IndexOf(item), item: item);
		}

		public void Add(params T[] items)
		{
			if (items.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				Add(items[(nint)num]);
				if (num + 1L >= items.Length)
				{
					break;
				}
				num++;
			}
		}

		public void Insert(int index, T item)
		{
			m_List.Insert(index, item);
			OnEvent(this.ItemAdded, index, item);
		}

		public bool Remove(T item)
		{
			int index = m_List.IndexOf(item);
			bool flag = m_List.Remove(item);
			if (flag)
			{
				OnEvent(this.ItemRemoved, index, item);
			}
			return flag;
		}

		public int Remove(params T[] items)
		{
			if (items != null)
			{
				if (items.Length < 1)
				{
					return 0;
				}
				long num = 0L;
				int num2 = 0;
				bool flag;
				while (true)
				{
					flag = Remove(items[(nint)num]);
					if (num + 1L >= items.Length)
					{
						break;
					}
					num++;
					num2 += (flag ? 1 : 0);
				}
				return num2 + (flag ? 1 : 0);
			}
			return 0;
		}

		public void RemoveAt(int index)
		{
			T item = m_List[index];
			m_List.RemoveAt(index);
			OnEvent(this.ItemRemoved, index, item);
		}

		public void Clear()
		{
			if (Count >= 1)
			{
				do
				{
					RemoveAt(Count + -1);
				}
				while (Count > 0);
			}
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			m_List.CopyTo(array, arrayIndex);
		}

		public global::System.Collections.Generic.IEnumerator<T> GetEnumerator()
		{
			return m_List.GetEnumerator();
		}

		global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}
}
