namespace MessagePack.Formatters
{
	public sealed class NullableInt32Formatter : IMessagePackFormatter<int?>, IMessagePackFormatter
	{
		public static readonly NullableInt32Formatter Instance = new NullableInt32Formatter();

		private NullableInt32Formatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, int? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, ((int?)value).Value);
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
