namespace MessagePack.Formatters
{
	public sealed class ForceInt64BlockFormatter : IMessagePackFormatter<long>, IMessagePackFormatter
	{
		public static readonly ForceInt64BlockFormatter Instance = new ForceInt64BlockFormatter();

		private ForceInt64BlockFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, long value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt64ForceInt64Block(ref bytes, offset, value);
		}

		public long Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadInt64(bytes, offset, out readSize);
		}
	}
}
