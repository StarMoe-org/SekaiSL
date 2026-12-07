namespace MessagePack.Formatters
{
	public sealed class NullableSByteFormatter : IMessagePackFormatter<sbyte?>, IMessagePackFormatter
	{
		public static readonly NullableSByteFormatter Instance = new NullableSByteFormatter();

		private NullableSByteFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, sbyte? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteSByte(ref bytes, offset, ((sbyte?)value).Value);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public sbyte? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			sbyte? result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = null;
			}
			else
			{
				sbyte value = global::MessagePack.MessagePackBinary.ReadSByte(bytes, offset, out readSize);
				result = null;
				result = value;
			}
			return result;
		}
	}
}
