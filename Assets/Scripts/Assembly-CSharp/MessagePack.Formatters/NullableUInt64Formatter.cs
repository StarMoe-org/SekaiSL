namespace MessagePack.Formatters
{
	public sealed class NullableUInt64Formatter : IMessagePackFormatter<ulong?>, IMessagePackFormatter
	{
		public static readonly NullableUInt64Formatter Instance = new NullableUInt64Formatter();

		private NullableUInt64Formatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, ulong? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteUInt64(ref bytes, offset, ((ulong?)value).Value);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public ulong? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			ulong? result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = null;
			}
			else
			{
				ulong value = global::MessagePack.MessagePackBinary.ReadUInt64(bytes, offset, out readSize);
				result = null;
				result = value;
			}
			return result;
		}
	}
}
