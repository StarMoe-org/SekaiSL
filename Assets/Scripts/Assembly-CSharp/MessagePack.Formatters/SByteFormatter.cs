namespace MessagePack.Formatters
{
	public sealed class SByteFormatter : IMessagePackFormatter<sbyte>, IMessagePackFormatter
	{
		public static readonly SByteFormatter Instance = new SByteFormatter();

		private SByteFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, sbyte value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteSByte(ref bytes, offset, value);
		}

		public sbyte Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadSByte(bytes, offset, out readSize);
		}
	}
}
