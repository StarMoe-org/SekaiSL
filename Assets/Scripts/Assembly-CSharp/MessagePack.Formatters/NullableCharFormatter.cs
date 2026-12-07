namespace MessagePack.Formatters
{
	public sealed class NullableCharFormatter : IMessagePackFormatter<char?>, IMessagePackFormatter
	{
		public static readonly NullableCharFormatter Instance = new NullableCharFormatter();

		private NullableCharFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, char? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteChar(ref bytes, offset, ((char?)value).Value);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public char? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			char? result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = null;
			}
			else
			{
				char value = global::MessagePack.MessagePackBinary.ReadChar(bytes, offset, out readSize);
				result = null;
				result = value;
			}
			return result;
		}
	}
}
