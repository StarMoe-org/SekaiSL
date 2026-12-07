using System;
using System.Threading;

namespace MessagePack.Internal
{
	internal class ThreadsafeTypeKeyHashTable<TValue>
	{
		private class Entry
		{
			public global::System.Type Key;

			public TValue Value;

			public int Hash;

			public Entry Next;

			public override string ToString()
			{
				return Key?.ToString() + "(" + Count() + ")";
			}

			private int Count()
			{
				if (Next != null)
				{
					Entry entry = this;
					int num = 1;
					while (true)
					{
						entry = entry.Next;
						if (entry.Next == null)
						{
							break;
						}
						num++;
					}
					return num + 1;
				}
				return 1;
			}
		}

		private Entry[] buckets;

		private int size;

		private readonly object writerLock = new object();

		private readonly float loadFactor;

		public ThreadsafeTypeKeyHashTable(int capacity = 4, float loadFactor = 0.75f)
		{
			buckets = new Entry[CalculateCapacity(capacity, loadFactor)];
			this.loadFactor = loadFactor;
		}

		public bool TryAdd(global::System.Type key, TValue value)
		{
			return TryAdd(key, (global::System.Type _) => value);
		}

		public bool TryAdd(global::System.Type key, global::System.Func<global::System.Type, TValue> valueFactory)
		{
			TValue resultingValue = default;
			return TryAddInternal(key, valueFactory, out resultingValue);
		}

		private bool TryAddInternal(global::System.Type key, global::System.Func<global::System.Type, TValue> valueFactory, out TValue resultingValue)
		{
			object obj = writerLock;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(obj, ref lockTaken);
				int num = CalculateCapacity(collectionSize: size + 1, loadFactor: loadFactor);
				Entry[] array = buckets;
				if (num > array.Length)
				{
					Entry[] value = new Entry[num];
					Entry[] array2 = buckets;
					for (long num2 = 0L; num2 < array2.Length; num2++)
					{
						Entry entry = array2[(nint)num2];
						if (entry != null)
						{
							do
							{
								Entry entry2 = new Entry();
								global::System.Type key2 = entry.Key;
								entry2.Key = key2;
								TValue value2 = entry.Value;
								entry2.Value = value2;
								int hash = entry.Hash;
								entry2.Hash = hash;
								bool flag = AddToBuckets(value, key, entry2, null, out resultingValue);
								entry = entry.Next;
							}
							while (entry != null);
							array2 = buckets;
						}
					}
					bool flag2 = AddToBuckets(value, key, null, valueFactory, out resultingValue);
					VolatileWrite(ref buckets, value);
					if (!flag2)
					{
						return false;
					}
				}
				else if (!AddToBuckets(array, key, null, valueFactory, out resultingValue))
				{
					return false;
				}
				size++;
				return true;
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(obj);
				}
			}
		}

		private bool AddToBuckets(Entry[] buckets, global::System.Type newKey, Entry newEntryOrNull, global::System.Func<global::System.Type, TValue> valueFactory, out TValue resultingValue)
		{
			int num = newEntryOrNull?.Hash ?? newKey.GetHashCode();
			int num2 = buckets.Length;
			if (num2 == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			Entry entry = buckets[(num2 + -1) & num];
			if (entry != null)
			{
				while (!(entry.Key == newKey))
				{
					if (entry.Next != null)
					{
						entry = entry.Next;
						continue;
					}
					if (newEntryOrNull != null)
					{
						resultingValue = newEntryOrNull.Value;
						VolatileWrite(ref entry.Next, newEntryOrNull);
						return true;
					}
					if (valueFactory == null)
					{
						throw new global::System.NullReferenceException();
					}
					resultingValue = valueFactory(newKey);
					Entry entry2 = new Entry();
					entry2.Key = newKey;
					TValue value = resultingValue;
					entry2.Value = value;
					entry2.Hash = num;
					VolatileWrite(ref entry.Next, entry2);
					return true;
				}
				resultingValue = entry.Value;
				return false;
			}
			Entry entry3;
			Entry referenceHolder = default;
			ref Entry reference = ref referenceHolder;
			Entry locationHolder = default;
			ref Entry location = ref locationHolder;
			if (newEntryOrNull != null)
			{
				resultingValue = newEntryOrNull.Value;
				int num3 = buckets.Length;
				if (num3 == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				reference = ref buckets[(num3 + -1) & num];
				entry3 = newEntryOrNull;
				location = ref reference;
			}
			else
			{
				if (valueFactory == null)
				{
					throw new global::System.NullReferenceException();
				}
				resultingValue = valueFactory(newKey);
				entry3 = new Entry();
				entry3.Key = newKey;
				TValue value = resultingValue;
				entry3.Value = value;
				entry3.Hash = num;
				int num4 = buckets.Length;
				if (num4 == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				location = ref buckets[(num4 + -1) & num];
			}
			VolatileWrite(ref location, entry3);
			return true;
		}

		public bool TryGetValue(global::System.Type key, out TValue value)
		{
			Entry[] array = buckets;
			int hashCode = key.GetHashCode();
			int num = array.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			Entry entry = array[(num + -1) & hashCode];
			if (entry != null)
			{
				while (!(entry.Key == key))
				{
					entry = entry.Next;
					if (entry != null)
					{
						continue;
					}
					value = default;
					return false;
				}
				value = entry.Value;
				return true;
			}
			value = default;
			return false;
		}

		public TValue GetOrAdd(global::System.Type key, global::System.Func<global::System.Type, TValue> valueFactory)
		{
			TValue value = default;
			if (!TryGetValue(key, out value))
			{
				bool flag = TryAddInternal(key, valueFactory, out value);
			}
			return value;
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

		private static void VolatileWrite(ref Entry location, Entry value)
		{
			global::System.Threading.Volatile.Write(ref location, value);
		}

		private static void VolatileWrite(ref Entry[] location, Entry[] value)
		{
			global::System.Threading.Thread.MemoryBarrier();
			location = value;
		}
	}
}
