namespace MessagePack.Formatters
{
	public sealed class BooleanFormatter : IMessagePackFormatter<bool>, IMessagePackFormatter
	{
		public static readonly BooleanFormatter Instance = new BooleanFormatter();

		private BooleanFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, bool value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, offset, value);
		}

		public bool Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadBoolean(bytes, offset, out readSize);
		}
	}
}
