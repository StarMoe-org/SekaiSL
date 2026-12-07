using MessagePack.Formatters;

namespace MessagePack
{
	public interface IFormatterResolver
	{
		global::MessagePack.Formatters.IMessagePackFormatter<T> GetFormatter<T>();
	}
}
