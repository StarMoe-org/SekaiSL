namespace MessagePack.Formatters
{
	public sealed class ForceUInt16BlockArrayFormatter : IMessagePackFormatter<ushort[]>, IMessagePackFormatter
	{
		public static readonly ForceUInt16BlockArrayFormatter Instance = new ForceUInt16BlockArrayFormatter();

		private ForceUInt16BlockArrayFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, ushort[] value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, value.Length);
				if (value.Length >= 1)
				{
					long num2 = 0L;
					int num3 = num + offset;
					int num4;
					while (true)
					{
						num4 = global::MessagePack.MessagePackBinary.WriteUInt16ForceUInt16Block(ref bytes, num3, value[(nint)num2]);
						if (num2 + 1L >= value.Length)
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

		public ushort[] Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			int num;
			ushort[] array;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				num = 1;
				array = null;
			}
			else
			{
				int num2 = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num3 = readSize;
				array = new ushort[num2];
				if (array.Length >= 1)
				{
					int num4 = num3 + offset;
					long num5 = 0L;
					int num8;
					while (true)
					{
						ushort num6 = global::MessagePack.MessagePackBinary.ReadUInt16(bytes, num4, out readSize);
						int num7 = array.Length;
						array[(nint)num5] = num6;
						num8 = readSize;
						if (num5 + 1L >= num7)
						{
							break;
						}
						num4 = num8 + num4;
						num5++;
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
