namespace MessagePack.Formatters
{
	public sealed class NullableUInt16Formatter : IMessagePackFormatter<ushort?>, IMessagePackFormatter
	{
		public static readonly NullableUInt16Formatter Instance = new NullableUInt16Formatter();

		private NullableUInt16Formatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, ushort? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteUInt16(ref bytes, offset, ((ushort?)value).Value);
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
