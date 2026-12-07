using System.Collections;

namespace MessagePack.Formatters
{
	public sealed class BitArrayFormatter : IMessagePackFormatter<global::System.Collections.BitArray>, IMessagePackFormatter
	{
		public static readonly IMessagePackFormatter<global::System.Collections.BitArray> Instance = new BitArrayFormatter();

		private BitArrayFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, global::System.Collections.BitArray value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				int length = value.Length;
				int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, length);
				if (length >= 1)
				{
					int num2 = 0;
					int num3 = num + offset;
					int num4;
					while (true)
					{
						num4 = global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num3, value.Get(num2));
						if (length == num2 + 1)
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

		public global::System.Collections.BitArray Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			int num;
			global::System.Collections.BitArray bitArray;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				num = 1;
				bitArray = null;
			}
			else
			{
				int num2 = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num3 = readSize;
				bitArray = new global::System.Collections.BitArray(num2);
				if (num2 >= 1)
				{
					int num4 = num3 + offset;
					int num5 = 0;
					int num6;
					while (true)
					{
						bitArray[num5] = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
						num6 = readSize;
						if (num2 == num5 + 1)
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
			return bitArray;
		}
	}
}
