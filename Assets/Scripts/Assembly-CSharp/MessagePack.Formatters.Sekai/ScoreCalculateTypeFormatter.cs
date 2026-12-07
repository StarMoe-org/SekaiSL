using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class ScoreCalculateTypeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ScoreCalculateType>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ScoreCalculateType value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.ScoreCalculateType Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.ScoreCalculateType)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
