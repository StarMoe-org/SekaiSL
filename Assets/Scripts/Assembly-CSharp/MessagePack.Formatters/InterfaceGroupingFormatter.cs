using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace MessagePack.Formatters
{
	public sealed class InterfaceGroupingFormatter<TKey, TElement> : IMessagePackFormatter<global::System.Linq.IGrouping<TKey, TElement>>, IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::System.Linq.IGrouping<TKey, TElement> value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, 2);
			int num2 = formatterResolver.GetFormatterWithVerify<TKey>().Serialize(ref bytes, num + offset, value.Key, formatterResolver);
			return num2 + num + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.IEnumerable<TElement>>().Serialize(ref bytes, num2 + (num + offset), value, formatterResolver);
		}

		public global::System.Linq.IGrouping<TKey, TElement> Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				return null;
			}
			if (global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize) == 2)
			{
				int num = readSize;
				TKey key = formatterResolver.GetFormatterWithVerify<TKey>().Deserialize(bytes, num + offset, formatterResolver, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.IEnumerable<TElement> elements = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.IEnumerable<TElement>>().Deserialize(bytes, num2 + (num + offset), formatterResolver, out readSize);
				readSize = num2 + num + readSize;
				return new Grouping<TKey, TElement>(key, elements);
			}
			throw new global::System.InvalidOperationException("Invalid Grouping format.");
		}
	}
}
