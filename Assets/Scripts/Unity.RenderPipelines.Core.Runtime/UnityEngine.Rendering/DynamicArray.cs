using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.Diagnostics.DebuggerDisplayAttribute("Size = {size} Capacity = {capacity}")]
	public class DynamicArray<T> where T : new()
	{
		public struct Iterator
		{
			private readonly DynamicArray<T> owner;

			private int index;

			public ref T Current => ref owner[index];

			public Iterator(DynamicArray<T> setOwner)
			{
				owner = setOwner;
				index = -1;
			}

			public bool MoveNext()
			{
				int num = index;
				DynamicArray<T> dynamicArray = owner;
				index = num + 1;
				return num + 1 < dynamicArray.size;
			}

			public void Reset()
			{
				index = -1;
			}
		}

		public struct RangeEnumerable
		{
			public struct RangeIterator
			{
				private readonly DynamicArray<T> owner;

				private int index;

				private int first;

				private int last;

				public ref T Current => ref owner[index];

				public RangeIterator(DynamicArray<T> setOwner, int first, int numItems)
				{
					owner = setOwner;
					index = first + -1;
					this.first = first;
					last = numItems + first;
				}

				public bool MoveNext()
				{
					int num = index;
					int num2 = last;
					index = num + 1;
					return num + 1 < num2;
				}

				public void Reset()
				{
					index = first + -1;
				}
			}

			public RangeIterator iterator;

			public RangeIterator GetEnumerator()
			{
				RangeIterator rangeIterator = iterator;
				RangeIterator rangeIterator2 = iterator;
				RangeIterator rangeIterator3 = iterator;
				RangeIterator rangeIterator4 = iterator;
				return iterator;
			}
		}

		private T[] m_Array;

		public int size { get; private set; }

		public int capacity => m_Array.Length;

		public ref T this[int index]
		{
			get
			{
				T[] array = m_Array;
				if ((uint)index >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return ref array[index];
			}
		}

		public DynamicArray()
		{
			m_Array = new T[32];
			size = 0;
		}

		public DynamicArray(int size)
		{
			m_Array = new T[size];
			this.size = size;
		}

		public void Clear()
		{
			size = 0;
		}

		public bool Contains(T item)
		{
			return IndexOf(item, 0) != -1;
		}

		public int Add(in T value)
		{
			T[] array = m_Array;
			int num = size;
			if (num >= array.Length)
			{
				T[] array2 = new T[(array.Length & 0x7FFFFFFF) << 1];
				T[] array3 = m_Array;
				global::System.Array.Copy(array3, array2, array3.Length);
				m_Array = array2;
				array = m_Array;
			}
			if ((uint)num >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[num] = value;
			size++;
			return num;
		}

		public void AddRange(DynamicArray<T> array)
		{
			int num = size;
			Reserve(array.size + num, keepContent: true);
			if (array.size < 1)
			{
				return;
			}
			int num2 = 0;
			while (true)
			{
				int num3 = size;
				T[] array2 = m_Array;
				size = num3 + 1;
				ref T reference = ref array[num2];
				if ((uint)num3 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[num3] = reference;
				if (num2 + 1 >= array.size)
				{
					break;
				}
				num2++;
			}
		}

		public bool Remove(T item)
		{
			int num = IndexOf(item, 0);
			if (num != -1)
			{
				RemoveAt(num);
			}
			return num != -1;
		}

		public void RemoveAt(int index)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				int num = size;
				if (num <= index)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num2;
				if (num + -1 == index)
				{
					num2 = num + -1;
				}
				else
				{
					T[] array = m_Array;
					global::System.Array.Copy(array, index + 1, array, index, num + ~index);
					num2 = size + -1;
				}
				size = num2;
				return;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public void RemoveRange(int index, int count)
		{
			if (count != 0)
			{
				if ((uint)index >> 31 << 31 != 0)
				{
					throw new global::System.ArgumentOutOfRangeException();
				}
				if ((uint)count >> 31 << 31 != 0)
				{
					throw new global::System.ArgumentOutOfRangeException();
				}
				int num = size;
				if (num <= index)
				{
					throw new global::System.ArgumentOutOfRangeException();
				}
				if (num < count + index)
				{
					throw new global::System.ArgumentOutOfRangeException();
				}
				T[] array = m_Array;
				global::System.Array.Copy(array, count + index, array, index, num - (count + index));
				size -= count;
			}
		}

		public int FindIndex(int startIndex, int count, global::System.Predicate<T> match)
		{
			//IL_00a7: Expected VT, but got Obj
			int num;
			if (size > startIndex)
			{
				num = startIndex;
				long num2 = startIndex;
				while (true)
				{
					T[] array = m_Array;
					if ((uint)num >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (match == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (match(array[(nint)num2]))
					{
						break;
					}
					if (num2 + 1L < size)
					{
						num++;
						num2++;
						continue;
					}
					num = -1;
					break;
				}
			}
			else
			{
				num = -1;
			}
			return num;
		}

		public int IndexOf(T item, int index, int count)
		{
			int num;
			if (count < 1)
			{
				num = -1;
			}
			else
			{
				if (size <= index)
				{
					return -1;
				}
				long num2 = (uint)index;
				int num3 = count;
				num = index;
				while (!((T)m_Array[(nint)num2]/*cast due to constrained. prefix*/).Equals(item))
				{
					if (num3 < 2)
					{
						return -1;
					}
					if (num + 1 < size)
					{
						num2 = (uint)(num + 1);
						num3 += -1;
						num++;
						continue;
					}
					num = -1;
					break;
				}
			}
			return num;
		}

		public int IndexOf(T item, int index)
		{
			int num;
			if (size > index)
			{
				num = index;
				int num2 = index;
				while (true)
				{
					T[] array = m_Array;
					if ((uint)num >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (((T)array[num2]/*cast due to constrained. prefix*/).Equals(item))
					{
						break;
					}
					if (num + 1 < size)
					{
						num++;
						num2++;
						continue;
					}
					num = -1;
					break;
				}
			}
			else
			{
				num = -1;
			}
			return num;
		}

		public int IndexOf(T item)
		{
			return IndexOf(item, 0);
		}

		public void Resize(int newSize, bool keepContent = false)
		{
			Reserve(newSize, keepContent);
			size = newSize;
		}

		public void Reserve(int newCapacity, bool keepContent = false)
		{
			if (m_Array.Length < newCapacity)
			{
				T[] array = new T[newCapacity];
				if (keepContent)
				{
					T[] array2 = m_Array;
					global::System.Array.Copy(array2, array, array2.Length);
				}
				m_Array = array;
			}
		}

		public static implicit operator T[](DynamicArray<T> array)
		{
			return array.m_Array;
		}

		public Iterator GetEnumerator()
		{
			Iterator iterator = default;
			return new Iterator(this);
		}

		public RangeEnumerable SubRange(int first, int numItems)
		{
			RangeEnumerable.RangeIterator rangeIterator = default;
			rangeIterator = new RangeEnumerable.RangeIterator(this, first, numItems);
			return new RangeEnumerable
			{
				iterator = rangeIterator
			};
		}

		internal void BumpVersion()
		{
		}
	}
}
