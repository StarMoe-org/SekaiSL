using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class FilterAttributeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CardList.FilterAttribute>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CardList.FilterAttribute value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.CardList.FilterAttribute Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.CardList.FilterAttribute)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
