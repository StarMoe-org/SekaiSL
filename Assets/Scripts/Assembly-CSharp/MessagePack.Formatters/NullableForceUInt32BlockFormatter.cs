namespace MessagePack.Formatters
{
	public sealed class NullableForceUInt32BlockFormatter : IMessagePackFormatter<uint?>, IMessagePackFormatter
	{
		public static readonly NullableForceUInt32BlockFormatter Instance = new NullableForceUInt32BlockFormatter();

		private NullableForceUInt32BlockFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, uint? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteUInt32ForceUInt32Block(ref bytes, offset, ((uint?)value).Value);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public uint? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			uint? result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = null;
			}
			else
			{
				uint value = global::MessagePack.MessagePackBinary.ReadUInt32(bytes, offset, out readSize);
				result = null;
				result = value;
			}
			return result;
		}
	}
}
