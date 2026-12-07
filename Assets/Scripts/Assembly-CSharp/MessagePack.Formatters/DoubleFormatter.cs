namespace MessagePack.Formatters
{
	public sealed class DoubleFormatter : IMessagePackFormatter<double>, IMessagePackFormatter
	{
		public static readonly DoubleFormatter Instance = new DoubleFormatter();

		private DoubleFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, double value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteDouble(ref bytes, offset, value);
		}

		public double Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadDouble(bytes, offset, out readSize);
		}
	}
}
