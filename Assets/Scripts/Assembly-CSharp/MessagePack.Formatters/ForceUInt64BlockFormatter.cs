namespace MessagePack.Formatters
{
	public sealed class ForceUInt64BlockFormatter : IMessagePackFormatter<ulong>, IMessagePackFormatter
	{
		public static readonly ForceUInt64BlockFormatter Instance = new ForceUInt64BlockFormatter();

		private ForceUInt64BlockFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, ulong value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteUInt64ForceUInt64Block(ref bytes, offset, value);
		}

		public ulong Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadUInt64(bytes, offset, out readSize);
		}
	}
}
