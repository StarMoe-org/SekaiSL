namespace MessagePack.Formatters
{
	public sealed class Int16Formatter : IMessagePackFormatter<short>, IMessagePackFormatter
	{
		public static readonly Int16Formatter Instance = new Int16Formatter();

		private Int16Formatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, short value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt16(ref bytes, offset, value);
		}

		public short Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadInt16(bytes, offset, out readSize);
		}
	}
}
