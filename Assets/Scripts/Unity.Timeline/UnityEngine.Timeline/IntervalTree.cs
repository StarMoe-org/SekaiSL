using System;
using System.Collections.Generic;

namespace UnityEngine.Timeline
{
	internal class IntervalTree<T> where T : IInterval
	{
		internal struct Entry
		{
			public long intervalStart;

			public long intervalEnd;

			public T item;
		}

		private const int kMinNodeSize = 10;

		private const int kInvalidNode = -1;

		private const long kCenterUnknown = long.MaxValue;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.Timeline.IntervalTree<T>.Entry> m_Entries = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.IntervalTree<T>.Entry>();

		private readonly global::System.Collections.Generic.List<global::UnityEngine.Timeline.IntervalTreeNode> m_Nodes = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.IntervalTreeNode>();

		public bool dirty { get; internal set; }

		public void Add(T item)
		{
			if (item != null)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.IntervalTree<T>.Entry> entries = m_Entries;
				long intervalStart = item.intervalStart;
				long intervalEnd = item.intervalEnd;
				entries.Add(new Entry
				{
					intervalStart = intervalStart,
					intervalEnd = intervalEnd,
					item = item
				});
				dirty = true;
			}
		}

		public void IntersectsWith(long value, global::System.Collections.Generic.List<T> results)
		{
			if (m_Entries.Count != 0)
			{
				if (dirty)
				{
					Rebuild();
					dirty = false;
				}
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.IntervalTreeNode> nodes = m_Nodes;
				if (nodes.Count >= 1)
				{
					Query(nodes[0], value, results);
				}
			}
		}

		public void IntersectsWithRange(long start, long end, global::System.Collections.Generic.List<T> results)
		{
			if (start <= end && m_Entries.Count != 0)
			{
				if (dirty)
				{
					Rebuild();
					dirty = false;
				}
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.IntervalTreeNode> nodes = m_Nodes;
				if (nodes.Count >= 1)
				{
					QueryRange(nodes[0], start, end, results);
				}
			}
		}

		public void UpdateIntervals()
		{
			//IL_006d: Expected Obj, but got VT
			//IL_007f: Expected Obj, but got VT
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.IntervalTree<T>.Entry> entries = m_Entries;
			int num = 0;
			bool flag = false;
			while (num < entries.Count)
			{
				Entry entry = entries[num];
				long intervalStart = ((IInterval)entry.item).intervalStart;
				long intervalEnd = ((IInterval)entry.item).intervalEnd;
				m_Entries[num] = new Entry
				{
					intervalStart = intervalStart,
					intervalEnd = intervalEnd,
					item = entry.item
				};
				entries = m_Entries;
				if (entries == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num2 = num + 1;
				flag = flag || entry.intervalStart != intervalStart || entry.intervalEnd != intervalEnd;
				num = num2;
			}
			bool flag2 = dirty;
			dirty = flag || flag2;
		}

		private void Query(IntervalTreeNode intervalTreeNode, long value, global::System.Collections.Generic.List<T> results)
		{
			for (int num = intervalTreeNode.first; num <= intervalTreeNode.last; num++)
			{
				Entry entry = m_Entries[num];
				if (entry.intervalStart <= value && entry.intervalEnd > value)
				{
					results.Add(entry.item);
				}
			}
			if (intervalTreeNode.center != long.MaxValue)
			{
				if (intervalTreeNode.center > value && intervalTreeNode.left != -1)
				{
					Query(m_Nodes[intervalTreeNode.left], value, results);
				}
				if (intervalTreeNode.right != -1 && intervalTreeNode.center < value)
				{
					Query(m_Nodes[intervalTreeNode.right], value, results);
				}
			}
		}

		private void QueryRange(IntervalTreeNode intervalTreeNode, long start, long end, global::System.Collections.Generic.List<T> results)
		{
			for (int num = intervalTreeNode.first; num <= intervalTreeNode.last; num++)
			{
				Entry entry = m_Entries[num];
				if (entry.intervalStart <= end && entry.intervalEnd > start)
				{
					results.Add(entry.item);
				}
			}
			if (intervalTreeNode.center != long.MaxValue)
			{
				if (intervalTreeNode.center > start && intervalTreeNode.left != -1)
				{
					QueryRange(m_Nodes[intervalTreeNode.left], start, end, results);
				}
				if (intervalTreeNode.right != -1 && intervalTreeNode.center < end)
				{
					QueryRange(m_Nodes[intervalTreeNode.right], start, end, results);
				}
			}
		}

		private void Rebuild()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.IntervalTreeNode> nodes = m_Nodes;
			nodes.Clear();
			nodes.Capacity = m_Entries.Capacity;
			Rebuild(0, m_Entries.Count + -1);
		}

