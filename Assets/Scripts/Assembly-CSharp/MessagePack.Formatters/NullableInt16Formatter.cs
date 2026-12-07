namespace MessagePack.Formatters
{
	public sealed class NullableInt16Formatter : IMessagePackFormatter<short?>, IMessagePackFormatter
	{
		public static readonly NullableInt16Formatter Instance = new NullableInt16Formatter();

		private NullableInt16Formatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, short? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteInt16(ref bytes, offset, ((short?)value).Value);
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
