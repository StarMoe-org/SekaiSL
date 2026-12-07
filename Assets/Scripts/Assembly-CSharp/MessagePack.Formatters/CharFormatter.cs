namespace MessagePack.Formatters
{
	public sealed class CharFormatter : IMessagePackFormatter<char>, IMessagePackFormatter
	{
		public static readonly CharFormatter Instance = new CharFormatter();

		private CharFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, char value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteChar(ref bytes, offset, value);
		}

		public char Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadChar(bytes, offset, out readSize);
		}
	}
}
