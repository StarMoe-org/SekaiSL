using System;

namespace UnityEngine.Rendering
{
	public static class DynamicArrayExtensions
	{
		private static int Partition<T>(T[] data, int left, int right) where T : global::System.IComparable<T>, new()
		{
			T other = data[left];
			int num = left + -1;
			int num2 = right + 1;
			while (true)
			{
				T val = data[num + 1];
				if ((uint)val.CompareTo(other) >> 31 << 31 != 0)
				{
					num++;
					continue;
				}
				T val2;
				while (true)
				{
					val2 = data[num2 + -1];
					if (val2.CompareTo(other) <= 0)
					{
						break;
					}
					num2 += -1;
				}
				if (num + 1 >= num2 + -1)
				{
					break;
				}
				data[num2 + -1] = val;
				data[num + 1] = val2;
				num++;
				num2 += -1;
			}
			return num2 + -1;
		}

		private static void QuickSort<T>(T[] data, int left, int right) where T : global::System.IComparable<T>, new()
		{
			int num = left;
			while (num < right)
			{
				int num2 = Partition(data, num, right);
				if (num2 >= 1)
				{
					QuickSort(data, num, num2);
				}
				if (num2 + 1 >= right)
				{
					break;
				}
				num = num2 + 1;
			}
		}

		public static void QuickSort<T>(this DynamicArray<T> array) where T : global::System.IComparable<T>, new()
		{
			QuickSort<T>(data: array, left: 0, right: array.size + -1);
			array.BumpVersion();
		}
	}
}
