using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	internal class PriorityQueue<TValue> where TValue : class
	{
		private class StackItem
		{
			internal int p;

			internal int r;
		}

		private PriorityHeap<TValue>.LessOrEqual _leq;

		private PriorityHeap<TValue> _heap;

		private TValue[] _keys;

		private int[] _order;

		private int _size;

		private int _max;

		private bool _initialized;

		public bool Empty
		{
			get
			{
				if (_size != 0)
				{
					return false;
				}
				return _heap.Empty;
			}
		}

		public PriorityQueue(int initialSize, PriorityHeap<TValue>.LessOrEqual leq)
		{
			_leq = leq;
			_heap = new PriorityHeap<TValue>(initialSize, leq);
			_keys = new TValue[initialSize];
			_size = 0;
			_max = initialSize;
			_initialized = false;
		}

		private static void Swap(ref int a, ref int b)
		{
			int num = b;
			int num2 = a;
			a = num;
			b = num2;
		}

		public void Init()
		{
			global::System.Collections.Generic.Stack<global::UnityEngine.Rendering.Universal.LibTessDotNet.PriorityQueue<TValue>.StackItem> stack = new global::System.Collections.Generic.Stack<global::UnityEngine.Rendering.Universal.LibTessDotNet.PriorityQueue<TValue>.StackItem>();
			int size = _size;
			_order = new int[size + 1];
			if ((uint)(size + -1) >> 31 << 31 == 0)
			{
				int[] order = _order;
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					order[(nint)num] = num2;
					if (num2 + 1 > size + -1)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			StackItem stackItem = new StackItem();
			stackItem.p = 0;
			stackItem.r = size + -1;
			stack.Push(stackItem);
			if (stack.Count >= 1)
			{
				int num3 = 2016473283;
				do
				{
					StackItem stackItem2 = stack.Pop();
					int num4 = stackItem2.p;
					int num5 = stackItem2.r;
					int num25;
					if (num5 > num4 + 10)
					{
						long num6 = (uint)num4;
						int num26;
						while (true)
						{
							int[] order2 = _order;
							int num7 = order2.Length;
							int num8 = num4;
							int num9 = num3 * 1539415821 + 1;
							long num10 = (uint)(num3 * 1539415821 + 1);
							long num11 = num5 + 1 - num4;
							long num12 = num10;
							if ((uint)(num8 + (num9 - (int)((num11 switch
							{
								0L => 0L, 
								-1L => -num12, 
								_ => num12 / num11, 
							}) & 0xFFFFFFFFL) * (num5 + 1 - num4))) >= (uint)num7)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							int[] array = order2;
							int num13 = num4;
							int num14 = num3 * 1539415821 + 1;
							long num15 = (uint)(num3 * 1539415821 + 1);
							long num16 = num5 + 1 - num4;
							long num17 = num15;
							int num18 = array[num13 + (num14 - (int)((num16 switch
							{
								0L => 0L, 
								-1L => -num17, 
								_ => num17 / num16, 
							}) & 0xFFFFFFFFL) * (num5 + 1 - num4))];
							int num19 = order2[(nint)num6];
							int[] array2 = order2;
							int num20 = num4;
							int num21 = num3 * 1539415821 + 1;
							long num22 = (uint)(num3 * 1539415821 + 1);
							long num23 = num5 + 1 - num4;
							long num24 = num22;
							array2[num20 + (num21 - (int)((num23 switch
							{
								0L => 0L, 
								-1L => -num24, 
								_ => num24 / num23, 
							}) & 0xFFFFFFFFL) * (num5 + 1 - num4))] = num19;
							order2[(nint)num6] = num18;
							num25 = num4 + -1;
							num26 = num5 + 1;
							int num32;
							while (true)
							{
								if ((uint)(num25 + 1) >= (uint)order2.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								TValue[] keys = _keys;
								if (keys == null)
								{
									throw new global::System.NullReferenceException();
								}
								int num27 = order2[num25 + 1];
								int num28 = keys.Length;
								if ((uint)num27 >= (uint)num28)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num18 >= (uint)num28)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								PriorityHeap<TValue>.LessOrEqual leq = _leq;
								if (leq == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (!leq(keys[num27], keys[num18]))
								{
									order2 = _order;
									num25++;
									continue;
								}
								while (true)
								{
									TValue[] keys2 = _keys;
									int num29 = keys2.Length;
									if ((uint)num18 >= (uint)num29)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									int num30 = _order[num26 + -1];
									if ((uint)num30 >= (uint)num29)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									PriorityHeap<TValue>.LessOrEqual leq2 = _leq;
									if (leq2 == null)
									{
										throw new global::System.NullReferenceException();
									}
									if (leq2(keys2[num18], keys2[num30]))
									{
										break;
									}
									num26 += -1;
								}
								order2 = _order;
								if ((uint)(num25 + 1) >= (uint)order2.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								int num31 = order2[num26 + -1];
								num32 = order2[num25 + 1];
								order2[num25 + 1] = num31;
								order2[num26 + -1] = num32;
								if (num25 + 1 >= num26 + -1)
								{
									break;
								}
								num25++;
								num26 += -1;
							}
							int num33 = order2[num25 + 1];
							order2[num25 + 1] = num32;
							order2[num26 + -1] = num33;
							StackItem stackItem3 = new StackItem();
							if (num25 - num4 + 1 >= num5 - (num26 + -1))
							{
								stackItem3.p = num4;
								stackItem3.r = num25;
								stack.Push(stackItem3);
								if (num5 <= num26 + 10)
								{
									break;
								}
								num4 = num26;
								num3 = num3 * 1539415821 + 1;
								num6 = (uint)num26;
								continue;
							}
							stackItem3.p = num26;
							stackItem3.r = num5;
							stack.Push(stackItem3);
							if (num25 <= num4 + 10)
							{
								num3 = num3 * 1539415821 + 1;
								goto IL_09ad;
							}
							num5 = num25;
							num3 = num3 * 1539415821 + 1;
						}
						num4 = num26;
						num3 = num3 * 1539415821 + 1;
					}
					num25 = num5;
					IL_09ad:
					if (num4 + 1 > num25)
					{
						continue;
					}
					int[] order3 = _order;
					long num34 = (uint)(num4 + 1);
					int num35 = num4 + 1;
					int num36 = num4;
					int num37 = num4;
					long num38 = (uint)num4;
					while (true)
					{
						int num39 = order3.Length;
						int num40 = order3[(nint)num34];
						long num47;
						if (num35 > num36)
						{
							int num41 = 0;
							long num42 = 0L;
							while (true)
							{
								long num43 = (num35 & 0x3FFFFFFFFFFFFFFFL) + (num42 & 0x3FFFFFFFFFFFFFFFL);
								long num44 = num43 + -1L;
								TValue[] keys3 = _keys;
								int num45 = keys3.Length;
								if ((uint)num40 >= (uint)num45)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num37 + num41) >= (uint)num39)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								int num46 = order3[(nint)num44];
								if ((uint)num46 >= (uint)num45)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								PriorityHeap<TValue>.LessOrEqual leq3 = _leq;
								if (leq3 == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (!leq3(keys3[num40], keys3[num46]))
								{
									order3 = _order;
									num39 = order3.Length;
									if ((uint)(num37 + num41) >= (uint)num39)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									if ((uint)(num37 + num41 + 1) >= (uint)num39)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									order3[(nint)num43] = order3[(nint)num44];
									if (num35 + (num42 + -1L) > num4)
									{
										num41 += -1;
										num42 += -1L;
										continue;
									}
									num47 = (uint)num4;
									num36 = num4;
									break;
								}
								order3 = _order;
								num47 = num38 + num42 + 1L;
								num36 = num4;
								break;
							}
						}
						else
						{
							num47 = (uint)num35;
						}
						order3[(nint)num47] = num40;
						if (num35 + 1 > num25)
						{
							break;
						}
						num34 = (uint)(num35 + 1);
						num35++;
						num37++;
						num38++;
					}
				}
				while (stack.Count > 0);
			}
			int size2 = _size;
			PriorityHeap<TValue> heap = _heap;
			_initialized = true;
			_max = size2;
			heap.Init();
		}

		public PQHandle Insert(TValue value)
		{
			if (_initialized)
			{
				return _heap.Insert(value);
			}
			int size = _size;
			int max = _max;
			_size = size + 1;
			if (size + 1 >= max)
			{
				_max = (max & 0x7FFFFFFF) << 1;
				global::System.Array.Resize(ref _keys, (max & 0x7FFFFFFF) << 1);
			}
			_keys[size] = value;
			return new PQHandle
			{
				_handle = ~size
			};
		}

		public TValue ExtractMin()
		{
			int size = _size;
			if (size != 0)
			{
				int[] order = _order;
				int num = order.Length;
				TValue[] keys = _keys;
				int num2 = order[size + -1];
				int num3 = keys.Length;
				PriorityHeap<TValue> heap = _heap;
				TValue val = keys[num2];
				int num4;
				if (!heap.Empty)
				{
					TValue lhs = _heap.Minimum();
					if (_leq(lhs, val))
					{
						return _heap.ExtractMin();
					}
					num4 = _size + -1;
				}
				else
				{
					num4 = _size + -1;
				}
				while (true)
				{
					_size = num4;
					if (num4 < 1)
					{
						break;
					}
					int[] order2 = _order;
					int num5 = order2.Length;
					if (_keys[order2[num4 + -1]] == null)
					{
						num4 += -1;
						continue;
					}
					return val;
				}
				return val;
			}
			return _heap.ExtractMin();
		}

		public TValue Minimum()
		{
			int size = _size;
			if (size != 0)
			{
				int[] order = _order;
				int num = order.Length;
				TValue[] keys = _keys;
				int num2 = order[size + -1];
				int num3 = keys.Length;
				PriorityHeap<TValue> heap = _heap;
				TValue val = keys[num2];
				TValue val2;
				if (!heap.Empty)
				{
					val2 = _heap.Minimum();
					if (!_leq(val2, val))
					{
						val2 = val;
					}
				}
				else
				{
					val2 = val;
				}
				return val2;
			}
			return _heap.Minimum();
		}

		public void Remove(PQHandle handle)
		{
			if ((uint)handle._handle >> 31 << 31 == 0)
			{
				_heap.Remove(handle);
				return;
			}
			_keys[~handle._handle] = null;
			int size = _size;
			if (size < 1)
			{
				return;
			}
			int[] order = _order;
			TValue[] keys = _keys;
			int num = order.Length;
			int num2 = size + 1;
			while (keys[order[num2 + -2]] == null)
			{
				_size = num2 + -2;
				if (num2 + -1 < 2)
				{
					break;
				}
				num2 += -1;
			}
		}
	}
}
