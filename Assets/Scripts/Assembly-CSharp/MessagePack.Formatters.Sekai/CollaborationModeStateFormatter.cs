using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class CollaborationModeStateFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.LiveMusicData.CollaborationModeState>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.LiveMusicData.CollaborationModeState value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.LiveMusicData.CollaborationModeState Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.LiveMusicData.CollaborationModeState)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