		private int Rebuild(int start, int end)
		{
			if (end - start + 1 >= 10)
			{
				long num;
				long num2;
				if (start > end)
				{
					num = long.MaxValue;
					num2 = long.MinValue;
				}
				else
				{
					int num3 = start;
					num = long.MaxValue;
					num2 = long.MinValue;
					while (true)
					{
						Entry entry = m_Entries[num3];
						num = global::System.Math.Min(num, entry.intervalStart);
						num2 = global::System.Math.Max(num2, entry.intervalEnd);
						if (num3 + 1 > end)
						{
							break;
						}
						num3++;
					}
				}
				int num4 = start;
				int num5 = end;
				while (true)
				{
					if (num4 <= end && m_Entries[num4].intervalEnd < (long)((ulong)((num + num2 < 0L) ? (num + num2 + 1L) : (num + num2)) >> 1 << 1) >> 1)
					{
						num4++;
						continue;
					}
					while (num5 >= start && m_Entries[num5].intervalEnd >= (long)((ulong)((num + num2 < 0L) ? (num + num2 + 1L) : (num + num2)) >> 1 << 1) >> 1)
					{
						num5 += -1;
					}
					if (num4 > num5)
					{
						break;
					}
					Entry value = m_Entries[num4];
					Entry value2 = m_Entries[num5];
					m_Entries[num5] = value;
					m_Entries[num4] = value2;
				}
				int num6 = num4;
				int num7 = end;
				while (true)
				{
					if (num6 <= end && m_Entries[num6].intervalStart <= (long)((ulong)((num + num2 < 0L) ? (num + num2 + 1L) : (num + num2)) >> 1 << 1) >> 1)
					{
						num6++;
						continue;
					}
					while (num7 >= start && m_Entries[num7].intervalStart > (long)((ulong)((num + num2 < 0L) ? (num + num2 + 1L) : (num + num2)) >> 1 << 1) >> 1)
					{
						num7 += -1;
					}
					if (num6 > num7)
					{
						break;
					}
					Entry value3 = m_Entries[num6];
					Entry value4 = m_Entries[num7];
					m_Entries[num7] = value3;
					m_Entries[num6] = value4;
				}
				m_Nodes.Add(default);
				int count = m_Nodes.Count;
				int left = ((num4 <= start) ? (-1) : Rebuild(start, num4 + -1));
				int right = ((num7 >= end) ? (-1) : Rebuild(num7 + 1, end));
				m_Nodes[count + -1] = new IntervalTreeNode
				{
					center = (long)((ulong)((num + num2 < 0L) ? (num + num2 + 1L) : (num + num2)) >> 1 << 1) >> 1,
					first = num4,
					last = num7,
					left = left,
					right = right
				};
				return count + -1;
			}
			m_Nodes.Add(new IntervalTreeNode
			{
				center = long.MaxValue,
				first = start,
				last = end,
				left = -1,
				right = -1
			});
			return m_Nodes.Count + -1;
		}

		public void Clear()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.IntervalTree<T>.Entry> entries = m_Entries;
			int count = entries.Count;
			entries.Clear();
			m_Nodes.Clear();
		}
	}
}
