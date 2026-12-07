using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class FilterUnitFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CardList.FilterUnit>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CardList.FilterUnit value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.CardList.FilterUnit Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.CardList.FilterUnit)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
