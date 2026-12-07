namespace MessagePack.Formatters
{
	public sealed class UInt64Formatter : IMessagePackFormatter<ulong>, IMessagePackFormatter
	{
		public static readonly UInt64Formatter Instance = new UInt64Formatter();

		private UInt64Formatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, ulong value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteUInt64(ref bytes, offset, value);
		}

		public ulong Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadUInt64(bytes, offset, out readSize);
		}
	}
}
