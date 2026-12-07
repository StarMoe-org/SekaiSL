namespace MessagePack.Formatters
{
	public sealed class NullableDoubleFormatter : IMessagePackFormatter<double?>, IMessagePackFormatter
	{
		public static readonly NullableDoubleFormatter Instance = new NullableDoubleFormatter();

		private NullableDoubleFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, double? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteDouble(ref bytes, offset, ((double?)value).Value);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public double? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			double? result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = null;
			}
			else
			{
				double value = global::MessagePack.MessagePackBinary.ReadDouble(bytes, offset, out readSize);
				result = null;
				result = value;
			}
			return result;
		}
	}
}
