namespace MessagePack.Formatters
{
	public sealed class NullableForceInt32BlockFormatter : IMessagePackFormatter<int?>, IMessagePackFormatter
	{
		public static readonly NullableForceInt32BlockFormatter Instance = new NullableForceInt32BlockFormatter();

		private NullableForceInt32BlockFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, int? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteInt32ForceInt32Block(ref bytes, offset, ((int?)value).Value);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public int? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			int? result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = null;
			}
			else
			{
				int value = global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				result = null;
				result = value;
			}
			return result;
		}
	}
}
