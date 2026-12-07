namespace MessagePack.Formatters
{
	public sealed class NullableForceInt16BlockFormatter : IMessagePackFormatter<short?>, IMessagePackFormatter
	{
		public static readonly NullableForceInt16BlockFormatter Instance = new NullableForceInt16BlockFormatter();

		private NullableForceInt16BlockFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, short? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteInt16ForceInt16Block(ref bytes, offset, ((short?)value).Value);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public short? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			short? result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = null;
			}
			else
			{
				short value = global::MessagePack.MessagePackBinary.ReadInt16(bytes, offset, out readSize);
				result = null;
				result = value;
			}
			return result;
		}
	}
}
