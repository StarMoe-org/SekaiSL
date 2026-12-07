namespace MessagePack.Formatters
{
	public sealed class NullableSingleFormatter : IMessagePackFormatter<float?>, IMessagePackFormatter
	{
		public static readonly NullableSingleFormatter Instance = new NullableSingleFormatter();

		private NullableSingleFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, float? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, offset, ((float?)value).Value);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public float? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			float? result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = null;
			}
			else
			{
				float value = global::MessagePack.MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				result = null;
				result = value;
			}
			return result;
		}
	}
}
