namespace MessagePack.Formatters
{
	public sealed class NullableStringArrayFormatter : IMessagePackFormatter<string[]>, IMessagePackFormatter
	{
		public static readonly NullableStringArrayFormatter Instance = new NullableStringArrayFormatter();

		private NullableStringArrayFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, string[] value, global::MessagePack.IFormatterResolver typeResolver)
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
						num4 = global::MessagePack.MessagePackBinary.WriteString(ref bytes, num3, value[(nint)num2]);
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

		public string[] Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver typeResolver, out int readSize)
		{
			int num;
			string[] array;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				num = 1;
				array = null;
			}
			else
			{
				int num2 = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num3 = readSize;
				array = new string[num2];
				if (array.Length >= 1)
				{
					int num4 = num3 + offset;
					long num5 = 0L;
					int num7;
					while (true)
					{
						array[(nint)num5] = global::MessagePack.MessagePackBinary.ReadString(bytes, num4, out readSize);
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
