using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class CardSupplyTypeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CardSupplyType>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CardSupplyType value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.CardSupplyType Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.CardSupplyType)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
