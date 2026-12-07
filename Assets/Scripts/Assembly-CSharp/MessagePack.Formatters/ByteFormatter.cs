namespace MessagePack.Formatters
{
	public sealed class ByteFormatter : IMessagePackFormatter<byte>, IMessagePackFormatter
	{
		public static readonly ByteFormatter Instance = new ByteFormatter();

		private ByteFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, byte value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteByte(ref bytes, offset, value);
		}

		public byte Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadByte(bytes, offset, out readSize);
		}
	}
}
