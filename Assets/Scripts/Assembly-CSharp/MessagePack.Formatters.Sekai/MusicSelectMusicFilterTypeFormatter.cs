using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MusicSelectMusicFilterTypeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicSelectMusicFilterType>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicSelectMusicFilterType value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.MusicSelectMusicFilterType Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.MusicSelectMusicFilterType)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
