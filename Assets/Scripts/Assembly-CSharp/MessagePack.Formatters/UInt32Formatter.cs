namespace MessagePack.Formatters
{
	public sealed class UInt32Formatter : IMessagePackFormatter<uint>, IMessagePackFormatter
	{
		public static readonly UInt32Formatter Instance = new UInt32Formatter();

		private UInt32Formatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, uint value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteUInt32(ref bytes, offset, value);
		}

		public uint Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadUInt32(bytes, offset, out readSize);
		}
	}
}
