namespace MessagePack.Formatters
{
	public sealed class SingleFormatter : IMessagePackFormatter<float>, IMessagePackFormatter
	{
		public static readonly SingleFormatter Instance = new SingleFormatter();

		private SingleFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, float value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, offset, value);
		}

		public float Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadSingle(bytes, offset, out readSize);
		}
	}
}
