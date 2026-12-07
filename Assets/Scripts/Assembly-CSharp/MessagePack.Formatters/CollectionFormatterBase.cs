using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	public abstract class CollectionFormatterBase<TElement, TIntermediate, TEnumerator, TCollection> : IMessagePackFormatter<TCollection>, IMessagePackFormatter where TEnumerator : global::System.Collections.Generic.IEnumerator<TElement> where TCollection : global::System.Collections.Generic.IEnumerable<TElement>
	{
		public int Serialize(ref byte[] bytes, int offset, TCollection value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			TElement val = default;
			TEnumerator val2 = default;
			val2 = default;
			if (value != null)
			{
				TElement[] array = value as TElement[];
				IMessagePackFormatter<TElement> formatterWithVerify = formatterResolver.GetFormatterWithVerify<TElement>();
				if (array != null)
				{
					int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, array.Length);
					int num2 = array.Length;
					if (num2 >= 1)
					{
						long num3 = 0L;
						uint num4 = (uint)num2;
						int num5 = num + offset;
						int num6;
						while (true)
						{
							if ((uint)num3 >= num4)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							num6 = formatterWithVerify.Serialize(ref bytes, num5, array[(nint)num3], formatterResolver);
							int num7 = array.Length;
							if (num3 + 1L >= num7)
							{
								break;
							}
							num3++;
							num4 = (uint)num7;
							num5 = num6 + num5;
						}
						return num6 + num5 - offset;
					}
					return num + offset - offset;
				}
				int? count = GetCount(value);
				if (count.HasValue)
				{
					int num8 = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, count.Value);
					val2 = GetSourceEnumerator(value);
					int num9 = num8 + offset;
					int num10 = default;
					global::System.Exception ex2;
					while (true)
					{
						int num11;
						try
						{
							num10 = num9;
							if (val2.MoveNext())
							{
								num10 = num9;
								val = val2.Current;
								num10 = num8 + offset;
								num10 = num9;
								num11 = formatterWithVerify.Serialize(ref bytes, num9, val, formatterResolver);
								goto IL_0367;
							}
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							break;
						}
						ex2 = null;
						num10 = num9;
						break;
						IL_0367:
						num9 = num11 + num9;
					}
					val2.Dispose();
					if (ex2 == null)
					{
						return num10 - offset;
					}
					throw ex2;
				}
				val2 = GetSourceEnumerator(value);
				int num12 = offset + 3;
				int num13 = 0;
				int num14 = 0;
				int count2;
				int num15;
				int count3;
				try
				{
					while (true)
					{
						count2 = num13;
						num15 = num12;
						count3 = num14;
						if (!val2.MoveNext())
						{
							break;
						}
						count2 = num13 + 1;
						num15 = num12;
						count3 = num14;
						val = val2.Current;
						count2 = num13 + 1;
						num15 = offset + 3;
						count3 = 0;
						count2 = num13 + 1;
						num15 = num12;
						count3 = num14;
						int num16 = formatterWithVerify.Serialize(ref bytes, num12, val, formatterResolver);
						num12 = num16 + num12;
						num13++;
						num14 = num16 + num14;
					}
					count2 = num13;
					num15 = num12;
					count3 = num14;
				}
				finally
				{
					val2.Dispose();
				}
				int arrayHeaderLength = global::MessagePack.MessagePackBinary.GetArrayHeaderLength(count2);
				switch (arrayHeaderLength)
				{
				default:
				{
					int num17 = 2;
					global::MessagePack.MessagePackBinary.EnsureCapacity(ref bytes, num15 + num17, arrayHeaderLength);
					byte[] array2 = bytes;
					global::System.Buffer.BlockCopy(array2, offset + 3, array2, arrayHeaderLength + offset, count3);
					num15 += num17;
					break;
				}
				case 1:
				{
					int num17 = -2;
					global::MessagePack.MessagePackBinary.EnsureCapacity(ref bytes, num15 + num17, arrayHeaderLength);
					byte[] array2 = bytes;
					global::System.Buffer.BlockCopy(array2, offset + 3, array2, arrayHeaderLength + offset, count3);
					num15 += num17;
					break;
				}
				case 3:
					break;
				}
				int num18 = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, count2);
				return num15 - offset;
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public TCollection Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			TCollection val = default;
			TIntermediate val2 = default;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				return default;
			}
			IMessagePackFormatter<TElement> formatterWithVerify = formatterResolver.GetFormatterWithVerify<TElement>();
			int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
			int num2 = readSize;
			val2 = Create(num);
			if (num >= 1)
			{
				int num3 = num2 + offset;
				int num4 = 0;
				int num5;
				while (true)
				{
					Add(val2, num4, formatterWithVerify.Deserialize(bytes, num3, formatterResolver, out readSize));
					num5 = readSize;
					if (num4 + 1 == num)
					{
						break;
					}
					num3 = num5 + num3;
					num4++;
				}
				readSize = num5 + num3 - offset;
				return Complete(val2);
			}
			readSize = num2 + offset - offset;
			return Complete(val2);
		}

		protected virtual int? GetCount(TCollection sequence)
		{
			int? num;
			if (sequence is global::System.Collections.Generic.ICollection<TElement> { Count: var count })
			{
				num = null;
				num = count;
			}
			else
			{
				num = null;
			}
			return num;
		}

		protected abstract TEnumerator GetSourceEnumerator(TCollection source);

		protected abstract TIntermediate Create(int count);

		protected abstract void Add(TIntermediate collection, int index, TElement value);

		protected abstract TCollection Complete(TIntermediate intermediateCollection);
	}
	public abstract class CollectionFormatterBase<TElement, TIntermediate, TCollection> : CollectionFormatterBase<TElement, TIntermediate, global::System.Collections.Generic.IEnumerator<TElement>, TCollection> where TCollection : global::System.Collections.Generic.IEnumerable<TElement>
	{
		protected override global::System.Collections.Generic.IEnumerator<TElement> GetSourceEnumerator(TCollection source)
		{
			return source.GetEnumerator();
		}
	}
	public abstract class CollectionFormatterBase<TElement, TCollection> : CollectionFormatterBase<TElement, TCollection, TCollection> where TCollection : global::System.Collections.Generic.IEnumerable<TElement>
	{
		protected sealed override TCollection Complete(TCollection intermediateCollection)
		{
			return intermediateCollection;
		}
	}
}
