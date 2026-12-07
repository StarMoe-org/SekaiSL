using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class FilterAnotherCutInFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CardList.FilterAnotherCutIn>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CardList.FilterAnotherCutIn value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.CardList.FilterAnotherCutIn Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.CardList.FilterAnotherCutIn)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
