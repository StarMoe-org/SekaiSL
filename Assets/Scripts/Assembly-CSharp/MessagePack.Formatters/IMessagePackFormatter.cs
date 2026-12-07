namespace MessagePack.Formatters
{
	public interface IMessagePackFormatter
	{
	}
	public interface IMessagePackFormatter<T> : IMessagePackFormatter
	{
		int Serialize(ref byte[] bytes, int offset, T value, global::MessagePack.IFormatterResolver formatterResolver);

		T Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize);
	}
}
