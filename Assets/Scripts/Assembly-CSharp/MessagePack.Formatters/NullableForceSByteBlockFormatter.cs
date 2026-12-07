namespace MessagePack.Formatters
{
	public sealed class NullableForceSByteBlockFormatter : IMessagePackFormatter<sbyte?>, IMessagePackFormatter
	{
		public static readonly NullableForceSByteBlockFormatter Instance = new NullableForceSByteBlockFormatter();

		private NullableForceSByteBlockFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, sbyte? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteSByteForceSByteBlock(ref bytes, offset, ((sbyte?)value).Value);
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
