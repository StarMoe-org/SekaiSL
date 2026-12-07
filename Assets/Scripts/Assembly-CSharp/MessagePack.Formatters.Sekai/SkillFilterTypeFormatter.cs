using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class SkillFilterTypeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.SkillFilterType>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.SkillFilterType value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.SkillFilterType Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.SkillFilterType)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
