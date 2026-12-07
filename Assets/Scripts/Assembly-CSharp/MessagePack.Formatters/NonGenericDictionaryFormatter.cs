using System;
using System.Collections;

namespace MessagePack.Formatters
{
	public sealed class NonGenericDictionaryFormatter<T> : IMessagePackFormatter<T>, IMessagePackFormatter where T : class, global::System.Collections.IDictionary, new()
	{
		public int Serialize(ref byte[] bytes, int offset, T value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Collections.IDictionaryEnumerator enumerator;
			int num2 = default;
			global::System.Exception ex2;
			if (value != null)
			{
				IMessagePackFormatter<object> formatterWithVerify = formatterResolver.GetFormatterWithVerify<object>();
				int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, value.Count);
				enumerator = value.GetEnumerator();
				int num3;
				try
				{
					num2 = num + offset;
					num3 = num + offset;
					while (true)
					{
						num2 = num3;
						if (!enumerator.MoveNext())
						{
							break;
						}
						num2 = num3;
						object current = enumerator.Current;
						num2 = num3;
						if (current == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::System.Collections.DictionaryEntry reference = (global::System.Collections.DictionaryEntry)current;
						num2 = num3;
						num2 = num + offset;
						if (formatterWithVerify == null)
						{
							throw new global::System.NullReferenceException();
						}
						object key = reference.Key;
						object value2 = reference.Value;
						num2 = num3;
						int num4 = formatterWithVerify.Serialize(ref bytes, num3, key, formatterResolver);
						num2 = num4 + num3;
						num3 = formatterWithVerify.Serialize(ref bytes, num4 + num3, value2, formatterResolver) + (num4 + num3);
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					goto IL_01e3;
				}
				ex2 = null;
				num2 = num3;
			}
			else
			{
				int num5 = global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
				return 1;
			}
			IL_01e3:
			if (enumerator is global::System.IDisposable disposable)
			{
				disposable.Dispose();
			}
			if (ex2 == null)
			{
				return num2 - offset;
			}
			throw ex2;
		}

		public T Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			int num;
			T result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				num = 1;
				result = null;
			}
			else
			{
				IMessagePackFormatter<object> formatterWithVerify = formatterResolver.GetFormatterWithVerify<object>();
				int num2 = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num3 = readSize;
				result = new T();
				if (num2 >= 1)
				{
					int num4 = num3 + offset;
					int num5 = 0;
					int num6;
					int num7;
					while (true)
					{
						object key = formatterWithVerify.Deserialize(bytes, num4, formatterResolver, out readSize);
						num6 = readSize;
						object value = formatterWithVerify.Deserialize(bytes, num6 + num4, formatterResolver, out readSize);
						num7 = readSize;
						result.Add(key, value);
						if (num5 + 1 == num2)
						{
							break;
						}
						num4 = num7 + (num6 + num4);
						num5++;
					}
					num = num7 + (num6 + num4) - offset;
				}
				else
				{
					num = num3 + offset - offset;
				}
			}
			readSize = num;
			return result;
		}
	}
}
