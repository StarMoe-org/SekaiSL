using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	public sealed class KeyValuePairFormatter<TKey, TValue> : IMessagePackFormatter<global::System.Collections.Generic.KeyValuePair<TKey, TValue>>, IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::System.Collections.Generic.KeyValuePair<TKey, TValue> value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, 2);
			int num2 = formatterResolver.GetFormatterWithVerify<TKey>().Serialize(ref bytes, num + offset, value.Key, formatterResolver);
			return num2 + num + formatterResolver.GetFormatterWithVerify<TValue>().Serialize(ref bytes, num2 + (num + offset), value.Value, formatterResolver);
		}

		public global::System.Collections.Generic.KeyValuePair<TKey, TValue> Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			TValue val = default;
			if (global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize) == 2)
			{
				int num = readSize;
				TKey key = formatterResolver.GetFormatterWithVerify<TKey>().Deserialize(bytes, num + offset, formatterResolver, out readSize);
				int num2 = readSize;
				val = formatterResolver.GetFormatterWithVerify<TValue>().Deserialize(bytes, num2 + (num + offset), formatterResolver, out readSize);
				readSize = num2 + num + readSize;
				global::System.Collections.Generic.KeyValuePair<TKey, TValue> keyValuePair = default;
				return new global::System.Collections.Generic.KeyValuePair<TKey, TValue>(key, val);
			}
			throw new global::System.InvalidOperationException("Invalid KeyValuePair format.");
		}
	}
}
