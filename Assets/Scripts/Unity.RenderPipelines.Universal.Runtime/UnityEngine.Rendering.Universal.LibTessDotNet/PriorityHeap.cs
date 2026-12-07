using System;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	internal class PriorityHeap<TValue> where TValue : class
	{
		public delegate bool LessOrEqual(TValue lhs, TValue rhs);

		protected class HandleElem
		{
			internal TValue _key;

			internal int _node;
		}

		private LessOrEqual _leq;

		private int[] _nodes;

		private HandleElem[] _handles;

		private int _size;

		private int _max;

		private int _freeList;

		private bool _initialized;

		public bool Empty => _size == 0;

		public PriorityHeap(int initialSize, LessOrEqual leq)
		{
			_leq = leq;
			_nodes = new int[initialSize + 1];
			_handles = new HandleElem[initialSize + 1];
			int[] nodes = _nodes;
			_size = 0;
			_max = initialSize;
			_freeList = 0;
			_initialized = false;
			nodes[1] = 1;
			HandleElem[] handles = _handles;
			HandleElem handleElem = new HandleElem
			{
				_key = null
			};
			object obj = handleElem;
			if (((!handles.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) != null)
			{
				handles[1] = handleElem;
				return;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		private void FloatDown(int curr)
		{
			int[] nodes = _nodes;
			int num = nodes.Length;
			int num2 = nodes[curr];
			long num3 = (uint)curr;
			int node = curr;
			while (true)
			{
				long num4 = num3 & 0x7FFFFFFFL;
				int num5 = (int)num4 << 1;
				int num6;
				long num7;
				if (num5 >= _size)
				{
					num6 = num5;
					num7 = num4 << 1;
				}
				else
				{
					long num8 = ((((long)((ulong)(uint)num4 << 33) >> 33) & 0x1FFFFFFFFFFFFFFFL) * 2L) & 0x1FFFFFFFFFFFFFFFL;
					int num9 = 1 | num5;
					if ((uint)num9 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					HandleElem[] handles = _handles;
					if (handles == null)
					{
						throw new global::System.NullReferenceException();
					}
					HandleElem handleElem = handles[nodes[(nint)((num8 << 3 >> 3) + 1L)]];
					if (handleElem == null)
					{
						throw new global::System.NullReferenceException();
					}
					if ((uint)num5 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					HandleElem handleElem2 = handles[nodes[(nint)num8]];
					bool flag = _leq(handleElem._key, handleElem2._key);
					nodes = _nodes;
					int num10 = ((!flag) ? num5 : num9);
					num7 = ((!flag) ? (num4 << 1) : (1L | (num4 << 1)));
					num6 = num10;
				}
				if ((uint)num6 >= (uint)nodes.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (num6 > _size)
				{
					break;
				}
				HandleElem[] handles2 = _handles;
				HandleElem handleElem3 = handles2[num2];
				if (handleElem3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num11 = nodes[(nint)num7];
				HandleElem handleElem4 = handles2[num11];
				bool flag2 = _leq(handleElem3._key, handleElem4._key);
				nodes = _nodes;
				if (flag2)
				{
					break;
				}
				num = nodes.Length;
				nodes[(nint)num3] = num11;
				_handles[num11]._node = node;
				num3 = (uint)num6;
				node = num6;
			}
			nodes[(nint)num3] = num2;
			_handles[num2]._node = node;
		}

		private void FloatUp(int curr)
		{
			int num = (int)((uint)curr >> 1 << 1) >> 1;
			int[] nodes = _nodes;
			int num2 = nodes.Length;
			if ((uint)curr >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)num >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num3 = nodes[curr];
			int num4 = num;
			long num5 = (uint)num;
			long num6 = (uint)curr;
			int node = curr;
			while (num4 != 0)
			{
				HandleElem[] handles = _handles;
				if (handles == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num7 = nodes[(nint)num5];
				HandleElem handleElem = handles[num7];
				if (handleElem == null)
				{
					throw new global::System.NullReferenceException();
				}
				HandleElem handleElem2 = handles[num3];
				bool flag = _leq(handleElem._key, handleElem2._key);
				nodes = _nodes;
				if (flag)
				{
					break;
				}
				int num8 = (int)(((ulong)num5 >> 1) & 0x7FFFFFFFL) << 1 >> 1;
				int num9 = nodes.Length;
				nodes[(nint)num6] = num7;
				_handles[num7]._node = node;
				if ((uint)num8 >= (uint)num9)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num5 = (uint)num8;
				num6 = (uint)num4;
				node = num4;
				num4 = num8;
			}
			nodes[(nint)num6] = num3;
			_handles[num3]._node = node;
		}

		public void Init()
		{
			int num = _size;
			if (num >= 1)
			{
				while (true)
				{
					FloatDown(num);
					if (num <= 1)
					{
						break;
					}
					num += -1;
				}
				_initialized = true;
			}
			else
			{
				_initialized = true;
			}
		}

		public PQHandle Insert(TValue value)
		{
			int size = _size;
			int max = _max;
			_size = size + 1;
			if (max < (((size & 0x7FFFFFFF) + 1) & 0x7FFFFFFF) << 1)
			{
				_max = (max & 0x7FFFFFFF) << 1;
				global::System.Array.Resize(ref _nodes, 1 | ((max & 0x7FFFFFFF) << 1));
				global::System.Array.Resize(array: ref _handles, newSize: _max + 1);
			}
			int num = _freeList;
			long num2;
			if (num == 0)
			{
				num = size + 1;
				num2 = (uint)(size + 1);
			}
			else
			{
				_freeList = _handles[num]._node;
				num2 = (uint)num;
			}
			_nodes[size + 1] = num;
			HandleElem[] handles = _handles;
			HandleElem handleElem = handles[(nint)num2];
			if (handleElem != null)
			{
				handleElem._key = value;
				handleElem._node = size + 1;
			}
			else
			{
				HandleElem handleElem2 = new HandleElem();
				handleElem2._key = value;
				handleElem2._node = size + 1;
				object obj = handleElem2;
				if (((!handles.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				handles[(nint)num2] = handleElem2;
			}
			if (_initialized)
			{
				FloatUp(size + 1);
			}
			return new PQHandle
			{
				_handle = num
			};
		}

		public TValue ExtractMin()
		{
			int[] nodes = _nodes;
			int num = nodes.Length;
			HandleElem[] handles = _handles;
			int num2 = nodes[1];
			HandleElem handleElem = handles[num2];
			int size = _size;
			TValue val = handleElem._key;
			if (size >= 1)
			{
				handles[nodes[1] = nodes[size]]._node = 1;
				handleElem._key = null;
				_handles[num2]._node = _freeList;
				int size2 = _size;
				_freeList = num2;
				_size = size2 + -1;
				if (size2 + -1 >= 1)
				{
					FloatDown(1);
				}
				else
				{
					val = ((size >= 1) ? val : null);
				}
			}
			return val;
		}

		public TValue Minimum()
		{
			int[] nodes = _nodes;
			int num = nodes.Length;
			return _handles[nodes[1]]._key;
		}

		public void Remove(PQHandle handle)
		{
			HandleElem[] handles = _handles;
			HandleElem handleElem = handles[handle._handle];
			if (handleElem == null)
			{
				throw new global::System.NullReferenceException();
			}
			int[] nodes = _nodes;
			int size = _size;
			int num = nodes.Length;
			if ((uint)size >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int node = handleElem._node;
			if ((uint)node >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			handles[nodes[node] = nodes[size]]._node = node;
			int size2 = _size;
			_size = size2 + -1;
			if (node <= size2 + -1)
			{
				if (node >= 2)
				{
					if ((uint)node >> 1 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					HandleElem handleElem2 = handles[nodes[(uint)node >> 1]];
					if (handleElem2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					HandleElem handleElem3 = handles[nodes[node]];
					if (_leq(handleElem2._key, handleElem3._key))
					{
						FloatDown(node);
					}
					else
					{
						FloatUp(node);
					}
				}
				else
				{
					FloatDown(node);
				}
			}
			_handles[handle._handle]._key = null;
			_handles[handle._handle]._node = _freeList;
			_freeList = handle._handle;
		}
	}
}
