using System;

namespace MessagePack.Formatters
{
	public sealed class ForceSByteBlockArrayFormatter : IMessagePackFormatter<sbyte[]>, IMessagePackFormatter
	{
		public static readonly ForceSByteBlockArrayFormatter Instance = new ForceSByteBlockArrayFormatter();

		private ForceSByteBlockArrayFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, sbyte[] value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, value.Length);
				int num2 = value.Length;
				if (num2 >= 1)
				{
					long num3 = 0L;
					uint num4 = (uint)num2;
					int num5 = -32;
					int num6 = num + offset;
					int num7;
					while (true)
					{
						if ((uint)num3 >= num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num7 = global::MessagePack.MessagePackBinary.WriteSByteForceSByteBlock(ref bytes, num6, value[(nint)(num5 + 32L)]);
						int num8 = value.Length;
						if (num3 + 1L >= num8)
						{
							break;
						}
						num3++;
						num4 = (uint)num8;
						num5++;
						num6 = num7 + num6;
					}
					return num7 + num6 - offset;
				}
				return num + offset - offset;
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public sbyte[] Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			int num;
			sbyte[] array;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				num = 1;
				array = null;
			}
			else
			{
				int num2 = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num3 = readSize;
				array = new sbyte[num2];
				if (array.Length >= 1)
				{
					int num4 = num3 + offset;
					long num5 = 0L;
					int num6 = -32;
					int num8;
					while (true)
					{
						sbyte b = global::MessagePack.MessagePackBinary.ReadSByte(bytes, num4, out readSize);
						int num7 = array.Length;
						if ((uint)num5 >= (uint)num7)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[(nint)(num6 + 32L)] = b;
						num8 = readSize;
						if (num5 + 1L >= num7)
						{
							break;
						}
						num4 = num8 + num4;
						num5++;
						num6++;
					}
					num = num8 + num4 - offset;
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
