using System;
using System.Collections.Generic;

namespace CP
{
	public static class ArrayUtility
	{
		public static T[] Shuffle<T>(T[] array, int seed = -1)
		{
			T val = default;
			global::System.Random random = new global::System.Random(seed);
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				int num3 = num;
				long num4 = 0L;
				while (true)
				{
					double num5 = random.NextDouble();
					int num6 = array.Length;
					int num7 = num2;
					int num8;
					if (num5 * (double)num3 == double.PositiveInfinity)
					{
						num8 = int.MinValue;
					}
					else
					{
						double num9 = num5 * (double)num3;
						num8 = ((num9 == num9) ? ((!(num9 < 2147483648.0)) ? int.MaxValue : ((num9 > -2147483648.0) ? ((int)num9) : int.MinValue)) : 0);
					}
					if ((uint)(num7 + num8) >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num10 = num2;
					int num11;
					if (num5 * (double)num3 == double.PositiveInfinity)
					{
						num11 = int.MinValue;
					}
					else
					{
						double num12 = num5 * (double)num3;
						num11 = ((num12 == num12) ? ((!(num12 < 2147483648.0)) ? int.MaxValue : ((num12 > -2147483648.0) ? ((int)num12) : int.MinValue)) : 0);
					}
					val = array[num10 + num11];
					if ((uint)num4 >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					T val2 = array[(nint)num4];
					int num13 = num2;
					int num14;
					if (num5 * (double)num3 == double.PositiveInfinity)
					{
						num14 = int.MinValue;
					}
					else
					{
						double num15 = num5 * (double)num3;
						num14 = ((num15 == num15) ? ((!(num15 < 2147483648.0)) ? int.MaxValue : ((num15 > -2147483648.0) ? ((int)num15) : int.MinValue)) : 0);
					}
					array[num13 + num14] = val2;
					int num16 = array.Length;
					int num17 = num2;
					int num18;
					if (num5 * (double)num3 == double.PositiveInfinity)
					{
						num18 = int.MinValue;
					}
					else
					{
						double num19 = num5 * (double)num3;
						num18 = ((num19 == num19) ? ((!(num19 < 2147483648.0)) ? int.MaxValue : ((num19 > -2147483648.0) ? ((int)num19) : int.MinValue)) : 0);
					}
					if ((uint)(num17 + num18) >= (uint)num16)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num4 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num4] = val;
					if ((uint)num4 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num == num4 + 1L)
					{
						break;
					}
					num2++;
					num3 += -1;
					num4++;
				}
				return array;
			}
			return array;
		}

		public static int WeightedPick(int[] array, int seed = -1)
		{
			int num = array.Length;
			double num7;
			if ((long)((ulong)(uint)num << 32) >= 1L)
			{
				long num2 = (uint)num;
				long num3 = 0L;
				long num4 = num;
				int num5 = 0;
				int num6;
				while (true)
				{
					if (num2 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num6 = array[(nint)num3];
					if (num4 + -1L == 0L)
					{
						break;
					}
					num2 += -1L;
					num3++;
					num4 += -1L;
					num5 = num6 + num5;
				}
				num7 = num6 + num5;
			}
			else
			{
				num7 = 0.0;
			}
			double num8 = new global::System.Random(seed).NextDouble();
			int num9 = array.Length;
			int num12;
			if (num9 >= 1)
			{
				int num10;
				if (num8 * num7 == double.PositiveInfinity)
				{
					num10 = int.MinValue;
				}
				else
				{
					double num11 = num8 * num7;
					num10 = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
				}
				num12 = 0;
				int num13 = num10;
				long num14 = 0L;
				while (true)
				{
					int num15 = array[(nint)num14];
					if (num13 < num15)
					{
						break;
					}
					if (num12 + 1 < num9)
					{
						num14++;
						num13 -= num15;
						num12++;
						continue;
					}
					num12 = 0;
					break;
				}
			}
			else
			{
				num12 = 0;
			}
			return num12;
		}

		public static int WeightedPick(global::System.Collections.Generic.ICollection<int> collection, int seed = -1)
		{
			int num;
			using (global::System.Collections.Generic.IEnumerator<int> enumerator = collection.GetEnumerator())
			{
				num = 0;
				num = 0;
				while (enumerator.MoveNext())
				{
					num = enumerator.Current + num;
				}
			}
			double num2 = new global::System.Random(seed).NextDouble();
			int num3;
			using (global::System.Collections.Generic.IEnumerator<int> enumerator2 = collection.GetEnumerator())
			{
				num3 = 0;
				if (enumerator2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num4;
				if (num2 * (double)num == double.PositiveInfinity)
				{
					num4 = int.MinValue;
				}
				else
				{
					double num5 = num2 * (double)num;
					num4 = ((num5 == num5) ? ((!(num5 < 2147483648.0)) ? int.MaxValue : ((num5 > -2147483648.0) ? ((int)num5) : int.MinValue)) : 0);
				}
				num3 = 0;
				int num6 = num4;
				while (enumerator2.MoveNext())
				{
					int current = enumerator2.Current;
					if (num6 <= current)
					{
						break;
					}
					num6 -= current;
					num3++;
				}
			}
			return num3;
		}
	}
}
