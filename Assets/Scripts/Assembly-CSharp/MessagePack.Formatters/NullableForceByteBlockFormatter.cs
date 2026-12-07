namespace MessagePack.Formatters
{
	public sealed class NullableForceByteBlockFormatter : IMessagePackFormatter<byte?>, IMessagePackFormatter
	{
		public static readonly NullableForceByteBlockFormatter Instance = new NullableForceByteBlockFormatter();

		private NullableForceByteBlockFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, byte? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteByteForceByteBlock(ref bytes, offset, ((byte?)value).Value);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public byte? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			byte? result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = null;
			}
			else
			{
				byte value = global::MessagePack.MessagePackBinary.ReadByte(bytes, offset, out readSize);
				result = null;
				result = value;
			}
			return result;
		}
	}
}
