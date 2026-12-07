using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MusicListViewModeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicListViewMode>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicListViewMode value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.MusicListViewMode Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.MusicListViewMode)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
