namespace MessagePack.Formatters
{
	public sealed class Int32Formatter : IMessagePackFormatter<int>, IMessagePackFormatter
	{
		public static readonly Int32Formatter Instance = new Int32Formatter();

		private Int32Formatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, int value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, value);
		}

		public int Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
