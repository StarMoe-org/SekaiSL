namespace MessagePack.Formatters
{
	public sealed class ByteArrayFormatter : IMessagePackFormatter<byte[]>, IMessagePackFormatter
	{
		public static readonly ByteArrayFormatter Instance = new ByteArrayFormatter();

		private ByteArrayFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, byte[] value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteBytes(ref bytes, offset, value);
		}

		public byte[] Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadBytes(bytes, offset, out readSize);
		}
	}
}
