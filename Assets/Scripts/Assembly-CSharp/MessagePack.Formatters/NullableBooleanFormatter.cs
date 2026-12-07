namespace MessagePack.Formatters
{
	public sealed class NullableBooleanFormatter : IMessagePackFormatter<bool?>, IMessagePackFormatter
	{
		public static readonly NullableBooleanFormatter Instance = new NullableBooleanFormatter();

		private NullableBooleanFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, bool? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, offset, ((bool?)value).Value);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public bool? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			bool? result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = null;
			}
			else
			{
				bool value = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, offset, out readSize);
				result = null;
				result = value;
			}
			return result;
		}
	}
}
