namespace MessagePack.Formatters
{
	public sealed class ForceUInt32BlockFormatter : IMessagePackFormatter<uint>, IMessagePackFormatter
	{
		public static readonly ForceUInt32BlockFormatter Instance = new ForceUInt32BlockFormatter();

		private ForceUInt32BlockFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, uint value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteUInt32ForceUInt32Block(ref bytes, offset, value);
		}

		public uint Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadUInt32(bytes, offset, out readSize);
		}
	}
}
