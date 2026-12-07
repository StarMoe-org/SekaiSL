namespace MessagePack.Formatters
{
	public sealed class ForceInt32BlockFormatter : IMessagePackFormatter<int>, IMessagePackFormatter
	{
		public static readonly ForceInt32BlockFormatter Instance = new ForceInt32BlockFormatter();

		private ForceInt32BlockFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, int value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32ForceInt32Block(ref bytes, offset, value);
		}

		public int Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
