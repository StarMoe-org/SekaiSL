namespace MessagePack.Formatters
{
	public sealed class IgnoreFormatter<T> : IMessagePackFormatter<T>, IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, T value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public T Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			T val = default;
			readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, offset);
			return default;
		}
	}
}
