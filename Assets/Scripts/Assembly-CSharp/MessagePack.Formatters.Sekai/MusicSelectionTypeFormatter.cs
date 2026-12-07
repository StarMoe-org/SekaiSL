using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MusicSelectionTypeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicSelectionType>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicSelectionType value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.MusicSelectionType Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.MusicSelectionType)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
