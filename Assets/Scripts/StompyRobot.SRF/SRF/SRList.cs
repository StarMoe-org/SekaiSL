using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace SRF
{
	[global::System.SerializableAttribute]
	public class SRList<T> : global::System.Collections.Generic.IList<T>, global::System.Collections.Generic.ICollection<T>, global::System.Collections.Generic.IEnumerable<T>, global::System.Collections.IEnumerable, global::UnityEngine.ISerializationCallbackReceiver
	{
		[global::UnityEngine.SerializeField]
		private T[] _buffer;

		[global::UnityEngine.SerializeField]
		private int _count;

		private global::System.Collections.Generic.EqualityComparer<T> _equalityComparer;

		private global::System.Collections.ObjectModel.ReadOnlyCollection<T> _readOnlyWrapper;

		public T[] Buffer
		{
			get
			{
				return _buffer;
			}
			private set
			{
				_buffer = value;
			}
		}

		private global::System.Collections.Generic.EqualityComparer<T> EqualityComparer
		{
			get
			{
				global::System.Collections.Generic.EqualityComparer<T> equalityComparer = _equalityComparer;
				if (equalityComparer == null)
				{
					_equalityComparer = global::System.Collections.Generic.EqualityComparer<T>.Default;
					equalityComparer = _equalityComparer;
				}
				return equalityComparer;
			}
		}

		public int Count
		{
			get
			{
				return _count;
			}
			private set
			{
				_count = value;
			}
		}

		public bool IsReadOnly => false;

		public T this[int index]
		{
			get
			{
				T[] buffer = _buffer;
				if (buffer != null)
				{
					return buffer[index];
				}
				throw new global::System.IndexOutOfRangeException();
			}
			set
			{
				T[] buffer = _buffer;
				if (buffer != null)
				{
					buffer[index] = value;
					return;
				}
				throw new global::System.IndexOutOfRangeException();
			}
		}

		public SRList()
		{
		}

		public SRList(int capacity)
		{
			_buffer = new T[capacity];
		}

		public SRList(global::System.Collections.Generic.IEnumerable<T> source)
		{
			AddRange(source);
		}

		public global::System.Collections.Generic.IEnumerator<T> GetEnumerator()
		{
			if (_buffer != null)
			{
				int i = 0;
				int num = 0;
				long num2 = 0L;
				while (num < _count)
				{
					yield return _buffer[(nint)num2];
					int num3 = i;
					i = num3 + 1;
					num = num3 + 1;
					num2 = (uint)(num3 + 1);
				}
			}
		}

		global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void Add(T item)
		{
			T[] buffer = _buffer;
			long num;
			if (buffer != null)
			{
				int count = _count;
				if (count != buffer.Length)
				{
					_count = count + 1;
					num = (uint)count;
					goto IL_00b4;
				}
			}
			Expand();
			int count2 = _count;
			buffer = _buffer;
			_count = count2 + 1;
			num = (uint)count2;
			IL_00b4:
			buffer[(nint)num] = item;
		}

		public void Clear()
		{
			_count = 0;
		}

		public bool Contains(T item)
		{
			bool flag;
			if (_buffer != null)
			{
				if (_count < 1)
				{
					flag = false;
				}
				else
				{
					long num = 0L;
					while (true)
					{
						global::System.Collections.Generic.EqualityComparer<T> equalityComparer = EqualityComparer;
						T[] buffer = _buffer;
						if ((uint)num >= (uint)buffer.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						flag = equalityComparer.Equals(buffer[(nint)num], item);
						if (flag || num + 1L >= _count)
						{
							break;
						}
						num++;
					}
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			Trim();
			_buffer.CopyTo(array, arrayIndex);
		}

		public bool Remove(T item)
		{
			if (_buffer != null)
			{
				int num = IndexOf(item);
				if ((uint)num >> 31 << 31 != 0)
				{
					return false;
				}
				RemoveAt(num);
				return true;
			}
			return false;
		}

		public int IndexOf(T item)
		{
			int num;
			if (_buffer != null)
			{
				if (_count < 1)
				{
					num = -1;
				}
				else
				{
					long num2 = 0L;
					num = 0;
					while (true)
					{
						global::System.Collections.Generic.EqualityComparer<T> equalityComparer = EqualityComparer;
						T[] buffer = _buffer;
						if ((uint)num2 >= (uint)buffer.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (equalityComparer.Equals(buffer[(nint)num2], item))
						{
							break;
						}
						if (num2 + 1L < _count)
						{
							num2++;
							num++;
							continue;
						}
						num = -1;
						break;
					}
				}
			}
			else
			{
				num = -1;
			}
			return num;
		}

		public void Insert(int index, T item)
		{
			T[] buffer = _buffer;
			int num;
			if (buffer != null)
			{
				num = _count;
				if (num == buffer.Length)
				{
					Expand();
					num = _count;
				}
			}
			else
			{
				Expand();
				num = _count;
			}
			if (num > index)
			{
				T[] buffer2 = _buffer;
				bool flag = buffer2 == null;
				long num2 = num;
				int num3 = num;
				long num4 = num2;
				bool flag2 = flag;
				while (true)
				{
					if (flag2)
					{
						throw new global::System.NullReferenceException();
					}
					int num5 = buffer2.Length;
					if ((uint)(num + -1) >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					buffer2[num3] = buffer2[(nint)(num4 + -1L)];
					buffer2 = _buffer;
					if (num4 + -1L <= index)
					{
						break;
					}
					bool flag3 = buffer2 == null;
					int num6 = num + -1;
					long num7 = num4 + -1L;
					num3 += -1;
					num4 = num7;
					num = num6;
					flag2 = flag3;
				}
				buffer2[index] = item;
				_count++;
			}
			else
			{
				Add(item);
			}
		}

		public void RemoveAt(int index)
		{
			T[] buffer = _buffer;
			if (buffer == null)
			{
				return;
			}
			int count = _count;
			if (count <= index)
			{
				return;
			}
			_count = count + -1;
			buffer[index] = default;
			if (_count <= index)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				T[] buffer2 = _buffer;
				int num3 = buffer2.Length;
				if ((uint)(index + num + 1) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(index + num) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				buffer2[(nint)((index & 0x1FFFFFFFFFFFFFFFL) + (num2 & 0x1FFFFFFFFFFFFFFFL))] = buffer2[(nint)((index & 0x1FFFFFFFFFFFFFFFL) + (num2 & 0x1FFFFFFFFFFFFFFFL) + 1L)];
				if (index + (num2 + 1L) >= _count)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void OnBeforeSerialize()
		{
			Clean();
		}

		public void OnAfterDeserialize()
		{
		}

		public void AddRange(global::System.Collections.Generic.IEnumerable<T> range)
		{
			foreach (T item in range)
			{
				Add(item);
			}
		}

		public void Clear(bool clean)
		{
			_count = 0;
			if (clean)
			{
				Clean();
			}
		}

		public void Clean()
		{
			T[] buffer = _buffer;
			if (buffer == null)
			{
				return;
			}
			int num = _count;
			long num2 = num;
			int num3 = num;
			while (true)
			{
				int num4 = buffer.Length;
				if (num2 >= num4)
				{
					return;
				}
				if ((uint)num >= (uint)num4)
				{
					break;
				}
				buffer[num3] = default;
				buffer = _buffer;
				num2++;
				num++;
				num3++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public global::System.Collections.ObjectModel.ReadOnlyCollection<T> AsReadOnly()
		{
			global::System.Collections.ObjectModel.ReadOnlyCollection<T> readOnlyWrapper = _readOnlyWrapper;
			if (readOnlyWrapper == null)
			{
				_readOnlyWrapper = new global::System.Collections.ObjectModel.ReadOnlyCollection<T>(this);
				readOnlyWrapper = _readOnlyWrapper;
			}
			return readOnlyWrapper;
		}

		private void Expand()
		{
			T[] buffer = _buffer;
			int num2;
			if (buffer != null)
			{
				int num = buffer.Length;
				num2 = (((num & 0x7FFFFFFF) << 1 <= 32) ? 32 : ((num & 0x7FFFFFFF) << 1));
			}
			else
			{
				num2 = 32;
			}
			T[] array = new T[num2];
			T[] buffer2 = _buffer;
			if (buffer2 != null)
			{
				if (_count < 1)
				{
					_buffer = array;
					return;
				}
				buffer2.CopyTo(array, 0);
			}
			_buffer = array;
		}

		public void Trim()
		{
			int count = _count;
			T[] array;
			if (count >= 1)
			{
				if (count >= _buffer.Length)
				{
					return;
				}
				array = new T[count];
				if (_count >= 1)
				{
					long num = 0L;
					while (true)
					{
						T[] buffer = _buffer;
						if ((uint)num >= (uint)buffer.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[(nint)num] = buffer[(nint)num];
						if (num + 1L >= _count)
						{
							break;
						}
						num++;
					}
				}
			}
			else
			{
				array = new T[0];
			}
			_buffer = array;
		}

		public void Sort(global::System.Comparison<T> comparer)
		{
			//IL_00fb: Expected VT, but got Obj
			//IL_00fb: Expected VT, but got Obj
			int num = 1;
			long num2 = 1L;
			bool flag = false;
			while (true)
			{
				if (num < _count)
				{
					T[] buffer = _buffer;
					int num3 = buffer.Length;
					if ((uint)(num + -1) >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (comparer == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (comparer(buffer[num + -1], buffer[(nint)num2]) >= 1)
					{
						T[] buffer2 = _buffer;
						T val = buffer2[(nint)num2];
						buffer2[(nint)num2] = buffer2[num + -1];
						_buffer[num + -1] = val;
						flag = true;
					}
					num2 = (uint)(num + 1);
					num++;
				}
				else
				{
					if (!flag)
					{
						break;
					}
					num = 1;
					num2 = 1L;
					flag = false;
				}
			}
		}
	}
}
