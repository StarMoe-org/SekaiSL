using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class FilteredTypeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.PublishedFilteredData.FilteredType>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.PublishedFilteredData.FilteredType value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.PublishedFilteredData.FilteredType Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.PublishedFilteredData.FilteredType)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
