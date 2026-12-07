using System;

namespace MessagePack.Formatters
{
	public sealed class ArraySegmentFormatter<T> : IMessagePackFormatter<global::System.ArraySegment<T>>, IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::System.ArraySegment<T> value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			T val = default;
			global::System.ArraySegment<T> arraySegment = value;
			if (arraySegment.Array != null)
			{
				IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
				int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, arraySegment.Count);
				T[] array = arraySegment.Array;
				int num2 = 0;
				int num3 = num + offset;
				while (num2 < arraySegment.Count)
				{
					int offset2 = arraySegment.Offset;
					int num4 = array.Length;
					int num5 = formatterWithVerify.Serialize(ref bytes, num3, array[offset2 + num2], formatterResolver);
					num2++;
					num3 = num5 + num3;
				}
				return num3 - offset;
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::System.ArraySegment<T> Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::System.ArraySegment<T> result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = default;
			}
			else
			{
				T[] array = formatterResolver.GetFormatterWithVerify<T[]>().Deserialize(bytes, offset, formatterResolver, out readSize);
				int count = array.Length;
				result = default;
				result = new global::System.ArraySegment<T>(array, 0, count);
			}
			return result;
		}
	}
}
