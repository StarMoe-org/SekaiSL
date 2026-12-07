using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	public abstract class DictionaryFormatterBase<TKey, TValue, TIntermediate, TDictionary> : IMessagePackFormatter<TDictionary>, IMessagePackFormatter where TDictionary : global::System.Collections.Generic.IDictionary<TKey, TValue>
	{
		public int Serialize(ref byte[] bytes, int offset, TDictionary value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				IMessagePackFormatter<TKey> formatterWithVerify = formatterResolver.GetFormatterWithVerify<TKey>();
				IMessagePackFormatter<TValue> formatterWithVerify2 = formatterResolver.GetFormatterWithVerify<TValue>();
				int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, value.Count);
				global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<TKey, TValue>> enumerator = value.GetEnumerator();
				int num2;
				try
				{
					num2 = num + offset;
					int num3 = num + offset;
					while (true)
					{
						num2 = num3;
						if (!enumerator.MoveNext())
						{
							break;
						}
						num2 = num3;
						global::System.Collections.Generic.KeyValuePair<TKey, TValue> current = enumerator.Current;
						num2 = num + offset;
						if (formatterWithVerify == null)
						{
							throw new global::System.NullReferenceException();
						}
						num2 = num3;
						int num4 = formatterWithVerify.Serialize(ref bytes, num3, current.Key, formatterResolver);
						num2 = num4 + num3;
						num2 = num4 + num3;
						num3 = formatterWithVerify2.Serialize(ref bytes, num4 + num3, current.Value, formatterResolver) + (num4 + num3);
					}
					num2 = num3;
				}
				finally
				{
					enumerator.Dispose();
				}
				return num2 - offset;
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public TDictionary Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				return default;
			}
			IMessagePackFormatter<TKey> formatterWithVerify = formatterResolver.GetFormatterWithVerify<TKey>();
			IMessagePackFormatter<TValue> formatterWithVerify2 = formatterResolver.GetFormatterWithVerify<TValue>();
			int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
			int num2 = readSize;
			TIntermediate val = Create(num);
			if (num >= 1)
			{
				int num3 = num2 + offset;
				int num4 = 0;
				int num5;
				int num6;
				while (true)
				{
					TKey key = formatterWithVerify.Deserialize(bytes, num3, formatterResolver, out readSize);
					num5 = readSize;
					TValue value = formatterWithVerify2.Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
					num6 = readSize;
					Add(val, num4, key, value);
					if (num4 + 1 == num)
					{
						break;
					}
					num3 = num6 + (num5 + num3);
					num4++;
				}
				readSize = num6 + (num5 + num3) - offset;
				return Complete(val);
			}
			readSize = num2 + offset - offset;
			return Complete(val);
		}

		protected abstract TIntermediate Create(int count);

		protected abstract void Add(TIntermediate collection, int index, TKey key, TValue value);

		protected abstract TDictionary Complete(TIntermediate intermediateCollection);
	}
}
