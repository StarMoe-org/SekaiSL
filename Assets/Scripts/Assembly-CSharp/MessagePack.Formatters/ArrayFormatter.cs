using System;

namespace MessagePack.Formatters
{
	public sealed class ArrayFormatter<T> : IMessagePackFormatter<T[]>, IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, T[] value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
				int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, value.Length);
				int num2 = value.Length;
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
						if (formatterWithVerify == null)
						{
							throw new global::System.NullReferenceException();
						}
						num6 = formatterWithVerify.Serialize(ref bytes, num5, value[(nint)num3], formatterResolver);
						int num7 = value.Length;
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
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public T[] Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			int num;
			T[] array;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				num = 1;
				array = null;
			}
			else
			{
				IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
				int num2 = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num3 = readSize;
				array = new T[num2];
				if (array.Length >= 1)
				{
					int num4 = num3 + offset;
					long num5 = 0L;
					int num7;
					while (true)
					{
						array[(nint)num5] = formatterWithVerify.Deserialize(bytes, num4, formatterResolver, out readSize);
						int num6 = array.Length;
						num7 = readSize;
						if (num5 + 1L >= num6)
						{
							break;
						}
						num4 = num7 + num4;
						num5++;
					}
					num = num7 + num4 - offset;
				}
				else
				{
					num = num3 + offset - offset;
				}
			}
			readSize = num;
			return array;
		}
	}
}
