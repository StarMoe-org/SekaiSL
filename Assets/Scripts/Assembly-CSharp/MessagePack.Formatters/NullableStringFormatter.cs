namespace MessagePack.Formatters
{
	public sealed class NullableStringFormatter : IMessagePackFormatter<string>, IMessagePackFormatter
	{
		public static readonly NullableStringFormatter Instance = new NullableStringFormatter();

		private NullableStringFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, string value, global::MessagePack.IFormatterResolver typeResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteString(ref bytes, offset, value);
		}

		public string Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver typeResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadString(bytes, offset, out readSize);
		}
	}
}
