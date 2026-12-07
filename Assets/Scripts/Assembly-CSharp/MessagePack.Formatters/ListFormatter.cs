using System.Collections.Generic;

namespace MessagePack.Formatters
{
	public sealed class ListFormatter<T> : IMessagePackFormatter<global::System.Collections.Generic.List<T>>, IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::System.Collections.Generic.List<T> value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
				int count = value.Count;
				int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, count);
				if (count >= 1)
				{
					int num2 = 0;
					int num3 = num + offset;
					int num4;
					while (true)
					{
						num4 = formatterWithVerify.Serialize(ref bytes, num3, value[num2], formatterResolver);
						if (num2 + 1 == count)
						{
							break;
						}
						num2++;
						num3 = num4 + num3;
					}
					return num4 + num3 - offset;
				}
				return num + offset - offset;
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::System.Collections.Generic.List<T> Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			int num;
			global::System.Collections.Generic.List<T> list;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				num = 1;
				list = null;
			}
			else
			{
				IMessagePackFormatter<T> formatterWithVerify = formatterResolver.GetFormatterWithVerify<T>();
				int num2 = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num3 = readSize;
				list = new global::System.Collections.Generic.List<T>(num2);
				if (num2 >= 1)
				{
					int num4 = num3 + offset;
					int num5 = 0;
					int num6;
					while (true)
					{
						list.Add(formatterWithVerify.Deserialize(bytes, num4, formatterResolver, out readSize));
						num6 = readSize;
						if (num5 + 1 == num2)
						{
							break;
						}
						num4 = num6 + num4;
						num5++;
					}
					num = num6 + num4 - offset;
				}
				else
				{
					num = num3 + offset - offset;
				}
			}
			readSize = num;
			return list;
		}
	}
}
