namespace MessagePack.Formatters
{
	public sealed class UInt16Formatter : IMessagePackFormatter<ushort>, IMessagePackFormatter
	{
		public static readonly UInt16Formatter Instance = new UInt16Formatter();

		private UInt16Formatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, ushort value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteUInt16(ref bytes, offset, value);
		}

		public ushort Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadUInt16(bytes, offset, out readSize);
		}
	}
}
