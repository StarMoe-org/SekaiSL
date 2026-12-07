namespace MessagePack.Formatters
{
	public sealed class NullableInt64Formatter : IMessagePackFormatter<long?>, IMessagePackFormatter
	{
		public static readonly NullableInt64Formatter Instance = new NullableInt64Formatter();

		private NullableInt64Formatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, long? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, offset, ((long?)value).Value);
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
