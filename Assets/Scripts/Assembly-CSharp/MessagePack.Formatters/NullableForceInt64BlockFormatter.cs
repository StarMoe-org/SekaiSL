namespace MessagePack.Formatters
{
	public sealed class NullableForceInt64BlockFormatter : IMessagePackFormatter<long?>, IMessagePackFormatter
	{
		public static readonly NullableForceInt64BlockFormatter Instance = new NullableForceInt64BlockFormatter();

		private NullableForceInt64BlockFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, long? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteInt64ForceInt64Block(ref bytes, offset, ((long?)value).Value);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public long? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			long? result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = null;
			}
			else
			{
				long value = global::MessagePack.MessagePackBinary.ReadInt64(bytes, offset, out readSize);
				result = null;
				result = value;
			}
			return result;
		}
	}
}
