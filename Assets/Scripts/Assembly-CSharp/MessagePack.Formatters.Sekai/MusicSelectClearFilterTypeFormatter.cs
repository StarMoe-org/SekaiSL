using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MusicSelectClearFilterTypeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicSelectClearFilterType>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicSelectClearFilterType value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.MusicSelectClearFilterType Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.MusicSelectClearFilterType)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
