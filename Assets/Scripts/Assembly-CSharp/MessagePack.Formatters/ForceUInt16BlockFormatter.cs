namespace MessagePack.Formatters
{
	public sealed class ForceUInt16BlockFormatter : IMessagePackFormatter<ushort>, IMessagePackFormatter
	{
		public static readonly ForceUInt16BlockFormatter Instance = new ForceUInt16BlockFormatter();

		private ForceUInt16BlockFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, ushort value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteUInt16ForceUInt16Block(ref bytes, offset, value);
		}

		public ushort Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadUInt16(bytes, offset, out readSize);
		}
	}
}
