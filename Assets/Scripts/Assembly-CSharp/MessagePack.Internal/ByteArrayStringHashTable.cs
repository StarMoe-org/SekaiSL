using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace MessagePack.Internal
{
	public class ByteArrayStringHashTable : global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, int>>, global::System.Collections.IEnumerable
	{
		internal struct Entry
		{
			public byte[] Key;

			public int Value;

			public override string ToString()
			{
				return "(" + global::System.Text.Encoding.UTF8.GetString(Key) + ", " + Value + ")";
			}
		}

		private readonly Entry[][] buckets;

		private readonly ulong indexFor;

		public ByteArrayStringHashTable(int capacity)
			: this(capacity, 0.42f)
		{
		}

		public ByteArrayStringHashTable(int capacity, float loadFactor)
		{
			int num = 1;
			long num2 = 1L;
			while (true)
			{
				int num3 = num;
				int num4;
				if ((float)capacity / loadFactor == float.PositiveInfinity)
				{
					num4 = int.MinValue;
				}
				else
				{
					float num5 = (float)capacity / loadFactor;
					num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
				if (num3 >= num4)
				{
					break;
				}
				num = (int)(num2 & 0x7FFFFFFFL) << 1;
				num2 = (num2 & 0x7FFFFFFFL) << 1;
			}
			buckets = new Entry[(num <= 8) ? 8 : num][];
			indexFor = (ulong)(buckets.Length + -1L);
		}

		public void Add(string key, int value)
		{
			if (TryAddInternal(global::System.Text.Encoding.UTF8.GetBytes(key), value))
			{
				return;
			}
			throw new global::System.ArgumentException("Key was already exists. Key:" + key);
		}

		public void Add(byte[] key, int value)
		{
			if (TryAddInternal(key, value))
			{
				return;
			}
			throw new global::System.ArgumentException("Key was already exists. Key:" + key);
		}

		private bool TryAddInternal(byte[] key, int value)
		{
			ulong num = ByteArrayGetHashCode(key, 0, key.Length);
			ulong num2 = indexFor;
			if ((long)(num2 & num) >= 0L)
			{
				long num3 = (long)(num2 & 0x1FFFFFFFFFFFFFFFL & (num & 0x1FFFFFFFFFFFFFFFL) & 0x1FFFFFFFFFFFFFFFL);
				Entry[][] array = buckets;
				if ((uint)((int)(num2 & 0xFFFFFFFFL) & (int)(num & 0xFFFFFFFFL)) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				Entry[] array2 = array[(nint)num3];
				if (array2 != null)
				{
					int num4 = array2.Length;
					uint num5;
					if (num4 < 1)
					{
						num5 = (uint)num4;
					}
					else
					{
						long num6 = 0L;
						int num7;
						while (true)
						{
							if (!ByteArrayComparer.Equals(ys: array2[(nint)num6].Key, xs: key, xsOffset: 0, xsCount: key.Length))
							{
								num7 = array2.Length;
								if (num6 + 1L >= num7)
								{
									break;
								}
								num6++;
								continue;
							}
							return false;
						}
						num5 = (uint)num7;
					}
					Entry[] array3 = new Entry[num5 + 1];
					global::System.Array.Copy(array2, array3, array2.Length);
					int num8 = array3.Length;
					if (num8 == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array3[num8 + -1] = new Entry
					{
						Key = key,
						Value = value
					};
					ulong num9 = indexFor;
					if ((long)(num9 & num) < 0L)
					{
						throw new global::System.OverflowException();
					}
					Entry[][] array4 = buckets;
					if ((uint)((int)(num9 & 0xFFFFFFFFL) & (int)(num & 0xFFFFFFFFL)) >= (uint)array4.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array4[(nuint)(num9 & 0x1FFFFFFFFFFFFFFFL & (num & 0x1FFFFFFFFFFFFFFFL) & 0x1FFFFFFFFFFFFFFFL)] = array3;
					return true;
				}
				Entry[] array5 = new Entry[1]
				{
					new Entry
					{
						Key = key,
						Value = value
					}
				};
				if ((uint)((int)(num2 & 0xFFFFFFFFL) & (int)(num & 0xFFFFFFFFL)) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num3] = array5;
				return true;
			}
			throw new global::System.OverflowException();
		}

		public bool TryGetValue(global::System.ArraySegment<byte> key, out int value)
		{
			Entry[][] array = buckets;
			ulong num = ByteArrayGetHashCode(key.Array, key.Offset, key.Count);
			ulong num2 = indexFor;
			if ((long)(num2 & num) >= 0L)
			{
				if ((uint)((int)(num2 & 0xFFFFFFFFL) & (int)(num & 0xFFFFFFFFL)) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				Entry[] array2 = array[(nuint)(num2 & 0x1FFFFFFFFFFFFFFFL & (num & 0x1FFFFFFFFFFFFFFFL) & 0x1FFFFFFFFFFFFFFFL)];
				int num3;
				bool result;
				if (array2 != null)
				{
					byte[] key2 = array2[0].Key;
					num3 = array2[0].Value;
					if (ByteArrayComparer.Equals(key.Array, key.Offset, key.Count, key2))
					{
						result = true;
					}
					else
					{
						int num4 = array2.Length;
						if (num4 < 2)
						{
							num3 = 0;
							result = false;
						}
						else
						{
							long num5 = 1L;
							uint num6 = (uint)num4;
							long num7 = 0L;
							while (true)
							{
								if ((uint)num5 >= num6)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								byte[] key3 = array2[(nint)(num7 + 1L)].Key;
								num3 = array2[(nint)(num7 + 1L)].Value;
								if (!ByteArrayComparer.Equals(key.Array, key.Offset, key.Count, key3))
								{
									int num8 = array2.Length;
									if (num5 + 1L < num8)
									{
										num5++;
										num6 = (uint)num8;
										num7++;
										continue;
									}
									num3 = 0;
									result = false;
									break;
								}
								result = true;
								break;
							}
						}
					}
				}
				else
				{
					num3 = 0;
					result = false;
				}
				value = num3;
				return result;
			}
			throw new global::System.OverflowException();
		}

		private static ulong ByteArrayGetHashCode(byte[] x, int offset, int count)
		{
			if (x == null)
			{
				return 0uL;
			}
			if (count + offset > offset)
			{
				int num = x.Length;
				long num2 = 0L;
				long num3 = (long)(count + offset) - (long)offset;
				int num4 = -2128831035;
				byte b;
				while (true)
				{
					if ((uint)(count + -1) >= (uint)(((uint)num >= (uint)offset) ? (num - offset) : 0))
					{
						throw new global::System.IndexOutOfRangeException();
					}
					b = x[(nint)(offset + num2)];
					if (num3 == 1L)
					{
						break;
					}
					num2++;
					num3 += -1L;
					num4 = (num4 ^ b) * 16777619;
				}
				return (uint)((num4 ^ b) * 16777619);
			}
			return 2166136261uL;
		}

		private static int CalculateCapacity(int collectionSize, float loadFactor)
		{
			int num = 1;
			long num2 = 1L;
			while (true)
			{
				int num3 = num;
				int num4;
				if ((float)collectionSize / loadFactor == float.PositiveInfinity)
				{
					num4 = int.MinValue;
				}
				else
				{
					float num5 = (float)collectionSize / loadFactor;
					num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
				if (num3 >= num4)
				{
					break;
				}
				num = (int)(num2 & 0x7FFFFFFFL) << 1;
				num2 = (num2 & 0x7FFFFFFFL) << 1;
			}
			return (num <= 8) ? 8 : num;
		}

		public global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<string, int>> GetEnumerator()
		{
			Entry[][] array = buckets;
			int num = 0;
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				Entry[][] array2 = array;
				if (num2 >= array2.Length)
				{
					break;
				}
				Entry[] array3 = array2[(nint)num3];
				if (array3 != null)
				{
					Entry[] array4 = array3;
					int num4 = 0;
					int num5 = 0;
					long num6 = 0L;
					while (true)
					{
						Entry[] array5 = array4;
						if (num5 >= array5.Length)
						{
							break;
						}
						byte[] key = array5[(nint)num6].Key;
						yield return new global::System.Collections.Generic.KeyValuePair<string, int>(value: array5[(nint)num6].Value, key: global::System.Text.Encoding.UTF8.GetString(key));
						int num7 = num4;
						num4 = num7 + 1;
						num5 = num7 + 1;
						num6 = (uint)(num7 + 1);
					}
					num2 = num;
				}
				num = num2 + 1;
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}
}
