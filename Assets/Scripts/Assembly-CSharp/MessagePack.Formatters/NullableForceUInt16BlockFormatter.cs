namespace MessagePack.Formatters
{
	public sealed class NullableForceUInt16BlockFormatter : IMessagePackFormatter<ushort?>, IMessagePackFormatter
	{
		public static readonly NullableForceUInt16BlockFormatter Instance = new NullableForceUInt16BlockFormatter();

		private NullableForceUInt16BlockFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, ushort? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteUInt16ForceUInt16Block(ref bytes, offset, ((ushort?)value).Value);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public ushort? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			ushort? result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = null;
			}
			else
			{
				ushort value = global::MessagePack.MessagePackBinary.ReadUInt16(bytes, offset, out readSize);
				result = null;
				result = value;
			}
			return result;
		}
	}
}
