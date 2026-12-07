namespace MessagePack.Formatters
{
	public sealed class Int64Formatter : IMessagePackFormatter<long>, IMessagePackFormatter
	{
		public static readonly Int64Formatter Instance = new Int64Formatter();

		private Int64Formatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, long value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, offset, value);
		}

		public long Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadInt64(bytes, offset, out readSize);
		}
	}
}
