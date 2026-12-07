using Sekai.MusicScoreMaker.Ingame.Models;

namespace MessagePack.Formatters.Sekai.MusicScoreMaker.Ingame.Models
{
	public sealed class NoteBaseTypeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
